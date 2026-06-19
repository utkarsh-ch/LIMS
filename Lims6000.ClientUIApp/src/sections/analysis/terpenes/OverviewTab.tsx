import React, { useState, useEffect } from 'react';
import { Card, Row, Col, Spin, Alert, Typography, Select, Space, Button, Divider, Modal, Upload, Form, Input, DatePicker, message, Collapse, List } from 'antd';
import { CheckCircleOutlined, UploadOutlined, ExperimentOutlined, WarningOutlined, FileTextOutlined, ToolOutlined, UserOutlined, LineChartOutlined, CalendarOutlined, ExperimentFilled, PlusOutlined, DownloadOutlined } from '@ant-design/icons';
import { fetchTerpenesInstruments, fetchInstrumentCalibrations, downloadCalibrationDocument, fetchInstrumentDocuments, uploadInstrumentDocument, downloadInstrumentDocument } from './terpenesService';
import type { TerpenesInstrument, CalibrationDetails, LabDocumentRs } from './types';
import type { RcFile } from 'antd/es/upload';
import dayjs from 'dayjs';
import ImportRawDataModal from './ImportRawDataModal';

const { Text } = Typography;

interface OverviewTabProps {
  onInstrumentChange?: (instrumentName: string, instrumentId: number | undefined) => void;
}

const OverviewTab: React.FC<OverviewTabProps> = ({ onInstrumentChange }) => {
  // State
  const [instruments, setInstruments] = useState<TerpenesInstrument[]>([]);
  const [selectedInstrumentId, setSelectedInstrumentId] = useState<number | null>(null);
  const [calibrationDetails, setCalibrationDetails] = useState<CalibrationDetails | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [loadingCalibration, setLoadingCalibration] = useState(false);
  const [documents, setDocuments] = useState<LabDocumentRs[]>([]);
  const [loadingDocuments, setLoadingDocuments] = useState(false);
  const [uploadModalVisible, setUploadModalVisible] = useState(false);
  const [uploadDocumentType, setUploadDocumentType] = useState<'Method' | 'Tuning' | null>(null);
  const [uploadForm] = Form.useForm();
  const [allCalibrations, setAllCalibrations] = useState<CalibrationDetails[]>([]);
  const [selectedCalibrationId, setSelectedCalibrationId] = useState<number | null>(null);
  const [showCalibrationHistory, setShowCalibrationHistory] = useState(false);
  const [importModalVisible, setImportModalVisible] = useState(false);

  // State for selected Method and Tuning files
  // NOTE: These selections will eventually be saved to AnalyticalBatch.BatchObjects
  // as LabAssetBatchObject entries when creating/updating analytical batches
  const [selectedMethodFileId, setSelectedMethodFileId] = useState<number | null>(null);
  const [selectedTuningFileId, setSelectedTuningFileId] = useState<number | null>(null);

  // Get selected instrument data
  const selectedInstrument = instruments.find(i => i.instrumentId === selectedInstrumentId);

  // Load instruments on mount
  useEffect(() => {
    loadInstruments();
  }, []);

  // Load calibration details and documents when instrument changes
  useEffect(() => {
    if (selectedInstrumentId) {
      loadCalibrationDetails(selectedInstrumentId);
      loadDocuments(selectedInstrumentId);
      sessionStorage.setItem('terpenes_selected_instrument', selectedInstrumentId.toString());
    }
  }, [selectedInstrumentId]);

  // Notify parent when instrument changes
  useEffect(() => {
    if (onInstrumentChange) {
      onInstrumentChange(selectedInstrument?.name || '', selectedInstrument?.instrumentId);
    }
  }, [selectedInstrument, onInstrumentChange]);

  const loadInstruments = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await fetchTerpenesInstruments();

      if (!data || data.length === 0) {
        console.warn('No terpenes instruments found');
        setInstruments([]);
        setLoading(false);
        return;
      }

      setInstruments(data);

      // Check for stored instrument or default
      const storedInstrumentId = sessionStorage.getItem('terpenes_selected_instrument');
      if (storedInstrumentId && data.some(i => i.instrumentId === parseInt(storedInstrumentId))) {
        setSelectedInstrumentId(parseInt(storedInstrumentId));
      } else {
        const defaultInstrument = data.find(i => i.active);
        if (defaultInstrument) {
          setSelectedInstrumentId(defaultInstrument.instrumentId);
        }
      }
    } catch (err: any) {
      console.error('Error loading instruments:', err);
      setError(err.message || 'Failed to load instruments');
    } finally {
      setLoading(false);
    }
  };

  const loadCalibrationDetails = async (instrumentId: number) => {
    try {
      setLoadingCalibration(true);
      const calibrations = await fetchInstrumentCalibrations(instrumentId);
      if (calibrations && calibrations.length > 0) {
        // Store all calibrations for history
        setAllCalibrations(calibrations);
        // Get the most recent calibration (they're already sorted by date descending from the API)
        setCalibrationDetails(calibrations[0]);
        setSelectedCalibrationId(calibrations[0].instrumentCalibrationId);
      } else {
        setAllCalibrations([]);
        setCalibrationDetails(null);
        setSelectedCalibrationId(null);
      }
    } catch (err: any) {
      console.error('Error loading calibration details:', err);
      setAllCalibrations([]);
      setCalibrationDetails(null);
      setSelectedCalibrationId(null);
    } finally {
      setLoadingCalibration(false);
    }
  };

  const loadDocuments = async (instrumentId: number) => {
    try {
      setLoadingDocuments(true);
      const docs = await fetchInstrumentDocuments(instrumentId);
      setDocuments(docs.filter(d => d.active));
    } catch (err: any) {
      console.error('Error loading instrument documents:', err);
      setDocuments([]);
    } finally {
      setLoadingDocuments(false);
    }
  };

  const handleUploadClick = (docType: 'Method' | 'Tuning') => {
    setUploadDocumentType(docType);
    setUploadModalVisible(true);
    // Reset form and set current timestamp with milliseconds for uniqueness
    uploadForm.setFieldsValue({
      version: '1.0',
      effectiveOn: dayjs()
    });
  };

  /**
   * Handle upload of Method or Tuning files
   * Files are stored in Azure File Storage via the backend API
   * The backend creates an InstrumentLabDocument record and uploads to Azure
   */
  const handleUploadSubmit = async (values: any) => {
    if (!selectedInstrumentId || !uploadDocumentType) return;

    try {
      const file = values.file?.file as RcFile;
      if (!file) {
        message.error('Please select a file');
        return;
      }

      // Convert file to base64 for API transmission
      const reader = new FileReader();
      reader.readAsDataURL(file);
      reader.onload = async () => {
        const base64 = reader.result?.toString().split(',')[1] || '';

        // Ensure uniqueness by adding milliseconds to the effective date
        // This prevents duplicate key errors when uploading multiple files quickly
        const effectiveDateTime = values.effectiveOn.clone().add(Date.now() % 1000, 'milliseconds');

        // Upload to Azure File Storage via backend API
        await uploadInstrumentDocument({
          entityType: 'Instrument',
          entityId: selectedInstrumentId,
          folder: uploadDocumentType,
          documentType: uploadDocumentType,
          name: values.name,
          version: values.version,
          effectiveOn: effectiveDateTime.format('YYYY-MM-DDTHH:mm:ss.SSS'),
          fileContent: base64,
          fileName: file.name,
          labId: 0 // Will be set by backend from X-Lab-Id header
        });

        message.success(`${uploadDocumentType} file uploaded successfully to Azure File Storage`);
        setUploadModalVisible(false);
        uploadForm.resetFields();
        setUploadDocumentType(null);
        await loadDocuments(selectedInstrumentId);
      };
      reader.onerror = () => {
        message.error('Error reading file');
      };
    } catch (err: any) {
      const errorMessage = err.message || 'Failed to upload document';

      // Check for duplicate effective date error
      if (errorMessage.includes('duplicate key') || errorMessage.includes('IX_LabDocumentVersion_EffectiveOn')) {
        message.error('A document version with this effective date already exists. Please choose a different date/time.');
      } else {
        message.error(errorMessage);
      }
    }
  };


  // Handler to select a calibration from history
  const handleCalibrationSelect = (calibrationId: number) => {
    const selected = allCalibrations.find(c => c.instrumentCalibrationId === calibrationId);
    if (selected) {
      setCalibrationDetails(selected);
      setSelectedCalibrationId(calibrationId);
    }
  };

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: 48 }}>
        <Spin size="large" tip="Loading instruments..." />
      </div>
    );
  }

  if (error) {
    return (
      <Alert
        message="Error Loading Instruments"
        description={error}
        type="error"
        showIcon
        style={{ margin: 24 }}
      />
    );
  }

  // Show message if no instruments available
  if (!instruments || instruments.length === 0) {
    return (
      <div style={{ padding: 24 }}>
        <Alert
          message="No Terpenes Instruments Configured"
          description="No instruments are configured for terpenes analysis. Please configure instruments in the Admin section or check that instruments have MeasurementType='Terpenes'."
          type="info"
          showIcon
        />
      </div>
    );
  }

  return (
    <div style={{ padding: 24, background: '#f5f5f5' }}>
      {/* Section Title with Instrument Selector */}
      <div style={{ marginBottom: 16 }}>
        <Text strong style={{ fontSize: 18, display: 'block', marginBottom: 16 }}>
          Overview {selectedInstrument && `- ${selectedInstrument.name}`}
        </Text>

        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          {/* Status Line and Instrument Selector */}
          <Space size={16}>
            <Text type="secondary" style={{ fontSize: 12 }}>
              Analytical Batch Status • Last Updated: {new Date().toLocaleString('en-US', {
                month: '2-digit',
                day: '2-digit',
                year: 'numeric',
                hour: '2-digit',
                minute: '2-digit',
                hour12: true
              })}
            </Text>
            <Space>
              <ExperimentOutlined style={{ color: '#8c8c8c' }} />
              <Text type="secondary" style={{ fontSize: 13 }}>
                Instrument: 
              </Text>
              <Select
                style={{ width: 200 }}
                placeholder="Select instrument"
                value={selectedInstrumentId}
                onChange={setSelectedInstrumentId}
                options={instruments.map(i => ({
                  value: i.instrumentId,
                  label: i.name,
                  disabled: !i.active
                }))}
              />
            </Space>
          </Space>

          {/* Import Raw Data Button */}
          <Button
            type="primary"
            icon={<UploadOutlined />}
            onClick={() => setImportModalVisible(true)}
            disabled={!selectedInstrumentId}
          >
            Import Raw Data
          </Button>
        </div>
      </div>

      {/* Two Column Layout */}
      <Row gutter={16}>
        {/* Left Column - Instrument Configuration & Calibration */}
        <Col xs={24} lg={12}>
          <Card
            title="Instrument Configuration & Calibration"
            extra={<CheckCircleOutlined style={{ color: '#52c41a', fontSize: 20 }} />}
            bordered={false}
            style={{ height: '100%' }}
            loading={loadingCalibration}
          >
            <Space direction="vertical" size={12} style={{ width: '100%' }}>
              {/* Analysis Start */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <CalendarOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Analysis Start</Text>
                </Space>
                <Text italic type="secondary">Awaiting Raw Data Import</Text>
              </div>

              {/* Analysis End */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <CalendarOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Analysis End</Text>
                </Space>
                <Text italic type="secondary">Awaiting Raw Data Import</Text>
              </div>

              {/* Tuning File - Stored in Azure File Storage */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <FileTextOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Tuning File *</Text>
                </Space>
                <Space>
                  {(() => {
                    const tuningDocs = documents.filter(d => d.documentType === 'Tuning');
                    return (
                      <>
                        {tuningDocs.length > 0 ? (
                          <Select
                            style={{ width: 240 }}
                            placeholder="Select tuning file"
                            value={selectedTuningFileId}
                            onChange={(docId) => {
                              setSelectedTuningFileId(docId);
                              // Selection will be saved to analytical batch configuration
                              // when user creates/starts a batch
                            }}
                            options={tuningDocs.map(doc => ({
                              value: doc.labDocumentId,
                              label: doc.name
                            }))}
                          />
                        ) : (
                          <Select style={{ width: 240 }} placeholder="Select tuning file" disabled />
                        )}
                        <Button
                          type="link"
                          size="small"
                          icon={<PlusOutlined />}
                          onClick={() => handleUploadClick('Tuning')}
                        >
                          Add New
                        </Button>
                      </>
                    );
                  })()}
                </Space>
              </div>

              {/* Method File - Stored in Azure File Storage */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <FileTextOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Method File *</Text>
                </Space>
                <Space>
                  {(() => {
                    const methodDocs = documents.filter(d => d.documentType === 'Method');
                    return (
                      <>
                        {methodDocs.length > 0 ? (
                          <Select
                            style={{ width: 240 }}
                            placeholder="Select method file"
                            value={selectedMethodFileId}
                            onChange={(docId) => {
                              setSelectedMethodFileId(docId);
                              // Selection will be saved to analytical batch configuration
                              // when user creates/starts a batch
                            }}
                            options={methodDocs.map(doc => ({
                              value: doc.labDocumentId,
                              label: doc.name
                            }))}
                          />
                        ) : (
                          <Select style={{ width: 240 }} placeholder="Select method file" disabled />
                        )}
                        <Button
                          type="link"
                          size="small"
                          icon={<PlusOutlined />}
                          onClick={() => handleUploadClick('Method')}
                        >
                          Add New
                        </Button>
                      </>
                    );
                  })()}
                </Space>
              </div>

              {/* Column */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <Space size={8}>
                  <ExperimentOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Column</Text>
                </Space>
                {selectedInstrument?.columnInfo ? (
                  <div style={{ textAlign: 'right', maxWidth: 500 }}>
                    <Text strong style={{ display: 'block', fontSize: 13 }}>
                      S/N: {selectedInstrument.columnInfo.serialNumber || 'N/A'}
                    </Text>
                    <Text type="secondary" style={{ fontSize: 11, display: 'block' }}>
                      {[
                        selectedInstrument.columnInfo.partNumber,
                        selectedInstrument.columnInfo.manufacturer
                      ].filter(Boolean).join(', ') || 'No specifications available'}
                    </Text>
                  </div>
                ) : (
                  <Text italic type="secondary">No column installed</Text>
                )}
              </div>

              {/* Last Cal Date */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <CalendarOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Last Cal Date</Text>
                </Space>
                {calibrationDetails?.calibrationDate ? (
                  <Text strong>
                    {new Date(calibrationDetails.calibrationDate).toLocaleDateString('en-US', {
                      month: 'long',
                      day: 'numeric',
                      year: 'numeric'
                    })}
                  </Text>
                ) : (
                  <Text italic type="secondary">No calibration data</Text>
                )}
              </div>

              {/* Cal Due Date */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <CalendarOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Cal Due Date</Text>
                </Space>
                {selectedInstrument?.calibrationDueDate ? (
                  <Text strong>
                    {new Date(selectedInstrument.calibrationDueDate).toLocaleDateString('en-US', {
                      month: 'long',
                      day: 'numeric',
                      year: 'numeric'
                    })}
                  </Text>
                ) : (
                  <Text italic type="secondary">N/A</Text>
                )}
              </div>

              {/* Calibrated By */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <UserOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Calibrated By</Text>
                </Space>
                {calibrationDetails?.performedByName ? (
                  <Text strong>{calibrationDetails.performedByName}</Text>
                ) : (
                  <Text italic type="secondary">N/A</Text>
                )}
              </div>

              {/* Coefficient of Determination */}
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space size={8}>
                  <LineChartOutlined style={{ color: '#8c8c8c' }} />
                  <Text type="secondary">Coefficient of Determination</Text>
                </Space>
                {calibrationDetails?.correlationCoefficient !== undefined && calibrationDetails?.correlationCoefficient !== null ? (
                  <Text strong>R² = {calibrationDetails.correlationCoefficient.toFixed(4)}</Text>
                ) : (
                  <Text italic type="secondary">N/A</Text>
                )}
              </div>


              {/* View Calibration Details Toggle Button */}
              {allCalibrations.length > 0 && (
                <>
                  <Button
                    type="primary"
                    block
                    icon={<FileTextOutlined />}
                    onClick={() => setShowCalibrationHistory(!showCalibrationHistory)}
                    style={{
                      height: 40,
                      fontSize: 14,
                      fontWeight: 500
                    }}
                  >
                    View Calibration Details {showCalibrationHistory ? '▲' : '▼'}
                  </Button>

                  {/* Calibration History List */}
                  {showCalibrationHistory && (
                    <div style={{
                      border: '1px solid #f0f0f0',
                      borderRadius: 4,
                      padding: 16,
                      background: '#fafafa',
                      marginTop: 8
                    }}>
                      <Text type="secondary" style={{ fontSize: 13, display: 'block', marginBottom: 12 }}>
                        Calibration History
                      </Text>
                      <List
                        size="small"
                        dataSource={allCalibrations}
                        renderItem={(cal) => (
                          <div style={{ marginBottom: 12, background: '#fff', borderRadius: 4, overflow: 'hidden' }}>
                            <List.Item
                              style={{
                                padding: '12px',
                                cursor: 'pointer',
                                background: selectedCalibrationId === cal.instrumentCalibrationId ? '#e6f7ff' : '#fff',
                                borderLeft: selectedCalibrationId === cal.instrumentCalibrationId ? '3px solid #1890ff' : 'none'
                              }}
                              onClick={() => handleCalibrationSelect(cal.instrumentCalibrationId)}
                            >
                              <Space direction="vertical" size={4} style={{ width: '100%' }}>
                                <Space style={{ width: '100%', justifyContent: 'space-between' }}>
                                  <Text strong style={{ fontSize: 13 }}>
                                    {new Date(cal.calibrationDate).toLocaleDateString('en-US', {
                                      month: 'short',
                                      day: 'numeric',
                                      year: 'numeric'
                                    })}
                                  </Text>
                                  <Text type="secondary" style={{ fontSize: 12 }}>
                                    R² = {cal.correlationCoefficient.toFixed(4)}
                                  </Text>
                                </Space>
                                <Text type="secondary" style={{ fontSize: 12 }}>
                                  By: {cal.performedByName}
                                </Text>
                              </Space>
                            </List.Item>

                            {/* Show documents for selected calibration */}
                            {selectedCalibrationId === cal.instrumentCalibrationId && cal.documents && cal.documents.filter(d => d.active).length > 0 && (
                              <div style={{ background: '#fff', borderTop: '1px solid #f0f0f0', padding: '8px 12px' }}>
                                <Text type="secondary" style={{ fontSize: 12, display: 'block', marginBottom: 8 }}>
                                  Calibration Files
                                </Text>
                                {cal.documents.filter(d => d.active).map((doc) => (
                                  <div
                                    key={doc.instrumentConfigurationFileId}
                                    style={{
                                      padding: '6px 8px',
                                      cursor: 'pointer',
                                      display: 'flex',
                                      justifyContent: 'space-between',
                                      alignItems: 'center',
                                      borderRadius: 2,
                                      marginBottom: 4
                                    }}
                                    onClick={(e) => {
                                      e.stopPropagation();
                                      downloadCalibrationDocument(doc.instrumentConfigurationFileId);
                                    }}
                                    onMouseEnter={(e) => {
                                      e.currentTarget.style.background = '#f5f5f5';
                                    }}
                                    onMouseLeave={(e) => {
                                      e.currentTarget.style.background = 'transparent';
                                    }}
                                  >
                                    <Text style={{ fontSize: 12 }}>{doc.fileName}</Text>
                                    <DownloadOutlined style={{ color: '#8c8c8c', fontSize: 12 }} />
                                  </div>
                                ))}
                              </div>
                            )}
                          </div>
                        )}
                      />
                    </div>
                  )}
                </>
              )}
            </Space>
          </Card>
        </Col>

        {/* Right Column - System Performance */}
        <Col xs={24} lg={12}>
          <Space direction="vertical" size={16} style={{ width: '100%' }}>
            {/* System Performance Card */}
            <Card
              title={
                <Space>
                  <CheckCircleOutlined style={{ color: '#52c41a' }} />
                  <span>System Performance</span>
                </Space>
              }
              bordered={false}
            >
              <Space direction="vertical" size={12} style={{ width: '100%' }}>
                {/* SSC Results */}
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <Text type="secondary">SSC Results:</Text>
                  <Text italic type="secondary">Awaiting Raw Data Import</Text>
                </div>

                {/* ICV Results */}
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <Text type="secondary">ICV Results:</Text>
                  <Text italic type="secondary">Awaiting Raw Data Import</Text>
                </div>

                {/* Internal Standards */}
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <Text type="secondary">Internal Standards:</Text>
                  <Text italic type="secondary">Awaiting Raw Data Import</Text>
                </div>
              </Space>
            </Card>

            {/* Software Version Card */}
            <Card
              title={
                <Space>
                  <ToolOutlined style={{ color: '#1890ff' }} />
                  <span>Software Version</span>
                </Space>
              }
              bordered={false}
            >
              <Space direction="vertical" size={12} style={{ width: '100%' }}>
                {/* Instrument Software */}
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <Text type="secondary">Instrument Software:</Text>
                  <Text italic type="secondary">N/A</Text>
                </div>

                {/* LIMS Version */}
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <Text type="secondary">LIMS Version:</Text>
                  <Text>6.0.0</Text>
                </div>

                {/* Instrument Firmware */}
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <Text type="secondary">Instrument Firmware:</Text>
                  <Text italic type="secondary">N/A</Text>
                </div>
              </Space>
            </Card>
          </Space>
        </Col>
      </Row>

      {/* Upload Document Modal */}
      <Modal
        title={`Upload ${uploadDocumentType} File`}
        open={uploadModalVisible}
        onCancel={() => {
          setUploadModalVisible(false);
          uploadForm.resetFields();
          setUploadDocumentType(null);
        }}
        onOk={() => uploadForm.submit()}
        okText="Upload"
        width={600}
      >
        <Form
          form={uploadForm}
          layout="vertical"
          onFinish={handleUploadSubmit}
        >
          <Form.Item
            name="name"
            label="Document Name"
            rules={[{ required: true, message: 'Please enter document name' }]}
          >
            <Input placeholder="e.g., Terpenes Analysis Method" />
          </Form.Item>

          <Form.Item
            name="version"
            label="Version"
            rules={[{ required: true, message: 'Please enter version' }]}
          >
            <Input placeholder="e.g., 1.0, 2.1, etc." />
          </Form.Item>

          <Form.Item
            name="effectiveOn"
            label="Effective Date and Time"
            rules={[{ required: true, message: 'Please select effective date and time' }]}
            help="Timestamp automatically includes milliseconds to ensure uniqueness"
          >
            <DatePicker
              showTime
              format="YYYY-MM-DD HH:mm:ss"
              style={{ width: '100%' }}
            />
          </Form.Item>

          <Form.Item
            name="file"
            label="File"
            rules={[{ required: true, message: 'Please select a file' }]}
          >
            <Upload
              maxCount={1}
              beforeUpload={() => false}
              accept=".pdf,.txt,.zip,.png,.jpg,.jpeg"
            >
              <Button icon={<UploadOutlined />}>Select File</Button>
            </Upload>
          </Form.Item>
        </Form>
      </Modal>

      {/* Import Raw Data Modal */}
      <ImportRawDataModal
        visible={importModalVisible}
        onClose={() => setImportModalVisible(false)}
        onSuccess={() => {
          setImportModalVisible(false);
          // Refresh the overview data after successful import
          if (selectedInstrumentId) {
            loadCalibrationDetails(selectedInstrumentId);
          }
          message.success('Overview updated with imported data');
        }}
        instrumentId={selectedInstrumentId || 0}
        analyticalBatchId={undefined} // TODO: Get from context or props
      />
    </div>
  );
};

export default OverviewTab;
