import { AxiosInstance } from 'axios';
import { 
    PesticidesResultsRs, 
    ServiceResponse 
} from '../types/pesticidesTypes';

export class PesticidesService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    async getPesticidesResults(sampleId: number): Promise<PesticidesResultsRs> {
        try {
            const url = `/MetrcReporting/GetPesticidesResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<PesticidesResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve pesticides results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve pesticides results');
        }
    }
}

export const createPesticidesService = (client: AxiosInstance): PesticidesService => {
    return new PesticidesService(client);
};