import agent from '../../../api/agent';
import type { NCAnalyticsRecord, AnalyticsPagedResult, AnalyticsStatsResponse } from '../../../types/analytics.types';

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

class AnalyticsService {
    private readonly BASE_URL = '/api/client-portal/analytics';

    async getAnalyticsGrid(request: GridFilterRequest): Promise<ServiceResponse<AnalyticsPagedResult>> {
        try {
            const response = await agent.post<ServiceResponse<any>>(`${this.BASE_URL}/grid`, {
                Page: request.page,
                PageSize: request.pageSize,
                FilterModel: request.filterModel || {},
                SortModel: request.sortModel || []
            });

            // Transform backend response to frontend format
            const transformedData: AnalyticsPagedResult = {
                items: response.data.items || [],
                totalCount: response.data.totalCount || 0,
                page: response.data.page || request.page,
                pageSize: response.data.pageSize || request.pageSize,
                totalPages: response.data.totalPages || Math.ceil((response.data.totalCount || 0) / request.pageSize)
            };

            return {
                success: response.success,
                data: transformedData,
                message: response.message,
                validationErrors: response.validationErrors
            };
        } catch (error) {
            console.error('Error fetching analytics grid:', error);
            throw error;
        }
    }

    async getAnalyticsStats(): Promise<ServiceResponse<AnalyticsStatsResponse>> {
        try {
            return await agent.get<ServiceResponse<AnalyticsStatsResponse>>(`${this.BASE_URL}/stats`);
        } catch (error) {
            console.error('Error fetching analytics stats:', error);
            throw error;
        }
    }

    async getRecentAnalytics(limit: number = 5, filters?: Record<string, any>): Promise<ServiceResponse<NCAnalyticsRecord[]>> {
        try {
            const request: GridFilterRequest = {
                page: 1,
                pageSize: limit,
                filterModel: filters || {},
                sortModel: [{
                    colId: 'lastModified',
                    sort: 'desc'
                }]
            };
            
            const response = await this.getAnalyticsGrid(request);
            return {
                success: response.success,
                data: response.data.items,
                message: response.message,
                validationErrors: response.validationErrors
            };
        } catch (error) {
            console.error('Error fetching recent analytics:', error);
            throw error;
        }
    }

    async exportAnalytics(filters?: Record<string, any>): Promise<ServiceResponse<Blob>> {
        try {
            const response = await agent.post<Blob>(`${this.BASE_URL}/export`, {
                FilterModel: filters || {},
                Format: 'csv'
            });

            return {
                success: true,
                data: response,
                message: 'Export successful'
            };
        } catch (error) {
            console.error('Error exporting analytics:', error);
            throw error;
        }
    }

    // Alternative datasource endpoint for AG-Grid
    async getAnalyticsDatasource(request: GridFilterRequest): Promise<{ rowData: NCAnalyticsRecord[]; rowCount: number; success: boolean }> {
        try {
            return await agent.post<{ rowData: NCAnalyticsRecord[]; rowCount: number; success: boolean }>(`${this.BASE_URL}/datasource`, {
                Page: request.page,
                PageSize: request.pageSize,
                FilterModel: request.filterModel || {},
                SortModel: request.sortModel || []
            });
        } catch (error) {
            console.error('Error fetching analytics datasource:', error);
            throw error;
        }
    }
}

export const analyticsService = new AnalyticsService();