import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Table, Button, Typography, Spin, Alert } from 'antd';
import type { ColumnsType } from 'antd/es/table';
import { MycotoxinsResultsRs, MycotoxinAnalyteRs } from '../types';
import { createMycotoxinsService } from '../services/mycotoxinsService';
import { useLabContext } from '../../admin/auth/useLabContext';
import { apiClient } from '../../../api/client';

const { Text, Title } = Typography;

interface MycotoxinsResultsTableProps {
    sampleId: number;
}

const MycotoxinsResultsTable: React.FC<MycotoxinsResultsTableProps> = ({ sampleId }) => {
    const { currentLab } = useLabContext();
    const [data, setData] = useState<MycotoxinsResultsRs | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    const mycotoxinsService = useMemo(() => {
        return createMycotoxinsService(apiClient);
    }, []);
    
    const fetchMycotoxinsResults = useCallback(async () => {
        if (!sampleId) return;
        
        try {
            setLoading(true);
            setError(null);
            
            const results = await mycotoxinsService.getMycotoxinsResults(sampleId);
            setData(results);
        } catch (err: any) {
            setError(err.message || 'Failed to load mycotoxins results');
        } finally {
            setLoading(false);
        }
    }, [sampleId, mycotoxinsService]);
    
    useEffect(() => {
        fetchMycotoxinsResults();
    }, [fetchMycotoxinsResults]);
    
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
    
    const columns: ColumnsType<MycotoxinAnalyteRs> = [
        {
            title: 'ANALYTE',
            dataIndex: 'analyteName',
            key: 'analyte',
            width: '40%',
            render: (text: string) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {text}
                </Text>
            )
        },
        {
            title: 'RESULT (PPM)',
            dataIndex: 'resultPpm',
            key: 'resultPpm',
            width: '20%',
            align: 'center' as const,
            render: (result: number | null) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {result?.toFixed(3) || ''}
                </Text>
            )
        },
        {
            title: 'LIMIT (PPM)',
            dataIndex: 'limitPpm',
            key: 'limitPpm',
            width: '20%',
            align: 'center' as const,
            render: (limit: number | null) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {limit?.toFixed(3) || ''}
                </Text>
            )
        },
        {
            title: 'STATUS',
            dataIndex: 'status',
            key: 'status',
            width: '20%',
            align: 'center' as const,
            render: (status: string | null) => (
                <Text style={{
                    color: getStatusColor(status || ''),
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
                    <Text type="secondary">Loading mycotoxins results...</Text>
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
                    action={<Button size="small" onClick={fetchMycotoxinsResults}>Retry</Button>}
                />
            </div>
        );
    }
    
    if (!data?.hasResults) {
        return (
            <div style={{ padding: '20px', textAlign: 'center' }}>
                <Text type="secondary">No mycotoxins results available for this sample</Text>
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
                    <Title level={4} style={{ margin: 0 }}>Mycotoxins</Title>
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
            
            <Table
                columns={columns}
                dataSource={data.analytes}
                pagination={false}
                size="small"
                rowKey="analyteName"
                tableLayout="fixed"
                style={{ backgroundColor: '#fff' }}
                className="mycotoxins-results-table"
            />
            
            <style>{`
                :global(.mycotoxins-results-table .ant-table-tbody > tr > td) {
                    border-bottom: 1px solid #f0f0f0;
                }
                :global(.mycotoxins-results-table .ant-table-thead > tr > th) {
                    background-color: #fafafa;
                    font-weight: 600;
                }
            `}</style>
        </div>
    );
};

export default MycotoxinsResultsTable;