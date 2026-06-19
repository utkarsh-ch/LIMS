import { AxiosInstance } from 'axios';
import {
    ResidualSolventsResultsRs,
    ServiceResponse
} from '../types/residualSolventsTypes';

export class ResidualSolventsService {
    private client: AxiosInstance;

    constructor(client: AxiosInstance) {
        this.client = client;
    }

    async getResidualSolventsResults(sampleId: number): Promise<ResidualSolventsResultsRs> {
        try {
            const url = `/MetrcReporting/GetResidualSolventsResults/${sampleId}`;
            const response = await this.client.get<ServiceResponse<ResidualSolventsResultsRs>>(url);

            if (!response.data.success) {
                throw new Error(response.data.message || 'Failed to retrieve residual solvents results');
            }

            return response.data.data!;
        } catch (error: any) {
            throw new Error(error.response?.data?.message || error.message || 'Failed to retrieve residual solvents results');
        }
    }
}

export const createResidualSolventsService = (client: AxiosInstance): ResidualSolventsService => {
    return new ResidualSolventsService(client);
};
