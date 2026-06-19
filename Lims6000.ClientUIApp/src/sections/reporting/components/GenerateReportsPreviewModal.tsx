import React, { useState, useEffect, useMemo } from 'react';
import {
    Modal,
    Button,
    Typography,
    Spin,
    Alert,
    Checkbox,
    Tabs,
    Radio,
    Space,
    Divider,
    Table,
    Tooltip
} from 'antd';
import { EyeOutlined, DownloadOutlined, ZoomInOutlined, ZoomOutOutlined, ExpandOutlined } from '@ant-design/icons';
import { Document, Page, pdfjs } from 'react-pdf';
import { sampleReportingService } from '../sampleReportingService';
import type { ReportPreviewRs, ReportableAssayRs } from '../types';

const { Title } = Typography;

// Set up PDF.js worker
pdfjs.GlobalWorkerOptions.workerSrc = `//unpkg.com/pdfjs-dist@${pdfjs.version}/build/pdf.worker.min.mjs`;

// Suppress only the specific font warnings that don't affect functionality
const originalWarn = console.warn;
console.warn = (message: any, ...args: any[]) => {
    // Only suppress very specific PDF.js font warnings
    if (typeof message === 'string' && 
        message.startsWith('Warning: getPathGenerator - ignoring character:') &&
        message.includes('Helvetica_path_')) {
        return; // Skip only these harmless font warnings
    }
    // All other warnings pass through normally
    originalWarn(message, ...args);
};

// Helper function to convert base64 to Uint8Array
const base64ToUint8Array = (base64: string): Uint8Array => {
    const binaryString = atob(base64);
    const bytes = new Uint8Array(binaryString.length);
    for (let i = 0; i < binaryString.length; i++) {
        bytes[i] = binaryString.charCodeAt(i);
    }
    return bytes;
};

interface GenerateReportsPreviewModalProps {
    visible: boolean;
    onClose: () => void;
    sampleId: number;
    labId: number;
    triggerDownload?: boolean;
}

const GenerateReportsPreviewModal: React.FC<GenerateReportsPreviewModalProps> = ({
    visible,
    onClose,
    sampleId,
    labId,
    triggerDownload = false
}) => {
    const [loading, setLoading] = useState(false);
    const [reportPreview, setReportPreview] = useState<ReportPreviewRs | null>(null);
    const [originalAssays, setOriginalAssays] = useState<ReportableAssayRs[]>([]);
    const [error, setError] = useState<string | null>(null);
    const [selectedAssays, setSelectedAssays] = useState<string[]>([]);
    const [downloadFormat, setDownloadFormat] = useState<'coa' | 'csv' | 'both'>('both');
    const [numPages, setNumPages] = useState<number | null>(null);
    const [scale, setScale] = useState<number>(1.7);
    const [useFallbackViewer, setUseFallbackViewer] = useState<boolean>(false);

    useEffect(() => {
        if (visible && sampleId) {
            fetchReportPreview();
        }
    }, [visible, sampleId]);

    // Auto-trigger download when triggerDownload is true and reportPreview is loaded
    useEffect(() => {
        if (triggerDownload && reportPreview && selectedAssays.length > 0) {
            handleDownload();
        }
    }, [triggerDownload, reportPreview, selectedAssays]);

    const fetchReportPreview = async () => {
        if (!sampleId) {
            return;
        }

        try {
            setLoading(true);
            setError(null);
            
            const response = await sampleReportingService.getReportPreview(sampleId);
            
            if (response.success && response.data) {
                setReportPreview(response.data);
                setOriginalAssays(response.data.reportableAssays || []);
                const allAssayCodes = response.data.reportableAssays?.map(assay => assay.code) || [];
                setSelectedAssays(allAssayCodes);
            } else {
                setError(response.message || 'Failed to load report preview');
            }
        } catch (error) {
            setError('Failed to load report preview');
        } finally {
            setLoading(false);
        }
    };

    const handleClose = () => {
        setReportPreview(null);
        setOriginalAssays([]);
        setError(null);
        setSelectedAssays([]);
        setDownloadFormat('both');
        setNumPages(null);
        setScale(1.7);
        setUseFallbackViewer(false);
        onClose();
    };

    const onDocumentLoadSuccess = ({ numPages }: { numPages: number }) => {
        setNumPages(numPages);
    };

    const onDocumentLoadError = (error: Error) => {
        setUseFallbackViewer(true);
    };

    const zoomIn = () => {
        setScale(prevScale => Math.min(prevScale + 0.2, 3.0));
    };

    const zoomOut = () => {
        setScale(prevScale => Math.max(prevScale - 0.2, 0.5));
    };

    const resetZoom = () => {
        setScale(1.7);
    };

    const fitWidth = () => {
        setScale(1.2); // Approximation for fitting width
    };

    const handleAssayChange = (checkedValues: string[]) => {
        setSelectedAssays(checkedValues);
        
        if (checkedValues.length > 0) {
            const selectedAssayIds = originalAssays
                .filter(assay => checkedValues.includes(assay.code))
                .map(assay => assay.assayId);

            if (selectedAssayIds.length > 0) {
                regeneratePreviewSimple(selectedAssayIds);
            }
        } else {
            setReportPreview(prev => prev ? {
                ...prev,
                pdfContentBase64: '',
                pdfFileName: '',
                csvContent: '',
                csvFileName: '',
                reportableAssays: originalAssays
            } : null);
        }
    };

    const regeneratePreviewSimple = async (selectedAssayIds: number[]) => {
        if (!sampleId || !selectedAssayIds.length) return;

        try {
            setLoading(true);
            setError(null);

            const response = await sampleReportingService.regenerateReportPreview(sampleId, selectedAssayIds);
            
            if (response.success && response.data) {
                setReportPreview({
                    ...response.data,
                    reportableAssays: originalAssays
                });
            } else {
                setError(response.message || 'Failed to regenerate preview');
            }
        } catch (error: any) {
            const errorMessage = error?.response?.data?.message || error?.message || 'Failed to regenerate preview';
            setError(errorMessage);
        } finally {
            setLoading(false);
        }
    };

    const downloadBase64File = (base64Content: string, fileName: string, contentType: string) => {
        const byteCharacters = atob(base64Content);
        const byteNumbers = new Array(byteCharacters.length);
        for (let i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i] = byteCharacters.charCodeAt(i);
        }
        const byteArray = new Uint8Array(byteNumbers);
        const blob = new Blob([byteArray], { type: contentType });
        
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);
    };

    const handleDownload = async () => {
        if (!sampleId || selectedAssays.length === 0) return;

        try {
            setLoading(true);
            setError(null);

            const selectedAssayIds = originalAssays
                .filter(assay => selectedAssays.includes(assay.code))
                .map(assay => assay.assayId);

            const response = await sampleReportingService.downloadReport(sampleId, selectedAssayIds, downloadFormat);

            if (response.success && response.data) {
                response.data.files.forEach(file => {
                    downloadBase64File(file.content, file.fileName, file.contentType);
                });
            } else {
                setError(response.message || 'Failed to download reports');
            }
        } catch (error: any) {
            const errorMessage = error?.response?.data?.message || error?.message || 'Failed to download reports';
            setError(errorMessage);
        } finally {
            setLoading(false);
        }
    };

    const parseCsvToTableData = (csvContent: string) => {
        if (!csvContent || csvContent.trim() === '') return { columns: [], dataSource: [] };

        const lines = csvContent.split('\n').filter(line => line.trim());
        if (lines.length === 0) return { columns: [], dataSource: [] };

        const headers = lines[0].split(',').map(header => header.trim().replace(/"/g, ''));

        const columns = headers.map((header, index) => ({
            title: header,
            dataIndex: `col_${index}`,
            key: `col_${index}`,
            ellipsis: true,
        }));
        
        const dataSource = lines.slice(1).map((line, rowIndex) => {
            const values = line.split(',').map(value => value.trim().replace(/"/g, ''));
            const row: any = { key: rowIndex };
            
            values.forEach((value, colIndex) => {
                row[`col_${colIndex}`] = value;
            });
            
            return row;
        });
        
        return { columns, dataSource };
    };

    const renderReportableAssays = () => {
        const assaysToShow = originalAssays.length > 0 ? originalAssays : (reportPreview?.reportableAssays || []);
        
        if (!assaysToShow.length) return null;

        const options = assaysToShow.map(assay => ({
            label: assay.name,
            value: assay.code,
            disabled: !assay.isAvailable
        }));

        return (
            <div style={{ marginBottom: '16px' }}>
                <Title level={5} style={{ marginBottom: '8px' }}>Reportable Assays:</Title>
                <Checkbox.Group
                    options={options}
                    value={selectedAssays}
                    onChange={handleAssayChange}
                />
            </div>
        );
    };

    const pdfFile = useMemo(() => {
        if (!reportPreview?.pdfContentBase64) {
            return null;
        }
        try {
            // Try data URI first, then fall back to Uint8Array if needed
            const dataUri = `data:application/pdf;base64,${reportPreview.pdfContentBase64}`;
            return dataUri;
        } catch (error) {
            return null;
        }
    }, [reportPreview?.pdfContentBase64]);

    const renderPdfViewer = () => {
        if (!reportPreview?.pdfContentBase64) {
            return (
                <div style={{ height: '600px', display: 'flex', alignItems: 'center', justifyContent: 'center', backgroundColor: '#f5f5f5', border: '1px solid #d9d9d9' }}>
                    <div style={{ textAlign: 'center' }}>
                        <Title level={4} style={{ color: '#666' }}>No PDF available</Title>
                        <p style={{ color: '#999' }}>PDF content could not be generated for this sample.</p>
                    </div>
                </div>
            );
        }

        // Use react-pdf with zoom controls - scrollable view of all pages
        return (
            <div style={{ height: '600px', border: '1px solid #d9d9d9', display: 'flex', flexDirection: 'column' }}>
                {/* Toolbar */}
                <div style={{
                    padding: '8px 16px',
                    borderBottom: '1px solid #d9d9d9',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    backgroundColor: '#fafafa'
                }}>
                    <Space>
                        <Tooltip title="Zoom Out">
                            <Button
                                size="small"
                                icon={<ZoomOutOutlined />}
                                onClick={zoomOut}
                                disabled={scale <= 0.5}
                            />
                        </Tooltip>
                        <span style={{ fontSize: '12px', color: '#666', minWidth: '40px', textAlign: 'center' }}>
                            {Math.round(scale * 100)}%
                        </span>
                        <Tooltip title="Zoom In">
                            <Button
                                size="small"
                                icon={<ZoomInOutlined />}
                                onClick={zoomIn}
                                disabled={scale >= 3.0}
                            />
                        </Tooltip>
                        <Tooltip title="Fit Width">
                            <Button
                                size="small"
                                icon={<ExpandOutlined />}
                                onClick={fitWidth}
                            />
                        </Tooltip>
                        <Button size="small" onClick={resetZoom}>
                            Reset
                        </Button>
                    </Space>

                    {numPages && (
                        <span style={{ fontSize: '12px', color: '#666' }}>
                            {numPages} page{numPages > 1 ? 's' : ''}
                        </span>
                    )}
                </div>

                {/* PDF Document - Scrollable view of all pages */}
                <div style={{ flex: 1, overflow: 'auto', backgroundColor: '#525659', padding: '16px 0' }}>
                    <Document
                        file={pdfFile}
                        onLoadSuccess={onDocumentLoadSuccess}
                        onLoadError={onDocumentLoadError}
                        loading={<div style={{ padding: '20px', textAlign: 'center', color: 'white' }}>Loading PDF...</div>}
                    >
                        {numPages && Array.from(new Array(numPages), (_, index) => (
                            <div
                                key={`page_${index + 1}`}
                                style={{
                                    display: 'flex',
                                    justifyContent: 'center',
                                    marginBottom: '16px'
                                }}
                            >
                                <Page
                                    pageNumber={index + 1}
                                    scale={scale}
                                    renderTextLayer={false}
                                    renderAnnotationLayer={false}
                                />
                            </div>
                        ))}
                    </Document>
                </div>
            </div>
        );
    };

    const renderCsvPreview = () => {
        if (!reportPreview?.csvContent || reportPreview.csvContent.trim() === '') {
            return (
                <div style={{ height: '600px', display: 'flex', alignItems: 'center', justifyContent: 'center', backgroundColor: '#f5f5f5', border: '1px solid #d9d9d9' }}>
                    <div style={{ textAlign: 'center' }}>
                        <Title level={4} style={{ color: '#666' }}>No CSV data available</Title>
                        <p style={{ color: '#999' }}>CSV content could not be generated for this sample.</p>
                    </div>
                </div>
            );
        }

        const { columns, dataSource } = parseCsvToTableData(reportPreview.csvContent);

        return (
            <div style={{ height: '600px' }}>
                <Table
                    columns={columns}
                    dataSource={dataSource}
                    scroll={{ x: 'max-content', y: 500 }}
                    size="small"
                    pagination={{ pageSize: 50, showSizeChanger: true, showTotal: (total) => `Total ${total} records` }}
                    bordered
                    style={{ backgroundColor: 'white' }}
                />
            </div>
        );
    };

    const tabItems = [
        {
            key: 'coa-preview',
            label: 'Certificate of Analysis Preview',
            children: renderPdfViewer()
        },
        {
            key: 'csv-preview',
            label: 'CSV Export Preview',
            children: renderCsvPreview()
        }
    ];

    const renderDownloadOptions = () => (
        <div>
            <Divider />
            <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <div>
                    <Title level={5} style={{ margin: 0 }}>Download Format:</Title>
                    <Radio.Group
                        value={downloadFormat}
                        onChange={(e) => setDownloadFormat(e.target.value)}
                        style={{ marginTop: '8px' }}
                    >
                        <Radio value="coa">CoA Only</Radio>
                        <Radio value="csv">CSV Only</Radio>
                        <Radio value="both">Both CoA & CSV</Radio>
                    </Radio.Group>
                </div>
                <Space>
                    <Button onClick={handleClose}>
                        Cancel
                    </Button>
                    <Button 
                        type="primary" 
                        icon={<DownloadOutlined />}
                        onClick={handleDownload}
                        disabled={selectedAssays.length === 0}
                    >
                        Download Reports
                    </Button>
                </Space>
            </div>
        </div>
    );

    return (
        <Modal
            title="Generate Reports Preview"
            open={visible}
            onCancel={handleClose}
            width={1400}
            footer={null}
            centered
        >
            <Spin spinning={loading}>
                {error ? (
                    <Alert
                        message="Error Loading Report"
                        description={error}
                        type="error"
                        showIcon
                        style={{ marginBottom: '16px' }}
                    />
                ) : reportPreview ? (
                    <div>
                        {renderReportableAssays()}
                        <Tabs 
                            defaultActiveKey="coa-preview" 
                            items={tabItems}
                            style={{ marginBottom: '16px' }}
                        />
                        {renderDownloadOptions()}
                    </div>
                ) : (
                    <div style={{ textAlign: 'center', padding: '40px' }}>
                        <Title level={4}>Loading Report Preview...</Title>
                    </div>
                )}
            </Spin>
        </Modal>
    );
};

export default GenerateReportsPreviewModal;