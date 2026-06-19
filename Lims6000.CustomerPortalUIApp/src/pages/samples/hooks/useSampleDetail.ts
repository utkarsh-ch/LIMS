import { useState, useCallback, useMemo } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useQuery, useMutation } from '@tanstack/react-query';
import agent from '../../../api/agent';
import type { ServiceResponse } from '../../../types/api.types';
import { addToast } from '@heroui/react';

// Sample detail response interface
export interface SampleData {
  id: number;
  sampleNumber: string;
  name: string;
  strain: string;
  sampleType?: string;
  clientName: string;
  status: string;
  tests: string[];
  lastUpdated?: string | null;
  compliance?: string;
  metrcSample?: string;
  metrcStatus?: string;
  manifestId?: string;
  orderNumber?: string;
  orderStatus?: string;
  orderDate?: string | null;
  totalSamples?: number;
  category?: string;
  type?: string;
  dateCreated?: string | null;
  dateReceived?: string | null;
  dateCompleted?: string | null;
  dateReported?: string | null;
  licenseNumber?: string;
  labId?: string;
  coaNumber?: string;
  analyst?: string;
  qcReview?: string;
  addressLine1?: string;
  city?: string;
  state?: string;
  zip?: string;
  phone?: string;
  email?: string;
}

// Log entry interface for sample logs
interface SampleLogEntry {
  id: number;
  message: string;
  createdBy: string;
  createdAt: string;
}

// Hook for managing sample detail page logic
export const useSampleDetail = () => {
  const { sampleId } = useParams<{ sampleId: string }>();
  const navigate = useNavigate();

  // Modal states
  const [isImageOpen, setIsImageOpen] = useState(false);
  const [isQrOpen, setIsQrOpen] = useState(false);
  const [selectedQrSize, setSelectedQrSize] = useState<string>('1x1');
  const [selectedLabelSize, setSelectedLabelSize] = useState<string>('small');

  // Log entry state
  const [logSearchTerm, setLogSearchTerm] = useState('');
  const [newLogEntry, setNewLogEntry] = useState('');

  // Fetch sample detail
  const fetchSampleDetail = useCallback(async (id: string) => {
    const res = await agent.get<ServiceResponse<SampleData>>(`/api/client-portal/samples/${id}`);
    if (!res.success) {
      throw new Error(res.message || 'Failed to fetch sample details');
    }
    return res.data;
  }, []);

  // Fetch sample logs (placeholder - needs backend implementation)
  const fetchSampleLogs = useCallback(async (_id: string) => {
    // TODO: Implement when backend endpoint is ready
    // const res = await agent.get<ServiceResponse<SampleLogEntry[]>>(`/api/client-portal/samples/${_id}/logs`);
    // return res.data;
    return [] as SampleLogEntry[];
  }, []);

  // Query for sample detail
  const {
    data: sampleData,
    isLoading: isSampleLoading,
    isError: isSampleError,
    error: sampleError,
    refetch: refetchSample
  } = useQuery({
    queryKey: ['sample-detail', sampleId],
    queryFn: () => fetchSampleDetail(sampleId!),
    enabled: !!sampleId,
    staleTime: 5 * 60 * 1000, // Consider data stale after 5 minutes
    gcTime: 10 * 60 * 1000, // Keep in cache for 10 minutes (formerly cacheTime)
  });

  // Query for sample logs
  const {
    data: sampleLogs,
    isLoading: isLogsLoading,
    refetch: refetchLogs
  } = useQuery({
    queryKey: ['sample-logs', sampleId],
    queryFn: () => fetchSampleLogs(sampleId!),
    enabled: !!sampleId,
    staleTime: 2 * 60 * 1000, // Logs refresh more frequently
  });

  // Mutation for adding log entry
  const addLogMutation = useMutation({
    mutationFn: async (logMessage: string) => {
      // TODO: Implement when backend endpoint is ready
      // const res = await agent.post<ServiceResponse<SampleLogEntry>>(
      //   `/api/client-portal/samples/${sampleId}/logs`,
      //   { message: logMessage }
      // );
      // return res.data;
      
      // Placeholder for now
      return {
        id: Date.now(),
        message: logMessage,
        createdBy: 'Current User',
        createdAt: new Date().toISOString()
      } as SampleLogEntry;
    },
    onSuccess: () => {
      addToast({
        title: 'Success',
        description: 'Log entry added successfully',
        color: 'success',
      });
      setNewLogEntry('');
      refetchLogs();
    },
    onError: () => {
      addToast({
        title: 'Error',
        description: 'Failed to add log entry',
        color: 'danger',
      });
    }
  });

  // Handlers
  const handleRefresh = useCallback(() => {
    refetchSample();
    refetchLogs();
    addToast({
      title: 'Refreshing',
      description: 'Sample data refreshed',
      color: 'primary',
    });
  }, [refetchSample, refetchLogs]);

  const handleExport = useCallback(() => {
    if (!sampleData) return;
    
    // TODO: Implement proper export functionality
    // For now, just show a toast
    addToast({
      title: 'Export',
      description: 'Export functionality coming soon',
      color: 'warning',
    });
  }, [sampleData]);

  const handleAddLog = useCallback(() => {
    if (!newLogEntry.trim()) {
      addToast({
        title: 'Validation',
        description: 'Please enter a log message',
        color: 'warning',
      });
      return;
    }
    addLogMutation.mutate(newLogEntry);
  }, [newLogEntry, addLogMutation]);

  const handleQrCodeSelect = useCallback((size: string) => {
    setSelectedQrSize(size);
    setIsQrOpen(true);
  }, []);

  const handleLabelSelect = useCallback((size: string) => {
    setSelectedLabelSize(size);
    // TODO: Implement label printing functionality
    addToast({
      title: 'Label Printing',
      description: `Printing ${size} label...`,
      color: 'primary',
    });
  }, []);

  const handleNavigateToOrder = useCallback(() => {
    if (sampleData?.manifestId) {
      navigate(`/manifests/${sampleData.manifestId}`);
    } else {
      navigate('/manifests');
    }
  }, [navigate, sampleData]);

  const handleDownloadLogs = useCallback(() => {
    // TODO: Implement log download functionality
    addToast({
      title: 'Download',
      description: 'Download functionality coming soon',
      color: 'warning',
    });
  }, []);

  // Computed values
  const filteredLogs = useMemo(() => {
    if (!sampleLogs || !logSearchTerm) return sampleLogs || [];
    
    return sampleLogs.filter(log =>
      log.message.toLowerCase().includes(logSearchTerm.toLowerCase()) ||
      log.createdBy.toLowerCase().includes(logSearchTerm.toLowerCase())
    );
  }, [sampleLogs, logSearchTerm]);

  const statusColor = useMemo(() => {
    if (!sampleData?.status) return 'default';
    
    const status = sampleData.status.toLowerCase();
    if (status.includes('pass')) return 'success';
    if (status.includes('fail')) return 'danger';
    if (status.includes('complete')) return 'primary';
    if (status.includes('progress')) return 'warning';
    return 'default';
  }, [sampleData?.status]);

  const timelineStatus = useMemo((): { placed: 'completed' | 'current' | 'pending'; testing: 'completed' | 'current' | 'pending'; reported: 'completed' | 'current' | 'pending' } => {
    if (!sampleData?.status) {
      return {
        placed: 'pending',
        testing: 'pending',
        reported: 'pending'
      };
    }

    const status = sampleData.status.toLowerCase();
    
    return {
      placed: 'completed',
      testing: status.includes('progress') ? 'current' : 
               (status.includes('complete') || status.includes('report')) ? 'completed' : 'pending',
      reported: (status.includes('report') || status.includes('complete')) ? 'completed' : 'pending'
    };
  }, [sampleData?.status]);

  // Format helpers
  const formatDate = useCallback((value?: string | null) => {
    if (!value) return '-';
    try {
      const d = new Date(value);
      return isNaN(d.getTime()) ? value : d.toLocaleDateString();
    } catch {
      return value;
    }
  }, []);

  const formatTime = useCallback((value?: string | null) => {
    if (!value) return '-';
    try {
      const d = new Date(value);
      return isNaN(d.getTime()) ? value : d.toLocaleTimeString([], { 
        hour: '2-digit', 
        minute: '2-digit' 
      });
    } catch {
      return value;
    }
  }, []);

  return {
    // Data
    sampleData,
    sampleLogs: filteredLogs,
    sampleId,
    
    // Loading states
    isSampleLoading,
    isSampleError,
    sampleError,
    isLogsLoading,
    isAddingLog: addLogMutation.isPending,
    
    // Modal states
    isImageOpen,
    setIsImageOpen,
    isQrOpen,
    setIsQrOpen,
    selectedQrSize,
    selectedLabelSize,
    
    // Form states
    logSearchTerm,
    setLogSearchTerm,
    newLogEntry,
    setNewLogEntry,
    
    // Computed values
    statusColor,
    timelineStatus,
    
    // Handlers
    handleRefresh,
    handleExport,
    handleAddLog,
    handleQrCodeSelect,
    handleLabelSelect,
    handleNavigateToOrder,
    handleDownloadLogs,
    
    // Utilities
    formatDate,
    formatTime,
    navigate,
  };
};