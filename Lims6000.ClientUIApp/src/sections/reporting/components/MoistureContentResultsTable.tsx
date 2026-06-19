import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Table, Button, Typography, Space, Spin, Alert } from 'antd';
import type { ColumnsType } from 'antd/es/table';
import { MoistureContentResultsRs, MoistureContentAnalyteRs } from '../types/moistureContentTypes';
import { createMoistureContentService } from '../services/moistureContentService';
import { useLabContext } from '../../admin/auth/useLabContext';
import { apiClient } from '../../../api/client';

const { Text, Title } = Typography;

interface MoistureContentResultsTableProps {
    sampleId: number;
}

const MoistureContentResultsTable: React.FC<MoistureContentResultsTableProps> = ({
    sampleId
}) => {
    const { currentLab } = useLabContext();
    const [data, setData] = useState<MoistureContentResultsRs | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    const moistureContentService = useMemo(() => {
        return createMoistureContentService(apiClient);
    }, []);
    
    const fetchMoistureContentResults = useCallback(async () => {
        if (!sampleId) {
            return;
        }

        try {
            setLoading(true);
            setError(null);

            const results = await moistureContentService.getMoistureContentResults(sampleId);
            setData(results);
            
        } catch (err: any) {
            setError(err.message || 'Failed to load moisture content results');
        } finally {
            setLoading(false);
        }
    }, [sampleId, currentLab?.labId, moistureContentService]);
    
    useEffect(() => {
        fetchMoistureContentResults();
    }, [fetchMoistureContentResults]);
    
    const getStatusColor = useCallback((status: string | null | undefined): string => {
        if (!status) return '#faad14'; // Default color for null/undefined (pending status)
        
        switch (status.toUpperCase()) {
            case 'PASS': return '#52c41a';
            case 'FAIL': return '#ff4d4f';
            case 'PASSED': return '#52c41a';
            case 'FAILED': return '#ff4d4f';
            case 'COMPLETE': return '#52c41a';
            case 'NO RESULTS':
            case 'MISSING RESULTS':
            case 'PARTIAL RESULTS':
            case 'PENDING': return '#faad14';
            case 'OFF-TARGET': return '#ff7a00';
            default: return '#666';
        }
    }, []);
    
    const formatResult = useCallback((value: number | null | undefined): string => {
        return value !== null && value !== undefined ? value.toFixed(2) : 'N/A';
    }, []);
    
    const columns: ColumnsType<MoistureContentAnalyteRs> = [
        {
            title: 'TEST',
            dataIndex: 'analyteName',
            key: 'analyte',
            width: '30%',
            render: (text: string) => (
                <Text style={{ fontWeight: 'normal' }}>{text}</Text>
            )
        },
        {
            title: 'LOQ (%)',
            key: 'loq',
            width: '15%',
            align: 'center' as const,
            render: (_, record: MoistureContentAnalyteRs) => (
                <Text>{formatResult(record.loqPercent)}</Text>
            )
        },
        {
            title: 'LIMIT (%)',
            key: 'limit',
            width: '15%',
            align: 'center' as const,
            render: (_, record: MoistureContentAnalyteRs) => (
                <Text>{formatResult(record.limitPercent)}</Text>
            )
        },
        {
            title: 'RESULT (%)',
            key: 'result',
            width: '15%',
            align: 'center' as const,
            render: (_, record: MoistureContentAnalyteRs) => (
                <Text>{formatResult(record.resultPercent)}</Text>
            )
        },
        {
            title: 'STATUS',
            dataIndex: 'status',
            key: 'status',
            width: 100,
            align: 'center' as const,
            render: (status: string | null) => (
                <Text style={{
                    color: getStatusColor(status),
                    fontWeight: 'bold'
                }}>
                    {status || ''}
                </Text>
            )
        }
    ];
    
    if (loading) {
        return (
            <div style={{ padding: '20px', textAlign: 'center' }}>
                <Spin size="large" />
                <div style={{ marginTop: '16px' }}>
                    <Text type="secondary">Loading moisture content results...</Text>
                </div>
            </div>
        );
    }
    
    if (error) {
        return (
            <div style={{ padding: '20px' }}>
                <Alert
                    message="Error Loading Results"
                    description={error}
                    type="error"
                    showIcon
                    action={
                        <Button size="small" onClick={fetchMoistureContentResults}>
                            Retry
                        </Button>
                    }
                />
            </div>
        );
    }
    
    if (!data?.hasResults) {
        return (
            <div style={{ padding: '20px', textAlign: 'center' }}>
                <Text type="secondary">No moisture content results available for this sample</Text>
            </div>
        );
    }
    
    return (
        <div style={{ padding: '16px', backgroundColor: '#fff' }}>
            {/* Header with status */}
            <div style={{ 
                display: 'flex', 
                justifyContent: 'space-between', 
                alignItems: 'center', 
                marginBottom: '16px' 
            }}>
                <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
                    <Title level={4} style={{ margin: 0 }}>Moisture Content</Title>
                </div>
                
                <Text style={{ 
                    color: getStatusColor(data.overallStatus), 
                    fontSize: '18px', 
                    fontWeight: 'bold' 
                }}>
                    {data.overallStatus}
                </Text>
            </div>
            
            
            {/* Results Table */}
            <Table
                columns={columns}
                dataSource={data.analytes}
                pagination={false}
                size="small"
                rowKey="analyteId"
                tableLayout="fixed"
                style={{ backgroundColor: '#fff' }}
                className="moisture-content-results-table"
            />
            
            <style>{`
                :global(.moisture-content-results-table .ant-table-tbody > tr > td) {
                    border-bottom: 1px solid #f0f0f0;
                }
                :global(.moisture-content-results-table .ant-table-thead > tr > th) {
                    background-color: #fafafa;
                    font-weight: 600;
                    border-bottom: 2px solid #f0f0f0;
                }
                :global(.moisture-content-results-table .ant-table-thead > tr > th:first-child) {
                    text-align: left;
                }
                :global(.moisture-content-results-table) {
                    border: 1px solid #f0f0f0;
                    border-radius: 6px;
                }
            `}</style>
            
        </div>
    );
};

export default MoistureContentResultsTable;