// services/microbialsService.ts
import type { AxiosInstance } from 'axios';
import type { MicrobialsResultsRs } from '../types';

export const createMicrobialsService = (client: AxiosInstance) => ({
  async getMicrobialsResults(sampleId: number, signal?: AbortSignal) {
    const { data } = await client.get(
      `/MetrcReporting/GetMicrobialsResults/${sampleId}`,
      { signal }
    );
    if (!data?.success) {
      throw new Error(data?.message || 'Failed to retrieve microbials results');
    }
    return data.data as MicrobialsResultsRs;
  }
});