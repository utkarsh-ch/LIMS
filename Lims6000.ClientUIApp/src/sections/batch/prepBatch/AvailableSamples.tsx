import React, { useState, useMemo } from 'react';
import { Card, Checkbox, Tag, Space, Typography, Empty, Spin, Input, theme } from 'antd';
import { ExperimentOutlined, ClockCircleOutlined, SearchOutlined } from '@ant-design/icons';
import { AvailableSample } from './types';

const { Text, Title } = Typography;
const { useToken } = theme;

interface AvailableSamplesProps {
  samples: AvailableSample[];
  selectedSamples: number[];
  onSelectionChange: (sampleIds: number[]) => void;
  loading: boolean;
  assayType?: string;
}

export const AvailableSamples: React.FC<AvailableSamplesProps> = ({
  samples,
  selectedSamples,
  onSelectionChange,
  loading,
  assayType
}) => {
  const { token } = useToken();
  const [searchText, setSearchText] = useState('');

  // Filter samples based on search text
  const filteredSamples = useMemo(() => {
    if (!searchText.trim()) return samples;
    
    const searchLower = searchText.toLowerCase();
    return samples.filter(sample => 
      sample.sampleName.toLowerCase().includes(searchLower) ||
      sample.clientName.toLowerCase().includes(searchLower) ||
      sample.orderNumber.toLowerCase().includes(searchLower) ||
      sample.labSampleNr?.toLowerCase().includes(searchLower) ||
      sample.metrcPackageNr?.toLowerCase().includes(searchLower) ||
      sample.itemCategory?.toLowerCase().includes(searchLower) ||
      sample.itemType?.toLowerCase().includes(searchLower)
    );
  }, [samples, searchText]);

  const handleSampleToggle = (sampleId: number, checked: boolean) => {
    if (checked) {
      onSelectionChange([...selectedSamples, sampleId]);
    } else {
      onSelectionChange(selectedSamples.filter(id => id !== sampleId));
    }
  };

  const handleSelectAll = (checked: boolean) => {
    if (checked) {
      // Add all filtered samples to selection (keeping existing selections from other samples)
      const filteredSampleIds = filteredSamples.map(s => s.sampleId);
      const newSelection = [...new Set([...selectedSamples, ...filteredSampleIds])];
      onSelectionChange(newSelection);
    } else {
      // Remove all filtered samples from selection
      const filteredSampleIds = new Set(filteredSamples.map(s => s.sampleId));
      onSelectionChange(selectedSamples.filter(id => !filteredSampleIds.has(id)));
    }
  };

  const selectedFilteredSamples = filteredSamples.filter(s => selectedSamples.includes(s.sampleId));
  const isAllSelected = filteredSamples.length > 0 && selectedFilteredSamples.length === filteredSamples.length;
  const isIndeterminate = selectedFilteredSamples.length > 0 && selectedFilteredSamples.length < filteredSamples.length;

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString();
  };

  const formatWeight = (weight: number) => {
    return `${weight}g`;
  };

  return (
    <Card
      title={
        <Space>
          <ExperimentOutlined />
          <span>Available Samples</span>
        </Space>
      }
      extra={
        samples.length > 0 && (
          <Checkbox
            indeterminate={isIndeterminate}
            checked={isAllSelected}
            onChange={(e) => handleSelectAll(e.target.checked)}
          >
            Select All ({selectedFilteredSamples.length}/{filteredSamples.length})
          </Checkbox>
        )
      }
      bodyStyle={{ padding: 0 }}
    >
      {/* Search Bar */}
      <div style={{ padding: '12px 16px', borderBottom: `1px solid ${token.colorBorderSecondary}` }}>
        <Input
          placeholder="Search samples by name, client, order number, lab ID, package number..."
          prefix={<SearchOutlined />}
          value={searchText}
          onChange={(e) => setSearchText(e.target.value)}
          allowClear
          style={{ width: '100%' }}
        />
      </div>

      <div style={{ padding: '8px 16px', backgroundColor: token.colorBgLayout, borderBottom: `1px solid ${token.colorBorderSecondary}` }}>
        <Text type="secondary">
          {searchText ? (
            `Showing ${filteredSamples.length} of ${samples.length} samples`
          ) : (
            `Samples awaiting preparation • Use Ctrl+Click or Shift+Click for multi-select`
          )}
        </Text>
      </div>

      <div style={{ maxHeight: '600px', overflowY: 'auto' }}>
        <Spin spinning={loading}>
          {filteredSamples.length === 0 ? (
            <Empty
              description={
                loading ? 'Loading samples...' : 
                searchText ? `No samples found matching "${searchText}"` :
                `No samples available for ${assayType || 'this assay'}`
              }
              style={{ padding: '40px' }}
            />
          ) : (
            filteredSamples.map((sample) => (
              <div
                key={sample.sampleId}
                style={{
                  padding: '12px 16px',
                  borderBottom: `1px solid ${token.colorBorderSecondary}`,
                  backgroundColor: selectedSamples.includes(sample.sampleId) ? token.colorPrimaryBg : token.colorBgContainer,
                  cursor: 'pointer',
                  transition: 'background-color 0.2s'
                }}
                onClick={() => 
                  handleSampleToggle(sample.sampleId, !selectedSamples.includes(sample.sampleId))
                }
              >
                <div style={{ display: 'flex', alignItems: 'flex-start', gap: '12px' }}>
                  <Checkbox
                    checked={selectedSamples.includes(sample.sampleId)}
                    onChange={(e) => {
                      e.stopPropagation();
                      handleSampleToggle(sample.sampleId, e.target.checked);
                    }}
                  />
                  
                  <div style={{ flex: 1 }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                      <div>
                        <Title level={5} style={{ margin: 0, fontSize: '14px', fontWeight: 600 }}>
                          {sample.sampleName}
                        </Title>
                        <Text type="secondary" style={{ fontSize: '12px' }}>
                          {sample.clientName} • Order: {sample.orderNumber}
                        </Text>
                      </div>
                      
                      <div style={{ textAlign: 'right' }}>
                        {sample.isRush && (
                          <Tag color="red" style={{ margin: 0, marginBottom: '4px' }}>
                            RUSH
                          </Tag>
                        )}
                      </div>
                    </div>

                    <div style={{ marginTop: '8px' }}>
                      <Space size="small" wrap>
                        <Text style={{ fontSize: '12px' }}>
                          <strong>Received:</strong> {formatDate(sample.receivedDate)}
                        </Text>
                        <Text style={{ fontSize: '12px' }}>
                          <strong>Due:</strong> {formatDate(sample.dueDate)}
                        </Text>
                        <Text style={{ fontSize: '12px' }}>
                          <strong>Weight:</strong> {formatWeight(sample.sampleWeight)}
                        </Text>
                      </Space>
                    </div>

                    <div style={{ marginTop: '8px' }}>
                      <Space size={4} wrap>
                        {sample.testTypes.map((testType) => (
                          <Tag key={testType} color="blue">
                            {testType}
                          </Tag>
                        ))}
                      </Space>
                    </div>

                    {sample.metrcPackageNr && (
                      <div style={{ marginTop: '4px' }}>
                        <Text style={{ fontSize: '11px', color: token.colorTextSecondary }}>
                          Package: {sample.metrcPackageNr}
                        </Text>
                      </div>
                    )}
                  </div>
                </div>
              </div>
            ))
          )}
        </Spin>
      </div>

      {samples.length > 0 && (
        <div style={{
          padding: '8px 16px',
          backgroundColor: token.colorBgLayout,
          borderTop: `1px solid ${token.colorBorderSecondary}`,
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center'
        }}>
          <Text type="secondary" style={{ fontSize: '12px' }}>
            {samples.length} sample{samples.length !== 1 ? 's' : ''} available
          </Text>
          <Text type="secondary" style={{ fontSize: '12px' }}>
            {selectedSamples.length} selected
          </Text>
        </div>
      )}
    </Card>
  );
};