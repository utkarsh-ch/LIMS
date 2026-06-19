import { apiClient } from '../../api/config';
import { FILTER_CONSTANTS } from '../../constants/filterConstants';
import {
    SampleQueuePagedResponse,
    ReportPreviewRs,
    ServiceResponse,
    TabKey,
    ClientSelectionRs,
    AssaySelectionRs,
    GenerateReportsResponse,
    SendToCcResponse,
    SendToMetrcResponse,
    DownloadFile,
    DownloadReportResponse
} from './types';

export class SampleReportingService {
    
    /**
     * Get non-reported samples
     */
    static async getNonReportedSamples(
        page: number = 1, 
        pageSize: number = 10, 
        searchTerm?: string,
        clientId?: string,
        dueDateFrom?: string,
        dueDateTo?: string,
        assayIds?: string[],
        testStatuses?: string[],
        specialFilter?: string
    ): Promise<ServiceResponse<SampleQueuePagedResponse>> {
        const maxRetries = 3;
        const baseDelay = 1000;
        
        for (let attempt = 1; attempt <= maxRetries; attempt++) {
            try {
                const params = new URLSearchParams({
                    page: page.toString(),
                    pageSize: pageSize.toString()
                });
                
                if (searchTerm?.trim()) {
                    params.append('searchTerm', searchTerm.trim());
                }
                if (clientId && clientId !== FILTER_CONSTANTS.ALL_CLIENTS) {
                    params.append('clientId', clientId);
                }
                if (dueDateFrom) {
                    params.append('dueDateFrom', dueDateFrom);
                }
                if (dueDateTo) {
                    params.append('dueDateTo', dueDateTo);
                }
                if (assayIds && assayIds.length > 0) {
                    assayIds.forEach(id => params.append('assayIds', id));
                }
                if (testStatuses && testStatuses.length > 0) {
                    testStatuses.forEach(status => params.append('testStatuses', status));
                }
                if (specialFilter) {
                    params.append('specialFilter', specialFilter);
                }
                
                const url = `/MetrcReporting/GetNonReportedSamples?${params}`;
                const response = await apiClient.get(url, {
                    timeout: 30000
                });
                
                return response.data;
            } catch (error) {
                const isTimeout = error instanceof Error && error.message.includes('timeout');

                if (attempt === maxRetries || !isTimeout) {
                    return {
                        success: false,
                        message: `API Error: ${error instanceof Error ? error.message : 'Unknown error'}`,
                        data: undefined
                    };
                }

                // Wait before retrying (exponential backoff)
                const delay = baseDelay * Math.pow(2, attempt - 1);
                await new Promise(resolve => setTimeout(resolve, delay));
            }
        }

        return {
            success: false,
            message: 'Max retries exceeded',
            data: undefined
        };
    }
    
    /**
     * Get reported samples
     */
    static async getReportedSamples(
        page: number = 1, 
        pageSize: number = 10, 
        dateRange: string = '30Days',
        searchTerm?: string,
        clientId?: string,
        dueDateFrom?: string,
        dueDateTo?: string,
        assayIds?: string[],
        testStatuses?: string[]
    ): Promise<ServiceResponse<SampleQueuePagedResponse>> {
        try {
            const params = new URLSearchParams({
                page: page.toString(),
                pageSize: pageSize.toString(),
                dateRange
            });
            
            if (searchTerm?.trim()) {
                params.append('searchTerm', searchTerm.trim());
            }
            if (clientId && clientId !== FILTER_CONSTANTS.ALL_CLIENTS) {
                params.append('clientId', clientId);
            }
            if (dueDateFrom) {
                params.append('dueDateFrom', dueDateFrom);
            }
            if (dueDateTo) {
                params.append('dueDateTo', dueDateTo);
            }
            if (assayIds && assayIds.length > 0) {
                assayIds.forEach(id => params.append('assayIds', id));
            }
            if (testStatuses && testStatuses.length > 0) {
                testStatuses.forEach(status => params.append('testStatuses', status));
            }
            
            const response = await apiClient.get(`/MetrcReporting/GetReportedSamples?${params}`, {
                timeout: 60000  // 60 second timeout for reported data
            });
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    
    /**
     * Get archive samples
     */
    static async getArchiveSamples(
        page: number = 1, 
        pageSize: number = 10,
        searchTerm?: string,
        clientId?: string,
        dueDateFrom?: string,
        dueDateTo?: string,
        assayIds?: string[],
        testStatuses?: string[]
    ): Promise<ServiceResponse<SampleQueuePagedResponse>> {
        try {
            const params = new URLSearchParams({
                page: page.toString(),
                pageSize: pageSize.toString()
            });
            
            if (searchTerm?.trim()) {
                params.append('searchTerm', searchTerm.trim());
            }
            if (clientId && clientId !== FILTER_CONSTANTS.ALL_CLIENTS) {
                params.append('clientId', clientId);
            }
            if (dueDateFrom) {
                params.append('dueDateFrom', dueDateFrom);
            }
            if (dueDateTo) {
                params.append('dueDateTo', dueDateTo);
            }
            if (assayIds && assayIds.length > 0) {
                assayIds.forEach(id => params.append('assayIds', id));
            }
            if (testStatuses && testStatuses.length > 0) {
                testStatuses.forEach(status => params.append('testStatuses', status));
            }
            
            const response = await apiClient.get(`/MetrcReporting/GetArchiveSamples?${params}`, {
                timeout: 60000  // 60 second timeout for archive data
            });
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    
    /**
     * Get sample statuses
     */
    static async getSampleStatuses(): Promise<ServiceResponse<string[]>> {
        try {
            const response = await apiClient.get('/MetrcReporting/GetSampleStatuses');
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    
    /**
     * Get all clients for filter dropdown
     */
    static async getClients(): Promise<ServiceResponse<ClientSelectionRs[]>> {
        try {
            const response = await apiClient.get('/MetrcReporting/GetClients');
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    
    /**
     * Get all assays for filter dropdown
     */
    static async getAssays(): Promise<ServiceResponse<AssaySelectionRs[]>> {
        try {
            const response = await apiClient.get('/MetrcReporting/GetAssays');
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    
    /**
     * Get report preview for a sample
     */
    static async getReportPreview(sampleId: number): Promise<ServiceResponse<ReportPreviewRs>> {
        try {
            const response = await apiClient.get(`/MetrcReporting/GetReportPreview/${sampleId}`);
            return response.data;
        } catch (error) {
            throw error;
        }
    }

    /**
     * Regenerate report preview with specific assay IDs (for when assays are checked/unchecked)
     */
    static async regenerateReportPreview(sampleId: number, selectedAssayIds: number[]): Promise<ServiceResponse<ReportPreviewRs>> {
        try {
            const response = await apiClient.post(`/MetrcReporting/RegenerateReportPreview/${sampleId}`, selectedAssayIds);
            return response.data;
        } catch (error) {
            throw error;
        }
    }

    /**
     * Download reports for a single sample
     */
    static async downloadReports(
        sampleId: number,
        selectedAssays: string[],
        downloadFormat: string
    ): Promise<any> {
        // This would typically trigger a file download or return file content
        // For now, return a placeholder response
        return {
            success: true,
            message: 'Report generated successfully',
            sampleId,
            format: downloadFormat,
            assays: selectedAssays
        };
    }

    /**
     * Download reports for multiple samples (bulk operation)
     */
    static async downloadBulkReports(
        sampleIds: number[],
        selectedAssays: string[], 
        downloadFormat: string
    ): Promise<any> {
        try {
            // For now, call individual download for each sample
            // In production, this would likely be a single bulk endpoint
            const downloadPromises = sampleIds.map(sampleId => 
                this.downloadReports(sampleId, selectedAssays, downloadFormat)
            );
            
            const results = await Promise.all(downloadPromises);
            return results;
        } catch (error) {
            throw error;
        }
    }
    
    /**
     * Load samples based on active tab
     */
    static async loadSamplesByTab(
        activeTab: TabKey,
        page: number = 1,
        pageSize: number = 10,
        searchTerm?: string,
        clientId?: string,
        dueDateFrom?: string,
        dueDateTo?: string,
        assayIds?: string[],
        testStatuses?: string[]
    ): Promise<ServiceResponse<SampleQueuePagedResponse>> {
        switch (activeTab) {
            case 'NotReported':
                return this.getNonReportedSamples(page, pageSize, searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses);
            case 'Reported':
                return this.getReportedSamples(page, pageSize, '30Days', searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses);
            case 'Archive':
                return this.getArchiveSamples(page, pageSize, searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses);
            case 'DueToday':
                // Use special filter for Due Today
                return this.getNonReportedSamples(page, pageSize, searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses, 'duetoday');
                
            case 'DueTomorrow':
                // Use special filter for Due Tomorrow
                return this.getNonReportedSamples(page, pageSize, searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses, 'duetomorrow');
                
            case 'DPMEarlyStart':
                // Use special filter for DPM Early Start
                return this.getNonReportedSamples(page, pageSize, searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses, 'dpmeearlystart');
            default:
                return this.getNonReportedSamples(page, pageSize, searchTerm, clientId, dueDateFrom, dueDateTo, assayIds, testStatuses);
        }
    }

    /**
     * Generate reports for multiple samples
     */
    static async generateReports(sampleIds: number[]): Promise<ServiceResponse<GenerateReportsResponse>> {
        try {
            const response = await apiClient.post('/MetrcReporting/GenerateReports', {
                sampleIds: sampleIds
            });
            return response.data;
        } catch (error) {
            console.error('Error generating reports:', error);
            throw error;
        }
    }

    /**
     * Send samples to Confident Cannabis
     */
    static async sendToConfidentCannabis(sampleIds: number[]): Promise<ServiceResponse<SendToCcResponse>> {
        try {
            const response = await apiClient.post('/MetrcReporting/SendToCC', {
                sampleIds: sampleIds
            });
            return response.data;
        } catch (error) {
            console.error('Error sending to Confident Cannabis:', error);
            throw error;
        }
    }

    /**
     * Send samples to Metrc
     */
    static async sendToMetrc(sampleIds: number[]): Promise<ServiceResponse<SendToMetrcResponse>> {
        try {
            const response = await apiClient.post('/MetrcReporting/SendToMetrc', {
                sampleIds: sampleIds
            });
            return response.data;
        } catch (error) {
            console.error('Error sending to Metrc:', error);
            throw error;
        }
    }

    /**
     * Download report for a single sample
     */
    static async downloadReport(sampleId: number, selectedAssayIds: number[], format: string): Promise<ServiceResponse<DownloadReportResponse>> {
        try {
            const response = await apiClient.post(`/MetrcReporting/DownloadReport/${sampleId}`, {
                selectedAssayIds: selectedAssayIds,
                format: format
            });
            return response.data;
        } catch (error) {
            throw error;
        }
    }
}

// Export an instance for use throughout the app
export const sampleReportingService = SampleReportingService;