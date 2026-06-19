import React, { useState, useEffect, useMemo } from 'react';
import { Table, Input, Button, Space, Typography, message, Spin, Dropdown } from 'antd';
import { SearchOutlined, DownloadOutlined, DownOutlined } from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import { fetchInstrumentSampleData } from './terpenesService';
import { InstrumentSampleData, FetchSampleDataRequest } from './types';

const { Text } = Typography;

type ViewMode = 'concentrations' | 'peakAreas' | 'peakHeights' | 'sequence';

interface SampleDataTabProps {
  instrumentId?: number;
  analyticalBatchId?: number;
}

const SampleDataTab: React.FC<SampleDataTabProps> = ({ instrumentId, analyticalBatchId }) => {
  const [loading, setLoading] = useState(false);
  const [sampleData, setSampleData] = useState<InstrumentSampleData[]>([]);
  const [searchText, setSearchText] = useState('');
  const [viewMode, setViewMode] = useState<ViewMode>('concentrations');

  // Fetch sample data on mount or when filters change
  useEffect(() => {
    loadSampleData();
  }, [instrumentId, analyticalBatchId]);

  const loadSampleData = async () => {
    try {
      setLoading(true);
      console.log('SampleDataTab: Loading sample data with filters:', {
        instrumentId,
        analyticalBatchId
      });

      const request: FetchSampleDataRequest = {
        instrumentId,
        analyticalBatchId,
      };

      const data = await fetchInstrumentSampleData(request);

      console.log('SampleDataTab: Received data from API:', {
        sampleCount: data?.length ?? 0,
        firstSample: data?.[0],
        hasAnalyteResults: data?.[0]?.analyteResults ? Object.keys(data[0].analyteResults).length : 0
      });

      setSampleData(data);
    } catch (error) {
      message.error('Failed to load sample data');
      console.error('Error loading sample data:', error);
      console.error('Error details:', {
        message: error instanceof Error ? error.message : 'Unknown error',
        response: (error as any)?.response?.data
      });
    } finally {
      setLoading(false);
    }
  };

  // Filter data based on search text
  const filteredData = useMemo(() => {
    if (!searchText) return sampleData;

    const searchLower = searchText.toLowerCase();
    return sampleData.filter(sample =>
      sample.labSampleNr.toLowerCase().includes(searchLower) ||
      sample.fileName.toLowerCase().includes(searchLower) ||
      sample.clientName?.toLowerCase().includes(searchLower)
    );
  }, [sampleData, searchText]);

  // Get all unique analyte names from the data
  const analyteNames = useMemo(() => {
    const names = new Set<string>();
    sampleData.forEach(sample => {
      Object.keys(sample.analyteResults).forEach(name => names.add(name));
    });
    return Array.from(names).sort();
  }, [sampleData]);

  // Format number with proper rounding
  const formatNumber = (value: number | null | undefined): string => {
    if (value === null || value === undefined) return 'ND';

    // Apply significant figures and rounding rules
    // For now, using 3 decimal places - this should be configurable based on business rules
    return value.toFixed(3);
  };

  // Get cell value based on view mode
  const getCellValue = (sample: InstrumentSampleData, analyteName: string): string => {
    const result = sample.analyteResults[analyteName];

    if (!result) return '-';
    if (result.isNonDetect) return 'ND';

    switch (viewMode) {
      case 'concentrations':
        return formatNumber(result.measuredResult);
      case 'peakAreas':
        return formatNumber(result.peakArea);
      case 'peakHeights':
        return formatNumber(result.peakHeight);
      case 'sequence':
        return result.rawMeasuredResult || '-';
      default:
        return formatNumber(result.measuredResult);
    }
  };

  // Build table columns
  const columns: ColumnsType<InstrumentSampleData> = useMemo(() => {
    // Fixed columns matching the mockup exactly
    const fixedColumns: ColumnsType<InstrumentSampleData> = [
      {
        title: 'SAMPLE ID',
        dataIndex: 'labSampleNr',
        key: 'labSampleNr',
        fixed: 'left',
        width: 180,
        sorter: (a, b) => a.labSampleNr.localeCompare(b.labSampleNr),
        render: (text) => <span style={{ fontWeight: 500 }}>{text}</span>,
      },
      {
        title: 'FILE NAME',
        dataIndex: 'fileName',
        key: 'fileName',
        width: 320,
        ellipsis: true,
        render: (text) => (
          <span style={{ fontSize: '13px' }}>
            📄 {text}
          </span>
        ),
      },
      {
        title: 'CLIENT',
        dataIndex: 'clientName',
        key: 'clientName',
        width: 220,
        ellipsis: true,
      },
      {
        title: 'WEIGHT (G)',
        dataIndex: 'sampleWeightG',
        key: 'sampleWeightG',
        width: 110,
        align: 'right',
        render: (value) => formatNumber(value),
      },
      {
        title: 'EV (ML)',
        dataIndex: 'volumeML',
        key: 'volumeML',
        width: 90,
        align: 'right',
        render: (value) => formatNumber(value),
      },
      {
        title: 'DF',
        dataIndex: 'dilution',
        key: 'dilution',
        width: 70,
        align: 'right',
        render: (value) => formatNumber(value),
      },
    ];

    // Dynamic analyte columns - using exact formatting from mockup
    const analyteColumns: ColumnsType<InstrumentSampleData> = analyteNames.map(analyteName => ({
      title: analyteName.toUpperCase().replace(/-/g, '-'),
      key: analyteName,
      width: 140,
      align: 'right' as const,
      render: (_, record) => {
        const value = getCellValue(record, analyteName);
        return (
          <span style={{
            color: value === 'ND' ? '#999' : 'inherit',
            fontWeight: value === 'ND' ? 'normal' : 400
          }}>
            {value}
          </span>
        );
      },
    }));

    return [...fixedColumns, ...analyteColumns];
  }, [analyteNames, viewMode]);

  const handleExportCSV = () => {
    // TODO: Implement CSV export
    message.info('CSV export coming soon');
  };

  return (
    <div style={{
      padding: '24px',
      background: '#fff',
      minHeight: 'calc(100vh - 200px)'
    }}>
      {/* Header Section - matches mockup */}
      <div style={{ marginBottom: 20 }}>
        <Text strong style={{ fontSize: 18, color: '#262626' }}>Raw Data Review</Text>
        <div style={{ marginTop: 4 }}>
          <Text type="secondary" style={{ fontSize: 13 }}>
            Complete sample data from raw instrument files • {sampleData.length} samples
          </Text>
        </div>
      </div>

      {/* Controls Section - exact layout from mockup */}
      <div style={{
        marginBottom: 20,
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        gap: 16
      }}>
        {/* Search - left side */}
        <Input
          placeholder="Search by sample ID, client, or file..."
          prefix={<SearchOutlined style={{ color: '#bfbfbf' }} />}
          value={searchText}
          onChange={(e) => setSearchText(e.target.value)}
          style={{
            width: 380,
            height: 36,
            borderRadius: 4
          }}
          allowClear
        />

        {/* Right side controls */}
        <Space size={12}>
          {/* View Mode Buttons */}
          <Button
            type={viewMode === 'concentrations' ? 'primary' : 'default'}
            onClick={() => setViewMode('concentrations')}
            style={{ height: 36 }}
          >
            Concentrations
          </Button>
          <Button
            type={viewMode === 'peakAreas' ? 'primary' : 'default'}
            onClick={() => setViewMode('peakAreas')}
            style={{ height: 36 }}
          >
            Peak Areas
          </Button>
          <Button
            type={viewMode === 'peakHeights' ? 'primary' : 'default'}
            onClick={() => setViewMode('peakHeights')}
            style={{ height: 36 }}
          >
            Peak Heights
          </Button>

          {/* Sequence Dropdown */}
          <Dropdown
            menu={{
              items: [
                { key: 'sequence', label: 'Sequence Data' },
              ],
            }}
            trigger={['click']}
          >
            <Button style={{ height: 36 }}>
              Sequence <DownOutlined />
            </Button>
          </Dropdown>

          {/* Export CSV Button */}
          <Button
            type="primary"
            icon={<DownloadOutlined />}
            onClick={handleExportCSV}
            style={{ height: 36 }}
          >
            Export CSV
          </Button>
        </Space>
      </div>

      {/* Table - exact styling from mockup */}
      <Spin spinning={loading}>
        <Table
          columns={columns}
          dataSource={filteredData}
          rowKey="instrumentSampleId"
          scroll={{ x: 'max-content', y: 'calc(100vh - 400px)' }}
          pagination={false}
          size="small"
          bordered
          sticky={{ offsetHeader: 0 }}
          style={{
            fontSize: '13px'
          }}
          rowClassName={(_, index) =>
            index % 2 === 0 ? 'table-row-light' : 'table-row-dark'
          }
        />
      </Spin>

      {/* Add custom CSS for alternating row colors */}
      <style>{`
        .table-row-light {
          background-color: #ffffff;
        }
        .table-row-dark {
          background-color: #fafafa;
        }
        .ant-table-thead > tr > th {
          background-color: #f5f5f5 !important;
          color: #595959 !important;
          font-weight: 600 !important;
          font-size: 12px !important;
          text-transform: uppercase;
          border-bottom: 2px solid #d9d9d9 !important;
          padding: 12px 8px !important;
        }
        .ant-table-tbody > tr > td {
          padding: 10px 8px !important;
          font-size: 13px !important;
        }
        .ant-table-cell-fix-left {
          background-color: #fafafa !important;
        }
        .ant-table-tbody > tr:hover > td {
          background-color: #e6f7ff !important;
        }
      `}</style>
    </div>
  );
};

export default SampleDataTab;
