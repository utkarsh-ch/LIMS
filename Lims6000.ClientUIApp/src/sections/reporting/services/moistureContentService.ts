import { AxiosInstance } from 'axios';
import { 
    MoistureContentResultsRs, 
    ServiceResponse 
} from '../types/moistureContentTypes';

export class MoistureContentService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    async getMoistureContentResults(sampleId: number): Promise<MoistureContentResultsRs> {
        try {
            const url = `/MetrcReporting/GetMoistureContentResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<MoistureContentResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve moisture content results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve moisture content results');
        }
    }
}

export const createMoistureContentService = (client: AxiosInstance): MoistureContentService => {
    return new MoistureContentService(client);
};