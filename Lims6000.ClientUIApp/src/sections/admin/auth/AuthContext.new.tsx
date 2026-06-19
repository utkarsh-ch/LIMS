// Enhanced AuthContext with Lab-Specific Permissions
import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';

import authService from './authService.new';
import { UserLabRs, UserPermissionContext, UserRs } from './authTypes';

// Define the shape of our authentication context
interface AuthContextType {
  user: UserRs | null;
  userLabs: UserLabRs[];
  currentLab: UserLabRs | null;
  currentStateId: number | null;
  permissionContext: UserPermissionContext | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (username: string, password: string) => Promise<boolean>;
  logout: () => void;
  hasRole: (role: string) => boolean;
  hasPermission: (permission: string) => boolean;
  hasClaim: (claimType: string, claimValue?: string) => boolean;
  getRoleNames: () => string[];
  getPermissions: () => string[];
  getAllClaims: () => Array<{type: string, value: string, source: 'user' | 'role' | 'lab'}>;
  switchLab: (labId: number) => Promise<boolean>;
  refreshUserInfo: () => Promise<void>;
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
  permissionContext: null,
  isAuthenticated: false,
  isLoading: true,
  login: async () => false,
  logout: () => {},
  hasRole: () => false,
  hasPermission: () => false,
  hasClaim: () => false,
  getRoleNames: () => [],
  getPermissions: () => [],
  getAllClaims: () => [],
  switchLab: async () => false,
  refreshUserInfo: async () => {},
  hasLabAccess: () => false,
  getEffectiveLabId: () => null,
  getEffectiveStateId: () => null,
});

// Create the AuthProvider component
interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider: React.FC<AuthProviderProps> = ({ children }) => {
  const [user, setUser] = useState<UserRs | null>(null);
  const [userLabs, setUserLabs] = useState<UserLabRs[]>([]);
  const [currentLab, setCurrentLab] = useState<UserLabRs | null>(null);
  const [permissionContext, setPermissionContext] = useState<UserPermissionContext | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Initialize auth state
  useEffect(() => {
    initializeAuthState();
  }, []);

  // Initialize authentication state from localStorage
  const initializeAuthState = async () => {
    try {
      console.log('🚀 AuthContext: Initializing auth state...');

      // Setup axios interceptor for auth header
      authService.setupAxiosInterceptor();

      // Load the user from local storage
      const currentUser = authService.getUser();
      const labs = authService.getUserLabs();
      const currentLabData = authService.getCurrentLab();
      const permissions = authService.getPermissionContext();

      console.log('📊 AuthContext: Auth state loaded:', {
        hasUser: !!currentUser,
        username: currentUser?.userName,
        labCount: labs.length,
        currentLabName: currentLabData?.labName,
        currentLabId: currentLabData?.labId,
        hasPermissions: !!permissions,
      });

      setUser(currentUser);
      setUserLabs(labs);
      setCurrentLab(currentLabData);
      setPermissionContext(permissions);

      // If we have a user but no permissions, try to fetch them
      if (currentUser && currentLabData && !permissions) {
        try {
          const labAuth = await authService.fetchLabPermissions(currentLabData.labId);
          if (labAuth) {
            setPermissionContext({
              globalRoles: labAuth.globalRoles,
              labRoles: labAuth.labRoles,
              labPermissions: labAuth.labPermissions,
              effectivePermissions: labAuth.effectivePermissions,
            });
          }
        } catch (error) {
          console.error('Failed to fetch lab permissions on init:', error);
        }
      }
    } catch (error) {
      console.error('❌ AuthContext: Error initializing auth state:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const login = async (username: string, password: string): Promise<boolean> => {
    try {
      const success = await authService.login(username, password);
      
      if (success) {
        // Reload auth state after successful login
        const currentUser = authService.getUser();
        const labs = authService.getUserLabs();
        const currentLabData = authService.getCurrentLab();
        const permissions = authService.getPermissionContext();

        setUser(currentUser);
        setUserLabs(labs);
        setCurrentLab(currentLabData);
        setPermissionContext(permissions);
      }

      return success;
    } catch (error) {
      console.error('Login error:', error);
      return false;
    }
  };

  const logout = () => {
    authService.logout();
    setUser(null);
    setUserLabs([]);
    setCurrentLab(null);
    setPermissionContext(null);
  };

  const hasRole = (role: string): boolean => {
    return authService.hasRole(role);
  };

  const hasPermission = (permission: string): boolean => {
    return authService.hasPermission(permission);
  };

  const hasClaim = (claimType: string, claimValue?: string): boolean => {
    if (!permissionContext) return false;

    // Check user claims
    if (user?.userClaimRss) {
      const hasUserClaim = user.userClaimRss.some(claim => 
        claim.claimType === claimType && 
        (!claimValue || claim.claimValue === claimValue)
      );
      if (hasUserClaim) return true;
    }

    // Check role claims (global and lab-specific)
    const allRoles = [
      ...permissionContext.globalRoles,
      ...permissionContext.labRoles
    ];

    return allRoles.some(role => 
      role.roleClaimRss.some(claim =>
        claim.claimType === claimType &&
        (!claimValue || claim.claimValue === claimValue)
      )
    );
  };

  const getRoleNames = (): string[] => {
    if (!permissionContext) return [];
    
    const globalRoleNames = permissionContext.globalRoles.map(r => r.name);
    const labRoleNames = permissionContext.labRoles.map(r => r.name);
    
    return [...new Set([...globalRoleNames, ...labRoleNames])];
  };

  const getPermissions = (): string[] => {
    return permissionContext?.effectivePermissions || [];
  };

  const getAllClaims = (): Array<{type: string, value: string, source: 'user' | 'role' | 'lab'}> => {
    const claims: Array<{type: string, value: string, source: 'user' | 'role' | 'lab'}> = [];

    // User claims
    if (user?.userClaimRss) {
      user.userClaimRss.forEach(claim => {
        if (claim.claimType && claim.claimValue) {
          claims.push({
            type: claim.claimType,
            value: claim.claimValue,
            source: 'user'
          });
        }
      });
    }

    // Role claims (global)
    permissionContext?.globalRoles.forEach(role => {
      role.roleClaimRss.forEach(claim => {
        claims.push({
          type: claim.claimType,
          value: claim.claimValue,
          source: 'role'
        });
      });
    });

    // Lab-specific permissions
    permissionContext?.labPermissions.forEach(perm => {
      if (perm.permissionName) {
        claims.push({
          type: 'permission',
          value: perm.permissionName,
          source: 'lab'
        });
      }
    });

    return claims;
  };

  const switchLab = async (labId: number): Promise<boolean> => {
    try {
      await authService.setCurrentLabId(labId);
      
      // Update state
      const newCurrentLab = authService.getCurrentLab();
      const newPermissions = authService.getPermissionContext();
      
      setCurrentLab(newCurrentLab);
      setPermissionContext(newPermissions);
      
      return true;
    } catch (error) {
      console.error('Failed to switch lab:', error);
      return false;
    }
  };

  const refreshUserInfo = async () => {
    try {
      const userInfo = await authService.getCurrentUser();
      if (userInfo) {
        setUser(userInfo.user);
        setUserLabs(userInfo.availableLabs);
        
        // Re-fetch permissions for current lab if needed
        if (currentLab) {
          const labAuth = await authService.fetchLabPermissions(currentLab.labId);
          if (labAuth) {
            setPermissionContext({
              globalRoles: labAuth.globalRoles,
              labRoles: labAuth.labRoles,
              labPermissions: labAuth.labPermissions,
              effectivePermissions: labAuth.effectivePermissions,
            });
          }
        }
      }
    } catch (error) {
      console.error('Failed to refresh user info:', error);
    }
  };

  const hasLabAccess = (labId: number): boolean => {
    return userLabs.some(lab => lab.labId === labId);
  };

  const getEffectiveLabId = (labId?: number): number | null => {
    if (labId && hasLabAccess(labId)) {
      return labId;
    }
    return currentLab?.labId || null;
  };

  const getEffectiveStateId = (labId?: number): number | null => {
    const effectiveLabId = getEffectiveLabId(labId);
    if (!effectiveLabId) return null;
    
    const lab = userLabs.find(l => l.labId === effectiveLabId);
    return lab?.stateId || null;
  };

  const currentStateId = currentLab?.stateId || null;

  const contextValue: AuthContextType = {
    user,
    userLabs,
    currentLab,
    currentStateId,
    permissionContext,
    isAuthenticated: !!user,
    isLoading,
    login,
    logout,
    hasRole,
    hasPermission,
    hasClaim,
    getRoleNames,
    getPermissions,
    getAllClaims,
    switchLab,
    refreshUserInfo,
    hasLabAccess,
    getEffectiveLabId,
    getEffectiveStateId,
  };

  return <AuthContext.Provider value={contextValue}>{children}</AuthContext.Provider>;
};

// Custom hook to use the auth context
export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

// Lab context hook
export const useLabContext = () => {
  const { currentLab, currentStateId, switchLab, hasLabAccess } = useAuth();
  return { currentLab, currentStateId, switchLab, hasLabAccess };
};

// Permission hook
export const usePermissions = () => {
  const { hasPermission, hasRole, getPermissions } = useAuth();
  return { hasPermission, hasRole, getPermissions };
};

export default AuthContext;