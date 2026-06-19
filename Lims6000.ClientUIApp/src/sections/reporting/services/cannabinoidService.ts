// services/cannabinoidService.ts
export const createCannabinoidService = (client: any) => ({
  async getCannabinoidResults(sampleId: number) {
    const { data } = await client.get(`/MetrcReporting/GetCannabinoidResults/${sampleId}`);
    
    if (!data?.success) {
      throw new Error(data?.message || 'Failed to retrieve cannabinoid results');
    }
    
    return data.data; // <-- CannabinoidResultsRs
  }
});