import { AxiosInstance } from 'axios';
import { 
    TerpenesResultsRs, 
    ServiceResponse 
} from '../types/terpenesTypes';

export class TerpenesService {
    private client: AxiosInstance;
    
    constructor(client: AxiosInstance) {
        this.client = client; // Already has lab headers from useLabContext
    }
    
    async getTerpenesResults(sampleId: number): Promise<TerpenesResultsRs> {
        try {
            const url = `/MetrcReporting/GetTerpenesResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<TerpenesResultsRs>>(url);
            
            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve terpenes results');
            }
            
            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve terpenes results');
        }
    }
}

export const createTerpenesService = (client: AxiosInstance): TerpenesService => {
    return new TerpenesService(client);
};