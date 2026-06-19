import React, { useState, useEffect } from 'react';
import {
  Modal,
  Row,
  Col,
  Input,
  Button,
  Select,
  Upload,
  Table,
  List,
  Space,
  Typography,
  DatePicker,
  Divider,
  Card,
  Spin,
  Tooltip,
  Tag,
  App,
} from 'antd';
import {
  PlusOutlined,
  UploadOutlined,
  DownloadOutlined,
  DeleteOutlined,
  FileOutlined,
  FolderOutlined,
} from '@ant-design/icons';
import type { UploadFile, UploadProps } from 'antd/es/upload';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';

import { AdminSelectors } from '../../shared/types/common';
import { fetchSelectors } from '../../shared/sharedService';
import { useAuth } from '../auth/AuthContext';
import {
  LabDocumentRs,
  LabDocumentVersionRs,
  CreateFolderRequest,
  DocumentUploadRequest,
  UpdateEffectiveDateRequest,
} from './types';
import {
  fetchLabDocuments,
  createDocumentFolder,
  uploadDocument,
  downloadDocument,
  updateDocumentEffectiveDate,
  deleteDocument,
} from './labAssetService';

const { Text } = Typography;
const { Option } = Select;

interface DocumentManagerModalProps {
  /** Whether the modal is visible */
  visible: boolean;
  /** Callback when modal should close */
  onClose: () => void;
  /** Entity type for document management */
  entityType: 'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument';
  /** Entity ID for document management */
  entityId: number;
  /** Entity name for display purposes */
  entityName?: string;
}

const DocumentManagerModal: React.FC<DocumentManagerModalProps> = ({
  visible,
  onClose,
  entityType,
  entityId,
  entityName,
}) => {
  const { message } = App.useApp();
  const { getEffectiveLabId } = useAuth();
  
  // State for documents
  const [documents, setDocuments] = useState<LabDocumentRs[]>([]);
  const [selectedDocument, setSelectedDocument] = useState<LabDocumentRs | null>(null);
  
  // Loading states
  const [documentsLoading, setDocumentsLoading] = useState<boolean>(false);
  const [uploading, setUploading] = useState<boolean>(false);
  
  // Folder creation
  const [folderName, setFolderName] = useState<string>('');
  const [folderType, setFolderType] = useState<string>('');
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  
  // File upload
  const [fileList, setFileList] = useState<UploadFile[]>([]);
  const [version, setVersion] = useState<string>('');

  // Load selectors for document types
  useEffect(() => {
    const loadSelectors = async () => {
      try {
        const effectiveLabId = getEffectiveLabId();
        if (!effectiveLabId) {
          console.error('No lab context available');
          return;
        }
        const selectorsData = await fetchSelectors(effectiveLabId);
        setSelectors(selectorsData);
      } catch (error) {
        console.error('Error loading selectors:', error);
      }
    };

    if (visible) {
      loadSelectors();
    }
  }, [visible]);

  // Load documents when modal opens or entity changes
  useEffect(() => {
    const loadDocuments = async () => {
      if (!visible || entityId <= 0) return;

      try {
        setDocumentsLoading(true);
        // Reset selected document when switching entities
        setSelectedDocument(null);
        
        const documentsData = await fetchLabDocuments(entityType, entityId);
        setDocuments(documentsData);
        
        // Select first document folder if available
        if (documentsData.length > 0) {
          setSelectedDocument(documentsData[0]);
        } else {
          setSelectedDocument(null);
        }
      } catch (error) {
        console.error('Error loading documents:', error);
        message.error('Failed to load documents');
        setDocuments([]);
        setSelectedDocument(null);
      } finally {
        setDocumentsLoading(false);
      }
    };

    loadDocuments();
  }, [visible, entityType, entityId]);

  // Reset state when modal closes
  useEffect(() => {
    if (!visible) {
      setDocuments([]);
      setSelectedDocument(null);
      setFileList([]);
      setVersion('');
      setFolderName('');
      setFolderType('');
    }
  }, [visible]);

  // Create new folder
  const handleCreateFolder = async () => {
    if (!folderName.trim() || !folderType) {
      message.warning('Please enter folder name and select document type');
      return;
    }

    try {
      const request: CreateFolderRequest = {
        entityType,
        entityId,
        folderName: folderName.trim(),
        documentType: folderType
      };
      
      const newDocument = await createDocumentFolder(request);
      
      // Reload all documents to ensure we have the latest data
      const refreshedDocuments = await fetchLabDocuments(entityType, entityId);
      setDocuments(refreshedDocuments);
      
      // Auto-select the newly created folder
      setSelectedDocument(newDocument);
      
      setFolderName('');
      setFolderType('');
      message.success('Folder created successfully');
    } catch (error: any) {
      message.error(error.message || 'Failed to create folder');
    }
  };

  // Handle file selection
  const uploadProps: UploadProps = {
    // No file extension restrictions for Calibration documents - instruments use proprietary formats
    // Other document types can use standard formats
    accept: selectedDocument?.documentType === 'Calibration'
      ? undefined
      : '.pdf,.doc,.docx,.xls,.xlsx,.png,.jpg,.jpeg,.gif,.txt',
    beforeUpload: (file) => {
      // Validate file size (50MB limit)
      const isLt50M = file.size / 1024 / 1024 < 50;
      if (!isLt50M) {
        message.error('File must be smaller than 50MB!');
        return false;
      }

      setFileList([file]);
      return false; // Prevent automatic upload
    },
    fileList,
    onRemove: () => {
      setFileList([]);
    },
  };

  // Upload document
  const handleUpload = async () => {
    if (!selectedDocument) {
      message.warning('Please select a folder first');
      return;
    }

    if (!fileList || fileList.length === 0) {
      message.warning('Please select a file to upload');
      return;
    }

    if (!version.trim()) {
      message.warning('Please enter a version');
      return;
    }

    try {
      setUploading(true);
      const uploadFile = fileList?.[0];
      if (!uploadFile) {
        message.error('No file selected');
        return;
      }
      
      // Get the actual File object
      const file = uploadFile.originFileObj || uploadFile as File;
      if (!file || !(file instanceof File)) {
        message.error('Invalid file object');
        return;
      }
      
      // Convert file to base64
      const fileContent = await new Promise<string>((resolve, reject) => {
        const reader = new FileReader();
        reader.onload = () => {
          const result = reader.result as string;
          // Remove the data URL prefix (e.g., "data:image/png;base64,")
          const base64 = result.split(',')[1];
          resolve(base64);
        };
        reader.onerror = reject;
        reader.readAsDataURL(file);
      });
      
      const request: DocumentUploadRequest = {
        entityType,
        entityId,
        folder: selectedDocument.folder,
        documentType: selectedDocument.documentType,
        name: file.name,
        version: version.trim(),
        effectiveOn: new Date().toISOString(),
        fileContent,
        fileName: file.name,
        labId: 0 // Will be set by backend
      };
      
      const updatedDocument = await uploadDocument(request);
      
      // Reload all documents to ensure we have the latest data
      const refreshedDocuments = await fetchLabDocuments(entityType, entityId);
      setDocuments(refreshedDocuments);
      
      // Update selected document to show new version
      const refreshedSelectedDoc = refreshedDocuments.find(doc => 
        doc.labDocumentId === updatedDocument.labDocumentId
      );
      if (refreshedSelectedDoc) {
        setSelectedDocument(refreshedSelectedDoc);
      }

      message.success('Document uploaded successfully');
      setFileList([]);
      setVersion('');
    } catch (error: any) {
      message.error(error.message || 'Failed to upload document');
    } finally {
      setUploading(false);
    }
  };

  // Download document
  const handleDownload = async (version: LabDocumentVersionRs) => {
    try {
      await downloadDocument(version.fileStorageId);
    } catch (error) {
      message.error('Failed to download document');
    }
  };

  // Update effective date
  const handleEffectiveDateChange = async (documentVersionId: number, effectiveOn: dayjs.Dayjs | null) => {
    if (!effectiveOn) return;

    try {
      const request: UpdateEffectiveDateRequest = {
        labDocumentVersionId: documentVersionId,
        effectiveOn: effectiveOn.toISOString()
      };
      
      const updatedVersion = await updateDocumentEffectiveDate(request);
      message.success('Effective date updated');
      
      // Update local state
      setDocuments(documents.map(doc => ({
        ...doc,
        versions: doc.versions.map(version => 
          version.labDocumentVersionId === documentVersionId 
            ? { ...version, effectiveOn: effectiveOn.toISOString() }
            : version
        )
      })));
    } catch (error) {
      message.error('Failed to update effective date');
    }
  };

  // Document table columns
  const documentColumns: ColumnsType<LabDocumentVersionRs> = [
    {
      title: 'File Name',
      dataIndex: 'fileName',
      key: 'fileName',
      render: (text, record) => (
        <Space>
          <FileOutlined style={{ color: '#1890ff' }} />
          <Text strong>{text}</Text>
        </Space>
      ),
    },
    {
      title: 'Version',
      dataIndex: 'version',
      key: 'version',
      width: 120,
    },
    {
      title: 'Effective On',
      dataIndex: 'effectiveOn',
      key: 'effectiveOn',
      width: 150,
      render: (date, record) => (
        <DatePicker
          value={dayjs(date)}
          format="MM/DD/YYYY"
          onChange={(value) => handleEffectiveDateChange(record.labDocumentVersionId, value)}
          style={{ width: '100%' }}
        />
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 120,
      render: (_, record) => (
        <Space>
          <Tooltip title="Download">
            <Button
              type="link"
              icon={<DownloadOutlined />}
              onClick={() => handleDownload(record)}
              size="small"
            />
          </Tooltip>
        </Space>
      ),
    },
  ];

  const documentTypes = selectors?.documentTypes || [];
  const isButtonDisabled = !folderName.trim() || !folderType;
  const isUploadEnabled = !!selectedDocument;

  return (
    <Modal
      title={`Document Manager - ${entityName || `${entityType} ${entityId}`}`}
      open={visible}
      onCancel={onClose}
      width={1300}
      style={{ top: 20 }}
      styles={{ body: { height: 650, overflow: 'hidden' } }}
      footer={null}
      destroyOnHidden
    >
      <Row style={{ height: '100%' }}>
        {/* Left Panel - Folder Management */}
        <Col span={7} style={{ height: '100%', paddingRight: 16 }}>
          <Space direction="vertical" style={{ width: '100%' }} size="middle">
            {/* Folder Creation */}
            <Card size="small" title="Create Folder">
              <Space direction="vertical" style={{ width: '100%' }}>
                <div>
                  <label htmlFor="folder-name-input" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
                    Folder Name
                  </label>
                  <Input
                    id="folder-name-input"
                    placeholder="Folder Name"
                    value={folderName}
                    onChange={(e) => setFolderName(e.target.value)}
                  />
                </div>
                <div>
                  <label htmlFor="document-type-select" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
                    Document Type
                  </label>
                  <Select
                    id="document-type-select"
                    placeholder="Select Document Type"
                    value={folderType}
                    onChange={setFolderType}
                    style={{ width: '100%' }}
                  >
                    {documentTypes?.map((type) => (
                      <Option key={type.id} value={type.label}>
                        {type.label}
                      </Option>
                    )) || []}
                  </Select>
                </div>
                <Button
                  type="primary"
                  icon={<PlusOutlined />}
                  onClick={handleCreateFolder}
                  disabled={isButtonDisabled}
                  style={{ width: '100%' }}
                >
                  Add Folder
                </Button>
              </Space>
            </Card>

            {/* Document Folders List */}
            <Card size="small" title="Document Folders" style={{ flex: 1 }}>
              <Spin spinning={documentsLoading}>
                {documents && documents.length > 0 ? (
                  <List
                    size="small"
                    dataSource={documents}
                    renderItem={(document) => (
                      <List.Item
                        onClick={() => setSelectedDocument(document)}
                        style={{
                          cursor: 'pointer',
                          backgroundColor: selectedDocument?.labDocumentId === document.labDocumentId ? '#f0f0f0' : 'transparent',
                          padding: '8px',
                          borderRadius: '4px',
                        }}
                      >
                        <Space>
                          <FolderOutlined style={{ color: '#faad14' }} />
                          <div>
                            <Text strong>{document.folder}</Text>
                            {document.documentType && (
                              <div>
                                <Tag color="blue">{document.documentType}</Tag>
                              </div>
                            )}
                            <div>
                              <Text type="secondary" style={{ fontSize: '12px' }}>
                                {document.versions?.length || 0} version(s)
                              </Text>
                            </div>
                          </div>
                        </Space>
                      </List.Item>
                    )}
                  />
                ) : (
                  <Text type="secondary">No document folders created yet</Text>
                )}
              </Spin>
            </Card>
          </Space>
        </Col>

        {/* Vertical Divider */}
        <Col span={1}>
          <Divider type="vertical" style={{ height: '100%', margin: '0 12px' }} />
        </Col>

        {/* Right Panel - Document Management */}
        <Col span={16} style={{ height: '100%' }}>
          <Space direction="vertical" style={{ width: '100%', height: '100%' }} size="middle">
            {/* File Upload */}
            <Card size="small" title="Upload Document">
              <Space direction="vertical" style={{ width: '100%' }}>
                <Upload {...uploadProps}>
                  <Button icon={<UploadOutlined />} disabled={!isUploadEnabled}>
                    Select File
                  </Button>
                </Upload>
                {fileList.length > 0 && (
                  <Text type="secondary">
                    Selected: {fileList[0].name} ({fileList[0].size ? Math.round(fileList[0].size / 1024) : '0'} KB)
                  </Text>
                )}
                <Row gutter={8}>
                  <Col flex="auto">
                    <div>
                      <label htmlFor="document-version-input" style={{ display: 'block', marginBottom: 4, fontWeight: 500 }}>
                        Version
                      </label>
                      <Input
                        id="document-version-input"
                        placeholder="Version (e.g., 1.0, Rev A)"
                        value={version}
                        onChange={(e) => setVersion(e.target.value)}
                        disabled={!isUploadEnabled}
                      />
                    </div>
                  </Col>
                  <Col>
                    <Button
                      type="primary"
                      onClick={handleUpload}
                      loading={uploading}
                      disabled={!isUploadEnabled || fileList.length === 0 || !version.trim()}
                    >
                      Upload
                    </Button>
                  </Col>
                </Row>
                {!selectedDocument && (
                  <Text type="secondary" style={{ fontSize: 12 }}>
                    Select a folder to enable file upload
                  </Text>
                )}
              </Space>
            </Card>

            {/* Documents Table */}
            <Card size="small" title={selectedDocument ? `Document Versions in "${selectedDocument?.folder || 'Unknown'}"` : 'Document Versions'} style={{ flex: 1 }}>
              <Table
                columns={documentColumns}
                dataSource={selectedDocument?.versions || []}
                loading={documentsLoading}
                size="small"
                pagination={{ pageSize: 10, showSizeChanger: false }}
                rowKey="labDocumentVersionId"
                locale={{ emptyText: selectedDocument ? 'No document versions in this folder' : 'Select a folder to view document versions' }}
                scroll={{ y: 300 }}
              />
            </Card>
          </Space>
        </Col>
      </Row>
    </Modal>
  );
};

export default DocumentManagerModal;