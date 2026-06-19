// Enhanced Auth Service with Lab-Specific Permissions
import axios from 'axios';

import { apiClient } from '../../../api/client';
import appConfig from '../../../config/appConfig';
import { ServiceResponse } from '../../shared/types/common';

import {
  CurrentUserResponse,
  LoginRequest,
  LoginResponse,
  UserAuthenticationRs,
  UserLabAuthorizationRs,
  UserLabRs,
  UserPermissionContext,
  UserRs,
} from './authTypes';

/**
 * Enhanced Authentication service for handling login, logout, token management,
 * and lab-specific permissions
 */
class AuthService {
  private tokenKey = 'auth_token';
  private userKey = 'user_info';
  private userLabsKey = 'user_labs';
  private currentLabKey = 'current_lab_id';
  private labPermissionsKey = 'lab_permissions';

  /**
   * Attempt to login with username and password
   */
  async login(username: string, password: string): Promise<boolean> {
    try {
      console.log('🚀 Starting login process for:', username);

      // Create API endpoint by combining base URL with auth endpoint
      const apiUrl = `${appConfig.api.baseUrl}/auth/login`;

      console.log('🌐 Making login request to:', apiUrl);

      // Make a direct request to the authentication endpoint
      const response = await axios.post<LoginResponse>(apiUrl, { username, password });

      console.log('✅ Login response received:', {
        hasToken: !!response.data?.token,
        username: response.data?.user?.userName,
        rolesCount: response.data?.globalRoles?.length,
        labsCount: response.data?.availableLabs?.length,
      });

      if (response.data && response.data.token) {
        // Store the token
        localStorage.setItem(this.tokenKey, response.data.token);

        // Store user information
        localStorage.setItem(this.userKey, JSON.stringify(response.data.user));

        // Store available labs
        localStorage.setItem(this.userLabsKey, JSON.stringify(response.data.availableLabs));

        // Set default lab as current if exists
        const defaultLab = response.data.availableLabs.find(lab => lab.isDefaultLab);
        if (defaultLab) {
          await this.setCurrentLabId(defaultLab.labId);
        }

        // Configure axios to use the token for future requests
        apiClient.defaults.headers.common['Authorization'] = `Bearer ${response.data.token}`;

        console.log('💾 User data stored, authentication complete');

        // Fetch permissions for the default lab if one exists
        if (defaultLab) {
          try {
            await this.fetchLabPermissions(defaultLab.labId);
            console.log('✅ Lab permissions fetched for default lab');
          } catch (error) {
            console.error('❌ Failed to fetch lab permissions:', error);
            // Don't fail login if permissions fetch fails
          }
        }

        return true;
      }

      console.log('❌ Login failed: No token in response');
      return false;
    } catch (error: any) {
      console.error('❌ Login failed with error:', error);

      if (error.response) {
        console.error('Login API error details:', {
          status: error.response.status,
          statusText: error.response.statusText,
          data: error.response.data,
        });
      }

      return false;
    }
  }

  /**
   * Get the current user information from /me endpoint
   */
  async getCurrentUser(): Promise<CurrentUserResponse | null> {
    try {
      const response = await apiClient.get<CurrentUserResponse>('/auth/me');
      
      if (response.data) {
        // Update stored user info
        localStorage.setItem(this.userKey, JSON.stringify(response.data.user));
        localStorage.setItem(this.userLabsKey, JSON.stringify(response.data.availableLabs));
        
        return response.data;
      }
      
      return null;
    } catch (error) {
      console.error('Failed to get current user:', error);
      return null;
    }
  }

  /**
   * Fetch lab-specific permissions for a given lab
   */
  async fetchLabPermissions(labId: number): Promise<UserLabAuthorizationRs | null> {
    try {
      console.log(`🔐 Fetching permissions for lab ${labId}`);
      
      const response = await apiClient.get<UserLabAuthorizationRs>(`/auth/lab-permissions/${labId}`);
      
      if (response.data) {
        // Store the permissions for the current lab
        localStorage.setItem(this.labPermissionsKey, JSON.stringify(response.data));
        console.log('✅ Lab permissions stored:', {
          labId: response.data.labId,
          globalRoles: response.data.globalRoles.length,
          labRoles: response.data.labRoles.length,
          labPermissions: response.data.labPermissions.length,
          effectivePermissions: response.data.effectivePermissions.length,
        });
        
        return response.data;
      }
      
      return null;
    } catch (error) {
      console.error('Failed to fetch lab permissions:', error);
      return null;
    }
  }

  /**
   * Get user labs for the currently authenticated user
   */
  getUserLabs(): UserLabRs[] {
    const labsJson = localStorage.getItem(this.userLabsKey);
    return labsJson ? JSON.parse(labsJson) : [];
  }

  /**
   * Get the current lab ID
   */
  getCurrentLabId(): number | null {
    const labId = localStorage.getItem(this.currentLabKey);
    return labId ? parseInt(labId, 10) : null;
  }

  /**
   * Get the current lab object
   */
  getCurrentLab(): UserLabRs | null {
    const currentLabId = this.getCurrentLabId();
    if (!currentLabId) return null;

    const userLabs = this.getUserLabs();
    return userLabs.find(lab => lab.labId === currentLabId) || null;
  }

  /**
   * Set the current lab ID and fetch permissions for that lab
   */
  async setCurrentLabId(labId: number): Promise<void> {
    const userLabs = this.getUserLabs();
    const lab = userLabs.find(l => l.labId === labId);
    
    if (!lab) {
      throw new Error(`User does not have access to lab ${labId}`);
    }

    localStorage.setItem(this.currentLabKey, labId.toString());
    
    // Fetch permissions for the new lab
    await this.fetchLabPermissions(labId);
  }

  /**
   * Get current permission context
   */
  getPermissionContext(): UserPermissionContext | null {
    const permissionsJson = localStorage.getItem(this.labPermissionsKey);
    if (!permissionsJson) return null;

    const permissions: UserLabAuthorizationRs = JSON.parse(permissionsJson);
    return {
      globalRoles: permissions.globalRoles,
      labRoles: permissions.labRoles,
      labPermissions: permissions.labPermissions,
      effectivePermissions: permissions.effectivePermissions,
    };
  }

  /**
   * Check if user has a specific permission in the current lab
   */
  hasPermission(permission: string): boolean {
    const context = this.getPermissionContext();
    if (!context) return false;

    return context.effectivePermissions.includes(permission);
  }

  /**
   * Check if user has a specific role (globally or in current lab)
   */
  hasRole(roleName: string): boolean {
    const context = this.getPermissionContext();
    if (!context) return false;

    // Check global roles
    if (context.globalRoles.some(r => r.name === roleName)) {
      return true;
    }

    // Check lab-specific roles
    return context.labRoles.some(r => r.name === roleName);
  }

  /**
   * Get all permissions for display
   */
  getAllPermissions(): string[] {
    const context = this.getPermissionContext();
    return context?.effectivePermissions || [];
  }

  /**
   * Check if user is authenticated
   */
  isAuthenticated(): boolean {
    const token = this.getToken();
    return !!token;
  }

  /**
   * Get the stored authentication token
   */
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  /**
   * Get the stored user
   */
  getUser(): UserRs | null {
    const userJson = localStorage.getItem(this.userKey);
    return userJson ? JSON.parse(userJson) : null;
  }

  /**
   * Clear all authentication data
   */
  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
    localStorage.removeItem(this.userLabsKey);
    localStorage.removeItem(this.currentLabKey);
    localStorage.removeItem(this.labPermissionsKey);
    delete apiClient.defaults.headers.common['Authorization'];
  }

  /**
   * Setup axios interceptor to add auth header
   */
  setupAxiosInterceptor(): void {
    const token = this.getToken();
    if (token) {
      apiClient.defaults.headers.common['Authorization'] = `Bearer ${token}`;
    }
  }
}

// Export singleton instance
export const authService = new AuthService();
export default authService;