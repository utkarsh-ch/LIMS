// src/sections/admin/reagentPrepLogBatchSop/reagentPrepLogBatchSopService.ts

import apiClient from '../../../api/client';
import { ServiceResponse } from '../../../api/types';
import { ReagentPrepLogBatchSopRs } from './types';

export class ReagentPrepLogBatchSopService {
  /**
   * Fetches all reagent prep log batch SOPs for the current laboratory
   * @returns List of reagent prep log batch SOPs
   */
  static async fetchReagentPrepLogBatchSopRss(): Promise<ReagentPrepLogBatchSopRs[]> {
    const response = await apiClient.get<ServiceResponse<ReagentPrepLogBatchSopRs[]>>(
      `/admin/FetchReagentPrepLogBatchSopRss`
    );
    
    if (!response.data.success) {
      throw new Error(response.data.message || 'Failed to fetch reagent prep log batch SOPs');
    }
    
    return response.data.data;
  }

  /**
   * Updates or inserts reagent prep log batch SOPs for the current laboratory
   * @param sopRss The reagent prep log batch SOPs to upsert
   * @returns Updated list of reagent prep log batch SOPs
   */
  static async upsertReagentPrepLogBatchSopRss(
    sopRss: ReagentPrepLogBatchSopRs[]
  ): Promise<ReagentPrepLogBatchSopRs[]> {
    const response = await apiClient.put<ServiceResponse<ReagentPrepLogBatchSopRs[]>>(
      `/admin/UpsertReagentPrepLogBatchSopRss`,
      sopRss
    );
    
    if (!response.data.success) {
      throw new Error(response.data.message || 'Failed to upsert reagent prep log batch SOPs');
    }
    
    return response.data.data;
  }
}