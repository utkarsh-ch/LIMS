import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Table, Button, Typography, Space, Spin, Alert } from 'antd';
import type { ColumnsType } from 'antd/es/table';
import { CannabinoidResultsRs, CannabinoidAnalyteRs, CannabinoidReplicateRs } from '../types/cannabinoidTypes';
import { createCannabinoidService } from '../services/cannabinoidService';
import { useLabContext } from '../../admin/auth/useLabContext';
import { apiClient } from '../../../api/client';

const { Text, Title } = Typography;

interface CannabinoidResultsTableProps {
    sampleId: number;
    // Future: labId?: number; // Optional override for multi-lab support
}

type UnitType = 'mg/g' | '%';

const CannabinoidResultsTable: React.FC<CannabinoidResultsTableProps> = ({ 
    sampleId 
}) => {
    const { currentLab } = useLabContext();
    const [data, setData] = useState<CannabinoidResultsRs | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const [currentUnit, setCurrentUnit] = useState<UnitType>('mg/g');
    
    const cannabinoidService = useMemo(() => {
        return createCannabinoidService(apiClient);
    }, []);
    
    const fetchCannabinoidResults = useCallback(async () => {
        if (!sampleId) {
            return;
        }
        
        try {
            setLoading(true);
            setError(null);
            
            const results = await cannabinoidService.getCannabinoidResults(sampleId);
            setData(results);
            
        } catch (err: any) {
            setError(err.message || 'Failed to load cannabinoid results');
        } finally {
            setLoading(false);
        }
    }, [sampleId, currentLab?.labId, cannabinoidService]);
    
    useEffect(() => {
        fetchCannabinoidResults();
    }, [fetchCannabinoidResults]);
    
    const handleUnitChange = useCallback((unit: UnitType): void => {
        setCurrentUnit(unit);
    }, []);
    
    const getStatusColor = (status: string): string => {
        switch (status.toUpperCase()) {
            case 'PASS': return '#52c41a';
            case 'FAIL': return '#ff4d4f';
            case 'COMPLETE': return '#52c41a'; // Same green as Pass
            case 'NO RESULTS':
            case 'MISSING RESULTS':
            case 'PARTIAL RESULTS':
            case 'PENDING': return '#faad14';
            case 'OFF-TARGET': return '#ff7a00';
            default: return '#666';
        }
    };
    
    // Calculate max replicates across all analytes
    const maxReplicates = useMemo(() => {
        if (!data?.analytes || data.analytes.length === 0) return 0;
        return Math.max(...data.analytes.map(a => a.replicates?.length || 0));
    }, [data]);

    const formatReplicateResult = useCallback((replicate: { concentrationMgG?: number; concentrationPercent?: number } | undefined): string => {
        if (!replicate) return 'N/A';
        
        const value = currentUnit === 'mg/g' ? replicate.concentrationMgG : replicate.concentrationPercent;
        return value !== null && value !== undefined ? value.toFixed(2) : 'N/A';
    }, [currentUnit]);

    const formatAverageResult = useCallback((analyte: CannabinoidAnalyteRs): string => {
        if (!analyte.averageMgG) return 'N/A';
        
        const value = currentUnit === 'mg/g' ? analyte.averageMgG : analyte.averageMgG / 10;
        return value.toFixed(2);
    }, [currentUnit]);
    
    // Generate dynamic replicate columns with unit toggle support
    const replicateColumns = useMemo(() => {
        const columns = [];
        for (let i = 0; i < maxReplicates; i++) {
            columns.push({
                title: `REP ${i + 1} (${currentUnit.toUpperCase()})`,
                key: `rep${i + 1}`,
                width: 130,
                align: 'center' as const,
                render: (_: any, record: CannabinoidAnalyteRs) => {
                    const replicate = record.replicates?.find(r => r.replicateNumber === i + 1);
                    return (
                        <Text style={{ fontWeight: record.isTotal ? 'bold' : 'normal' }}>
                            {formatReplicateResult(replicate)}
                        </Text>
                    );
                }
            });
        }
        return columns;
    }, [maxReplicates, currentUnit, formatReplicateResult]);

    const columns: ColumnsType<CannabinoidAnalyteRs> = [
        {
            title: 'ANALYTE',
            dataIndex: 'analyteName',
            key: 'analyte',
            width: 280,
            render: (text: string, record: CannabinoidAnalyteRs) => (
                <Text style={{ fontWeight: record.isTotal ? 'bold' : 'normal' }}>
                    {text}
                </Text>
            )
        },
        // Add dynamic replicate columns
        ...replicateColumns,
        {
            title: `REPORTABLE (${currentUnit.toUpperCase()})`,
            key: 'average',
            width: 130,
            align: 'center' as const,
            render: (_, record: CannabinoidAnalyteRs) => (
                <Text style={{ fontWeight: record.isTotal ? 'bold' : 'normal' }}>
                    {formatAverageResult(record)}
                </Text>
            )
        }
    ];
    
    if (loading) {
        return (
            <div style={{ padding: '20px', textAlign: 'center' }}>
                <Spin size="large" />
                <div style={{ marginTop: '16px' }}>
                    <Text type="secondary">Loading cannabinoid results...</Text>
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
                        <Button size="small" onClick={fetchCannabinoidResults}>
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
                <Text type="secondary">No cannabinoid results available for this sample</Text>
            </div>
        );
    }
    
    return (
        <div style={{ padding: '16px', backgroundColor: '#fff' }}>
            {/* Header with status and unit toggle */}
            <div style={{ 
                display: 'flex', 
                justifyContent: 'space-between', 
                alignItems: 'center', 
                marginBottom: '16px' 
            }}>
                <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
                    <Title level={4} style={{ margin: 0 }}>Cannabinoids</Title>
                </div>
                
                <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
                    <Text style={{ 
                        color: getStatusColor(data.overallStatus), 
                        fontSize: '18px', 
                        fontWeight: 'bold' 
                    }}>
                        {data.overallStatus}
                    </Text>
                    
                    <Button.Group>
                        <Button 
                            type={currentUnit === 'mg/g' ? 'primary' : 'default'} 
                            size="small"
                            onClick={() => handleUnitChange('mg/g')}
                        >
                            mg/g
                        </Button>
                        <Button 
                            type={currentUnit === '%' ? 'primary' : 'default'} 
                            size="small"
                            onClick={() => handleUnitChange('%')}
                        >
                            %
                        </Button>
                    </Button.Group>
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
                className="cannabinoid-results-table"
            />
            
            
            <style>{`
                :global(.cannabinoid-results-table .ant-table-tbody > tr > td) {
                    border-bottom: 1px solid #f0f0f0;
                }
                :global(.cannabinoid-results-table .ant-table-thead > tr > th) {
                    background-color: #fafafa;
                    font-weight: 600;
                }
            `}</style>
        </div>
    );
};

export default CannabinoidResultsTable;