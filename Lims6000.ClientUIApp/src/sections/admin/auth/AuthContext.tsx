// src/features/auth/AuthContext.tsx
import React, { createContext, useContext, useState, useEffect, ReactNode, useRef } from 'react';

import authService, { User } from './authService';
import { UserLab } from './types';

// Define the shape of our authentication context
interface AuthContextType {
  user: User | null;
  userLabs: UserLab[];
  currentLab: UserLab | null;
  currentStateId: number | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  hasInitializedAuth: boolean;
  login: (username: string, password: string) => Promise<boolean>;
  logout: () => void;
  hasRole: (role: string) => boolean;
  hasClaim: (claimType: string, claimValue?: string) => boolean;
  getRoleNames: () => string[];
  getAllClaims: () => Array<{type: string, value: string, source: 'user' | 'role'}>;
  switchLab: (labId: number) => Promise<boolean>;
  refreshUserLabs: () => Promise<void>;
  hasLabAccess: (labId: number) => boolean;
  getEffectiveLabId: (labId?: number) => number | null;
  getEffectiveStateId: (labId?: number) => number | null;
}

// Create the context with a default value
const AuthContext = createContext<AuthContextType>({
  user: null,
  userLabs: [],
  currentLab: null,
  currentStateId: null,
  isAuthenticated: false,
  isLoading: true,
  hasInitializedAuth: false,
  login: async () => false,
  logout: () => {},
  hasRole: () => false,
  hasClaim: () => false,
  getRoleNames: () => [],
  getAllClaims: () => [],
  switchLab: async () => false,
  refreshUserLabs: async () => {},
  hasLabAccess: () => false,
  getEffectiveLabId: () => null,
  getEffectiveStateId: () => null,
});

// Create the AuthProvider component
interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider: React.FC<AuthProviderProps> = ({ children }) => {
  const [user, setUser] = useState<User | null>(null);
  const [userLabs, setUserLabs] = useState<UserLab[]>([]);
  const [currentLab, setCurrentLab] = useState<UserLab | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [hasInitializedAuth, setHasInitializedAuth] = useState(false);
  const hasInitialized = useRef(false);

  // Initialize auth state
  useEffect(() => {
    if (!hasInitialized.current) {
      hasInitialized.current = true;
      initializeAuthState();
    }
  }, []);

  // Initialize authentication state from localStorage
  const initializeAuthState = () => {
    try {
      // Initialize the auth service
      authService.initializeAuth();

      // Check if we have a token first
      const token = authService.getToken();
      
      if (!token) {
        setIsLoading(false);
        setHasInitializedAuth(true);
        return;
      }

      // Load the user from local storage
      const currentUser = authService.getUser();
      const labs = authService.getUserLabs();
      const defaultLab = authService.getDefaultLab();

      setUser(currentUser);
      setUserLabs(labs);
      setCurrentLab(defaultLab);
      
      // Don't call setCurrentLabId during initialization as it tries to fetch permissions
      // The login flow already handles this properly

      // Set loading to false now that we have essential auth data
      setIsLoading(false);
      setHasInitializedAuth(true);

      // Additional debugging
      if (currentUser && labs.length === 0) {
        // Try to fetch labs if we have a user but no labs
        if (currentUser) {
          authService
            .refreshUserLabs()
            .then(newLabs => {
              // Update the state with newly fetched labs
              const newDefaultLab = authService.getDefaultLab();
              setUserLabs(newLabs);
              setCurrentLab(newDefaultLab);
              
              // Don't call setCurrentLabId here - let the login flow handle it
            })
            .catch(error => {
              // Silent error handling - initialization continues
            });
        }
      }
    } catch (error) {
      setIsLoading(false);
      setHasInitializedAuth(true);
    }
  };

  // Login function
  const login = async (username: string, password: string): Promise<boolean> => {
    try {


      const success = await authService.login(username, password);

      if (success) {


        // Update state with new user data
        const newUser = authService.getUser();
        const newUserLabs = authService.getUserLabs();
        const newDefaultLab = authService.getDefaultLab();


        setUser(newUser);
        setUserLabs(newUserLabs);
        setCurrentLab(newDefaultLab);
        
        // Don't call setCurrentLabId here - the login method already handles fetching permissions

        // Verify the state was set correctly


        // If we still don't have labs, there might be an issue
        if (newUserLabs.length === 0) {
        }
      } else {

      }

      return success;
    } catch (error) {

      return false;
    }
  };

  // Logout function
  const logout = () => {

    authService.logout();
    setUser(null);
    setUserLabs([]);
    setCurrentLab(null);

  };

  // Switch to a different lab
  const switchLab = async (labId: number): Promise<boolean> => {


    const lab = userLabs.find(l => l.labId === labId);
    if (lab) {
      setCurrentLab(lab);
      // Store the current lab ID in localStorage and fetch permissions
      await authService.setCurrentLabId(labId);

      return true;
    }


    return false;
  };

  // Refresh user labs from the server
  const refreshUserLabs = async (): Promise<void> => {
    try {


      if (!user) {

        return;
      }

      const refreshedLabs = await authService.refreshUserLabs();

      setUserLabs(refreshedLabs);

      // Update current lab if it still exists
      if (currentLab) {
        const updatedCurrentLab = refreshedLabs.find(l => l.labId === currentLab.labId);
        if (updatedCurrentLab) {
          setCurrentLab(updatedCurrentLab);

        } else {
          const newDefaultLab = authService.getDefaultLab();
          setCurrentLab(newDefaultLab);
        }
      }


    } catch (error) {

    }
  };

  // Check if user has a specific role
  const hasRole = (role: string): boolean => {
    const result = authService.hasRole(role);

    return result;
  };

  // Check if user has a specific claim
  const hasClaim = (claimType: string, claimValue?: string): boolean => {
    const result = authService.hasClaim(claimType, claimValue);

    return result;
  };

  // Get role names as simple array (backward compatibility)
  const getRoleNames = (): string[] => {
    const result = authService.getRoleNames();

    return result;
  };

  // Get all claims for the user
  const getAllClaims = (): Array<{type: string, value: string, source: 'user' | 'role'}> => {
    const result = authService.getAllClaims();

    return result;
  };

  // Check if user has access to a specific lab
  const hasLabAccess = (labId: number): boolean => {
    const result = authService.hasLabAccess(labId);

    return result;
  };

  // Get effective lab ID for API calls
  const getEffectiveLabId = (labId?: number): number | null => {
    if (labId && hasLabAccess(labId)) {

      return labId;
    }

    const effectiveId = currentLab?.labId || null;

    return effectiveId;
  };

  // Get effective state ID for API calls
  const getEffectiveStateId = (labId?: number): number | null => {
    if (labId && hasLabAccess(labId)) {
      const lab = userLabs.find(l => l.labId === labId);
      const stateId = lab?.stateId || null;

      return stateId;
    }

    const effectiveStateId = currentLab?.stateId || null;

    return effectiveStateId;
  };

  // Create the context value object
  const value = {
    user,
    userLabs,
    currentLab,
    currentStateId: currentLab?.stateId || null,
    isAuthenticated: !!user,
    isLoading,
    hasInitializedAuth,
    login,
    logout,
    hasRole,
    hasClaim,
    getRoleNames,
    getAllClaims,
    switchLab,
    refreshUserLabs,
    hasLabAccess,
    getEffectiveLabId,
    getEffectiveStateId,
  };

  // Log context state changes for debugging
  useEffect(() => {
  }, [user, userLabs, currentLab, isLoading, hasInitializedAuth]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

// Custom hook for using the auth context
export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

export default AuthContext;
