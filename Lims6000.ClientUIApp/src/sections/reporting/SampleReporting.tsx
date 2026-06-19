import React, { useState, useEffect, useCallback } from 'react';
import { Card, Space, Spin, Alert, message, Row, Col, Button, Radio, Divider, Select, DatePicker, Modal, Tabs, Badge } from 'antd';
import { ExperimentOutlined, UserOutlined, CalendarOutlined, CheckCircleOutlined, ExclamationCircleOutlined, BugOutlined, MedicineBoxOutlined, AlertOutlined, EyeOutlined, RadarChartOutlined, FireOutlined, DropboxOutlined, CloudOutlined } from '@ant-design/icons';
import { FilterOutlined, ExperimentFilled, CheckCircleFilled, ClockCircleFilled, CloseCircleFilled, SendOutlined, FileTextOutlined, UploadOutlined } from '@ant-design/icons';
import PageHeader from '../shared/components/PageHeader';
import SearchBar from './components/SearchBar';
import SampleReportingTabs from './components/SampleReportingTabs';
import SampleTable from './components/SampleTable';
import { SampleReportingService } from './sampleReportingService';
import { apiClient } from '../../api/client';
import { FILTER_CONSTANTS, TEST_STATUS_CONSTANTS, ALL_TEST_STATUSES } from '../../constants/filterConstants';
import {
    TabKey,
    SampleQueuePagedResponse,
    SampleStatusCountsRs,
    SampleReportingState,
    ClientSelectionRs,
    AssaySelectionRs,
    AssayTypes,
    SampleQueueRs,
    AssayBadgeRs
} from './types';
import CannabinoidResultsTable from './components/CannabinoidResultsTable';
import ForeignMatterResultsTable from './components/ForeignMatterResultsTable';
import HeavyMetalsResultsTable from './components/HeavyMetalsResultsTable';
import WaterActivityResultsTable from './components/WaterActivityResultsTable';
import MoistureContentResultsTable from './components/MoistureContentResultsTable';
import MycotoxinsResultsTable from './components/MycotoxinsResultsTable';
import PesticidesResultsTable from './components/PesticidesResultsTable';
import TerpenesResultsTable from './components/TerpenesResultsTable';
import MicrobialResultsTable from './components/MicrobialResultsTable';
import ResidualSolventsResultsTable from './components/ResidualSolventsResultsTable';
import GenerateReportsPreviewModal from './components/GenerateReportsPreviewModal';
import { useLabContext } from '../admin/auth/useLabContext';

const STORAGE_KEY = 'sampleReporting_activeTab';

const getInitialTab = (): TabKey => {
    const saved = localStorage.getItem(STORAGE_KEY);
    if (saved && ['DueToday', 'DueTomorrow', 'DPMEarlyStart', 'NotReported', 'Reported', 'Archive'].includes(saved)) {
        return saved as TabKey;
    }
    return 'NotReported';
};

const SampleReporting: React.FC = () => {
    const { currentLab } = useLabContext();
    const [state, setState] = useState<SampleReportingState>({
        activeTab: getInitialTab(),
        searchTerm: '',
        currentPage: 1,
        pageSize: 10,
        isLoading: true,
    });

    const [testStatusFilter, setTestStatusFilter] = useState<string>('all');
    const [showAdvancedFilters, setShowAdvancedFilters] = useState<boolean>(false);
    const [selectedSamples, setSelectedSamples] = useState<number[]>([]);
    
    // View Sample Modal state
    const [viewModalVisible, setViewModalVisible] = useState<boolean>(false);
    const [selectedSampleId, setSelectedSampleId] = useState<number | null>(null);
    const [selectedSampleData, setSelectedSampleData] = useState<SampleQueueRs | null>(null);
    
    // Report Preview Modal state
    const [reportModalVisible, setReportModalVisible] = useState<boolean>(false);
    const [reportSampleId, setReportSampleId] = useState<number | null>(null);
    const [triggerDownload, setTriggerDownload] = useState<boolean>(false);
    
    // Assay data and loading states
    const [assayData, setAssayData] = useState<Record<string, any>>({});
    const [assayLoading, setAssayLoading] = useState<Record<string, boolean>>({});
    const [assayErrors, setAssayErrors] = useState<Record<string, string>>({});
    
    // Advanced filter states
    const [selectedClient, setSelectedClient] = useState<string>('all'); 
    const [dueDateFrom, setDueDateFrom] = useState<any>(null);
    const [dueDateTo, setDueDateTo] = useState<any>(null);
    const [selectedAssays, setSelectedAssays] = useState<string[]>([]);
    const [selectedTestStatuses, setSelectedTestStatuses] = useState<string[]>([]);
    
    // Client and Assay data for dropdowns
    const [clients, setClients] = useState<ClientSelectionRs[]>([]);
    const [assays, setAssays] = useState<AssaySelectionRs[]>([]);
    
    // Track loading state to prevent concurrent calls
    const [isApiLoading, setIsApiLoading] = useState(false);

    // Load samples data
    const loadSamples = useCallback(async () => {
        // Prevent multiple concurrent calls
        if (isApiLoading) {
            return;
        }

        try {
            setIsApiLoading(true);
            setState(prev => ({ ...prev, isLoading: true }));

            const response = await SampleReportingService.loadSamplesByTab(
                state.activeTab,
                state.currentPage,
                state.pageSize,
                state.searchTerm,
                selectedClient !== 'all' ? selectedClient : undefined,
                dueDateFrom ? dueDateFrom.format('YYYY-MM-DD') : undefined,
                dueDateTo ? dueDateTo.format('YYYY-MM-DD') : undefined,
                selectedAssays.length > 0 ? selectedAssays : undefined,
                selectedTestStatuses.length > 0 ? selectedTestStatuses : undefined,
                undefined
            );

            if (response && response.success && response.data) {
                setState(prev => ({
                    ...prev,
                    sampleData: response.data,
                    statusCounts: {
                        totalSamples: response.data!.totalSamples,
                        filteredTotal: response.data!.filteredTotal,
                        readyToReport: response.data!.totalReadyToReport,
                        inProgress: response.data!.totalInProgress,
                        failed: response.data!.totalFailed,
                        recentlyReported: response.data!.totalRecentlyReported,
                        dueToday: response.data!.totalDueToday,
                        dueTomorrow: response.data!.totalDueTomorrow,
                        dpmEarlyStart: response.data!.totalDPMEarlyStart,
                        passed: response.data!.totalPassed,
                        notBatched: response.data!.totalNotBatched,
                    },
                    isLoading: false,
                }));
            } else {
                setState(prev => ({ 
                    ...prev, 
                    isLoading: false,
                    sampleData: null 
                }));
                message.error({
                    content: response?.message || `Failed to load ${state.activeTab} samples`,
                    duration: 5,
                    key: `load-${state.activeTab}`
                });
            }
        } catch (error: any) {
            setState(prev => ({ 
                ...prev, 
                isLoading: false,
                sampleData: null 
            }));

            // Extract specific API error details
            let errorMessage = `Error loading ${state.activeTab} samples`;
            let errorDetails = '';

            if (error?.response?.data) {
                // Handle structured API error response
                if (typeof error.response.data === 'string') {
                    errorMessage = error.response.data;
                } else if (error.response.data.message) {
                    errorMessage = error.response.data.message;
                    errorDetails = error.response.data.details || '';
                } else if (error.response.data.error) {
                    errorMessage = error.response.data.error;
                }
            } else if (error?.message) {
                errorMessage = `${errorMessage}: ${error.message}`;
            }

            // Include status code if available
            const statusCode = error?.response?.status;
            const fullErrorMessage = statusCode 
                ? `${errorMessage} (Status: ${statusCode})`
                : errorMessage;

            message.error({
                content: `Sample Loading Error: ${fullErrorMessage}${errorDetails ? ` - ${errorDetails}` : ''}`,
                duration: 8,
                key: `load-error-${state.activeTab}`
            });
        } finally {
            setIsApiLoading(false);
            setState(prev => ({ ...prev, isLoading: false }));
        }
    }, [
        isApiLoading,
        state.activeTab, 
        state.currentPage, 
        state.pageSize, 
        state.searchTerm, 
        selectedClient, 
        dueDateFrom, 
        dueDateTo, 
        selectedAssays.length, 
        selectedAssays.join(','), 
        selectedTestStatuses.length, 
        selectedTestStatuses.join(',')
    ]);

    // Load reports effect - cleaned up after merge

    // Load clients data
    const loadClients = useCallback(async () => {
        try {
            const response = await SampleReportingService.getClients();
            if (response && response.success && response.data) {
                setClients(response.data);
            }
        } catch (error) {
        }
    }, []);

    // Load assays data
    const loadAssays = useCallback(async () => {
        try {
            const response = await SampleReportingService.getAssays();
            if (response && response.success && response.data) {
                setAssays(response.data);
            }
        } catch (error) {
            console.error('Error loading assays:', error);
        }
    }, []);

    // Load dropdown data once on mount
    useEffect(() => {
        loadClients();
        loadAssays();
    }, [loadClients, loadAssays]);

    // Unified effect for all data loading with debounced search
    useEffect(() => {
        // Debounce search term changes, immediate for other changes
        const isSearchChange = state.searchTerm !== undefined;
        const delay = isSearchChange ? 500 : 0;

        const timeoutId = setTimeout(() => {
            loadSamples();
        }, delay);

        return () => clearTimeout(timeoutId);
    }, [
        state.activeTab, 
        state.currentPage, 
        state.pageSize, 
        state.searchTerm,
        selectedClient, 
        dueDateFrom, 
        dueDateTo, 
        selectedTestStatuses.length, 
        selectedTestStatuses.join(','),
        selectedAssays.length, 
        selectedAssays.join(',')
    ]);


    // Handle tab change
    const handleTabChange = (tabKey: TabKey) => {
        // Save to localStorage for persistence across refresh
        localStorage.setItem(STORAGE_KEY, tabKey);
        setState(prev => ({
            ...prev,
            activeTab: tabKey,
            currentPage: 1, // Reset to first page
            sampleData: null, // Clear data to show loader
            isLoading: true, // Show loader immediately
        }));
        setSelectedSamples([]); // Clear selection when changing tabs
    };

    // Handle search
    const handleSearch = useCallback(() => {
        setState(prev => ({
            ...prev,
            currentPage: 1, // Reset to first page
        }));
    }, []);

    // Handle search term change with debounced search
    const handleSearchTermChange = useCallback((value: string) => {
        setState(prev => ({
            ...prev,
            searchTerm: value,
            currentPage: 1, // Reset to first page when searching
        }));
    }, []);

    // Handle pagination change
    const handlePaginationChange = (page: number, pageSize?: number) => {
        setState(prev => ({
            ...prev,
            currentPage: page,
            pageSize: pageSize || prev.pageSize,
        }));
        setSelectedSamples([]); // Clear selection when changing pages
    };

    // Handle sample selection
    const handleSelectionChange = (selectedSampleIds: number[]) => {
        setSelectedSamples(selectedSampleIds);
    };

    // Handle view sample - Open enhanced popup with dynamic assays
    const handleViewSample = async (sampleId: number) => {
        // Find the sample data from current samples
        const sampleData = state.sampleData?.samples?.find(sample => sample.sampleId === sampleId);
        
        setSelectedSampleId(sampleId);
        setSelectedSampleData(sampleData || null);
        setViewModalVisible(true);
    };

    // Close view sample modal
    const handleCloseViewModal = () => {
        setViewModalVisible(false);
        setSelectedSampleId(null);
        setSelectedSampleData(null);
        // Clear assay data when closing modal
        setAssayData({});
        setAssayLoading({});
        setAssayErrors({});
    };

    // Handle opening report modal from view modal buttons
    const handleOpenReportModal = (sampleId: number, shouldTriggerDownload: boolean = false) => {
        setReportSampleId(sampleId);
        setReportModalVisible(true);
        setTriggerDownload(shouldTriggerDownload);
    };

    // Close report modal
    const handleCloseReportModal = () => {
        setReportModalVisible(false);
        setReportSampleId(null);
        setTriggerDownload(false);
    };

    // API service functions for each assay type
    const fetchAssayData = async (assayType: AssayTypes, sampleId: number): Promise<any> => {
        try {
            let response;

            switch (assayType) {
                case AssayTypes.Cannabinoid:
                    response = await apiClient.get(`/MetrcReporting/GetCannabinoidResults/${sampleId}`);
                    break;
                case AssayTypes.ForeignMatter:
                    response = await apiClient.get(`/MetrcReporting/GetForeignMatterResults/${sampleId}`);
                    break;
                case AssayTypes.HeavyMetals:
                    response = await apiClient.get(`/MetrcReporting/GetHeavyMetalsResults/${sampleId}`);
                    break;
                case AssayTypes.Microbial:
                    response = await apiClient.get(`/MetrcReporting/GetMicrobialsResults/${sampleId}`);
                    break;
                case AssayTypes.Mycotoxins:
                    response = await apiClient.get(`/MetrcReporting/GetMycotoxinsResults/${sampleId}`);
                    break;
                case AssayTypes.Terpenes:
                    response = await apiClient.get(`/MetrcReporting/GetTerpenesResults/${sampleId}`);
                    break;
                case AssayTypes.Pesticides:
                    response = await apiClient.get(`/MetrcReporting/GetPesticidesResults/${sampleId}`);
                    break;
                case AssayTypes.WaterActivity:
                    response = await apiClient.get(`/MetrcReporting/GetWaterActivityResults/${sampleId}`);
                    break;
                case AssayTypes.MoistureContent:
                    response = await apiClient.get(`/MetrcReporting/GetMoistureContentResults/${sampleId}`);
                    break;
                case AssayTypes.ResidualSolvents:
                    response = await apiClient.get(`/MetrcReporting/GetResidualSolventsResults/${sampleId}`);
                    break;
                default:
                    throw new Error(`Assay type ${assayType} not supported`);
            }

            if (!response.data?.success) {
                throw new Error(response.data?.message || 'Failed to retrieve assay data');
            }

            return response.data.data;
        } catch (error: any) {
            console.error(`Error fetching ${assayType} data:`, error);
            throw error;
        }
    };

    // Load assay data with loading state management
    const loadAssayData = async (assayType: AssayTypes, sampleId: number, assayKey: string) => {
        // Skip if data already loaded
        if (assayData[assayKey]) {
            return;
        }

        // Set loading state
        setAssayLoading(prev => ({ ...prev, [assayKey]: true }));
        setAssayErrors(prev => ({ ...prev, [assayKey]: '' }));

        try {
            const data = await fetchAssayData(assayType, sampleId);
            setAssayData(prev => ({ ...prev, [assayKey]: data }));
        } catch (error: any) {
            setAssayErrors(prev => ({
                ...prev,
                [assayKey]: error.message || 'Failed to load assay data'
            }));
        } finally {
            setAssayLoading(prev => ({ ...prev, [assayKey]: false }));
        }
    };

    // Get assay icon based on assay type
    const getAssayIcon = (assayType: AssayTypes) => {
        switch (assayType) {
            case AssayTypes.Cannabinoid:
                return <ExperimentOutlined />;
            case AssayTypes.Microbial:
                return <BugOutlined />;
            case AssayTypes.HeavyMetals:
                return <AlertOutlined />;
            case AssayTypes.Pesticides:
                return <RadarChartOutlined />;
            case AssayTypes.ForeignMatter:
                return <EyeOutlined />;
            case AssayTypes.Terpenes:
                return <FireOutlined />;
            case AssayTypes.Mycotoxins:
                return <CloudOutlined />;
            case AssayTypes.WaterActivity:
                return <DropboxOutlined />;
            case AssayTypes.MoistureContent:
                return <DropboxOutlined />;
            default:
                return <ExperimentOutlined />;
        }
    };

    // Get assay status color
    const getAssayStatus = (assay: AssayBadgeRs) => {
        // This would need to be determined from actual test results
        // For now, using a placeholder logic
        return 'success'; // 'success', 'error', 'processing', 'warning'
    };

    // Load all assay data when modal opens
    useEffect(() => {
        if (selectedSampleData && selectedSampleId && viewModalVisible) {
            const assays = selectedSampleData.assays || [];
            
            assays.forEach(assay => {
                const assayKey = `${assay.assayType}-${selectedSampleId}`;
                if (!assayData[assayKey] && !assayLoading[assayKey]) {
                    loadAssayData(assay.assayType, selectedSampleId, assayKey);
                }
            });
        }
    }, [selectedSampleData, selectedSampleId, viewModalVisible]);

    // Render assay content with data fetching and loading states
    const renderAssayContent = (assay: AssayBadgeRs, sampleId: number) => {
        const assayKey = `${assay.assayType}-${sampleId}`;
        const data = assayData[assayKey];
        const loading = assayLoading[assayKey];
        const error = assayErrors[assayKey];

        // Show loading state
        if (loading) {
            return (
                <div style={{ padding: '40px', textAlign: 'center' }}>
                    <Spin size="large" />
                    <p style={{ marginTop: '16px', color: '#666' }}>
                        Loading {assay.name} results...
                    </p>
                </div>
            );
        }

        // Show error state
        if (error) {
            return (
                <div style={{ padding: '40px', textAlign: 'center' }}>
                    <Alert
                        message="Error Loading Data"
                        description={error}
                        type="error"
                        showIcon
                        action={
                            <Button
                                size="small"
                                type="primary"
                                onClick={() => loadAssayData(assay.assayType, sampleId, assayKey)}
                            >
                                Retry
                            </Button>
                        }
                    />
                </div>
            );
        }

        // Show assay content with data
        switch (assay.assayType) {
            case AssayTypes.Cannabinoid:
                return <CannabinoidResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.ForeignMatter:
                return <ForeignMatterResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.HeavyMetals:
                return <HeavyMetalsResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.Pesticides:
                return <PesticidesResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.Microbial:
                return <MicrobialResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.Terpenes:
                return <TerpenesResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.Mycotoxins:
                return <MycotoxinsResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.WaterActivity:
                return <WaterActivityResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.MoistureContent:
                return <MoistureContentResultsTable sampleId={sampleId} data={data} />;
            case AssayTypes.ResidualSolvents:
                return <ResidualSolventsResultsTable sampleId={sampleId} data={data} />;
            default:
                return (
                    <div style={{ padding: '20px', textAlign: 'center', color: '#666' }}>
                        <p>Assay type not yet implemented: {assay.name}</p>
                    </div>
                );
        }
    };

    // Handle report sample  
    const handleReportSample = async (sampleId: number) => {
        try {
            const response = await SampleReportingService.getReportPreview(sampleId);
            if (response.success && response.data) {
                message.success(`Report preview generated for sample ${sampleId}`);
                // In a full implementation, this would open a modal or navigate to preview page
            } else {
                message.error(response.message || 'Failed to generate report preview');
            }
        } catch (error) {
            message.error('Error generating report preview');
        }
    };

    // Helper function to trigger file download (like original Blazor behavior)
    const downloadFile = (fileName: string, content: string, contentType: string) => {
        try {
            // Convert Base64 to blob
            const byteCharacters = atob(content);
            const byteNumbers = new Array(byteCharacters.length);
            for (let i = 0; i < byteCharacters.length; i++) {
                byteNumbers[i] = byteCharacters.charCodeAt(i);
            }
            const byteArray = new Uint8Array(byteNumbers);
            const blob = new Blob([byteArray], { type: contentType });
            
            // Create download link and trigger download
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = fileName;
            document.body.appendChild(link);
            link.click();
            
            // Clean up
            document.body.removeChild(link);
            window.URL.revokeObjectURL(url);
        } catch (error) {
            console.error('Error downloading file:', fileName, error);
            message.error(`Failed to download ${fileName}`);
        }
    };

    // Handle bulk generate reports
    const handleBulkGenerateReports = async () => {
        try {
            // Validate selection
            if (selectedSamples.length === 0) {
                message.warning('Please select samples to generate reports');
                return;
            }

            setState(prev => ({ ...prev, isLoading: true }));
            message.loading({ content: 'Generating reports...', key: 'generating' });

            const response = await SampleReportingService.generateReports(selectedSamples);
            
            if (response.success && response.data) {
                const { successful, failed, totalRequested, downloadFiles } = response.data;
                message.success({ 
                    content: `Generated reports for ${successful} of ${totalRequested} samples${failed > 0 ? ` (${failed} failed)` : ''}`,
                    key: 'generating',
                    duration: 6
                });
                
                // Auto-download generated files (like original Blazor behavior)
                if (downloadFiles && downloadFiles.length > 0) {
                    downloadFiles.forEach(file => {
                        downloadFile(file.fileName, file.content, file.contentType);
                    });
                    message.info(`Downloaded ${downloadFiles.length} files`);
                }
                
                // Clear selection and refresh data
                setSelectedSamples([]);
                await loadSamples();
            } else {
                message.error({ 
                    content: response.message || 'Failed to generate reports',
                    key: 'generating'
                });
            }
        } catch (error) {
            message.error({ 
                content: 'Error generating reports',
                key: 'generating'
            });
            console.error('Error generating reports:', error);
        } finally {
            setState(prev => ({ ...prev, isLoading: false }));
        }
    };

    // Handle bulk send to Confident Cannabis
    const handleBulkSendToCC = async () => {
        try {
            // Validate selection
            if (selectedSamples.length === 0) {
                message.warning('Please select samples to send to Confident Cannabis');
                return;
            }

            setState(prev => ({ ...prev, isLoading: true }));
            message.loading({ content: 'Sending to Confident Cannabis...', key: 'sendingCC' });

            const response = await SampleReportingService.sendToConfidentCannabis(selectedSamples);
            
            if (response.success && response.data) {
                const { successful, failed, totalRequested } = response.data;
                message.success({ 
                    content: `Sent ${successful} of ${totalRequested} samples to CC${failed > 0 ? ` (${failed} failed)` : ''}`,
                    key: 'sendingCC',
                    duration: 6
                });
                
                // Show detailed errors if any failed
                if (failed > 0) {
                    const failedSamples = response.data.results
                        .filter(r => !r.success)
                        .map(r => `Sample ${r.sampleId}: ${r.error}`);
                    
                    failedSamples.forEach(errorMsg => {
                        message.error(errorMsg, 8); // 8 second duration for errors
                    });
                }
                
                // Clear selection and refresh data
                setSelectedSamples([]);
                await loadSamples();
            } else {
                message.error({ 
                    content: response.message || 'Failed to send to Confident Cannabis',
                    key: 'sendingCC'
                });
            }
        } catch (error) {
            message.error({ 
                content: 'Error sending to Confident Cannabis',
                key: 'sendingCC'
            });
            console.error('Error sending to CC:', error);
        } finally {
            setState(prev => ({ ...prev, isLoading: false }));
        }
    };

    const handleBulkSendToMetrc = async () => {
        try {
            // Validate selection
            if (selectedSamples.length === 0) {
                message.warning('Please select samples');
                return;
            }

            setState(prev => ({ ...prev, isLoading: true }));
            message.loading({ content: 'Sending to Metrc...', key: 'sendingMetrc' });

            const response = await SampleReportingService.sendToMetrc(selectedSamples);
            
            if (response.success && response.data) {
                const { successful, failed, totalRequested } = response.data;
                message.success({ 
                    content: `Sent ${successful} of ${totalRequested} samples to Metrc${failed > 0 ? ` (${failed} failed)` : ''}`,
                    key: 'sendingMetrc',
                    duration: 6
                });
                
                // Show detailed errors if any failed
                if (failed > 0) {
                    const failedSamples = response.data.results
                        .filter(r => !r.success)
                        .map(r => `Sample ${r.sampleId}: ${r.error}`);
                    
                    failedSamples.forEach(errorMsg => {
                        message.error(errorMsg, 8); // 8 second duration for errors
                    });
                }
                
                // Clear selection and refresh data
                setSelectedSamples([]);
                await loadSamples();
            } else {
                message.error({ 
                    content: response.message || 'Failed to send to Metrc',
                    key: 'sendingMetrc'
                });
            }
        } catch (error) {
            message.error({ 
                content: 'Error sending to Metrc',
                key: 'sendingMetrc'
            });
            console.error('Error sending to Metrc:', error);
        } finally {
            setState(prev => ({ ...prev, isLoading: false }));
        }
    };

    const handleBulkSendToCcAndMetrc = async () => {
        try {
            // Validate selection
            if (selectedSamples.length === 0) {
                message.warning('Please select samples');
                return;
            }

            setState(prev => ({ ...prev, isLoading: true }));
            message.loading({ content: 'Sending to CC and Metrc...', key: 'sendingBoth' });

            // For now, call both services separately
            // TODO: Could be optimized with a single API call if available
            const ccResponse = await SampleReportingService.sendToConfidentCannabis(selectedSamples);
            const metrcResponse = await SampleReportingService.sendToMetrc(selectedSamples);
            
            const totalRequested = selectedSamples.length;
            const ccSuccessful = ccResponse.success && ccResponse.data ? ccResponse.data.successful : 0;
            const metrcSuccessful = metrcResponse.success && metrcResponse.data ? metrcResponse.data.successful : 0;
            const bothSuccessful = Math.min(ccSuccessful, metrcSuccessful);
            
            if (bothSuccessful > 0) {
                message.success({ 
                    content: `Successfully sent ${bothSuccessful} samples to both CC and Metrc`,
                    key: 'sendingBoth',
                    duration: 6
                });
            }
            
            // Show individual service results
            if (ccResponse.success && ccResponse.data && ccResponse.data.failed > 0) {
                message.warning(`CC: ${ccResponse.data.failed} samples failed`, 5);
            }
            if (metrcResponse.success && metrcResponse.data && metrcResponse.data.failed > 0) {
                message.warning(`Metrc: ${metrcResponse.data.failed} samples failed`, 5);
            }
            
            if (!ccResponse.success) {
                message.error(`CC Error: ${ccResponse.message}`, 8);
            }
            if (!metrcResponse.success) {
                message.error(`Metrc Error: ${metrcResponse.message}`, 8);
            }
            
            // Clear selection and refresh data
            setSelectedSamples([]);
            await loadSamples();
            
        } catch (error) {
            message.error({ 
                content: 'Error sending to CC and Metrc',
                key: 'sendingBoth'
            });
            console.error('Error sending to CC and Metrc:', error);
        } finally {
            setState(prev => ({ ...prev, isLoading: false }));
        }
    };

    const hasFiltersApplied = () => {
        return selectedClient !== 'all' ||
               dueDateFrom !== null ||
               dueDateTo !== null ||
               selectedAssays.length > 0 ||
               selectedTestStatuses.length > 0;
    };

    const clearAllFilters = () => {
        setSelectedClient('all');
        setDueDateFrom(null);
        setDueDateTo(null);
        setSelectedAssays([]);
        setSelectedTestStatuses([]);
        message.success('All filters cleared');
    };


    return (
        <div style={{ padding: '24px', backgroundColor: 'rgb(249, 250, 251)', minHeight: '100vh' }}>
            <PageHeader
                title="Sample Reporting"
                subtitle="Manage and report sample test results"
            />

            <Space direction="vertical" size="large" style={{ width: '100%' }}>
                {/* Search Bar and Status Summary in one Card */}
                <Card style={{ backgroundColor: 'white', borderRadius: '8px' }}>
                    {/* Search and Tabs Row */}
                    <Row gutter={16} align="middle" style={{ width: '100%', marginBottom: '16px' }}>
                        <Col flex="1">
                            <SearchBar
                                value={state.searchTerm}
                                onChange={handleSearchTermChange}
                                onSearch={handleSearch}
                                loading={state.isLoading}
                            />
                        </Col>
                        <Col>
                            <SampleReportingTabs
                                activeTab={state.activeTab}
                                onChange={handleTabChange}
                                statusCounts={state.statusCounts}
                                loading={state.isLoading}
                            />
                        </Col>
                    </Row>

                    {/* Status Summary Row */}
                    <Row justify="space-between" align="middle" style={{ 
                        padding: '16px 24px', 
                        backgroundColor: 'white', 
                        borderRadius: '8px',
                        border: '1px solid #f0f0f0'
                    }}>
                        <Col flex="auto">
                            <Space size="large" wrap>
                                <Space align="center">
                                    <ExperimentFilled style={{ color: '#1677ff', fontSize: '16px' }} />
                                    <span>
                                        {hasFiltersApplied() && state.statusCounts?.filteredTotal !== state.statusCounts?.totalSamples
                                            ? <>Showing: <strong>{state.statusCounts?.filteredTotal || 0}</strong> of <strong>{state.statusCounts?.totalSamples || 0}</strong></>
                                            : <>Total Samples: <strong>{state.statusCounts?.totalSamples || 0}</strong></>
                                        }
                                    </span>
                                </Space>
                                <Space align="center">
                                    <CheckCircleFilled style={{ color: '#52c41a', fontSize: '16px' }} />
                                    <span>Ready to Report: <strong>{state.statusCounts?.readyToReport || 0}</strong></span>
                                </Space>
                                <Space align="center">
                                    <ClockCircleFilled style={{ color: '#faad14', fontSize: '16px' }} />
                                    <span>In Progress: <strong>{state.statusCounts?.inProgress || 0}</strong></span>
                                </Space>
                                <Space align="center">
                                    <CloseCircleFilled style={{ color: '#ff4d4f', fontSize: '16px' }} />
                                    <span>Failed Tests: <strong>{state.statusCounts?.failed || 0}</strong></span>
                                </Space>
                                <Space align="center">
                                    <SendOutlined style={{ color: '#722ed1', fontSize: '16px' }} />
                                    <span>Recently Reported: <strong>{state.statusCounts?.recentlyReported || 0}</strong></span>
                                </Space>
                                <Button 
                                    icon={<FilterOutlined />}
                                    onClick={() => setShowAdvancedFilters(!showAdvancedFilters)}
                                    type="text"
                                >
                                    {showAdvancedFilters ? 'Hide Advanced Filters' : 'Show Advanced Filters'}
                                </Button>
                                <Button 
                                    type="primary"
                                    icon={<FileTextOutlined />}
                                    style={{ backgroundColor: '#1677ff', borderColor: '#1677ff' }}
                                    onClick={handleBulkGenerateReports}
                                >
                                    Generate Reports ({selectedSamples.length})
                                </Button>
                                <Button 
                                    type="default"
                                    icon={<SendOutlined />}
                                    style={{ backgroundColor: '#00b96b', borderColor: '#00b96b', color: 'white' }}
                                    onClick={handleBulkSendToCC}
                                >
                                    Send to CC ({selectedSamples.length})
                                </Button>
                                <Button 
                                    type="default"
                                    icon={<UploadOutlined />}
                                    style={{ backgroundColor: '#722ed1', borderColor: '#722ed1', color: 'white' }}
                                    onClick={handleBulkSendToMetrc}
                                >
                                    Send to Metrc ({selectedSamples.length})
                                </Button>
                                <Button 
                                    type="primary"
                                    icon={<UploadOutlined />}
                                    style={{ backgroundColor: '#1677ff', borderColor: '#1677ff' }}
                                    onClick={handleBulkSendToCcAndMetrc}
                                >
                                    Send to Metrc and CC ({selectedSamples.length})
                                </Button>
                            </Space>
                        </Col>
                    </Row>
                </Card>

                {/* Advanced Filters */}
                {showAdvancedFilters && (
                    <div style={{ 
                        padding: '20px', 
                        backgroundColor: '#f9f9f9', 
                        borderRadius: '8px',
                        border: '1px solid #e8e8e8',
                        marginBottom: '16px'
                    }}>
                        <Row gutter={[24, 16]}>
                            <Col span={6}>
                                <div style={{ marginBottom: '8px', fontWeight: '500' }}>Client</div>
                                <Select
                                    value={selectedClient}
                                    onChange={setSelectedClient}
                                    placeholder="All Clients"
                                    style={{ width: '100%' }}
                                    loading={state.isLoading}
                                >
                                    <Select.Option value={FILTER_CONSTANTS.ALL_CLIENTS}>All Clients</Select.Option>
                                    {clients.map(client => (
                                        <Select.Option key={client.id} value={client.id.toString()}>
                                            {client.name}
                                        </Select.Option>
                                    ))}
                                </Select>
                            </Col>
                            
                            <Col span={6}>
                                <div style={{ marginBottom: '8px', fontWeight: '500' }}>Due Date From</div>
                                <DatePicker 
                                    value={dueDateFrom}
                                    onChange={setDueDateFrom}
                                    placeholder="mm-dd-yyyy"
                                    style={{ width: '100%' }}
                                    format="MM-DD-YYYY"
                                    disabled={state.isLoading}
                                />
                            </Col>
                            
                            <Col span={6}>
                                <div style={{ marginBottom: '8px', fontWeight: '500' }}>Due Date To</div>
                                <DatePicker 
                                    value={dueDateTo}
                                    onChange={setDueDateTo}
                                    placeholder="mm-dd-yyyy"
                                    style={{ width: '100%' }}
                                    format="MM-DD-YYYY"
                                    disabled={state.isLoading}
                                />
                            </Col>
                        </Row>
                        
                        <Row gutter={[24, 16]} style={{ marginTop: '16px' }}>
                            <Col span={6}>
                                <div style={{ marginBottom: '8px', fontWeight: '500' }}>Assays</div>
                                <Select
                                    mode="multiple"
                                    value={selectedAssays}
                                    onChange={setSelectedAssays}
                                    placeholder="Select assays..."
                                    style={{ width: '100%' }}
                                    loading={state.isLoading}
                                    dropdownRender={(menu) => (
                                        <>
                                            <div style={{ padding: '8px 12px', borderBottom: '1px solid #f0f0f0', cursor: 'pointer' }}
                                                onClick={() => {
                                                    const allAssayIds = assays.map(a => a.id.toString());
                                                    if (selectedAssays.length === assays.length) {
                                                        setSelectedAssays([]);
                                                    } else {
                                                        setSelectedAssays(allAssayIds);
                                                    }
                                                }}
                                            >
                                                <span style={{ color: '#1677ff', fontWeight: '500' }}>
                                                    {selectedAssays.length === assays.length ? '✓ Deselect All' : '☐ Select All'}
                                                </span>
                                            </div>
                                            {menu}
                                        </>
                                    )}
                                >
                                    {assays.map(assay => (
                                        <Select.Option key={assay.id} value={assay.id.toString()}>
                                            {assay.name}
                                        </Select.Option>
                                    ))}
                                </Select>
                            </Col>
                            
                            <Col span={6}>
                                <div style={{ marginBottom: '8px', fontWeight: '500' }}>Test Statuses</div>
                                <Select
                                    mode="multiple"
                                    value={selectedTestStatuses}
                                    onChange={setSelectedTestStatuses}
                                    placeholder="Select statuses..."
                                    style={{ width: '100%' }}
                                    loading={state.isLoading}
                                >
                                    {ALL_TEST_STATUSES.map(status => (
                                        <Select.Option key={status} value={status}>{status}</Select.Option>
                                    ))}
                                </Select>
                            </Col>
                        </Row>
                        
                        {/* Clear Button Row */}
                        {hasFiltersApplied() && (
                            <Row justify="end" style={{ marginTop: '16px' }}>
                                <Col>
                                    <Button 
                                        type="default" 
                                        danger 
                                        onClick={clearAllFilters}
                                        style={{
                                            borderColor: '#ff4d4f',
                                            color: '#ff4d4f'
                                        }}
                                    >
                                        Clear
                                    </Button>
                                </Col>
                            </Row>
                        )}
                    </div>
                )}


                {/* Results Card */}
                <Card>
                    {state.isLoading && !state.sampleData ? (
                        <div style={{ textAlign: 'center', padding: '40px' }}>
                            <Spin size="large" />
                            <div style={{ marginTop: '16px' }}>Loading samples...</div>
                        </div>
                    ) : state.sampleData?.samples?.length ? (
                        <>
                            <SampleTable
                                samples={state.sampleData.samples}
                                loading={state.isLoading}
                                pagination={{
                                    current: state.currentPage,
                                    pageSize: state.pageSize,
                                    total: state.sampleData.filteredTotal,
                                    onChange: handlePaginationChange,
                                }}
                                onViewSample={handleViewSample}
                                onReportSample={handleReportSample}
                                activeTab={state.activeTab}
                                selectedSamples={selectedSamples}
                                onSelectionChange={handleSelectionChange}
                            />

                            {/* Summary Info */}                       
                            <div style={{ 
                                marginTop: '16px', 
                                padding: '12px', 
                                backgroundColor: '#fafafa', 
                                borderRadius: '6px',
                                fontSize: '14px',
                                color: '#666'
                            }}>
                                <Space size="large">
                                    <span>
                                        Showing {state.sampleData.samples.length} of {state.sampleData.totalSamples} total samples
                                    </span>
                                    {selectedSamples.length > 0 && (
                                        <span style={{ color: '#1677ff', fontWeight: 500 }}>
                                            {selectedSamples.length} sample{selectedSamples.length !== 1 ? 's' : ''} selected
                                        </span>
                                    )}
                                    {state.sampleData.totalInProgress > 0 && (
                                        <span>
                                            <span style={{ color: '#faad14' }}>●</span> {state.sampleData.totalInProgress} In Progress
                                        </span>
                                    )}
                                    {state.sampleData.totalFailed > 0 && (
                                        <span>
                                            <span style={{ color: '#ff4d4f' }}>●</span> {state.sampleData.totalFailed} Failed
                                        </span>
                                    )}
                                    {state.sampleData.totalReadyToReport > 0 && (
                                        <span>
                                            <span style={{ color: '#52c41a' }}>●</span> {state.sampleData.totalReadyToReport} Ready to Report
                                        </span>
                                    )}
                                </Space>
                            </div>
                        </>
                    ) : (
                        <div style={{ textAlign: 'center', padding: '40px' }}>
                            <div style={{ fontSize: '48px', color: '#d9d9d9', marginBottom: '16px' }}>
                                📋
                            </div>
                            <h3 style={{ color: '#999' }}>No samples found</h3>
                            <p style={{ color: '#999' }}>
                                {state.searchTerm ? 
                                    `No samples found for search term: "${state.searchTerm}"` :
                                    'No samples match the current filter criteria.'
                                }
                            </p>
                        </div>
                    )}
                </Card>
            </Space>

            {/* Enhanced View Sample Modal with Dynamic Assays */}
            <Modal
                title={null}
                open={viewModalVisible}
                onCancel={handleCloseViewModal}
                footer={null}
                width="80%"
                style={{ top: 20 }}
                bodyStyle={{ padding: 0 }}
            >
                {selectedSampleData && selectedSampleId ? (
                    <div style={{ padding: '16px', background: '#f5f5f5' }}>
                        {/* Back Button */}
                        <div style={{ marginBottom: '16px' }}>
                            <Button 
                                type="text"
                                icon={<span style={{ marginRight: '8px' }}>←</span>}
                                onClick={handleCloseViewModal}
                                style={{ 
                                    padding: '4px 0',
                                    fontSize: '14px',
                                    color: '#666',
                                    display: 'flex',
                                    alignItems: 'center'
                                }}
                            >
                                Back to Reporting
                            </Button>
                        </div>
                        {/* Sample Header Card */}
                        <Card 
                            style={{ 
                                marginBottom: '16px',
                                boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)',
                                borderRadius: '8px'
                            }}
                            bodyStyle={{ padding: '24px' }}
                        >
                            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '20px' }}>
                                <div>
                                    <h2 style={{ margin: 0, fontSize: '24px', fontWeight: 600, color: '#1a1a1a' }}>
                                        {selectedSampleData.product || 'Sample'}
                                    </h2>
                                    <div style={{ display: 'flex', gap: '24px', marginTop: '8px', fontSize: '14px', color: '#666' }}>
                                        <span>
                                            <strong>#</strong> {selectedSampleData.sampleId_Display || 'N/A'}
                                        </span>
                                        <span>
                                            <strong>📋</strong> {selectedSampleData.manifestNumber || 'N/A'}
                                        </span>
                                        <span>
                                            <strong>🏢</strong> {selectedSampleData.client || 'N/A'}
                                        </span>
                                    </div>
                                </div>
                                <div style={{ display: 'flex', gap: '12px' }}>
                                    <Button 
                                        type="primary" 
                                        icon={<EyeOutlined />}
                                        style={{ backgroundColor: '#52c41a', borderColor: '#52c41a' }}
                                        onClick={() => selectedSampleId && handleOpenReportModal(selectedSampleId)}
                                    >
                                        Preview
                                    </Button>
                                    <Button 
                                        type="default" 
                                        icon={<FileTextOutlined />}
                                        onClick={() => selectedSampleId && handleOpenReportModal(selectedSampleId, true)}
                                    >
                                        Download CoA/CSV
                                    </Button>
                                </div>
                            </div>
                            
                            <Row gutter={[32, 16]}>
                                <Col span={6}>
                                    <div>
                                        <div style={{ fontWeight: 500, fontSize: '12px', color: '#666', textTransform: 'uppercase', marginBottom: '4px' }}>
                                            PRODUCT TYPE
                                        </div>
                                        <div style={{ fontSize: '14px', color: '#1a1a1a' }}>
                                            {selectedSampleData.product || 'N/A'}
                                        </div>
                                    </div>
                                </Col>
                                <Col span={6}>
                                    <div>
                                        <div style={{ fontWeight: 500, fontSize: '12px', color: '#666', textTransform: 'uppercase', marginBottom: '4px' }}>
                                            TEST CATEGORY
                                        </div>
                                        <div style={{ fontSize: '14px', color: '#1a1a1a' }}>
                                            {selectedSampleData.testCategory || 'N/A'}
                                        </div>
                                    </div>
                                </Col>
                                <Col span={6}>
                                    <div>
                                        <div style={{ fontWeight: 500, fontSize: '12px', color: '#666', textTransform: 'uppercase', marginBottom: '4px' }}>
                                            SAMPLE WEIGHT
                                        </div>
                                        <div style={{ fontSize: '14px', color: '#1a1a1a' }}>
                                            {selectedSampleData.grossWeight ? 
                                                `${selectedSampleData.grossWeight}${selectedSampleData.grossWeightUnit || 'g'}` : 
                                                'N/A'}
                                        </div>
                                    </div>
                                </Col>
                                <Col span={6}>
                                    <div>
                                        <div style={{ fontWeight: 500, fontSize: '12px', color: '#666', textTransform: 'uppercase', marginBottom: '4px' }}>
                                            DUE DATE
                                        </div>
                                        <div style={{ fontSize: '14px', color: '#1a1a1a' }}>
                                            {selectedSampleData.dueDateFormatted && selectedSampleData.dueTimeFormatted 
                                                ? `${selectedSampleData.dueDateFormatted} ${selectedSampleData.dueTimeFormatted}` 
                                                : 'N/A'}
                                        </div>
                                    </div>
                                </Col>
                            </Row>
                        </Card>

                        {selectedSampleData.assays && selectedSampleData.assays.length > 0 ? (
                            <Card 
                                style={{ 
                                    boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)',
                                    borderRadius: '8px'
                                }}
                            >
                                <Tabs 
                                    defaultActiveKey={selectedSampleData.assays[0]?.code || 'first'}
                                    type="card"
                                    size="large"
                                    style={{ 
                                        height: '700px',
                                        overflow: 'hidden'
                                    }}
                                >
                                    {selectedSampleData.assays.map((assay, index) => (
                                        <Tabs.TabPane
                                            key={assay.code || `assay-${index}`}
                                            tab={
                                                <div style={{ 
                                                    display: 'flex', 
                                                    alignItems: 'center', 
                                                    gap: '8px',
                                                    padding: '4px 8px'
                                                }}>
                                                    {getAssayIcon(assay.assayType)}
                                                    <span>{assay.name}</span>
                                                    <Badge 
                                                        status={getAssayStatus(assay)}
                                                        style={{ marginLeft: '4px' }}
                                                    />
                                                </div>
                                            }
                                        >
                                            <div style={{
                                                height: '640px',
                                                overflowY: 'auto',
                                                padding: '8px'
                                            }}>
                                                {/* Assay Header Card */}
                                                <Card 
                                                    style={{ 
                                                        marginBottom: '16px',
                                                        borderRadius: '6px',
                                                        boxShadow: '0 2px 8px rgba(0, 0, 0, 0.06)'
                                                    }}
                                                    bodyStyle={{ padding: '16px' }}
                                                >
                                                    <div>
                                                        <h3 style={{ margin: 0, color: '#1890ff' }}>
                                                            {getAssayIcon(assay.assayType)} {assay.name}
                                                        </h3>
                                                        <p style={{ margin: '4px 0 0 0', color: '#666' }}>
                                                            {assay.assayType === AssayTypes.Cannabinoid ? 'Cannabinoid profile analysis' :
                                                             assay.assayType === AssayTypes.Microbial ? 'Microbial contamination testing' :
                                                             assay.assayType === AssayTypes.HeavyMetals ? 'Heavy metals contamination analysis' :
                                                             assay.assayType === AssayTypes.Pesticides ? 'Pesticide residue testing' :
                                                             'Laboratory analysis'}
                                                        </p>
                                                    </div>
                                                </Card>

                                                {/* Assay Content Card */}
                                                <Card 
                                                    style={{ 
                                                        borderRadius: '6px',
                                                        boxShadow: '0 2px 8px rgba(0, 0, 0, 0.06)'
                                                    }}
                                                    bodyStyle={{ padding: '16px' }}
                                                >
                                                    {renderAssayContent(assay, selectedSampleId)}
                                                </Card>
                                            </div>
                                        </Tabs.TabPane>
                                    ))}
                                </Tabs>
                            </Card>
                        ) : (
                            <Card 
                                style={{ 
                                    boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)',
                                    borderRadius: '8px'
                                }}
                            >
                                <div style={{ 
                                    textAlign: 'center', 
                                    padding: '60px',
                                    color: '#666'
                                }}>
                                    <ExperimentOutlined style={{ fontSize: '48px', opacity: 0.5 }} />
                                    <h3 style={{ color: '#999', marginTop: '16px' }}>
                                        No test assays available
                                    </h3>
                                    <p>This sample has no associated test assays.</p>
                                </div>
                            </Card>
                        )}
                    </div>
                ) : (
                    <div style={{ 
                        padding: '60px', 
                        textAlign: 'center',
                        color: '#666'
                    }}>
                        <Spin size="large" />
                        <p style={{ marginTop: '16px' }}>Loading sample details...</p>
                    </div>
                )}
            </Modal>

            {/* Report Preview Modal */}
            {reportSampleId && currentLab && (
                <GenerateReportsPreviewModal
                    visible={reportModalVisible}
                    onClose={handleCloseReportModal}
                    sampleId={reportSampleId}
                    labId={currentLab.labId}
                    triggerDownload={triggerDownload}
                />
            )}
        </div>
    );
};

export default SampleReporting;