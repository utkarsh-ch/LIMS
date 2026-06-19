// src/sections/admin/users/userAdminService.ts
import { apiClient } from '../../../api/config';
import { ServiceResponse } from '../../shared/types/common';
import { RoleRs, UserRs, UserLabPermissionRs, RoleClaimRs, UserClaimRs } from './types';

// Admin selectors interface
export interface AdminSelectors {
  roles: Array<{ value: number; label: string }>;
  labs: Array<{ value: number; label: string }>;
  userLabs: Array<{ value: number; label: string }>;
}

/**
 * Fetches all roles
 * @returns Promise with array of RoleRs data
 */
export const fetchRoles = async (): Promise<RoleRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<RoleRs[]>>(
      `/UserAdmin/FetchRoleRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch roles');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching roles:', error);
    throw error;
  }
};

/**
 * Saves changes to roles (now uses Identity service methods internally on backend)
 * @param roles The array of role data to save
 * @returns Promise with the updated RoleRs array
 */
export const upsertRoles = async (roles: RoleRs[]): Promise<RoleRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<RoleRs[]>>(
      `/UserAdmin/UpsertRoleRss`,
      roles
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save roles');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving roles:', error);
    throw error;
  }
};

/**
 * Deletes a role and all its associated claims
 * @param roleId The ID of the role to delete
 * @returns Promise with the updated RoleRs array
 */
export const deleteRole = async (roleId: number): Promise<RoleRs[]> => {
  try {
    const response = await apiClient.delete<ServiceResponse<RoleRs[]>>(
      `/UserAdmin/DeleteRoleRss/${roleId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to delete role');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error deleting role:', error);
    throw error;
  }
};

/**
 * Fetches all users for a specific lab
 * @param labId The lab ID to fetch users for
 * @returns Promise with array of UserRs data
 */
export const fetchUsers = async (labId: number): Promise<UserRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<UserRs[]>>(
      `/UserAdmin/FetchUserRss/${labId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch users');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching users:', error);
    throw error;
  }
};


/**
 * Saves user + claims + roles using Identity service methods
 * @param user The user data to save (Identity-based items)
 * @returns Promise with the updated UserRs
 */
export const upsertUser = async (user: UserRs): Promise<UserRs> => {
  try {
    const response = await apiClient.put<ServiceResponse<UserRs>>(
      `/UserAdmin/UpsertUserRss`,
      user
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save user');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving user:', error);
    throw error;
  }
};

/**
 * Saves lab-specific user data (user labs, user lab roles, user lab permissions)
 * @param user The user data to save (lab-specific items)
 * @param labId The lab ID to save user details for
 * @returns Promise with the updated UserRs
 */
export const upsertUserLabDetails = async (user: UserRs, labId: number): Promise<UserRs> => {
  try {
    const response = await apiClient.put<ServiceResponse<UserRs>>(
      `/UserAdmin/UpsertUserLabDetailsRss/${labId}`,
      user
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save user lab details');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving user lab details:', error);
    throw error;
  }
};

/**
 * Fetches all user permissions for a specific lab
 * @param labId The lab ID to fetch permissions for
 * @returns Promise with array of UserLabPermissionRs data
 */
export const fetchUserPermissions = async (labId: number): Promise<UserLabPermissionRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<UserLabPermissionRs[]>>(
      `/UserAdmin/FetchUserLabPermissionRss/${labId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch user permissions');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching user permissions:', error);
    throw error;
  }
};

/**
 * Saves changes to user permissions
 * @param permissions The array of permission data to save
 * @param labId The lab ID to save permissions for
 * @returns Promise with the saved UserLabPermissionRs array
 */
export const upsertUserPermissions = async (permissions: UserLabPermissionRs[], labId: number): Promise<UserLabPermissionRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<UserLabPermissionRs[]>>(
      `/UserAdmin/UpsertUserLabPermissionRss/${labId}`,
      permissions
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save user permissions');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving user permissions:', error);
    throw error;
  }
};

// Role claims are now managed through the main upsertRoles endpoint
// Individual claim operations have been removed - use add and update only


/**
 * Fetches admin selectors for dropdowns
 * @param labId The lab ID to fetch selectors for
 * @returns Promise with AdminSelectors data
 */
export const fetchAdminSelectors = async (labId: number): Promise<AdminSelectors> => {
  try {
    const response = await apiClient.get<ServiceResponse<any>>(
      `/Admin/FetchSelectors/${labId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch admin selectors');
    }

    const data = response.data.data;
    
    // Debug: Log the actual response structure
    console.log('=== ADMIN SELECTORS DEBUG ===');
    console.log('Full response:', response);
    console.log('Response data:', response.data);
    console.log('Response data.data:', data);
    console.log('Available properties:', Object.keys(data || {}));
    console.log('Roles property:', data?.roles);
    console.log('Labs property:', data?.labs);
    console.log('UserLabs property:', data?.userLabs);
    
    // Transform the server response to our format
    // Server returns DropDownItem with Id and Label properties
    const result = {
      roles: (data?.roles || []).map((item: any) => {
        console.log('Role item:', item);
        return {
          value: item.id,
          label: item.label
        };
      }),
      labs: (data?.labs || []).map((item: any) => {
        console.log('Lab item:', item);
        return {
          value: item.id,
          label: item.label
        };
      }),
      // Use AllUsers if UserLabs is not populated
      userLabs: (data?.userLabs || data?.allUsers || []).map((item: any) => {
        console.log('UserLab item:', item);
        return {
          value: item.id,
          label: item.label
        };
      })
    };
    
    console.log('Final transformed result:', result);
    console.log('=== END DEBUG ===');
    
    return result;
  } catch (error: any) {
    console.error('Error fetching admin selectors:', error);
    console.error('Full error:', error);
    throw error;
  }
};


// Export default object with all service methods
const userAdminService = {
  fetchRoles,
  upsertRoles, // now uses Identity service internally
  fetchUsers,
  upsertUser, // new - for Identity-based items
  upsertUserLabDetails, // new - for lab-specific items
  fetchUserPermissions,
  upsertUserPermissions,
  fetchAdminSelectors,
};

export default userAdminService;