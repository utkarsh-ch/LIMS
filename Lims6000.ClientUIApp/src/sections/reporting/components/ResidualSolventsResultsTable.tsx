import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Table, Button, Typography, Spin, Alert } from 'antd';
import type { ColumnsType } from 'antd/es/table';
import { ResidualSolventsResultsRs, ResidualSolventAnalyteRs } from '../types/residualSolventsTypes';
import { createResidualSolventsService } from '../services/residualSolventsService';
import { useLabContext } from '../../admin/auth/useLabContext';
import { apiClient } from '../../../api/client';

const { Text, Title } = Typography;

interface ResidualSolventsResultsTableProps {
    sampleId: number;
}

const ResidualSolventsResultsTable: React.FC<ResidualSolventsResultsTableProps> = ({ sampleId }) => {
    const { currentLab } = useLabContext();
    const [data, setData] = useState<ResidualSolventsResultsRs | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    const residualSolventsService = useMemo(() => {
        return createResidualSolventsService(apiClient);
    }, []);

    const fetchResidualSolventsResults = useCallback(async () => {
        if (!sampleId) return;

        try {
            setLoading(true);
            setError(null);

            const results = await residualSolventsService.getResidualSolventsResults(sampleId);
            setData(results);
        } catch (err: any) {
            setError(err.message || 'Failed to load residual solvents results');
        } finally {
            setLoading(false);
        }
    }, [sampleId, currentLab?.labId, residualSolventsService]);

    useEffect(() => {
        fetchResidualSolventsResults();
    }, [fetchResidualSolventsResults]);

    const getStatusColor = useCallback((status: string | null | undefined): string => {
        if (!status) return '#faad14';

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

    const columns: ColumnsType<ResidualSolventAnalyteRs> = [
        {
            title: 'ANALYTE',
            dataIndex: 'analyteName',
            key: 'analyte',
            width: '40%',
            render: (text: string) => (
                <Text>{text}</Text>
            )
        },
        {
            title: 'RESULT (PPM)',
            key: 'result',
            width: '20%',
            align: 'center' as const,
            render: (_, record: ResidualSolventAnalyteRs) => (
                <Text>{formatResult(record.resultPpm)}</Text>
            )
        },
        {
            title: 'LIMIT (PPM)',
            key: 'limit',
            width: '20%',
            align: 'center' as const,
            render: (_, record: ResidualSolventAnalyteRs) => (
                <Text>{formatResult(record.limitPpm)}</Text>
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
                    <Text type="secondary">Loading residual solvents results...</Text>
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
                    action={<Button size="small" onClick={fetchResidualSolventsResults}>Retry</Button>}
                />
            </div>
        );
    }

    if (!data?.hasResults) {
        return (
            <div style={{ padding: '20px', textAlign: 'center' }}>
                <Text type="secondary">No residual solvents results available for this sample</Text>
            </div>
        );
    }

    return (
        <div style={{ padding: '16px', backgroundColor: '#fff' }}>
            <div style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                marginBottom: '16px'
            }}>
                <Title level={4} style={{ margin: 0 }}>Residual Solvents</Title>

                <Text style={{
                    color: getStatusColor(data.overallStatus),
                    fontSize: '18px',
                    fontWeight: 'bold'
                }}>
                    {data.overallStatus}
                </Text>
            </div>

            <Table
                columns={columns}
                dataSource={data.analytes}
                pagination={false}
                size="small"
                rowKey="analyteName"
                tableLayout="fixed"
                style={{ backgroundColor: '#fff' }}
                className="residual-solvents-results-table"
            />
        </div>
    );
};

export default ResidualSolventsResultsTable;
