// src/features/shared/sharedService.ts
import apiClient from '../../api/client';

import { AdminSelectors } from './types/common';

/**
 * Fetches all selectors for dropdowns
 * @param labId - Optional lab ID, defaults to 0 if not provided
 * @returns Promise with selectors data
 */
export const fetchSelectors = async (labId?: number): Promise<AdminSelectors> => {
  try {
    // Use provided labId or default to 0 (which should use the context from headers)
    const effectiveLabId = labId ?? 0;
    const url = `/admin/FetchSelectors/${effectiveLabId}`;
    
    const response = await apiClient.get(url);
    
    console.log('FetchSelectors raw response:', response.data);
    console.log('FetchSelectors clientRoles from backend:', response.data?.data?.clientRoles);

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch selectors');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching selectors:', error);
    throw error;
  }
};

// Export as a default object
const sharedService = {
  fetchSelectors,
};

export default sharedService;
