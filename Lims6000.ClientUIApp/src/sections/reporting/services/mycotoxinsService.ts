import { AxiosInstance } from 'axios';
import { 
    MycotoxinsResultsRs, 
    ServiceResponse 
} from '../types/mycotoxinsTypes';

export class MycotoxinsService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    async getMycotoxinsResults(sampleId: number): Promise<MycotoxinsResultsRs> {
        try {
            const url = `/MetrcReporting/GetMycotoxinsResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<MycotoxinsResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve mycotoxins results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve mycotoxins results');
        }
    }
}

export const createMycotoxinsService = (client: AxiosInstance): MycotoxinsService => {
    return new MycotoxinsService(client);
};