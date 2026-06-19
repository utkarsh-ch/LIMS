// src/sections/admin/clients/clientService.ts
import { apiClient } from '../../../api/config';
import { ServiceResponse } from '../../shared/types/common';

import { Client, ClientLicenseType, ClientLicenseCategory, ClientUser, ClientRole } from './types';

/**
 * Fetches all clients
 * @returns Promise with array of Client data
 */
export const fetchClients = async (): Promise<Client[]> => {
  try {
    console.log(`Calling API to fetch clients`);

    // Using the correct endpoint based on other working services
    const response = await apiClient.get<ServiceResponse<Client[]>>(
      `/admin/FetchClientRss`
    );

    if (!response.data || response.data.success === false) {
      console.error('API returned error or no data:', response.data);
      throw new Error(response.data?.message || 'Failed to fetch clients');
    }

    console.log(`API returned ${response.data.data?.length || 0} clients`);
    return response.data.data || [];
  } catch (error: any) {
    console.error('Error in fetchClients service call:', error.message, error.response?.status);
    throw error;
  }
};

/**
 * Saves changes to clients
 * @param clients The array of client data to save
 * @returns Promise with the saved Client array
 */
export const upsertClients = async (
  clients: Client[]
): Promise<Client[]> => {
  try {
    console.log(`Saving ${clients.length} clients`);
    console.log('Full request payload being sent to backend:', JSON.stringify(clients, null, 2));
    console.log('First client object structure:', clients[0]);
    
    // Log specific client users if any
    clients.forEach((client, index) => {
      if (client.clientUsers && client.clientUsers.length > 0) {
        console.log(`Client ${index} (${client.name}) has ${client.clientUsers.length} users:`, client.clientUsers);
      }
    });

    // Log the exact request being made
    console.log('Making PUT request to:', `/admin/UpsertClientRss`);
    console.log('Request headers:', apiClient.defaults.headers);
    console.log('Request data type:', typeof clients);
    console.log('Is array:', Array.isArray(clients));
    
    const response = await apiClient.put<ServiceResponse<Client[]>>(
      `/admin/UpsertClientRss`,
      clients
    );
    
    console.log('Response received:', response);

    if (!response.data || response.data.success === false) {
      console.error('API returned error on save:', response.data);
      throw new Error(response.data?.message || 'Failed to save clients');
    }

    console.log(`Saved ${response.data.data?.length || 0} clients successfully`);
    return response.data.data || [];
  } catch (error: any) {
    console.error('Error in upsertClients service call:', error.message, error.response?.status);
    throw error;
  }
};

/**
 * Fetches all client license types
 * @returns Promise with array of ClientLicenseType data
 */
export const fetchClientLicenseTypes = async (): Promise<ClientLicenseType[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<ClientLicenseType[]>>(
      `/admin/FetchClientLicenseTypeRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch client license types');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error fetching client license types:', error);
    throw error;
  }
};

/**
 * Saves changes to client license types
 * @param licenseTypes The array of license type data to save
 * @returns Promise with the saved ClientLicenseType array
 */
export const upsertClientLicenseTypes = async (
  licenseTypes: ClientLicenseType[]
): Promise<ClientLicenseType[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<ClientLicenseType[]>>(
      `/admin/UpsertClientLicenseTypeRss`,
      licenseTypes
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save client license types');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error saving client license types:', error);
    throw error;
  }
};

/**
 * Fetches all client license categories
 * @returns Promise with array of ClientLicenseCategory data
 */
export const fetchClientLicenseCategories = async (): Promise<ClientLicenseCategory[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<ClientLicenseCategory[]>>(
      `/admin/FetchClientLicenseCategoryRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch client license categories');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error fetching client license categories:', error);
    throw error;
  }
};

/**
 * Saves changes to client license categories
 * @param licenseCategories The array of license category data to save
 * @returns Promise with the saved ClientLicenseCategory array
 */
export const upsertClientLicenseCategories = async (
  licenseCategories: ClientLicenseCategory[]
): Promise<ClientLicenseCategory[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<ClientLicenseCategory[]>>(
      `/admin/UpsertClientLicenseCategoryRss`,
      licenseCategories
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save client license categories');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error saving client license categories:', error);
    throw error;
  }
};

/**
 * Fetches all client roles
 * @returns Promise with array of ClientRole data
 */
export const fetchClientRoles = async (): Promise<ClientRole[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<ClientRole[]>>(
      `/admin/FetchClientRoleRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch client roles');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error fetching client roles:', error);
    throw error;
  }
};

/**
 * Resets a client user's password to the default password
 * @param clientUserId The user ID to reset
 * @returns Promise indicating success
 */
export const resetClientUserPassword = async (clientUserId: number): Promise<boolean> => {
  try {
    const response = await apiClient.post<ServiceResponse<any>>(
      `/api/client-auth/admin-reset-password/${clientUserId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to reset password');
    }

    return true;
  } catch (error: any) {
    console.error('Error resetting password:', error);
    throw error;
  }
};

// Export as a default object
const clientsService = {
  fetchClients,
  upsertClients,
  fetchClientLicenseTypes,
  upsertClientLicenseTypes,
  fetchClientLicenseCategories,
  upsertClientLicenseCategories,
  fetchClientRoles,
  resetClientUserPassword,
};

export default clientsService;
