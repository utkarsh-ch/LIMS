import { AxiosInstance } from 'axios';
import { 
    WaterActivityResultsRs, 
    ServiceResponse 
} from '../types';

export class WaterActivityService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    async getWaterActivityResults(sampleId: number): Promise<WaterActivityResultsRs> {
        try {
            const url = `/MetrcReporting/GetWaterActivityResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<WaterActivityResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve water activity results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve water activity results');
        }
    }
}

export const createWaterActivityService = (client: AxiosInstance): WaterActivityService => {
    return new WaterActivityService(client);
};