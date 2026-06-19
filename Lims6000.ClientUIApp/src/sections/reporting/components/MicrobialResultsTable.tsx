import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Table, Button, Typography, Space, Spin, Alert } from 'antd';
import type { ColumnsType } from 'antd/es/table';
import { MicrobialsResultsRs, MicrobialAnalyteRs } from '../types';
import { createMicrobialsService } from '../services/microbialsService';
import { useLabContext } from '../../admin/auth/useLabContext';
import { apiClient } from '../../../api/client';

const { Text, Title } = Typography;

interface MicrobialResultsTableProps {
    sampleId: number;
}

const MicrobialResultsTable: React.FC<MicrobialResultsTableProps> = ({ 
    sampleId 
}) => {
    const { currentLab } = useLabContext();
    const [data, setData] = useState<MicrobialsResultsRs | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    
    const microbialsService = useMemo(() => {
        return createMicrobialsService(apiClient);
    }, []);
    
    const fetchMicrobialResults = useCallback(async () => {
        if (!sampleId) {
            return;
        }
        
        try {
            setLoading(true);
            setError(null);
            
            const results = await microbialsService.getMicrobialsResults(sampleId);
            setData(results);
            
        } catch (err: any) {
            setError(err.message || 'Failed to load microbial results');
        } finally {
            setLoading(false);
        }
    }, [sampleId, currentLab?.labId, microbialsService]);
    
    useEffect(() => {
        fetchMicrobialResults();
    }, [fetchMicrobialResults]);
    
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
            case 'TESTED': return '#faad14'; // Keep this for microbials
            case 'OFF-TARGET': return '#ff7a00';
            default: return '#666';
        }
    }, []);
    
    const columns: ColumnsType<MicrobialAnalyteRs> = [
        {
            title: 'TEST',
            dataIndex: 'testName',
            key: 'test',
            width: '40%',
            render: (text: string) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {text}
                </Text>
            )
        },
        {
            title: 'STATUS',
            dataIndex: 'status',
            key: 'status',
            width: '15%',
            align: 'center' as const,
            render: (status: string) => (
                <Text style={{
                    color: getStatusColor(status),
                    fontWeight: 'bold'
                }}>
                    {status || 'N/A'}
                </Text>
            )
        },
        {
            title: 'RESULT (CFU/G)',
            dataIndex: 'result',
            key: 'result',
            width: '20%',
            align: 'center' as const,
            render: (result: string) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {result || 'N/A'}
                </Text>
            )
        },
        {
            title: 'ANALYST',
            dataIndex: 'analyst',
            key: 'analyst',
            width: '25%',
            align: 'center' as const,
            render: (analyst: string | null) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {analyst || ''}
                </Text>
            )
        },
        {
            title: 'BATCH',
            dataIndex: 'batch',
            key: 'batch',
            width: 130,
            align: 'center' as const,
            render: (batch: string | null) => (
                <Text style={{ fontWeight: 'normal' }}>
                    {batch || ''}
                </Text>
            )
        },
        {
            title: 'READOUT ETA',
            dataIndex: 'readoutEta',
            key: 'readoutEta',
            width: 130,
            align: 'center' as const,
            render: (readoutEta: string) => (
                <Text style={{ fontWeight: 'normal', color: '#888' }}>
                    {readoutEta || 'TBD'}
                </Text>
            )
        }
    ];
    
    if (loading) {
        return (
            <div style={{ padding: '20px', textAlign: 'center' }}>
                <Spin size="large" />
                <div style={{ marginTop: '16px' }}>
                    <Text type="secondary">Loading microbial results...</Text>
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
                        <Button size="small" onClick={fetchMicrobialResults}>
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
                <Text type="secondary">No microbial results available for this sample</Text>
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
                    <Title level={4} style={{ margin: 0 }}>Microbials</Title>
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
                rowKey="testName"
                tableLayout="fixed"
                style={{ backgroundColor: '#fff' }}
                className="microbial-results-table"
            />
            
            <style>{`
                :global(.microbial-results-table .ant-table-tbody > tr > td) {
                    border-bottom: 1px solid #f0f0f0;
                }
                :global(.microbial-results-table .ant-table-thead > tr > th) {
                    background-color: #fafafa;
                    font-weight: 600;
                }
            `}</style>
        </div>
    );
};

export default MicrobialResultsTable;