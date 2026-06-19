import React, { useState } from 'react';
import { Tabs, Typography, Space, Tag } from 'antd';
import {
  AppstoreOutlined,
  FileTextOutlined,
  CheckCircleOutlined,
  ExperimentOutlined,
  LineChartOutlined,
  DashboardOutlined,
  SafetyOutlined,
} from '@ant-design/icons';
import type { TabsProps } from 'antd';
import OverviewTab from './OverviewTab';
import SampleDataTab from './SampleDataTab';
import PlaceholderPage from '../../main/PlaceholderPage';

const { Title, Text } = Typography;

const TerpenesAnalysis: React.FC = () => {
  // State for selected instrument (passed to OverviewTab and SampleDataTab)
  const [selectedInstrumentName, setSelectedInstrumentName] = useState<string>('');
  const [selectedInstrumentId, setSelectedInstrumentId] = useState<number | undefined>();

  // Mock data for header - in real app, this would come from props or API
  const batchInfo = {
    analyticalBatchId: 'TERP_AN20251007_01',
    analysisDate: '18/09/2025',
    analyst: 'Adam Scavone',
    instrument: selectedInstrumentName || 'Not Selected',
    sop: 'SOP-123',
  };

  const items: TabsProps['items'] = [
    {
      key: 'overview',
      label: (
        <span>
          <AppstoreOutlined /> Overview
        </span>
      ),
      children: <OverviewTab
        onInstrumentChange={(name, id) => {
          setSelectedInstrumentName(name);
          setSelectedInstrumentId(id);
        }}
      />,
    },
    {
      key: 'raw-data',
      label: (
        <span>
          <FileTextOutlined /> Raw Data
        </span>
      ),
      children: <SampleDataTab instrumentId={selectedInstrumentId} />,
    },
    {
      key: 'ssc',
      label: (
        <span>
          <CheckCircleOutlined /> SSC
        </span>
      ),
      children: <PlaceholderPage title="System Suitability Check" />,
    },
    {
      key: 'sbis',
      label: (
        <span>
          <ExperimentOutlined /> SBIS
        </span>
      ),
      children: <PlaceholderPage title="Solvent Blank with Internal Standard" />,
    },
    {
      key: 'icv',
      label: (
        <span>
          <LineChartOutlined /> ICV
        </span>
      ),
      children: <PlaceholderPage title="Independent Calibration Verification" />,
    },
    {
      key: 'is',
      label: (
        <span>
          <DashboardOutlined /> IS
        </span>
      ),
      children: <PlaceholderPage title="Internal Standard" />,
    },
    {
      key: 'batch-1',
      label: (
        <span>
          TER_PR20251006_01 <Tag color="blue" style={{ marginLeft: 4 }}>10</Tag>
        </span>
      ),
      children: <PlaceholderPage title="Batch 1" />,
    },
    {
      key: 'batch-2',
      label: (
        <span>
          TER_PR20251006_02 <Tag color="blue" style={{ marginLeft: 4 }}>10</Tag>
        </span>
      ),
      children: <PlaceholderPage title="Batch 2" />,
    },
    {
      key: 'batch-3',
      label: (
        <span>
          TER_PR20251006_03 <Tag color="blue" style={{ marginLeft: 4 }}>8</Tag>
        </span>
      ),
      children: <PlaceholderPage title="Batch 3" />,
    },
    {
      key: 'qc-review',
      label: (
        <span>
          <SafetyOutlined /> QC Review
        </span>
      ),
      children: <PlaceholderPage title="QC Review" />,
    },
  ];

  return (
    <div style={{ background: '#f5f5f5', minHeight: '100vh' }}>
      {/* Page Header */}
      <div style={{ background: '#fff', padding: '20px 24px', borderBottom: '1px solid #f0f0f0' }}>
        <Title level={2} style={{ margin: '0 0 4px 0' }}>
          Terpenes Analysis Dashboard
        </Title>
        <Text type="secondary" style={{ fontSize: '13px' }}>
          Analytical Testing Quality Control System
        </Text>

        {/* Batch Info Pills */}
        <Space size={16} style={{ marginTop: 16 }} wrap>
          <Space size={4}>
            <FileTextOutlined style={{ color: '#8c8c8c' }} />
            <Text type="secondary" style={{ fontSize: '12px' }}>Analytical Batch ID</Text>
            <Text strong style={{ fontSize: '13px' }}>{batchInfo.analyticalBatchId}</Text>
          </Space>
          <Space size={4}>
            <FileTextOutlined style={{ color: '#8c8c8c' }} />
            <Text type="secondary" style={{ fontSize: '12px' }}>Analysis Date</Text>
            <Text strong style={{ fontSize: '13px' }}>{batchInfo.analysisDate}</Text>
          </Space>
          <Space size={4}>
            <FileTextOutlined style={{ color: '#8c8c8c' }} />
            <Text type="secondary" style={{ fontSize: '12px' }}>Analyst</Text>
            <Text strong style={{ fontSize: '13px' }}>{batchInfo.analyst}</Text>
          </Space>
          <Space size={4}>
            <FileTextOutlined style={{ color: '#8c8c8c' }} />
            <Text type="secondary" style={{ fontSize: '12px' }}>Instrument</Text>
            <Text strong style={{ fontSize: '13px' }}>{batchInfo.instrument}</Text>
          </Space>
          <Space size={4}>
            <FileTextOutlined style={{ color: '#8c8c8c' }} />
            <Text type="secondary" style={{ fontSize: '12px' }}>SOP</Text>
            <Text strong style={{ fontSize: '13px' }}>{batchInfo.sop}</Text>
          </Space>
        </Space>
      </div>

      {/* Tabs */}
      <div style={{ background: '#fff' }}>
        <Tabs
          defaultActiveKey="overview"
          items={items}
          style={{ padding: '0 24px' }}
          tabBarStyle={{ marginBottom: 0 }}
        />
      </div>
    </div>
  );
};

export default TerpenesAnalysis;
