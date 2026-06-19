import React, { useState } from 'react';
import { Card, Button, Tag, Space, Typography, Empty, Spin, Badge, Collapse, Descriptions, List, message, theme } from 'antd';
import {
  ExperimentOutlined,
  CaretRightOutlined,
  CaretDownOutlined,
  FileTextOutlined,
  RollbackOutlined,
  CheckCircleOutlined,
  ClockCircleOutlined,
  UserOutlined,
  CalendarOutlined,
  ExperimentFilled
} from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import { PrepBatchDashboardVm, PrepBatchState, SingleValueBatchObjectVm } from './types';
import { prepBatchService } from './prepBatchService';

const { Text, Title } = Typography;
const { useToken } = theme;

interface InPrepBatchesProps {
  batches: PrepBatchDashboardVm[];
  onBatchAction: (action: 'returnSamples' | 'markReady', batchId: number, sampleIds?: number[]) => void;
  loading: boolean;
  assayType?: string;
}

export const InPrepBatches: React.FC<InPrepBatchesProps> = ({
  batches,
  onBatchAction,
  loading,
  assayType
}) => {
  const { token } = useToken();
  const navigate = useNavigate();
  const [expandedBatches, setExpandedBatches] = useState<Set<number>>(new Set());
  const [selectedSamplesInBatch, setSelectedSamplesInBatch] = useState<Record<number, number[]>>({});
  const [batchObjects, setBatchObjects] = useState<Record<number, SingleValueBatchObjectVm[]>>({});
  const [loadingBatchObjects, setLoadingBatchObjects] = useState<Set<number>>(new Set());
  const formatDate = (dateString?: string) => {
    if (!dateString) return '';
    const date = new Date(dateString);
    return date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  };

  const getBatchStatusInfo = (state: PrepBatchState | string) => {
    // Handle both string and numeric enum values
    const stateStr = typeof state === 'string' ? state : PrepBatchState[state as PrepBatchState];
    
    switch (stateStr) {
      case 'InProcess':
      case PrepBatchState.InProcess:
        return { 
          color: 'orange', 
          text: 'Open - In Progress',
          icon: <ClockCircleOutlined />
        };
      case 'ReadyForAnalysis':
      case PrepBatchState.ReadyForAnalysis:
        return { 
          color: 'green', 
          text: 'Ready for Analysis',
          icon: <CheckCircleOutlined />
        };
      case 'SentToAnalysis':
      case PrepBatchState.SentToAnalysis:
        return { 
          color: 'blue', 
          text: 'Sent to Analysis',
          icon: <CheckCircleOutlined />
        };
      default:
        return { 
          color: 'default', 
          text: `Unknown (${state})`,
          icon: <ClockCircleOutlined />
        };
    }
  };

  const handleBenchSheet = (batchId: number) => {
    // Find the batch data to pass along
    const batchData = batches.find(b => b.prepBatchId === batchId);
    
    if (!batchData) {
      message.error('Batch data not available. Cannot access bench sheet.');
      return;
    }
    
    // Validate batch is in proper state for bench sheet access
    
    // Check if batch is in valid state (handle both numeric and string values)
    const isValidState = batchData.prepBatchState === PrepBatchState.InProcess || 
                         batchData.prepBatchState === PrepBatchState.ReadyForAnalysis ||
                         batchData.prepBatchState === 10 || // InProcess numeric value
                         batchData.prepBatchState === 20 || // ReadyForAnalysis numeric value
                         batchData.prepBatchState === 'InProcess' || // String value
                         batchData.prepBatchState === 'ReadyForAnalysis'; // String value
    
    if (!isValidState) {
      message.error(`This batch is not in a valid state for bench sheet creation. Current state: ${batchData.prepBatchState} (${typeof batchData.prepBatchState})`);
      return;
    }
    
    // Navigate to bench sheet view with batch data in state (proper two-phase workflow)
    navigate(`/client/prep-batch/bench-sheet/${batchId}`, {
      state: { 
        batchData,
        accessTime: new Date().toISOString(), // Track when access was granted
        source: 'batch-management', // Track navigation source
        assayType: assayType // Pass along the assay type for proper back navigation
      }
    });
  };

  const handleReturnSamples = (batchId: number) => {
    const selectedSamples = selectedSamplesInBatch[batchId] || [];
    if (selectedSamples.length === 0) {
      return; // Do nothing if no samples selected
    }
    
    // Call the action and handle potential authorization errors
    onBatchAction('returnSamples', batchId, selectedSamples);
    
    // Clear selection immediately after calling the action
    // This will disable the button and reset count to 0
    setSelectedSamplesInBatch(prev => ({
      ...prev,
      [batchId]: []
    }));
  };

  const handleSampleSelection = (batchId: number, sampleIds: number[]) => {
    setSelectedSamplesInBatch(prev => ({
      ...prev,
      [batchId]: sampleIds
    }));
  };

  const handleMarkReady = (batchId: number) => {
    onBatchAction('markReady', batchId);
  };

  const fetchBatchObjects = async (batchId: number) => {
    if (batchObjects[batchId] || loadingBatchObjects.has(batchId)) {
      return; // Already loaded or loading
    }

    setLoadingBatchObjects(prev => new Set(prev).add(batchId));
    
    try {
      const benchSheetData = await prepBatchService.fetchPrepBatchBenchSheet(batchId);
      if (benchSheetData?.singleValuedBatchObjects) {
        setBatchObjects(prev => ({
          ...prev,
          [batchId]: benchSheetData.singleValuedBatchObjects
        }));
      }
    } catch (error) {
      console.error('Error fetching batch objects:', error);
    } finally {
      setLoadingBatchObjects(prev => {
        const newSet = new Set(prev);
        newSet.delete(batchId);
        return newSet;
      });
    }
  };

  const toggleBatchExpansion = async (batchId: number) => {
    const newExpanded = new Set(expandedBatches);
    if (newExpanded.has(batchId)) {
      newExpanded.delete(batchId);
    } else {
      newExpanded.add(batchId);
      // Fetch batch objects when expanding
      await fetchBatchObjects(batchId);
    }
    setExpandedBatches(newExpanded);
  };

  return (
    <Card
      title={
        <Space>
          <ExperimentOutlined />
          <span>In Prep</span>
        </Space>
      }
      bodyStyle={{ padding: 0 }}
    >
      <div style={{ padding: '8px 16px', backgroundColor: token.colorBgLayout, borderBottom: `1px solid ${token.colorBorderSecondary}` }}>
        <Text type="secondary">
          Batches currently being prepared
        </Text>
      </div>

      <div style={{ maxHeight: '600px', overflowY: 'auto' }}>
        <Spin spinning={loading}>
          {batches.length === 0 ? (
            <Empty
              description={
                loading ? 'Loading batches...' : `No prep batches in progress for ${assayType || 'this assay'}`
              }
              style={{ padding: '40px' }}
            />
          ) : (
            batches.map((batch, index) => {
              const statusInfo = getBatchStatusInfo(batch.prepBatchState);
              const batchId = batch.prepBatchId || 0;
              const isExpanded = expandedBatches.has(batchId);
              
              return (
                <div
                  key={batch.prepBatchId || batch.labBatchId || `batch-${index}`}
                  style={{
                    borderBottom: `1px solid ${token.colorBorderSecondary}`,
                    backgroundColor: token.colorBgContainer,
                    padding: '20px 24px'
                  }}
                >
                  <div style={{ display: 'flex', alignItems: 'flex-start', gap: '16px' }}>
                    {isExpanded ? (
                      <CaretDownOutlined
                        style={{
                          marginTop: '2px',
                          color: token.colorTextSecondary,
                          cursor: 'pointer',
                          fontSize: '12px'
                        }}
                        onClick={() => toggleBatchExpansion(batchId)}
                      />
                    ) : (
                      <CaretRightOutlined
                        style={{
                          marginTop: '2px',
                          color: token.colorTextSecondary,
                          cursor: 'pointer',
                          fontSize: '12px'
                        }}
                        onClick={() => toggleBatchExpansion(batchId)}
                      />
                    )}
                  
                  <div style={{ flex: 1 }}>
                    {/* Main line: Batch name, status, sample count, and buttons */}
                    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '8px' }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
                        <div>
                          <Title level={4} style={{
                            margin: 0,
                            fontSize: '18px',
                            fontWeight: 600,
                            color: token.colorText,
                            lineHeight: 1.2
                          }}>
                            {batch.labBatchId}
                          </Title>
                          {batch.createdOn ? (
                            <Text style={{
                              fontSize: '13px',
                              color: token.colorTextSecondary,
                              display: 'block',
                              marginTop: '2px'
                            }}>
                              Created: {formatDate(batch.createdOn)}
                            </Text>
                          ) : (
                            <Text style={{
                              fontSize: '13px',
                              color: token.colorTextSecondary,
                              display: 'block',
                              marginTop: '2px'
                            }}>
                              Created: Not available
                            </Text>
                          )}
                          {batch.startedBy && (
                            <Text style={{
                              fontSize: '13px',
                              color: token.colorTextSecondary,
                              display: 'block',
                              marginTop: '2px'
                            }}>
                              Prepared By: {batch.startedBy}
                            </Text>
                          )}
                        </div>
                        
                        <div style={{
                          backgroundColor: statusInfo.color === 'orange' ? '#fef9e6' : statusInfo.color === 'green' ? '#f6ffed' : '#e6f7ff',
                          border: `1px solid ${statusInfo.color === 'orange' ? '#fadb14' : statusInfo.color === 'green' ? '#b7eb8f' : '#91d5ff'}`,
                          borderRadius: '16px',
                          padding: '4px 12px',
                          display: 'flex',
                          alignItems: 'center',
                          gap: '6px',
                          maxWidth: '150px',
                          flexWrap: 'wrap'
                        }}>
                          {statusInfo.icon}
                          <Text style={{ 
                            color: statusInfo.color === 'orange' ? '#d48806' : statusInfo.color === 'green' ? '#52c41a' : '#1890ff',
                            fontSize: '13px', 
                            fontWeight: 500,
                            lineHeight: 1.2,
                            wordBreak: 'break-word',
                            whiteSpace: 'normal'
                          }}>
                            {statusInfo.text}
                          </Text>
                        </div>
                        
                        <Text style={{
                          fontSize: '16px',
                          color: token.colorText,
                          fontWeight: 500
                        }}>
                          {batch.sampleCount}
                        </Text>
                        <Text style={{
                          fontSize: '13px',
                          color: token.colorTextSecondary
                        }}>
                          sample{batch.sampleCount !== 1 ? 's' : ''}
                        </Text>
                      </div>

                      <div style={{ display: 'flex', gap: '8px' }}>
                        <Button
                          size="middle"
                          type="primary"
                          icon={<FileTextOutlined />}
                          onClick={() => batch.prepBatchId && handleBenchSheet(batch.prepBatchId)}
                          style={{ 
                            backgroundColor: '#722ed1',
                            borderColor: '#722ed1',
                            borderRadius: '6px',
                            fontWeight: 500,
                            height: '36px',
                            paddingLeft: '16px',
                            paddingRight: '16px'
                          }}
                        >
                          Bench Sheet
                        </Button>
                        
                        <Button
                          size="middle"
                          icon={<RollbackOutlined />}
                          onClick={() => batch.prepBatchId && handleReturnSamples(batch.prepBatchId)}
                          disabled={batch.sampleCount === 0 || (selectedSamplesInBatch[batch.prepBatchId!] || []).length === 0}
                          style={{ 
                            borderRadius: '6px',
                            fontWeight: 500,
                            height: '36px',
                            paddingLeft: '16px',
                            paddingRight: '16px',
                            backgroundColor: (selectedSamplesInBatch[batch.prepBatchId!] || []).length > 0 ? '#fff1f0' : '#f5f5f5',
                            borderColor: (selectedSamplesInBatch[batch.prepBatchId!] || []).length > 0 ? '#ff7875' : '#d9d9d9',
                            color: (selectedSamplesInBatch[batch.prepBatchId!] || []).length > 0 ? '#ff4d4f' : '#8c8c8c'
                          }}
                        >
                          Return Samples ({(selectedSamplesInBatch[batch.prepBatchId!] || []).length}/{batch.sampleCount || 0})
                        </Button>
                        
                        <Button
                          size="middle"
                          type="primary"
                          onClick={() => batch.prepBatchId && handleMarkReady(batch.prepBatchId)}
                          disabled={batch.sampleCount === 0}
                          style={{ 
                            backgroundColor: '#1890ff',
                            borderColor: '#1890ff',
                            borderRadius: '6px',
                            fontWeight: 500,
                            height: '36px',
                            paddingLeft: '16px',
                            paddingRight: '16px'
                          }}
                        >
                          Mark Ready
                        </Button>
                      </div>
                    </div>

                    {/* Expandable Details Section */}
                    {isExpanded && (
                      <div style={{ marginTop: '16px', paddingTop: '16px', borderTop: `1px solid ${token.colorBorderSecondary}` }}>
                        {/* Prepared By */}
                        <div style={{ marginBottom: '16px' }}>
                          <Text style={{
                            fontSize: '14px',
                            color: token.colorTextSecondary,
                            fontWeight: 500
                          }}>
                            Prepared By:
                          </Text>
                          <Text style={{
                            fontSize: '14px',
                            color: token.colorTextSecondary,
                            marginLeft: '4px'
                          }}>
                            {batch.startedBy || 'Not specified'}
                          </Text>
                        </div>

                        {/* SOP Section */}
                        {batch.sopName && (
                          <div style={{ marginBottom: '16px' }}>
                            <Text style={{
                              fontSize: '13px',
                              color: token.colorTextTertiary,
                              fontWeight: 600,
                              textTransform: 'uppercase',
                              letterSpacing: '0.5px',
                              display: 'block',
                              marginBottom: '4px'
                            }}>
                              STANDARD OPERATING PROCEDURE
                            </Text>
                            <Text style={{
                              fontSize: '16px',
                              color: token.colorTextSecondary,
                              fontWeight: 500
                            }}>
                              {assayType ? `SOP-${assayType.toUpperCase()}-PREP-${batch.sopName.replace(/^Sop\s*/i, '').replace(/\s+/g, '-')}` : batch.sopName}
                            </Text>
                          </div>
                        )}

                        {/* Equipment Section */}
                        {batch.equipmentUsed && batch.equipmentUsed.length > 0 && (
                          <div style={{ marginBottom: '16px' }}>
                            <Text style={{
                              fontSize: '13px',
                              color: token.colorTextTertiary,
                              fontWeight: 600,
                              textTransform: 'uppercase',
                              letterSpacing: '0.5px',
                              display: 'block',
                              marginBottom: '8px'
                            }}>
                              EQUIPMENT USED
                            </Text>
                            <List
                              size="small"
                              dataSource={batch.equipmentUsed}
                              renderItem={(equipment) => (
                                <List.Item style={{ 
                                  padding: '4px 0',
                                  borderBottom: 'none'
                                }}>
                                  <div style={{
                                    display: 'flex',
                                    justifyContent: 'space-between',
                                    width: '100%',
                                    alignItems: 'center'
                                  }}>
                                    <Text style={{ fontSize: '14px', color: token.colorTextSecondary }}>
                                      {equipment.equipmentName} ({equipment.equipmentCode})
                                    </Text>
                                    {equipment.calibrationDueDate && (
                                      <Text style={{ fontSize: '13px', color: token.colorTextTertiary }}>
                                        Cal. due: {new Date(equipment.calibrationDueDate).toLocaleDateString()}
                                      </Text>
                                    )}
                                  </div>
                                </List.Item>
                              )}
                            />
                          </div>
                        )}

                        {/* Batch Objects Section */}
                        {loadingBatchObjects.has(batchId) && (
                          <div style={{ marginBottom: '16px', textAlign: 'center' }}>
                            <Spin size="small" />
                            <Text style={{ marginLeft: '8px', fontSize: '13px', color: token.colorTextTertiary }}>
                              Loading batch objects...
                            </Text>
                          </div>
                        )}

                        {(() => {
                          // Filter to show only equipment-related batch objects
                          const equipmentObjects = batchObjects[batchId]?.filter(bo => {
                            const displayName = (bo.displayName || '').toLowerCase();
                            const section = (bo.section || '').toLowerCase();

                            return displayName.includes('equipment') ||
                                   displayName.includes('instrument') ||
                                   displayName.includes('balance') ||
                                   displayName.includes('device') ||
                                   displayName.includes('peripheral') ||
                                   section.includes('equipment') ||
                                   section.includes('instrument');
                          }) || [];

                          return equipmentObjects.length > 0 && (
                            <div style={{ marginBottom: '16px' }}>
                              <Text style={{
                                fontSize: '13px',
                                color: token.colorTextTertiary,
                                fontWeight: 600,
                                textTransform: 'uppercase',
                                letterSpacing: '0.5px',
                                display: 'block',
                                marginBottom: '8px'
                              }}>
                                BATCH EQUIPMENT
                              </Text>
                              <div>
                                {equipmentObjects.map((batchObject, index) => (
                                  <div key={batchObject.batchObjectId || index} style={{
                                    marginBottom: index < equipmentObjects.length - 1 ? '4px' : '0'
                                  }}>
                                    <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px' }}>
                                      <Text style={{ fontSize: '14px', color: token.colorTextSecondary }}>
                                        {batchObject.displayName}
                                      </Text>
                                      <Text style={{ fontSize: '13px', color: token.colorTextTertiary }}>
                                        Cal. due: TBD
                                      </Text>
                                    </div>
                                  </div>
                                ))}
                              </div>
                            </div>
                          );
                        })()}

                        {/* Samples Section */}
                        {batch.samples && batch.samples.length > 0 && (
                          <div>
                            <Text style={{
                              fontSize: '13px',
                              color: token.colorTextTertiary,
                              fontWeight: 600,
                              textTransform: 'uppercase',
                              letterSpacing: '0.5px',
                              display: 'block',
                              marginBottom: '8px'
                            }}>
                              SAMPLES IN BATCH (CLICK TO SELECT FOR RETURN)
                            </Text>
                            <div style={{ display: 'flex', flexDirection: 'column', gap: '8px' }}>
                              {batch.samples.map((sample, sampleIndex) => (
                                <div key={sample.assayRequestId || sampleIndex} style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
                                  <input
                                    type="checkbox"
                                    checked={(selectedSamplesInBatch[batch.prepBatchId!] || []).includes(sample.sampleId)}
                                    onChange={(e) => {
                                      const batchId = batch.prepBatchId!;
                                      const currentSelection = selectedSamplesInBatch[batchId] || [];
                                      let newSelection;

                                      if (e.target.checked) {
                                        newSelection = [...currentSelection, sample.sampleId];
                                      } else {
                                        newSelection = currentSelection.filter(id => id !== sample.sampleId);
                                      }

                                      handleSampleSelection(batchId, newSelection);
                                    }}
                                    style={{
                                      width: '16px',
                                      height: '16px',
                                      accentColor: token.colorPrimary
                                    }}
                                  />
                                  <div>
                                    <Text style={{
                                      fontSize: '16px',
                                      color: token.colorText,
                                      fontWeight: 500,
                                      display: 'block'
                                    }}>
                                      {sample.labSampleNr || `Sample-${sampleIndex + 1}`}
                                    </Text>
                                    <Text style={{
                                      fontSize: '13px',
                                      color: token.colorTextTertiary
                                    }}>
                                      {sample.clientName || 'Unknown Client'}
                                    </Text>
                                  </div>
                                </div>
                              ))}
                            </div>
                          </div>
                        )}
                      </div>
                    )}
                  </div>
                  </div>

                </div>
              );
            })
          )}
        </Spin>
      </div>

      {batches.length > 0 && (
        <div style={{
          padding: '8px 16px',
          backgroundColor: token.colorBgLayout,
          borderTop: `1px solid ${token.colorBorderSecondary}`,
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center'
        }}>
          <Text type="secondary" style={{ fontSize: '12px' }}>
            {batches.length} batch{batches.length !== 1 ? 'es' : ''} in progress
          </Text>
          <Text type="secondary" style={{ fontSize: '12px' }}>
            {batches.reduce((total, batch) => total + (batch.sampleCount || 0), 0)} total samples
          </Text>
        </div>
      )}
    </Card>
  );
};