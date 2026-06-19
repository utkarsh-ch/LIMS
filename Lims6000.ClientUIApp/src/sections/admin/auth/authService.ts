// src/sections/admin/auth/authService.ts
import axios from 'axios';

import { apiClient } from '../../../api/client';
import appConfig from '../../../config/appConfig';
import { ServiceResponse } from '../../shared/types/common';

import { UserLab, UserWithLabs } from './types';

// Define types for authentication
export interface LoginRequest {
  username: string;
  password: string;
}

export interface RoleClaim {
  type: string;
  value: string;
}

export interface UserClaim {
  type: string;
  value: string;
}

export interface RoleWithClaims {
  name: string;
  id: number; // Server returns integer ID, not GUID
  claims: RoleClaim[];
}

export interface LoginResponse {
  token: string;
  refreshToken?: string;
  username: string;
  roles: RoleWithClaims[];
  userClaims: UserClaim[];
  expires: string;
  // Removed userId since it's not needed - the server gets this from the token
}

export interface User {
  username: string;
  email?: string; // Added email field that server returns in /me endpoint
  roles: RoleWithClaims[];
  userClaims: UserClaim[];
  // Removed userId since we don't need it for API calls
}

/**
 * Authentication service for handling login, logout, and token management
 */
class AuthService {
  private tokenKey = 'auth_token';
  private userKey = 'user_info';
  private userLabsKey = 'user_labs';
  private currentLabKey = 'current_lab_id';

  /**
   * Attempt to login with username and password
   */
  async login(username: string, password: string): Promise<boolean> {
    try {

      // Create API endpoint by combining base URL with auth endpoint
      const apiUrl = `${appConfig.api.baseUrl}/auth/login`;


      // Make a direct request to the authentication endpoint
      const response = await axios.post<LoginResponse>(apiUrl, { username, password });


      // Debug: Log the entire response to see what fields are actually available

      if (response.data && response.data.token) {
        // Store the token and user info in localStorage
        localStorage.setItem(this.tokenKey, response.data.token);

        // Handle new response format - userClaims come from the user object
        const userData: User = {
          username: response.data.user?.userName || response.data.username,
          email: response.data.user?.email,
          roles: response.data.globalRoles || response.data.roles || [],
          userClaims: response.data.user?.userClaims || [],
        };

        localStorage.setItem(this.userKey, JSON.stringify(userData));
        
        // Store available labs if they come with login response
        let defaultLab = null;
        if (response.data.availableLabs) {
          localStorage.setItem(this.userLabsKey, JSON.stringify(response.data.availableLabs));
          
          // Find default lab
          defaultLab = response.data.availableLabs.find((lab: any) => lab.isDefaultLab);
          if (defaultLab) {
            localStorage.setItem(this.currentLabKey, defaultLab.labId.toString());
          }
        }

        // Configure axios to use the token for future requests MUST BE BEFORE ANY API CALLS
        apiClient.defaults.headers.common['Authorization'] = `Bearer ${response.data.token}`;


        // Fetch lab permissions for the default lab if one exists
        if (defaultLab) {
          try {
            const permissionsUrl = `/auth/lab-permissions/${defaultLab.labId}`;
            const permissionsResponse = await apiClient.get(permissionsUrl);
            if (permissionsResponse.data) {
              localStorage.setItem('lab_permissions', JSON.stringify(permissionsResponse.data));
            }
          } catch (error: any) {
            // Log more details about the error
            if (error.response) {
            } else if (error.request) {
            } else {
            }
            // Don't fail login if permissions fetch fails
          }
        }

        // After successful login, fetch user labs if not included in response
        if (!response.data.availableLabs) {
          try {
            await this.fetchAndStoreUserLabs();
          } catch (labError: any) {
            // Don't fail the login if lab fetching fails, but let's investigate why

            // Check if it's a network issue or API issue
            if (labError.response) {
            } else if (labError.request) {
            } else {
            }
          }
        }

        return true;
      }

      return false;
    } catch (error: any) {

      // More detailed error logging
      if (error.response) {
      }

      return false;
    }
  }

  /**
   * Fetch user labs for the currently authenticated user
   * @returns Promise with array of UserLab data
   */
  async fetchUserLabs(): Promise<UserLab[]> {
    try {

      const endpoint = `/admin/FetchUserLabRss`;

      const response = await apiClient.get<ServiceResponse<UserLab[]>>(endpoint);


      if (!response.data || response.data.success === false) {
        const errorMessage = response.data?.message || 'Failed to fetch user labs';
        throw new Error(errorMessage);
      }

      const userLabs = response.data.data || [];

      return userLabs;
    } catch (error: any) {
      throw error;
    }
  }

  /**
   * Fetch user labs and store them in localStorage
   */
  private async fetchAndStoreUserLabs(): Promise<void> {
    try {

      const userLabs = await this.fetchUserLabs();


      localStorage.setItem(this.userLabsKey, JSON.stringify(userLabs));


      // Log default lab info
      const defaultLab = userLabs.find(lab => lab.isDefaultLab);
      if (defaultLab) {
      } else {
      }
    } catch (error) {
      // Clear any existing lab data on error
      localStorage.removeItem(this.userLabsKey);
      throw error; // Re-throw to let caller handle
    }
  }

  /**
   * Get the stored user labs from localStorage
   * @returns Array of UserLab objects or empty array
   */
  getUserLabs(): UserLab[] {
    try {
      const labsJson = localStorage.getItem(this.userLabsKey);
      if (labsJson) {
        const labs = JSON.parse(labsJson) as UserLab[];
        return labs;
      }
    } catch (error) {
    }
    return [];
  }

  /**
   * Get the user's default lab
   * @returns The default UserLab or null if none found
   */
  getDefaultLab(): UserLab | null {
    const userLabs = this.getUserLabs();
    const defaultLab = userLabs.find(lab => lab.isDefaultLab) || null;

    if (defaultLab) {
    } else {
    }

    return defaultLab;
  }

  /**
   * Get the current user with lab information
   * @returns UserWithLabs object or null
   */
  getUserWithLabs(): UserWithLabs | null {
    const user = this.getUser();
    if (!user) {
      return null;
    }

    const userLabs = this.getUserLabs();
    const defaultLab = this.getDefaultLab();

    return {
      username: user.username,
      email: user.email,
      roles: user.roles,
      userClaims: user.userClaims,
      userLabs: userLabs,
      defaultLab: defaultLab || undefined,
    };
  }

  /**
   * Refresh user labs data
   * @returns Promise that resolves when labs are refreshed
   */
  async refreshUserLabs(): Promise<UserLab[]> {
    const user = this.getUser();
    if (!user) {
      throw new Error('No authenticated user found');
    }

    const userLabs = await this.fetchUserLabs();
    localStorage.setItem(this.userLabsKey, JSON.stringify(userLabs));
    return userLabs;
  }

  /**
   * Check if user has access to a specific lab
   * @param labId The lab ID to check
   * @returns Boolean indicating if user has access to the lab
   */
  hasLabAccess(labId: number): boolean {
    const userLabs = this.getUserLabs();
    return userLabs.some(lab => lab.labId === labId);
  }

  /**
   * Get the effective lab ID to use for API calls
   * If no specific lab is provided, use the default lab
   * @param labId Optional specific lab ID
   * @returns Lab ID to use or null if none available
   */
  getEffectiveLabId(labId?: number): number | null {
    if (labId && this.hasLabAccess(labId)) {
      return labId;
    }

    const defaultLab = this.getDefaultLab();
    return defaultLab ? defaultLab.labId : null;
  }

  /**
   * Get the effective state ID to use for API calls
   * If no specific lab is provided, use the default lab's state
   * If a specific lab is provided, get that lab's state
   * @param labId Optional specific lab ID to get state for
   * @returns State ID to use or null if none available
   */
  getEffectiveStateId(labId?: number): number | null {
    // If a specific lab ID is provided, find that lab's state
    if (labId) {
      const userLabs = this.getUserLabs();
      const specificLab = userLabs.find(lab => lab.labId === labId);
      if (specificLab && this.hasLabAccess(labId)) {
        return specificLab.stateId;
      }
    }

    // Fall back to default lab's state
    const defaultLab = this.getDefaultLab();
    return defaultLab ? defaultLab.stateId : null;
  }

  /**
   * Get state ID for a specific lab
   * @param labId The lab ID to get state for
   * @returns State ID for the lab or null if lab not found/accessible
   */
  getStateIdForLab(labId: number): number | null {
    if (!this.hasLabAccess(labId)) {
      return null;
    }

    const userLabs = this.getUserLabs();
    const lab = userLabs.find(lab => lab.labId === labId);
    return lab ? lab.stateId : null;
  }

  /**
   * Set the current lab ID and fetch permissions for that lab
   * @param labId The lab ID to set as current
   */
  async setCurrentLabId(labId: number): Promise<void> {
    localStorage.setItem(this.currentLabKey, labId.toString());
    
    // Fetch permissions for the new lab
    try {
      const permissionsResponse = await apiClient.get(`/auth/lab-permissions/${labId}`);
      if (permissionsResponse.data) {
        localStorage.setItem('lab_permissions', JSON.stringify(permissionsResponse.data));
      }
    } catch (error) {
    }
  }

  /**
   * Get the current lab ID
   * @returns The current lab ID or null if not set
   */
  getCurrentLabId(): number | null {
    const labIdStr = localStorage.getItem(this.currentLabKey);
    if (labIdStr) {
      const labId = parseInt(labIdStr, 10);
      // Verify the user still has access to this lab
      if (this.hasLabAccess(labId)) {
        return labId;
      }
    }
    // Fall back to default lab
    const defaultLab = this.getDefaultLab();
    return defaultLab ? defaultLab.labId : null;
  }

  /**
   * Get the current lab object
   * @returns The current UserLab or null if not found
   */
  getCurrentLab(): UserLab | null {
    const currentLabId = this.getCurrentLabId();
    if (currentLabId) {
      const userLabs = this.getUserLabs();
      return userLabs.find(lab => lab.labId === currentLabId) || null;
    }
    return null;
  }

  /**
   * Log the user out by removing stored tokens
   */
  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
    localStorage.removeItem(this.userLabsKey);
    localStorage.removeItem(this.currentLabKey);
    localStorage.removeItem('lab_permissions');

    // Remove authorization header from future requests
    delete apiClient.defaults.headers.common['Authorization'];
  }

  /**
   * Get the current authentication token
   */
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  /**
   * Get the current lab permissions
   */
  getLabPermissions(): any | null {
    const permissionsJson = localStorage.getItem('lab_permissions');
    if (permissionsJson) {
      try {
        return JSON.parse(permissionsJson);
      } catch (error) {
        return null;
      }
    }
    return null;
  }

  /**
   * Get the current authenticated user
   */
  getUser(): User | null {
    const userJson = localStorage.getItem(this.userKey);
    if (userJson) {
      try {
        const user = JSON.parse(userJson) as User;
        return user;
      } catch (error) {
        return null;
      }
    }
    return null;
  }

  /**
   * Check if user is authenticated
   */
  isAuthenticated(): boolean {
    const hasToken = this.getToken() !== null;
    return hasToken;
  }

  /**
   * Check if user has a specific role
   */
  hasRole(role: string): boolean {
    const user = this.getUser();
    const hasRole = user !== null && user.roles && user.roles.some(r => r.name === role);
    return hasRole;
  }

  /**
   * Get all role names as a simple array (for backward compatibility)
   */
  getRoleNames(): string[] {
    const user = this.getUser();
    return user ? user.roles.map(r => r.name) : [];
  }

  /**
   * Check if user has a specific claim (from either user claims or role claims)
   */
  hasClaim(claimType: string, claimValue?: string): boolean {
    const user = this.getUser();
    if (!user) return false;

    // Check user claims
    const hasUserClaim = user.userClaims.some(c => 
      c.type === claimType && (claimValue === undefined || c.value === claimValue)
    );

    if (hasUserClaim) return true;

    // Check role claims
    const hasRoleClaim = user.roles.some(role =>
      role.claims.some(c => 
        c.type === claimType && (claimValue === undefined || c.value === claimValue)
      )
    );

    return hasRoleClaim;
  }

  /**
   * Get all claims for the user (combines user claims and role claims)
   */
  getAllClaims(): Array<{type: string, value: string, source: 'user' | 'role'}> {
    const user = this.getUser();
    if (!user) return [];

    const claims: Array<{type: string, value: string, source: 'user' | 'role'}> = [];

    // Add user claims
    user.userClaims.forEach(claim => {
      claims.push({ ...claim, source: 'user' });
    });

    // Add role claims
    user.roles.forEach(role => {
      role.claims.forEach(claim => {
        claims.push({ ...claim, source: 'role' });
      });
    });

    return claims;
  }

  /**
   * Fetch current user info from the /me endpoint
   * @returns Promise with current user data
   */
  async getCurrentUser(): Promise<User | null> {
    try {
      
      const apiUrl = `${appConfig.api.baseUrl}/auth/me`;
      const response = await apiClient.get(apiUrl);
      
      
      if (response.data) {
        const userData: User = {
          username: response.data.username,
          email: response.data.email,
          roles: response.data.roles || [],
          userClaims: response.data.userClaims || [],
        };
        
        // Update localStorage with fresh user data
        localStorage.setItem(this.userKey, JSON.stringify(userData));
        
        return userData;
      }
      
      return null;
    } catch (error: any) {
      if (error.response?.status === 401) {
        // Token is invalid, clear auth state
        this.logout();
      }
      return null;
    }
  }

  /**
   * Initialize auth state from localStorage when the app loads
   */
  initializeAuth(): void {

    const token = this.getToken();
    if (token) {
      apiClient.defaults.headers.common['Authorization'] = `Bearer ${token}`;

      // Optionally refresh user labs on app initialization
      const user = this.getUser();
      if (user) {
        // Refresh labs in background, but don't block app initialization
        this.fetchAndStoreUserLabs().catch(error => {
        });
      }
    } else {
    }
  }
}

// Export a singleton instance
export const authService = new AuthService();
export default authService;
