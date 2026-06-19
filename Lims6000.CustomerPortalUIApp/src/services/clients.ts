import agent from '../api/agent';

export interface ServiceResponse<T> {
    success: boolean;
    data: T;
    message: string;
    validationErrors?: any[];
}

export interface ClientSummary {
    id: number;
    name: string;
    dbaName: string;
    preferredName: string;
    phone: string;
    email: string;
    lastActivity?: string;
    active: boolean;
}

export interface ClientDetail {
    id: number;
    name: string;
    dbaName: string;
    preferredName: string;
    contactFirstName: string;
    contactLastName: string;
    contactName: string;
    phone: string;
    email: string;
    address1: string;
    address2: string;
    city: string;
    postalCode: string;
    state: string;
    active: boolean;
    licenses: ClientLicense[];
    apiKey: string;
    apiId: string;
}

export interface ClientLicense {
    id: number;
    name: string;
    licenseNumber: string;
    licenseType: string;
    licenseTypeId: number;
    active: boolean;
}

export interface ClientTeamMember {
    id: number;
    firstName: string;
    lastName: string;
    name: string;
    email: string;
    phone: string;
    role: string;
    isActive: boolean;
    emailConfirmed: boolean;
    lastLoginDate?: string;
    createdOn: string;
}

export interface ClientStats {
    openOrders: number;
    completedOrders: number;
    totalOrders: number;
    totalSamples: number;
    lastActivity?: string;
}

export interface ClientsStats {
    totalClients: number;
    activeClients: number;
    openOrdersCount: number;
    completedOrdersCount: number;
}

class ClientsService {
    private readonly BASE_URL = '/api/client-portal/clients';

    async getClientsList(search?: string): Promise<ServiceResponse<ClientSummary[]>> {
        try {
            const url = search 
                ? `${this.BASE_URL}?search=${encodeURIComponent(search)}`
                : this.BASE_URL;
            
            return await agent.get<ServiceResponse<ClientSummary[]>>(url);
        } catch (error) {
            console.error('Error fetching clients list:', error);
            throw error;
        }
    }

    async getClientById(clientId: number): Promise<ServiceResponse<ClientDetail>> {
        try {
            return await agent.get<ServiceResponse<ClientDetail>>(`${this.BASE_URL}/${clientId}`);
        } catch (error) {
            console.error('Error fetching client details:', error);
            throw error;
        }
    }

    async getClientStats(clientId: number): Promise<ServiceResponse<ClientStats>> {
        try {
            return await agent.get<ServiceResponse<ClientStats>>(`${this.BASE_URL}/${clientId}/stats`);
        } catch (error) {
            console.error('Error fetching client stats:', error);
            throw error;
        }
    }

    async getClientsStats(): Promise<ServiceResponse<ClientsStats>> {
        try {
            return await agent.get<ServiceResponse<ClientsStats>>(`${this.BASE_URL}/stats`);
        } catch (error) {
            console.error('Error fetching clients stats:', error);
            throw error;
        }
    }

    async getClientTeam(clientId: number): Promise<ServiceResponse<ClientTeamMember[]>> {
        try {
            return await agent.get<ServiceResponse<ClientTeamMember[]>>(`${this.BASE_URL}/${clientId}/team`);
        } catch (error) {
            console.error('Error fetching client team:', error);
            throw error;
        }
    }
}

export const clientsService = new ClientsService();