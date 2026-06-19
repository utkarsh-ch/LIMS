import React, { useState } from 'react';
import { Card, Button, Tag, Space, Typography, Empty, Spin, Badge, Descriptions, List, theme } from 'antd';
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
import { PrepBatchDashboardVm, PrepBatchState } from './types';

const { Text, Title } = Typography;
const { useToken } = theme;

interface PendingAnalysisProps {
  analysisBatches: PrepBatchDashboardVm[];
  onBatchAction: (action: 'returnSamples' | 'markReady', batchId: number, sampleIds?: number[]) => void;
  loading: boolean;
  assayType?: string;
}

export const PendingAnalysis: React.FC<PendingAnalysisProps> = ({
  analysisBatches,
  onBatchAction,
  loading,
  assayType
}) => {
  const { token } = useToken();
  const [expandedBatches, setExpandedBatches] = useState<Set<number>>(new Set());

  const formatDate = (dateString?: string) => {
    if (!dateString) return '';
    const date = new Date(dateString);
    return date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  };

  const getBatchStatusInfo = (state: PrepBatchState | string) => {
    // Handle both string and numeric enum values
    const stateStr = typeof state === 'string' ? state : PrepBatchState[state as PrepBatchState];
    
    switch (stateStr) {
      case 'ReadyForAnalysis':
      case PrepBatchState.ReadyForAnalysis:
        return { 
          color: 'blue', 
          text: 'Pending Analysis',
          icon: <ClockCircleOutlined />
        };
      case 'SentToAnalysis':
      case PrepBatchState.SentToAnalysis:
        return { 
          color: 'green', 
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

  const handleAnalysisSheet = (batchId: number) => {
    // navigate(`/analysis-batch/sheet/${batchId}`);
  };

  const handleStartAnalysis = (batchId: number) => {
    // Custom action for starting analysis
  };

  const toggleBatchExpansion = (batchId: number) => {
    const newExpanded = new Set(expandedBatches);
    if (newExpanded.has(batchId)) {
      newExpanded.delete(batchId);
    } else {
      newExpanded.add(batchId);
    }
    setExpandedBatches(newExpanded);
  };

  return (
    <Card
      title={
        <Space>
          <ExperimentOutlined />
          <span>Pending Analysis</span>
        </Space>
      }
      bodyStyle={{ padding: 0 }}
    >
      <div style={{ padding: '8px 16px', backgroundColor: token.colorBgLayout, borderBottom: `1px solid ${token.colorBorderSecondary}` }}>
        <Text type="secondary">
          Batches ready for analysis
        </Text>
      </div>

      <div style={{ maxHeight: '600px', overflowY: 'auto' }}>
        <Spin spinning={loading}>
          {analysisBatches.length === 0 ? (
            <Empty
              description={
                loading ? 'Loading batches...' : `No batches pending analysis for ${assayType || 'this assay'}`
              }
              style={{ padding: '40px' }}
            />
          ) : (
            analysisBatches.map((batch, index) => {
              const statusInfo = getBatchStatusInfo(batch.prepBatchState);
              const batchId = batch.prepBatchId || 0;
              const isExpanded = expandedBatches.has(batchId);
              
              return (
                <div
                  key={batch.prepBatchId || batch.labBatchId || `batch-${index}`}
                  style={{
                    borderBottom: `1px solid ${token.colorBorderSecondary}`,
                    backgroundColor: token.colorBgContainer
                  }}
                >
                  <div style={{ padding: '12px 16px' }}>
                    <div style={{ display: 'flex', alignItems: 'flex-start', gap: '12px' }}>
                      {isExpanded ? (
                        <CaretDownOutlined 
                          style={{ 
                            marginTop: '4px', 
                            color: '#1890ff',
                            cursor: 'pointer'
                          }}
                          onClick={() => toggleBatchExpansion(batchId)}
                        />
                      ) : (
                        <CaretRightOutlined 
                          style={{ 
                            marginTop: '4px', 
                            color: '#1890ff',
                            cursor: 'pointer'
                          }}
                          onClick={() => toggleBatchExpansion(batchId)}
                        />
                      )}
                    
                    <div style={{ flex: 1 }}>
                      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                        <div>
                          <Title level={5} style={{ margin: 0, fontSize: '14px', fontWeight: 600 }}>
                            {batch.labBatchId}
                          </Title>
                          {batch.createdDate && (
                            <Text type="secondary" style={{ fontSize: '12px' }}>
                              Created: {formatDate(batch.createdDate)}
                            </Text>
                          )}
                        </div>
                      </div>

                      <div style={{ marginTop: '8px', display: 'flex', alignItems: 'center', gap: '12px' }}>
                        <Tag color={statusInfo.color} icon={statusInfo.icon}>
                          {statusInfo.text}
                        </Tag>
                        
                        <Badge 
                          count={batch.sampleCount} 
                          showZero 
                          style={{ backgroundColor: '#1890ff' }}
                        />
                        <Text style={{ fontSize: '12px' }}>
                          sample{batch.sampleCount !== 1 ? 's' : ''}
                        </Text>
                      </div>

                      <div style={{ marginTop: '12px', display: 'flex', gap: '8px', flexWrap: 'wrap' }}>
                        <Button
                          size="small"
                          type="primary"
                          icon={<FileTextOutlined />}
                          onClick={() => batch.prepBatchId && handleAnalysisSheet(batch.prepBatchId)}
                          style={{ backgroundColor: '#52c41a', borderColor: '#52c41a' }}
                        >
                          Analysis Sheet
                        </Button>
                        
                        <Button
                          size="small"
                          icon={<ExperimentOutlined />}
                          onClick={() => batch.prepBatchId && handleStartAnalysis(batch.prepBatchId)}
                          disabled={batch.sampleCount === 0}
                        >
                          Start Analysis
                        </Button>
                        
                        {batch.prepBatchState === PrepBatchState.ReadyForAnalysis && (
                          <Button
                            size="small"
                            icon={<RollbackOutlined />}
                            onClick={() => batch.prepBatchId && onBatchAction('returnSamples', batch.prepBatchId, [])}
                            disabled={batch.sampleCount === 0}
                          >
                            Return to Prep ({batch.sampleCount || 0})
                          </Button>
                        )}
                      </div>

                      {batch.sopName && (
                        <div style={{ marginTop: '8px' }}>
                          <Text style={{ fontSize: '11px', color: token.colorTextSecondary }}>
                            SOP: {batch.sopName}
                          </Text>
                        </div>
                      )}

                      {batch.maxSamplesPerBatch && (
                        <div style={{ marginTop: '4px' }}>
                          <Text style={{ fontSize: '11px', color: token.colorTextSecondary }}>
                            Capacity: {batch.sampleCount}/{batch.maxSamplesPerBatch} samples
                          </Text>
                        </div>
                      )}
                    </div>
                  </div>
                  </div>

                  {/* Expandable Panel Content */}
                  {isExpanded && (
                    <div style={{
                      padding: '16px',
                      backgroundColor: token.colorBgLayout,
                      borderTop: `1px solid ${token.colorBorderSecondary}`
                    }}>
                      <Descriptions 
                        size="small" 
                        column={2}
                        style={{ marginBottom: '16px' }}
                      >
                        <Descriptions.Item label="Batch ID">
                          {batch.labBatchId}
                        </Descriptions.Item>
                        <Descriptions.Item label="Status">
                          <Tag color={statusInfo.color} icon={statusInfo.icon}>
                            {statusInfo.text}
                          </Tag>
                        </Descriptions.Item>
                        {batch.createdDate && (
                          <Descriptions.Item label="Created">
                            <Space>
                              <CalendarOutlined />
                              {formatDate(batch.createdDate)}
                            </Space>
                          </Descriptions.Item>
                        )}
                        <Descriptions.Item label="Sample Count">
                          <Badge 
                            count={batch.sampleCount} 
                            showZero 
                            style={{ backgroundColor: '#1890ff' }}
                          />
                        </Descriptions.Item>
                        {batch.maxSamplesPerBatch && (
                          <Descriptions.Item label="Max Capacity">
                            {batch.maxSamplesPerBatch} samples
                          </Descriptions.Item>
                        )}
                        {batch.sopName && (
                          <Descriptions.Item label="SOP" span={2}>
                            <Space>
                              <ExperimentFilled />
                              {batch.sopName}
                            </Space>
                          </Descriptions.Item>
                        )}
                      </Descriptions>

                      {/* Sample List */}
                      {batch.samples && batch.samples.length > 0 && (
                        <div>
                          <Title level={5} style={{ margin: '0 0 8px 0', fontSize: '13px' }}>
                            Samples ({batch.samples.length})
                          </Title>
                          <List
                            size="small"
                            dataSource={batch.samples}
                            renderItem={(sample) => (
                              <List.Item style={{ padding: '4px 0' }}>
                                <Space>
                                  <Text style={{ fontSize: '12px', fontWeight: 500 }}>
                                    {sample.labSampleNr}
                                  </Text>
                                  <Text type="secondary" style={{ fontSize: '11px' }}>
                                    {sample.sampleTypeName}
                                  </Text>
                                  {sample.rush && (
                                    <Tag color="red" size="small">RUSH</Tag>
                                  )}
                                  {sample.retest && (
                                    <Tag color="orange" size="small">RETEST</Tag>
                                  )}
                                </Space>
                              </List.Item>
                            )}
                            style={{
                              maxHeight: '200px',
                              overflowY: 'auto',
                              border: `1px solid ${token.colorBorderSecondary}`,
                              borderRadius: '4px',
                              backgroundColor: token.colorBgContainer,
                              padding: '8px'
                            }}
                          />
                        </div>
                      )}

                      {/* Extended Actions */}
                      <div style={{ marginTop: '16px', display: 'flex', gap: '8px', justifyContent: 'flex-end' }}>
                        <Button
                          size="small"
                          type="primary"
                          icon={<FileTextOutlined />}
                          onClick={() => batch.prepBatchId && handleAnalysisSheet(batch.prepBatchId)}
                          style={{ backgroundColor: '#52c41a', borderColor: '#52c41a' }}
                        >
                          Open Analysis Sheet
                        </Button>
                      </div>
                    </div>
                  )}
                </div>
              );
            })
          )}
        </Spin>
      </div>

      {analysisBatches.length > 0 && (
        <div style={{
          padding: '8px 16px',
          backgroundColor: token.colorBgLayout,
          borderTop: `1px solid ${token.colorBorderSecondary}`,
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center'
        }}>
          <Text type="secondary" style={{ fontSize: '12px' }}>
            {analysisBatches.length} batch{analysisBatches.length !== 1 ? 'es' : ''} pending analysis
          </Text>
          <Text type="secondary" style={{ fontSize: '12px' }}>
            {analysisBatches.reduce((total, batch) => total + (batch.sampleCount || 0), 0)} total samples
          </Text>
        </div>
      )}
    </Card>
  );
};