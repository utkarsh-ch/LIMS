import React, { useState } from 'react';

import { Table, Tag, Space, Button, Tooltip, message, Input, Skeleton, Badge, Empty } from 'antd';
import { EyeOutlined, DownloadOutlined, CloseOutlined, CheckCircleOutlined, ClockCircleOutlined, ExclamationCircleOutlined } from '@ant-design/icons';

import { MetrcManifestListRs, PagedResult, ManifestSamplesRs, ManifestSampleRs } from '../types';
import metrcReceivingService from '../metrcReceivingService';
import SamplesTable from './SamplesTable';
import { useLabContext } from '../../admin/auth/useLabContext';
import styles from './ManifestTable.module.css';

interface ManifestTableProps {
  data: PagedResult<MetrcManifestListRs>;
  loading: boolean;
  onPageChange: (page: number, pageSize?: number) => void;
  showActions?: boolean;
  showReceiveButton?: boolean; // Add prop to control when to show receive button
  showDetailsButton?: boolean; // Add prop to control when to show details button (for active manifests)
  onViewDetails?: (manifest: MetrcManifestListRs) => void;
  onReceiveManifest?: (manifest: MetrcManifestListRs) => void;
  fetchSamplesFunction?: (manifestId: number) => Promise<ManifestSamplesRs>; // Function to fetch samples
  isActiveManifest?: boolean; // Add prop to indicate if this is for active manifests
  editableManifestNumbers?: Set<number>; // Add prop to control which manifest numbers are editable
  onCloseManifestDetails?: (manifestId: number, updatedManifestNumber?: string) => void; // Callback when manifest details are closed
  onGetEditedManifestNumber?: (manifestId: number) => string | undefined; // Get edited manifest number
  readOnly?: boolean; // Add prop to make samples table read-only (for archived manifests)
  onManifestSaved?: () => void; // Callback when manifest data is saved successfully
}

const ManifestTable: React.FC<ManifestTableProps> = ({
  data,
  loading,
  onPageChange,
  showActions = true,
  showReceiveButton = false,
  showDetailsButton = false,
  onViewDetails,
  onReceiveManifest,
  fetchSamplesFunction,
  isActiveManifest = false,
  editableManifestNumbers = new Set(),
  onCloseManifestDetails,
  onManifestSaved,
  onGetEditedManifestNumber,
  readOnly = false,
}) => {
  // State to track which rows are expanded
  const [expandedRows, setExpandedRows] = useState<Set<number>>(new Set());
  
  // State for samples data
  const [samplesData, setSamplesData] = useState<Record<number, ManifestSamplesRs>>({});
  const [samplesLoading, setSamplesLoading] = useState<Set<number>>(new Set());

  // State for editable manifest numbers and validation
  const [editingManifestNumbers, setEditingManifestNumbers] = useState<Record<number, string>>({});
  const [manifestNumberErrors, setManifestNumberErrors] = useState<Record<number, string>>({});
  const [validatingManifestNumbers, setValidatingManifestNumbers] = useState<Set<number>>(new Set());
  
  // Get current lab context for validation
  const { currentLab } = useLabContext();

  // Get the current edited manifest number for a given manifest ID
  const getEditedManifestNumber = (manifestId: number): string | undefined => {
    const editedValue = editingManifestNumbers[manifestId];
    if (editedValue !== undefined) {
      return editedValue;
    }
    
    // If no edited value, return the original value from data
    const originalManifest = data.items.find(item => item.id === manifestId);
    return originalManifest?.manifestNumber;
  };

  // Clear editing state for a specific manifest
  const clearEditingState = (manifestId: number) => {
    setEditingManifestNumbers(prev => {
      const updated = { ...prev };
      delete updated[manifestId];
      return updated;
    });
  };

  // Toggle row expansion and fetch samples data
  const toggleRowExpansion = async (manifestId: number) => {
    const newExpandedRows = new Set(expandedRows);
    
    if (newExpandedRows.has(manifestId)) {
      // Collapsing row - clear any edited manifest number
      clearEditingState(manifestId);
      
      newExpandedRows.delete(manifestId);
      setExpandedRows(newExpandedRows);
      
      // Notify parent component that manifest details are being closed
      if (onCloseManifestDetails) {
        onCloseManifestDetails(manifestId);
      }
    } else {
      // Expanding row - expand immediately and then fetch data
      newExpandedRows.add(manifestId);
      setExpandedRows(newExpandedRows); // Expand immediately
      
      if (!samplesData[manifestId] && fetchSamplesFunction) {
        setSamplesLoading(prev => new Set(prev.add(manifestId)));
        
        try {
          const samples = await fetchSamplesFunction(manifestId);
          setSamplesData(prev => ({ ...prev, [manifestId]: samples }));
        } catch (error: any) {
          console.error('Error fetching samples:', error);
          message.error(`Failed to load samples: ${error.message}`);
          // Collapse on error
          const errorExpandedRows = new Set(expandedRows);
          errorExpandedRows.delete(manifestId);
          setExpandedRows(errorExpandedRows);
        } finally {
          setSamplesLoading(prev => {
            const updated = new Set(prev);
            updated.delete(manifestId);
            return updated;
          });
        }
      }
    }
  };

  // Check if a row is expanded
  const isRowExpanded = (manifestId: number) => expandedRows.has(manifestId);

  // Handle saving samples (this is called after successful API save)
  const handleSaveSamples = async (manifestId: number, samples: ManifestSampleRs[]) => {
    // Get the edited manifest number before clearing the editing state
    const editedManifestNumber = editingManifestNumbers[manifestId];

    // Clear the edited manifest number since save was successful
    clearEditingState(manifestId);

    // Notify parent that manifest was saved (to refresh parent grid)
    if (onManifestSaved) {
      onManifestSaved();
    }

    if (isActiveManifest) {
      // For active manifests: Keep the row expanded and refresh the samples data
      if (fetchSamplesFunction) {
        try {
          setSamplesLoading(prev => new Set(prev.add(manifestId)));
          const refreshedSamples = await fetchSamplesFunction(manifestId);
          setSamplesData(prev => ({ ...prev, [manifestId]: refreshedSamples }));
        } catch (error) {
          console.error('Error refreshing samples after save:', error);
        } finally {
          setSamplesLoading(prev => {
            const updated = new Set(prev);
            updated.delete(manifestId);
            return updated;
          });
        }
      }

      // Notify parent component that manifest details have been updated
      if (onCloseManifestDetails) {
        onCloseManifestDetails(manifestId, editedManifestNumber);
      }
    } else {
      // For pending manifests: Collapse the row and refresh the list
      // The manifest is now received, so it should be removed from pending list
      const newExpandedRows = new Set(expandedRows);
      newExpandedRows.delete(manifestId);
      setExpandedRows(newExpandedRows);

      // Clear samples data for this manifest
      setSamplesData(prev => {
        const updated = { ...prev };
        delete updated[manifestId];
        return updated;
      });

      // Notify parent component to refresh the list (removes received manifest from pending)
      // Pass 'received' as a truthy value to trigger refresh even if manifest number wasn't edited
      if (onCloseManifestDetails) {
        onCloseManifestDetails(manifestId, editedManifestNumber || 'received');
      }
    }
  };

  // Handle canceling sample editing
  const handleCancelSamples = (manifestId: number) => {
    // Clear the edited manifest number since user cancelled
    clearEditingState(manifestId);
    
    const newExpandedRows = new Set(expandedRows);
    newExpandedRows.delete(manifestId);
    setExpandedRows(newExpandedRows);
    
    // Notify parent component that manifest details are being closed
    if (onCloseManifestDetails) {
      onCloseManifestDetails(manifestId);
    }
  };

  // Handle refreshing manifest samples
  const handleRefreshSamples = async (manifestId: number) => {
    if (!fetchSamplesFunction) return;
    
    try {
      setSamplesLoading(prev => new Set(prev.add(manifestId)));
      
      const samples = await fetchSamplesFunction(manifestId);
      setSamplesData(prev => ({ ...prev, [manifestId]: samples }));
      
    } catch (error: any) {
      console.error('Error refreshing samples:', error);
      throw error; // Let SamplesTable handle the error message
    } finally {
      setSamplesLoading(prev => {
        const updated = new Set(prev);
        updated.delete(manifestId);
        return updated;
      });
    }
  };

  // Handle manifest number validation on blur
  const handleManifestNumberBlur = async (manifestId: number, newManifestNumber: string) => {
    if (!currentLab) {
      message.error('Lab context not available');
      return;
    }

    // Clear any existing error for this manifest
    setManifestNumberErrors(prev => {
      const updated = { ...prev };
      delete updated[manifestId];
      return updated;
    });

    // If the manifest number hasn't changed, skip validation
    const originalManifest = data.items.find(item => item.id === manifestId);
    if (originalManifest && newManifestNumber === originalManifest.manifestNumber) {
      return;
    }

    try {
      setValidatingManifestNumbers(prev => new Set(prev.add(manifestId)));
      
      let validationResult;
      if (isActiveManifest) {
        // For active manifests, use the ManifestReceivingController endpoint
        validationResult = await metrcReceivingService.validateActiveManifestNumber(
          manifestId,
          newManifestNumber
        );
      } else {
        // For pending manifests, use the MetrcReceivingController endpoint
        validationResult = await metrcReceivingService.validateManifestNumber(
          null, // For pending manifests, always use null
          newManifestNumber,
          currentLab.id
        );
      }

      if (!validationResult.isValid) {
        setManifestNumberErrors(prev => ({
          ...prev,
          [manifestId]: validationResult.errorMessage || 'Invalid manifest number'
        }));
        message.error(validationResult.errorMessage || 'Invalid manifest number');
      } else {
        // Validation passed - you could update the data here or handle success
        message.success('Manifest number is valid');
      }
    } catch (error: any) {
      console.error('Error validating manifest number:', error);
      const errorMessage = error.message || 'Failed to validate manifest number';
      setManifestNumberErrors(prev => ({
        ...prev,
        [manifestId]: errorMessage
      }));
      message.error(errorMessage);
    } finally {
      setValidatingManifestNumbers(prev => {
        const updated = new Set(prev);
        updated.delete(manifestId);
        return updated;
      });
    }
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'pending':
        return 'orange';
      case 'in transit':
      case 'intransit':
        return 'blue';
      case 'received':
        return 'green';
      case 'active':
        return 'green';
      case 'rejected':
        return 'red';
      default:
        return 'default';
    }
  };

  const formatDateTime = (dateTimeStr?: string) => {
    if (!dateTimeStr) return '-';
    try {
      const date = new Date(dateTimeStr);
      return date.toLocaleString();
    } catch {
      return dateTimeStr;
    }
  };

  const columns = [
    {
      title: 'Manifest #',
      dataIndex: 'manifestNumber',
      key: 'manifestNumber',
      width: 150,
      ellipsis: false,  // Allow full text display
      className: 'manifest-column',  // Add CSS class for custom styling
      render: (text: string, record: MetrcManifestListRs) => {
        const isEditable = editableManifestNumbers.has(record.id);
        const isValidating = validatingManifestNumbers.has(record.id);
        const hasError = manifestNumberErrors[record.id];
        const editingValue = editingManifestNumbers[record.id];
        
        if (!isEditable) {
          // Show as read-only text when not in edit mode
          return (
            <span style={{
              fontWeight: 'bold',
              whiteSpace: 'nowrap',  // Prevent text from wrapping
              display: 'inline-block'
            }}>
              {text || '-'}
            </span>
          );
        }
        
        // Show as editable input when in edit mode
        return (
          <div>
            <Input
              value={editingValue !== undefined ? editingValue : text}
              onChange={(e) => {
                setEditingManifestNumbers(prev => ({
                  ...prev,
                  [record.id]: e.target.value
                }));
              }}
              onBlur={(e) => {
                const newValue = e.target.value.trim();
                if (newValue) {
                  handleManifestNumberBlur(record.id, newValue);
                }
                // Keep the edited value - don't clear the editing state on blur
                // The value will be cleared when the manifest is saved or cancelled
              }}
              status={hasError ? 'error' : undefined}
              loading={isValidating}
              disabled={isValidating}
              style={{
                fontWeight: 'bold',
                width: '180px'  // Increased width for better visibility
              }}
            />
            {hasError && (
              <div style={{ color: '#ff4d4f', fontSize: '12px', marginTop: '2px' }}>
                {hasError}
              </div>
            )}
          </div>
        );
      },
    },
    {
      title: 'Client',
      dataIndex: 'clientName',
      key: 'clientName',
      width: 200,
    },
    {
      title: 'License #',
      dataIndex: 'licenseNumber',
      key: 'licenseNumber',
      width: 150,
    },
    {
      title: 'Status',
      dataIndex: 'status',
      key: 'status',
      width: 120,
      render: (status: string) => {
        let icon = null;
        let color = getStatusColor(status);

        switch(status?.toLowerCase()) {
          case 'pending':
            icon = <ClockCircleOutlined />;
            break;
          case 'received':
            icon = <CheckCircleOutlined />;
            break;
          case 'failed':
          case 'error':
            icon = <ExclamationCircleOutlined />;
            break;
        }

        return (
          <Tag color={color} icon={icon}>
            {status}
          </Tag>
        );
      },
    },
    {
      title: 'Samples',
      dataIndex: 'sampleCount',
      key: 'sampleCount',
      width: 100,
      align: 'center' as const,
      render: (count: number) => (
        <Badge
          count={count}
          style={{ backgroundColor: count > 0 ? '#52c41a' : '#d9d9d9' }}
          showZero
        />
      ),
    },
    {
      title: 'Test Categories',
      dataIndex: 'testCategories',
      key: 'testCategories',
      width: 180,
      render: (categories: string[]) => (
        <Space direction="vertical" size="small">
          {categories.map((category, index) => (
            <Tag key={index}>
              {category}
            </Tag>
          ))}
        </Space>
      ),
    },
    {
      title: 'ETA',
      key: 'eta',
      width: 120,
      render: (_: any, record: MetrcManifestListRs) => (
        <Space direction="vertical" size="small">
          <div>{record.etaTime}</div>
          {record.etaMinutes && (
            <Tag color={record.etaTime === 'Overdue' ? 'red' : 'blue'}>
              {record.etaMinutes}
            </Tag>
          )}
        </Space>
      ),
    },
    {
      title: 'Created',
      dataIndex: 'createdDateTime',
      key: 'createdDateTime',
      width: 160,
      render: (dateTime: string) => formatDateTime(dateTime),
    },
    ...(showActions
      ? [
          {
            title: 'Actions',
            key: 'actions',
            width: 120,
            fixed: 'right' as const,
            render: (_: any, record: MetrcManifestListRs) => (
              <Space>
                {showReceiveButton && (
                  <Tooltip title={isRowExpanded(record.id) ? "Close" : "Receive Manifest"}>
                    <Button
                      type={isRowExpanded(record.id) ? "default" : "primary"}
                      icon={isRowExpanded(record.id) ? <CloseOutlined /> : <DownloadOutlined />}
                      onClick={() => {
                        // If opening receive, enable editing first
                        if (!isRowExpanded(record.id) && onReceiveManifest) {
                          onReceiveManifest(record);
                        }
                        toggleRowExpansion(record.id);
                      }}
                      size="small"
                    >
                      {isRowExpanded(record.id) ? "Close" : "Receive"}
                    </Button>
                  </Tooltip>
                )}
                {showDetailsButton && (
                  <Tooltip title={isRowExpanded(record.id) ? "Close" : "View Details"}>
                    <Button
                      type={isRowExpanded(record.id) ? "default" : "primary"}
                      icon={isRowExpanded(record.id) ? <CloseOutlined /> : <EyeOutlined />}
                      onClick={() => {
                        // If opening details, enable editing first
                        if (!isRowExpanded(record.id) && onViewDetails) {
                          onViewDetails(record);
                        }
                        toggleRowExpansion(record.id);
                      }}
                      size="small"
                    >
                      {isRowExpanded(record.id) ? "Close" : "Details"}
                    </Button>
                  </Tooltip>
                )}
              </Space>
            ),
          },
        ]
      : []),
  ];

  // Expandable row render function
  const expandedRowRender = (record: MetrcManifestListRs) => {
    const isLoading = samplesLoading.has(record.id);
    const samples = samplesData[record.id];
    const editedManifestNumber = getEditedManifestNumber(record.id);

    return (
      <SamplesTable
        data={samples}
        loading={isLoading}
        manifestRecord={record}
        onSave={async (samples) => { await handleSaveSamples(record.id, samples); }}
        onCancel={() => handleCancelSamples(record.id)}
        onRefresh={() => handleRefreshSamples(record.id)}
        isActiveManifest={isActiveManifest}
        editedManifestNumber={editedManifestNumber}
        readOnly={readOnly}
      />
    );
  };

  return (
    <Table
      className={styles.manifestTable}
      columns={columns}
      dataSource={data.items}
      rowKey="id"
      loading={{
        spinning: loading,
        tip: 'Loading manifests...',
        size: 'large'
      }}
      locale={{
        emptyText: (
          <Empty
            image={Empty.PRESENTED_IMAGE_SIMPLE}
            description={
              <span>
                {loading ? 'Loading manifests...' : 'No manifests found'}
                {!loading && showReceiveButton && (
                  <div style={{ marginTop: 16 }}>
                    <Button type="primary" icon={<DownloadOutlined />} onClick={() => window.location.reload()}>
                      Refresh from METRC
                    </Button>
                  </div>
                )}
              </span>
            }
          />
        )
      }}
      expandable={{
        expandedRowRender,
        expandedRowKeys: Array.from(expandedRows),
        onExpand: (expanded, record) => {
          // This is handled by our toggle button, so we don't need to do anything here
        },
        showExpandColumn: false, // Hide the default expand column since we're using our own button
      }}
      pagination={{
        current: data.page,
        pageSize: data.pageSize,
        total: data.totalCount,
        showSizeChanger: true,
        showQuickJumper: true,
        showTotal: (total, range) =>
          `${range[0]}-${range[1]} of ${total} manifests`,
        onChange: onPageChange,
        onShowSizeChange: onPageChange,
      }}
      scroll={{ x: true }}
    />
  );
};

export default ManifestTable;