import React, { useState, useEffect } from 'react';

import { message, Card } from 'antd';

import { MetrcManifestListRs, PagedResult } from './types';
import metrcReceivingService from './metrcReceivingService';
import ManifestTable from './components/ManifestTable';

interface ActiveManifeststTabProps {
  refreshTrigger?: number;
}

const ActiveManifeststTab: React.FC<ActiveManifeststTabProps> = ({ refreshTrigger }) => {
  const [data, setData] = useState<PagedResult<MetrcManifestListRs>>({
    items: [],
    totalCount: 0,
    page: 1,
    pageSize: 20,
    totalPages: 0,
    hasNextPage: false,
    hasPreviousPage: false,
  });
  const [loading, setLoading] = useState(false);
  const [editableManifestNumbers, setEditableManifestNumbers] = useState<Set<number>>(new Set());

  // Fetch data
  const fetchData = async (page: number = 1, pageSize: number = 20) => {
    try {
      setLoading(true);
      const result = await metrcReceivingService.fetchActiveManifests({
        page,
        pageSize,
      });
      setData(result);
    } catch (error: any) {
      console.error('Error fetching active manifests:', error);
      message.error(error.userMessage || 'Failed to fetch active manifests');
    } finally {
      setLoading(false);
    }
  };

  // Initial data fetch
  useEffect(() => {
    fetchData();
  }, []);

  // Listen for refresh trigger from parent component
  useEffect(() => {
    if (refreshTrigger && refreshTrigger > 0) {
      fetchData();
    }
  }, [refreshTrigger]);

  // Handle page change
  const handlePageChange = (page: number, pageSize?: number) => {
    fetchData(page, pageSize || data.pageSize);
  };

  // Handle view details - enable editing for this manifest
  const handleViewDetails = (manifest: MetrcManifestListRs) => {
    // Enable editing for this manifest number
    setEditableManifestNumbers(prev => new Set(prev.add(manifest.id)));
  };

  // Handle manifest data saved
  const handleManifestSaved = () => {
    // Refetch data to get all updated fields
    fetchData(data.page, data.pageSize);
  };

  // Handle closing manifest details (when row is collapsed)
  const handleCloseManifestDetails = (manifestId: number, updatedManifestNumber?: string) => {
    // Disable editing when closing
    setEditableManifestNumbers(prev => {
      const updated = new Set(prev);
      updated.delete(manifestId);
      return updated;
    });

    // If an updated manifest number was provided (successful save), update immediately
    if (updatedManifestNumber) {
      setData(prev => ({
        ...prev,
        items: prev.items.map(item =>
          item.id === manifestId
            ? { ...item, manifestNumber: updatedManifestNumber }
            : item
        )
      }));
    }
  };

  return (
    <Card title="Active Manifests (Last 30 Days)" size="small">
      <ManifestTable
        data={data}
        loading={loading}
        onPageChange={handlePageChange}
        showActions={true}
        showDetailsButton={true}
        fetchSamplesFunction={metrcReceivingService.fetchActiveManifestSamples}
        isActiveManifest={true}
        editableManifestNumbers={editableManifestNumbers}
        onCloseManifestDetails={handleCloseManifestDetails}
        onManifestSaved={handleManifestSaved}
      />
    </Card>
  );
};

export default ActiveManifeststTab;