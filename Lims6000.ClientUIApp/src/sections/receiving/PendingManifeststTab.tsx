import React, { useState, useEffect, useMemo } from 'react';

import { message, Card, Input, Row, Col, DatePicker, Space } from 'antd';
import { SearchOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';

import { MetrcManifestListRs, PagedResult } from './types';
import metrcReceivingService from './metrcReceivingService';
import ManifestTable from './components/ManifestTable';

const { Search } = Input;
const { RangePicker } = DatePicker;

interface PendingManifeststTabProps {
  refreshTrigger?: number;
  onManifestReceived?: () => void;
}

const PendingManifeststTab: React.FC<PendingManifeststTabProps> = ({ refreshTrigger, onManifestReceived }) => {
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

  // Search and filter states
  const [searchText, setSearchText] = useState('');
  const [dateRange, setDateRange] = useState<[dayjs.Dayjs | null, dayjs.Dayjs | null] | null>(null);

  // Fetch data
  const fetchData = async (page: number = 1, pageSize: number = 20) => {
    try {
      setLoading(true);
      const result = await metrcReceivingService.fetchPendingManifests({
        page,
        pageSize,
      });
      setData(result);
    } catch (error: any) {
      console.error('Error fetching pending manifests:', error);
      message.error(error.userMessage || 'Failed to fetch pending manifests');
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

  // Handle view details
  const handleViewDetails = (manifest: MetrcManifestListRs) => {
    // TODO: Navigate to details page or open modal
    message.info(`Details for manifest ${manifest.manifestNumber} - Coming soon`);
  };

  // Handle receive manifest - enable editing for this manifest
  const handleReceiveManifest = async (manifest: MetrcManifestListRs) => {
    // Enable editing for this manifest number
    setEditableManifestNumbers(prev => new Set(prev.add(manifest.id)));
  };

  // Filter the data based on search and filters
  const filteredData = useMemo(() => {
    let filtered = [...data.items];

    // Apply search filter
    if (searchText) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(item =>
        item.manifestNumber?.toLowerCase().includes(searchLower) ||
        item.clientName?.toLowerCase().includes(searchLower) ||
        item.licenseNumber?.toLowerCase().includes(searchLower)
      );
    }

    // Apply date range filter
    if (dateRange && dateRange[0] && dateRange[1]) {
      filtered = filtered.filter(item => {
        if (!item.createdDateTime) return false;
        const itemDate = dayjs(item.createdDateTime);
        return itemDate.isAfter(dateRange[0].startOf('day')) && itemDate.isBefore(dateRange[1].endOf('day'));
      });
    }

    return {
      ...data,
      items: filtered,
      totalCount: filtered.length
    };
  }, [data, searchText, dateRange]);

  // Handle closing manifest details (when row is collapsed)
  const handleCloseManifestDetails = (manifestId: number, updatedManifestNumber?: string) => {
    // Disable editing when closing
    setEditableManifestNumbers(prev => {
      const updated = new Set(prev);
      updated.delete(manifestId);
      return updated;
    });

    // If an updated manifest number was provided (successful save), refresh both tabs
    // This removes the manifest from pending list and adds it to active list
    if (updatedManifestNumber) {
      fetchData();
      // Notify parent to refresh active tab
      if (onManifestReceived) {
        onManifestReceived();
      }
    }
  };

  return (
    <Card
      title="Pending METRC Manifests"
      size="small"
      extra={
        <Space size="small">
          <span style={{ color: '#888', fontSize: '14px' }}>
            {filteredData.totalCount} manifest{filteredData.totalCount !== 1 ? 's' : ''}
          </span>
        </Space>
      }
    >
      <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
        <Col xs={24} sm={12} md={8}>
          <Search
            placeholder="Search manifests, clients, or licenses..."
            allowClear
            enterButton={<SearchOutlined />}
            value={searchText}
            onChange={(e) => setSearchText(e.target.value)}
            onSearch={setSearchText}
          />
        </Col>
        <Col xs={24} sm={12} md={8}>
          <RangePicker
            style={{ width: '100%' }}
            placeholder={['Start Date', 'End Date']}
            value={dateRange}
            onChange={(dates) => setDateRange(dates)}
            format="MM/DD/YYYY"
          />
        </Col>
      </Row>

      <ManifestTable
        data={filteredData}
        loading={loading}
        onPageChange={handlePageChange}
        showActions={true}
        showReceiveButton={true}
        onReceiveManifest={handleReceiveManifest}
        fetchSamplesFunction={metrcReceivingService.fetchManifestSamples}
        editableManifestNumbers={editableManifestNumbers}
        onCloseManifestDetails={handleCloseManifestDetails}
      />
    </Card>
  );
};

export default PendingManifeststTab;