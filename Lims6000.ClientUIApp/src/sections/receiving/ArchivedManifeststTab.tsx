import React, { useState, useEffect } from 'react';

import { message, Card } from 'antd';

import { MetrcManifestListRs, PagedResult } from './types';
import metrcReceivingService from './metrcReceivingService';
import ManifestTable from './components/ManifestTable';

const ArchivedManifeststTab: React.FC = () => {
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

  // Fetch data
  const fetchData = async (page: number = 1, pageSize: number = 20) => {
    try {
      setLoading(true);
      const result = await metrcReceivingService.fetchArchivedManifests({
        page,
        pageSize,
      });
      setData(result);
    } catch (error: any) {
      console.error('Error fetching archived manifests:', error);
      message.error(error.userMessage || 'Failed to fetch archived manifests');
    } finally {
      setLoading(false);
    }
  };

  // Initial data fetch
  useEffect(() => {
    fetchData();
  }, []);

  // Handle page change
  const handlePageChange = (page: number, pageSize?: number) => {
    fetchData(page, pageSize || data.pageSize);
  };

  // Handle view details - no need to enable editing for archived manifests
  const handleViewDetails = (manifest: MetrcManifestListRs) => {
    console.log('View details for archived manifest:', manifest.manifestNumber);
    // For archived manifests, we just show the details without enabling editing
  };

  return (
    <Card title="Archived Manifests (Older than 30 Days)" size="small">
      <ManifestTable
        data={data}
        loading={loading}
        onPageChange={handlePageChange}
        showActions={true}
        showDetailsButton={true}
        onViewDetails={handleViewDetails}
        fetchSamplesFunction={metrcReceivingService.fetchActiveManifestSamples}
        isActiveManifest={false}
        readOnly={true}
      />
    </Card>
  );
};

export default ArchivedManifeststTab;