import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Table, Button, Typography, Space, Spin, Alert } from 'antd';
import type { ColumnsType } from 'antd/es/table';
import { WaterActivityResultsRs, WaterActivityAnalyteRs } from '../types';
import { createWaterActivityService } from '../services/waterActivityService';
import { useLabContext } from '../../admin/auth/useLabContext';
import { apiClient } from '../../../api/client';

const { Text, Title } = Typography;

interface WaterActivityResultsTableProps {
    sampleId: number;
}

const WaterActivityResultsTable: React.FC<WaterActivityResultsTableProps> = ({ 
    sampleId 
}) => {
    const { currentLab } = useLabContext();
    const [data, setData] = useState<WaterActivityResultsRs | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    const waterActivityService = useMemo(() => {
        return createWaterActivityService(apiClient);
    }, []);
    
    const fetchWaterActivityResults = useCallback(async () => {
        if (!sampleId) {
            return;
        }
        
        try {
            setLoading(true);
            setError(null);
            
            const results = await waterActivityService.getWaterActivityResults(sampleId);
            setData(results);
            
        } catch (err: any) {
            setError(err.message || 'Failed to load water activity results');
        } finally {
            setLoading(false);
        }
    }, [sampleId, currentLab?.labId, waterActivityService]);
    
    useEffect(() => {
        fetchWaterActivityResults();
    }, [fetchWaterActivityResults]);
    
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
        return value !== null && value !== undefined ? value.toFixed(3) : 'N/A';
    }, []);
    
    const columns: ColumnsType<WaterActivityAnalyteRs> = [
        {
            title: 'TEST',
            dataIndex: 'analyteName',
            key: 'analyte',
            width: '30%',
            render: (text: string) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {text}
                </Text>
            )
        },
        {
            title: 'RESULT (aw)',
            key: 'result',
            width: '15%',
            align: 'center' as const,
            render: (_, record: WaterActivityAnalyteRs) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {formatResult(record.averageResult)}
                </Text>
            )
        },
        {
            title: 'LIMIT (aw)',
            key: 'limit',
            width: '15%',
            align: 'center' as const,
            render: (_, record: WaterActivityAnalyteRs) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {formatResult(record.limit)}
                </Text>
            )
        },
        {
            title: 'LLOQ (aw)',
            key: 'lloq',
            width: '15%',
            align: 'center' as const,
            render: (_, record: WaterActivityAnalyteRs) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {formatResult(record.lLoq)}
                </Text>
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
                    <Text type="secondary">Loading water activity results...</Text>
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
                        <Button size="small" onClick={fetchWaterActivityResults}>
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
                <Text type="secondary">No water activity results available for this sample</Text>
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
                    <Title level={4} style={{ margin: 0 }}>Water Activity</Title>
                </div>
                
                <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
                    <Text style={{ 
                        color: getStatusColor(data.overallStatus), 
                        fontSize: '18px', 
                        fontWeight: 'bold' 
                    }}>
                        {data.overallStatus}
                    </Text>
                </div>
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
                className="water-activity-results-table"
            />
            
            <style>{`
                :global(.water-activity-results-table .ant-table-tbody > tr > td) {
                    border-bottom: 1px solid #f0f0f0;
                }
                :global(.water-activity-results-table .ant-table-thead > tr > th) {
                    background-color: #fafafa;
                    font-weight: 600;
                }
            `}</style>
        </div>
    );
};

export default WaterActivityResultsTable;