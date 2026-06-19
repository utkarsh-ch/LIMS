import { AxiosInstance } from 'axios';
import { 
    HeavyMetalsResultsRs, 
    ServiceResponse 
} from '../types/heavyMetalsTypes';

export class HeavyMetalsService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    /**
     * Get heavy metals results for a sample using current lab context
     */
    async getHeavyMetalsResults(sampleId: number): Promise<HeavyMetalsResultsRs> {
        try {
            const url = `/MetrcReporting/GetHeavyMetalsResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<HeavyMetalsResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve heavy metals results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve heavy metals results');
        }
    }
}

// Singleton instance creator
export const createHeavyMetalsService = (client: AxiosInstance): HeavyMetalsService => {
    return new HeavyMetalsService(client);
};