import { AxiosInstance } from 'axios';
import { 
    ForeignMatterResultsRs, 
    ServiceResponse 
} from '../types/foreignMatterTypes';

export class ForeignMatterService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    async getForeignMatterResults(sampleId: number): Promise<ForeignMatterResultsRs> {
        try {
            const url = `/MetrcReporting/GetForeignMatterResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<ForeignMatterResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve foreign matter results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve foreign matter results');
        }
    }
}

export const createForeignMatterService = (client: AxiosInstance): ForeignMatterService => {
    return new ForeignMatterService(client);
};