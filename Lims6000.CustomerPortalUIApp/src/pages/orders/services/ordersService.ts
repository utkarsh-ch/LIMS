import agent from '../../../api/agent';
import type { NCOrder, OrdersPagedResult } from '../../../types/orders.types';

export interface GridFilterRequest {
    page: number;
    pageSize: number;
    filterModel?: Record<string, any>;
    sortModel?: Array<{
        colId: string;
        sort: 'asc' | 'desc';
    }>;
}

export interface ServiceResponse<T> {
    success: boolean;
    data: T;
    message: string;
    validationErrors?: any[];
}

export interface OrderDetailResponse {
    id: number;
    orderNumber: string;
    externalId?: string;
    clientName: string;
    labName: string;
    licenseNumber?: string;
    phone?: string;
    email?: string;
    sampleNumbers: string[];
    status: string;
    paid: boolean;
    delivery: string;
    totalAmount: string;
    invoiceNumber: string;
    lastUpdated: string;
    dateCreated: string;
    dateReceived?: string;
    dateVerified?: string;
    dateCompleted?: string;
    addressLine1?: string;
    addressLine2?: string;
    city?: string;
    state?: string;
    zip?: string;
}

export interface OrderStatsResponse {
    placed: {
        orders: number;
        samples: number;
    };
    processing: {
        orders: number;
        samples: number;
    };
    completed: {
        orders: number;
        samples: number;
    };
}

class OrdersService {
    private readonly BASE_URL = '/api/client-portal/orders';

    async getOrdersGrid(request: GridFilterRequest): Promise<ServiceResponse<OrdersPagedResult>> {
        try {
            const response = await agent.post<ServiceResponse<any>>(`${this.BASE_URL}/grid`, {
                Page: request.page,
                PageSize: request.pageSize,
                FilterModel: request.filterModel || {},
                SortModel: request.sortModel || []
            });

            // Transform backend response to frontend format
            const transformedData: OrdersPagedResult = {
                items: response.data.items || [],
                totalCount: response.data.totalCount || 0
            };

            return {
                success: response.success,
                data: transformedData,
                message: response.message,
                validationErrors: response.validationErrors
            };
        } catch (error) {
            console.error('Error fetching orders grid:', error);
            throw error;
        }
    }

    async getOrderById(orderId: number): Promise<ServiceResponse<OrderDetailResponse>> {
        try {
            return await agent.get<ServiceResponse<OrderDetailResponse>>(`${this.BASE_URL}/${orderId}`);
        } catch (error) {
            console.error('Error fetching order details:', error);
            throw error;
        }
    }

    async getOrderStats(): Promise<ServiceResponse<OrderStatsResponse>> {
        try {
            return await agent.get<ServiceResponse<OrderStatsResponse>>(`${this.BASE_URL}/stats`);
        } catch (error) {
            console.error('Error fetching order stats:', error);
            throw error;
        }
    }

    async getLatestOrders(limit: number = 5, filters?: Record<string, any>): Promise<ServiceResponse<NCOrder[]>> {
        try {
            const request: GridFilterRequest = {
                page: 1,
                pageSize: limit,
                filterModel: filters || {},
                sortModel: [{
                    colId: 'lastUpdated',
                    sort: 'desc'
                }]
            };
            
            const response = await this.getOrdersGrid(request);
            return {
                success: response.success,
                data: response.data.items,
                message: response.message,
                validationErrors: response.validationErrors
            };
        } catch (error) {
            console.error('Error fetching latest orders:', error);
            throw error;
        }
    }

    // Alternative datasource endpoint for AG-Grid
    async getOrdersDatasource(request: GridFilterRequest): Promise<{ rowData: NCOrder[]; rowCount: number; success: boolean }> {
        try {
            return await agent.post<{ rowData: NCOrder[]; rowCount: number; success: boolean }>(`${this.BASE_URL}/datasource`, {
                Page: request.page,
                PageSize: request.pageSize,
                FilterModel: request.filterModel || {},
                SortModel: request.sortModel || []
            });
        } catch (error) {
            console.error('Error fetching orders datasource:', error);
            throw error;
        }
    }
}

export const ordersService = new OrdersService();