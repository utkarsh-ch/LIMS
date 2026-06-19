// src/sections/admin/analyticalBatchSop/analyticalBatchSopService.ts
import { apiClient } from '../../../api/config';
import { ServiceResponse } from '../../shared/types/common';

import { AnalyticalBatchSopRs, AnalyticalBatchSopSelectionRs } from './types';

/**
 * Fetches all analytical batch SOP selections
 * @returns Promise with array of AnalyticalBatchSopSelectionRs data
 */
export const fetchAnalyticalBatchSopSelections = async (): Promise<
  AnalyticalBatchSopSelectionRs[]
> => {
  try {
    const response = await apiClient.get<ServiceResponse<AnalyticalBatchSopSelectionRs[]>>(
      `/admin/FetchAnalyticalBatchSopSelections`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch analytical batch SOP selections');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching analytical batch SOP selections:', error);
    throw error;
  }
};

/**
 * Fetches a specific analytical batch SOP detail
 * @param analyticalBatchSopId ID of the analytical batch SOP to fetch
 * @returns Promise with AnalyticalBatchSopRs data
 */
export const fetchAnalyticalBatchSopDetail = async (
  analyticalBatchSopId: number
): Promise<AnalyticalBatchSopRs> => {
  try {
    const response = await apiClient.get<ServiceResponse<AnalyticalBatchSopRs>>(
      `/admin/FetchAnalyticalBatchSopRs/${analyticalBatchSopId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch analytical batch SOP detail');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching analytical batch SOP detail:', error);
    throw error;
  }
};

/**
 * Alias for fetchAnalyticalBatchSopDetail to maintain compatibility with existing code
 * @param analyticalBatchSopId ID of the analytical batch SOP to fetch
 * @returns Promise with AnalyticalBatchSopRs data
 */
export const fetchAnalyticalBatchSopRs = async (
  analyticalBatchSopId: number
): Promise<AnalyticalBatchSopRs> => {
  return fetchAnalyticalBatchSopDetail(analyticalBatchSopId);
};

/**
 * Fetches all analytical batch SOPs for the current lab
 * @returns Promise with array of AnalyticalBatchSopRs data
 */
export const fetchAnalyticalBatchSopRss = async (): Promise<AnalyticalBatchSopRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<AnalyticalBatchSopRs[]>>(
      `/admin/FetchAnalyticalBatchSopRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch analytical batch SOPs');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching analytical batch SOPs:', error);
    throw error;
  }
};

/**
 * Upserts (creates/updates) analytical batch SOPs
 * @param analyticalBatchSops Array of analytical batch SOP data to save
 * @returns Promise with array of saved AnalyticalBatchSopRs
 */
export const upsertAnalyticalBatchSopRss = async (
  analyticalBatchSops: AnalyticalBatchSopRs[]
): Promise<AnalyticalBatchSopRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<AnalyticalBatchSopRs[]>>(
      `/admin/UpsertAnalyticalBatchSopRss`,
      analyticalBatchSops
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save analytical batch SOPs');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving analytical batch SOPs:', error);
    throw error;
  }
};

/**
 * Saves changes to an analytical batch SOP (legacy single item method)
 * @param analyticalBatchSop The analytical batch SOP data to save
 * @returns Promise with the saved AnalyticalBatchSopRs
 * @deprecated Use upsertAnalyticalBatchSopRss for consistency with other admin endpoints
 */
export const saveAnalyticalBatchSop = async (
  analyticalBatchSop: AnalyticalBatchSopRs
): Promise<AnalyticalBatchSopRs> => {
  try {
    const response = await upsertAnalyticalBatchSopRss([analyticalBatchSop]);
    return response[0];
  } catch (error: any) {
    console.error('Error saving analytical batch SOP:', error);
    throw error;
  }
};

// Export as a default object
const analyticalBatchSopService = {
  fetchAnalyticalBatchSopSelections,
  fetchAnalyticalBatchSopDetail,
  fetchAnalyticalBatchSopRs,
  fetchAnalyticalBatchSopRss,
  upsertAnalyticalBatchSopRss,
  saveAnalyticalBatchSop,
};

export default analyticalBatchSopService;
