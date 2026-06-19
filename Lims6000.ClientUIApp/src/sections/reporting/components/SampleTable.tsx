import React, { useState, useCallback, useMemo } from 'react';
import { Table, Tabs, Button, Space, Tooltip, Card, Row, Col, Typography, Descriptions, Divider } from 'antd';
import { EyeOutlined, FileTextOutlined, DownOutlined, RightOutlined } from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import { SampleQueueRs, AssayBadgeRs, AssayTypes } from '../types';
import GenerateReportsPreviewModal from './GenerateReportsPreviewModal';
import CannabinoidResultsTable from './CannabinoidResultsTable';
import ForeignMatterResultsTable from './ForeignMatterResultsTable';
import HeavyMetalsResultsTable from './HeavyMetalsResultsTable';
import WaterActivityResultsTable from './WaterActivityResultsTable';
import MoistureContentResultsTable from './MoistureContentResultsTable';
import MycotoxinsResultsTable from './MycotoxinsResultsTable';
import PesticidesResultsTable from './PesticidesResultsTable';
import TerpenesResultsTable from './TerpenesResultsTable';
import MicrobialResultsTable from './MicrobialResultsTable';
import ResidualSolventsResultsTable from './ResidualSolventsResultsTable';
import { useLabContext } from '../../admin/auth/useLabContext';

const { Text, Title } = Typography;
const { TabPane } = Tabs;

interface SampleTableProps {
    samples: SampleQueueRs[];
    loading?: boolean;
    pagination: {
        current: number;
        pageSize: number;
        total: number;
        onChange: (page: number, pageSize?: number) => void;
    };
    onViewSample: (sampleId: number) => void;
    onReportSample: (sampleId: number) => void;
    activeTab: string;
    selectedSamples?: number[];
    onSelectionChange?: (selectedSampleIds: number[]) => void;
}

// Removed CannabinoidResult and UnitType - now handled by CannabinoidResultsTable component

const SampleTable: React.FC<SampleTableProps> = ({
    samples,
    loading = false,
    pagination,
    onViewSample,
    onReportSample,
    activeTab,
    selectedSamples = [],
    onSelectionChange
}) => {
    const { currentLab } = useLabContext();
    const [reportModalVisible, setReportModalVisible] = useState<boolean>(false);
    const [selectedSampleForReport, setSelectedSampleForReport] = useState<number | null>(null);
    // Removed currentUnits state - now handled by CannabinoidResultsTable component

    const handleReportClick = useCallback((sampleId: number): void => {
        setSelectedSampleForReport(sampleId);
        setReportModalVisible(true);
    }, []);

    const handleCloseReportModal = useCallback((): void => {
        setReportModalVisible(false);
        setSelectedSampleForReport(null);
    }, []);

    // Removed handleUnitChange - now handled by CannabinoidResultsTable component

    const renderOverviewContent = useCallback((record: SampleQueueRs): React.ReactElement => {
        if (!record) {
            return (
                <div style={{ padding: '16px 0', textAlign: 'center' }}>
                    <Text type="secondary">No sample data available</Text>
                </div>
            );
        }

        const sampleId = record.sampleId_Display || 'N/A';
        const metrcTag = record.metrcTag || 'N/A';
        const manifestNumber = record.manifestNumber || 'N/A';
        const productType = record.product || 'N/A';
        const reportableAssays = record.assays?.length 
            ? record.assays.map(assay => assay.name).join(', ') 
            : 'N/A';

        return (
            <div style={{ padding: '16px 0' }}>
                <Row gutter={[24, 16]} style={{ marginBottom: '24px' }}>
                    <Col span={8}>
                        <div>
                            <Text strong style={{ 
                                color: '#666', 
                                fontSize: '11px', 
                                textTransform: 'uppercase', 
                                letterSpacing: '0.5px' 
                            }}>
                                SAMPLE ID
                            </Text>
                            <br />
                            <Text strong style={{ fontSize: '14px' }}>{sampleId}</Text>
                        </div>
                        <div style={{ marginTop: '16px' }}>
                            <Text strong style={{ 
                                color: '#666', 
                                fontSize: '11px', 
                                textTransform: 'uppercase', 
                                letterSpacing: '0.5px' 
                            }}>
                                METRC TAG
                            </Text>
                            <br />
                            <Text code style={{ fontSize: '12px' }}>{metrcTag}</Text>
                        </div>
                    </Col>
                    <Col span={8}>
                        <div>
                            <Text strong style={{ 
                                color: '#666', 
                                fontSize: '11px', 
                                textTransform: 'uppercase', 
                                letterSpacing: '0.5px' 
                            }}>
                                MANIFEST NUMBER
                            </Text>
                            <br />
                            <Text style={{ fontSize: '14px' }}>{manifestNumber}</Text>
                        </div>
                        <div style={{ marginTop: '16px' }}>
                            <Text strong style={{ 
                                color: '#666', 
                                fontSize: '11px', 
                                textTransform: 'uppercase', 
                                letterSpacing: '0.5px' 
                            }}>
                                CC ORDER VERIFIED
                            </Text>
                            <br />
                            <Text style={{ fontSize: '14px' }}>Yes</Text>
                        </div>
                    </Col>
                    <Col span={8}>
                        <div>
                            <Text strong style={{ 
                                color: '#666', 
                                fontSize: '11px', 
                                textTransform: 'uppercase', 
                                letterSpacing: '0.5px' 
                            }}>
                                PRODUCT TYPE
                            </Text>
                            <br />
                            <Text style={{ fontSize: '14px' }}>{productType}</Text>
                        </div>
                        <div style={{ marginTop: '16px' }}>
                            <Text strong style={{ 
                                color: '#666', 
                                fontSize: '11px', 
                                textTransform: 'uppercase', 
                                letterSpacing: '0.5px' 
                            }}>
                                REPORTABLE ASSAYS
                            </Text>
                            <br />
                            <Text style={{ fontSize: '14px' }}>{reportableAssays}</Text>
                        </div>
                    </Col>
                </Row>

                {record.assays?.some(assay => assay.code === 'POT' && assay.potencyResults) && (
                    <div style={{ marginBottom: '24px' }}>
                        <Text strong style={{ 
                            color: '#666', 
                            fontSize: '11px', 
                            textTransform: 'uppercase', 
                            letterSpacing: '0.5px' 
                        }}>
                            POTENCY TARGETS
                        </Text>
                        <Row gutter={[48, 16]} style={{ marginTop: '12px' }}>
                            {record.assays
                                .find(assay => assay.code === 'POT')
                                ?.potencyResults?.analytes?.map((analyte, index) => (
                                    <Col span={12} key={`${record.sampleId}-potency-${index}`}>
                                        <div style={{ 
                                            backgroundColor: '#f8f9fa', 
                                            padding: '12px', 
                                            borderRadius: '4px' 
                                        }}>
                                            <Text strong style={{ fontSize: '14px' }}>
                                                {analyte.analyteName || 'Unknown'}
                                            </Text>
                                            <br />
                                            <Text type="secondary" style={{ fontSize: '13px' }}>
                                                {analyte.reportablePercent ? `${analyte.reportablePercent}%` : 'Pending'}
                                            </Text>
                                        </div>
                                    </Col>
                                )) || []
                            }
                        </Row>
                    </div>
                )}
            </div>
        );
    }, []);

    const renderPlaceholderContent = useCallback((assay: AssayBadgeRs): React.ReactElement => {
        try {
            const assayName = assay?.name || 'Unknown assay';
            const assayStatus = assay?.status || 'Unknown';

            return (
                <div style={{ padding: '20px', textAlign: 'center', color: '#999' }}>
                    <Text type="secondary">{assayName} tab content - Coming soon</Text>
                </div>
            );
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="secondary">Content coming soon</Text>
                </div>
            );
        }
    }, []);

    // Removed cannabinoidResults mock data and createCannabinoidColumns - now handled by CannabinoidResultsTable component

    const renderForeignMatterContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for foreign matter results</Text>
                    </div>
                );
            }

            // Use the foreign matter results component
            return <ForeignMatterResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading foreign matter results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderHeavyMetalsContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for heavy metals results</Text>
                    </div>
                );
            }

            // Use the heavy metals results component
            return <HeavyMetalsResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading heavy metals results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderCannabinoidContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {

            if (!sample || !sample.sampleId) {

                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for potency results</Text>
                    </div>
                );
            }

            // Use the new real cannabinoid results component
            return <CannabinoidResultsTable sampleId={sample.sampleId} />;
        } catch (error) {

            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading potency results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderWaterActivityContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for water activity results</Text>
                    </div>
                );
            }

            return <WaterActivityResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading water activity results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderMoistureContentContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for moisture content results</Text>
                    </div>
                );
            }

            return <MoistureContentResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading moisture content results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderMycotoxinsContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for mycotoxins results</Text>
                    </div>
                );
            }

            return <MycotoxinsResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading mycotoxins results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderPesticidesContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for pesticides results</Text>
                    </div>
                );
            }

            return <PesticidesResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading pesticides results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderTerpenesContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for terpenes results</Text>
                    </div>
                );
            }

            return <TerpenesResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading terpenes results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderMicrobialContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for microbial results</Text>
                    </div>
                );
            }

            return <MicrobialResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading microbial results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderResidualSolventsContent = useCallback((sample: SampleQueueRs, assay: AssayBadgeRs): React.ReactElement => {
        try {
            if (!sample || !sample.sampleId) {
                return (
                    <div style={{ padding: '20px', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available for residual solvents results</Text>
                    </div>
                );
            }

            return <ResidualSolventsResultsTable sampleId={sample.sampleId} />;
        } catch (error) {
            return (
                <div style={{ padding: '20px', textAlign: 'center' }}>
                    <Text type="danger">Error loading residual solvents results. Please try again.</Text>
                </div>
            );
        }
    }, []);

    const renderExpandedRow = useCallback((record: SampleQueueRs): React.ReactElement => {
        try {
            if (!record) {
                return (
                    <div style={{ padding: '16px', backgroundColor: '#fafafa', textAlign: 'center' }}>
                        <Text type="secondary">No sample data available</Text>
                    </div>
                );
            }

            const assays = Array.isArray(record.assays) ? record.assays : [];

            return (
                <div style={{ padding: '16px', backgroundColor: '#fafafa' }}>
                    <Tabs defaultActiveKey="overview" size="small">
                        <TabPane tab="Overview" key={`overview-${record.sampleId}`}>
                            {renderOverviewContent(record)}
                        </TabPane>
                        {assays.map((assay, index) => (
                            <TabPane 
                                tab={assay.name || 'Unknown'} 
                                key={`${record.sampleId}-${assay.code || 'unknown'}-${index}`}
                            >
                                {(() => {
                                    
                                    // Use AssayType for more reliable detection
                                    switch (assay.assayType) {
                                        case AssayTypes.Cannabinoid:
                                            return renderCannabinoidContent(record, assay);
                                        
                                        case AssayTypes.ForeignMatter:
                                            return renderForeignMatterContent(record, assay);
                                        
                                        case AssayTypes.HeavyMetals:
                                            return renderHeavyMetalsContent(record, assay);
                                        
                                        case AssayTypes.Pesticides:
                                            return renderPesticidesContent(record, assay);
                                        
                                        case AssayTypes.Microbial:
                                            return renderMicrobialContent(record, assay);
                                        
                                        case AssayTypes.Terpenes:
                                            return renderTerpenesContent(record, assay);
                                        
                                        case AssayTypes.Mycotoxins:
                                            return renderMycotoxinsContent(record, assay);
                                        
                                        case AssayTypes.ResidualSolvents:
                                            return renderResidualSolventsContent(record, assay);
                                        
                                        case AssayTypes.WaterActivity:
                                            return renderWaterActivityContent(record, assay);

                                        case AssayTypes.MoistureContent:
                                            return renderMoistureContentContent(record, assay);
                                        
                                        default:
                                            return renderPlaceholderContent(assay);
                                    }
                                })()}
                            </TabPane>
                        ))}
                    </Tabs>
                </div>
            );
        } catch (error) {
            return (
                <div style={{ padding: '16px', backgroundColor: '#fafafa', textAlign: 'center' }}>
                    <Text type="danger">Error loading sample details. Please try again or contact support.</Text>
                </div>
            );
        }
    }, [renderOverviewContent, renderCannabinoidContent, renderForeignMatterContent, renderHeavyMetalsContent, renderPesticidesContent, renderMicrobialContent, renderTerpenesContent, renderMycotoxinsContent, renderResidualSolventsContent, renderWaterActivityContent, renderMoistureContentContent, renderPlaceholderContent]);

    const getAssayBadgeStyle = useCallback((assay: AssayBadgeRs): React.CSSProperties => {
        const baseStyle: React.CSSProperties = {
            margin: '2px',
            color: '#0366d6',
            fontWeight: 'bold',
            border: 'none',
            backgroundColor: 'transparent',
            textDecoration: 'none'
        };

        if (assay.isNotStarted) {
            baseStyle.color = '#0366d6';
        }

        if (assay.isCompleted) {
            baseStyle.color = '#c0c0c0';
        }

        if (assay.isFailed) {
            baseStyle.textDecorationLine = 'underline';
            baseStyle.textDecorationStyle = 'wavy';
            baseStyle.textDecorationColor = '#ff0000';
        }

        if (assay.isInProgress) {
            baseStyle.color = '#c0c0c0';
            baseStyle.fontStyle = 'italic';
        }

        return baseStyle;
    }, []);

    const renderAssayBadges = useCallback((assays: AssayBadgeRs[]): React.ReactElement => {
        if (!assays || !Array.isArray(assays)) {
            return <span>-</span>;
        }

        return (
            <Space wrap>
                {assays.map((assay, index) => (
                    <Tooltip 
                        key={`${assay.code}-${index}`} 
                        title={`${assay.name || 'Unknown Assay'} - ${assay.status || 'Unknown Status'}`}
                    >
                        <span 
                            style={getAssayBadgeStyle(assay)}
                            className="assay-badge"
                        >
                            {assay.code || 'N/A'}
                        </span>
                    </Tooltip>
                ))}
            </Space>
        );
    }, [getAssayBadgeStyle]);

    const columns: ColumnsType<SampleQueueRs> = useMemo(() => [
        {
            title: 'SAMPLE ID',
            dataIndex: 'sampleId_Display',
            key: 'sampleId',
            width: 120,
            render: (text: string) => <strong>{text}</strong>,
        },
        {
            title: 'ORDER',
            dataIndex: 'manifestNumber',
            key: 'manifestNumber',
            width: 140,
        },
        {
            title: 'PRODUCT',
            dataIndex: 'product',
            key: 'product',
            width: 200,
            ellipsis: true,
        },
        {
            title: 'CLIENT',
            dataIndex: 'client',
            key: 'client',
            width: 180,
            ellipsis: true,
        },
        {
            title: 'TEST CATEGORY',
            dataIndex: 'testCategory',
            key: 'testCategory',
            width: 160,
            ellipsis: true,
        },
        {
            title: 'ASSAYS',
            dataIndex: 'assays',
            key: 'assays',
            width: 200,
            render: renderAssayBadges,
        },
        {
            title: 'DUE DATE/TIME',
            key: 'dueDate',
            width: 140,
            render: (_, record) => (
                <span>
                    {record.dueDateFormatted || ''}
                </span>
            ),
        },
        {
            title: 'ACTIONS',
            key: 'actions',
            width: 120,
            fixed: 'right',
            render: (_, record) => (
                <Space>
                    <Tooltip title="View">
                        <Button
                            type="text"
                            icon={<EyeOutlined />}
                            onClick={() => onViewSample(record.sampleId)}
                            size="small"
                        />
                    </Tooltip>
                    <Tooltip title="Report">
                        <Button
                            type="text"
                            icon={<FileTextOutlined />}
                            onClick={() => handleReportClick(record.sampleId)}
                            size="small"
                            style={{ color: '#52c41a' }}
                        />
                    </Tooltip>
                </Space>
            ),
        },
    ], [activeTab, onViewSample, handleReportClick, renderAssayBadges]);

    const rowSelection = useMemo(() => {
        if (!onSelectionChange) return undefined;

        return {
            selectedRowKeys: selectedSamples,
            onChange: (selectedRowKeys: React.Key[]) => {
                onSelectionChange(selectedRowKeys as number[]);
            },
            getCheckboxProps: (record: SampleQueueRs) => ({
                disabled: false,
            }),
        };
    }, [selectedSamples, onSelectionChange]);

    const expandableConfig = useMemo(() => ({
        expandedRowRender: renderExpandedRow,
        rowExpandable: () => true,
        expandIcon: ({ expanded, onExpand, record }: any) => (
            <Button
                type="text"
                size="small"
                icon={expanded ? <DownOutlined /> : <RightOutlined />}
                onClick={(e) => onExpand(record, e)}
                style={{ 
                    color: '#1890ff',
                    padding: '0 4px',
                    minWidth: '24px'
                }}
            />
        ),
    }), [renderExpandedRow]);

    const paginationConfig = useMemo(() => ({
        ...pagination,
        showSizeChanger: true,
        showQuickJumper: true,
        showTotal: (total: number, range: [number, number]) => 
            `${range[0]}-${range[1]} of ${total} samples`,
        pageSizeOptions: ['20', '50', '100', '200'],
    }), [pagination]);

    return (
        <div>
            <Table
                columns={columns}
                dataSource={samples}
                loading={loading}
                rowSelection={rowSelection}
                expandable={expandableConfig}
                pagination={paginationConfig}
                rowKey="sampleId"
                scroll={{ x: 1200 }}
                size="small"
                rowClassName={(record) => 
                    record.hasFailedTests ? 'sample-row-failed' : ''
                }
            />
            
            <style>{`
                :global(.sample-row-failed) {
                    background-color: #fff2f0 !important;
                }
                :global(.sample-row-failed:hover) {
                    background-color: #ffebe6 !important;
                }
                :global(.assay-badge) {
                    margin-right: 10px;
                    font-size: 14px;
                    display: inline-block;
                }
                :global(.ant-table-expanded-row-fixed) {
                    width: 100% !important;
                }
                :global(.ant-table-expanded-row > td) {
                    padding: 0 !important;
                }
                :global(.ant-descriptions-item-label) {
                    font-weight: 600;
                    color: #666;
                    font-size: 11px;
                    text-transform: uppercase;
                    letter-spacing: 0.5px;
                }
                :global(.ant-descriptions-item-content) {
                    font-size: 13px;
                }
                :global(.cannabinoid-results-table .ant-table-tbody > tr > td) {
                    border-bottom: 1px solid #f0f0f0;
                }
                :global(.cannabinoid-results-table .ant-table-thead > tr > th) {
                    background-color: #fafafa;
                    font-weight: 600;
                }
            `}</style>

            {selectedSampleForReport && currentLab && (
                <GenerateReportsPreviewModal
                    visible={reportModalVisible}
                    onClose={handleCloseReportModal}
                    sampleId={selectedSampleForReport}
                    labId={currentLab.labId}
                />
            )}
        </div>
    );
};

export default SampleTable;