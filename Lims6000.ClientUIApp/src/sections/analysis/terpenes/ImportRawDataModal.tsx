import React, { useState } from 'react';
import { Modal, Upload, Form, Select, message, Progress } from 'antd';
import { UploadOutlined, InboxOutlined } from '@ant-design/icons';
import type { RcFile } from 'antd/es/upload';
import { importRawData } from './terpenesService';

const { Dragger } = Upload;

interface ImportRawDataModalProps {
  visible: boolean;
  onClose: () => void;
  onSuccess: () => void;
  instrumentId: number;
  analyticalBatchId?: number;
}

interface FileParser {
  id: number;
  name: string;
  version: string;
  fileType: string;
}

const ImportRawDataModal: React.FC<ImportRawDataModalProps> = ({
  visible,
  onClose,
  onSuccess,
  instrumentId,
  analyticalBatchId,
}) => {
  const [form] = Form.useForm();
  const [uploading, setUploading] = useState(false);
  const [uploadProgress, setUploadProgress] = useState(0);
  const [selectedFile, setSelectedFile] = useState<RcFile | null>(null);

  // TODO: Fetch file parsers from API based on instrument type
  // For now, using placeholder data
  const fileParsers: FileParser[] = [
    { id: 1, name: 'Agilent GC-MS Terpenes', version: '1.0', fileType: 'CSV' },
    { id: 2, name: 'Shimadzu GC-MS Terpenes', version: '1.0', fileType: 'TXT' },
  ];

  const handleFileSelect = (file: RcFile): boolean => {
    // Validate file type
    const allowedExtensions = ['.csv', '.txt', '.xlsx', '.xlsm'];
    const fileExtension = file.name.substring(file.name.lastIndexOf('.')).toLowerCase();

    if (!allowedExtensions.includes(fileExtension)) {
      message.error(`File type not supported. Please upload ${allowedExtensions.join(', ')} files.`);
      return false;
    }

    // Validate file size (50MB max)
    const maxSize = 50 * 1024 * 1024; // 50MB in bytes
    if (file.size > maxSize) {
      message.error('File size must be less than 50MB');
      return false;
    }

    setSelectedFile(file);
    form.setFieldValue('file', file);
    return false; // Prevent auto upload
  };

  const handleSubmit = async (values: any) => {
    if (!selectedFile) {
      message.error('Please select a file to import');
      return;
    }

    setUploading(true);
    setUploadProgress(0);

    try {
      // Convert file to base64
      const reader = new FileReader();
      reader.readAsDataURL(selectedFile);

      reader.onprogress = (event) => {
        if (event.lengthComputable) {
          const progress = Math.round((event.loaded / event.total) * 50); // First 50% for reading
          setUploadProgress(progress);
        }
      };

      reader.onload = async () => {
        try {
          const base64 = reader.result?.toString().split(',')[1] || '';

          setUploadProgress(60); // Reading complete, starting upload

          // Call the import API
          const response = await importRawData({
            instrumentId,
            analyticalBatchId,
            fileParserId: values.fileParserId,
            fileContent: base64,
            fileName: selectedFile.name,
          });

          setUploadProgress(100);

          // Reset uploading state first so modal can close
          setUploading(false);
          setUploadProgress(0);

          // Show success message
          message.success('Raw data imported successfully');

          // Show info messages
          if (response.infoMessages && response.infoMessages.length > 0) {
            response.infoMessages.forEach((msg) => {
              message.info(msg);
            });
          }

          // Show warnings
          if (response.warnings && response.warnings.length > 0) {
            response.warnings.forEach((warning) => {
              message.warning(warning);
            });
          }

          // Reset form and close modal
          form.resetFields();
          setSelectedFile(null);

          // Close modal via success callback
          onSuccess();
        } catch (error: any) {
          console.error('Import error:', error);
          const errorMessage = error.response?.data?.message || error.message || 'Failed to import raw data';
          message.error(errorMessage);
          setUploading(false);
          setUploadProgress(0);
        }
      };

      reader.onerror = () => {
        message.error('Error reading file');
        setUploading(false);
        setUploadProgress(0);
      };
    } catch (error: any) {
      const errorMessage = error.response?.data?.message || error.message || 'Failed to import raw data';
      message.error(errorMessage);
      setUploading(false);
      setUploadProgress(0);
    }
  };

  const handleCancel = () => {
    if (uploading) {
      Modal.confirm({
        title: 'Import in Progress',
        content: 'Are you sure you want to cancel the import? This may result in incomplete data.',
        onOk: () => {
          form.resetFields();
          setSelectedFile(null);
          setUploading(false);
          setUploadProgress(0);
          onClose();
        },
      });
    } else {
      form.resetFields();
      setSelectedFile(null);
      onClose();
    }
  };

  return (
    <Modal
      title="Import Raw Data from Instrument"
      open={visible}
      onCancel={handleCancel}
      onOk={() => form.submit()}
      okText="Import"
      cancelText="Cancel"
      width={700}
      confirmLoading={uploading}
      okButtonProps={{ disabled: uploading || !selectedFile }}
    >
      <Form
        form={form}
        layout="vertical"
        onFinish={handleSubmit}
      >
        {/* File Parser Selection */}
        <Form.Item
          name="fileParserId"
          label="File Parser"
          rules={[{ required: true, message: 'Please select a file parser' }]}
          tooltip="Select the parser configuration that matches your instrument's output format"
        >
          <Select
            placeholder="Select file parser"
            disabled={uploading}
            options={fileParsers.map((parser) => ({
              value: parser.id,
              label: `${parser.name} (${parser.version}) - ${parser.fileType}`,
            }))}
          />
        </Form.Item>

        {/* File Upload */}
        <Form.Item
          name="file"
          label="Raw Data File"
          rules={[{ required: true, message: 'Please upload a raw data file' }]}
          tooltip="Upload the raw data file exported from your instrument software"
        >
          <Dragger
            name="file"
            multiple={false}
            beforeUpload={handleFileSelect}
            fileList={selectedFile ? [selectedFile as any] : []}
            onRemove={() => {
              setSelectedFile(null);
              form.setFieldValue('file', null);
            }}
            disabled={uploading}
            accept=".csv,.txt,.xlsx,.xlsm"
          >
            <p className="ant-upload-drag-icon">
              <InboxOutlined />
            </p>
            <p className="ant-upload-text">Click or drag file to this area to upload</p>
            <p className="ant-upload-hint">
              Supported formats: CSV, TXT, XLSX, XLSM (Max 50MB)
            </p>
          </Dragger>
        </Form.Item>

        {/* Progress Indicator */}
        {uploading && (
          <Form.Item>
            <Progress
              percent={uploadProgress}
              status={uploadProgress === 100 ? 'success' : 'active'}
              strokeColor={{
                '0%': '#108ee9',
                '100%': '#87d068',
              }}
            />
          </Form.Item>
        )}
      </Form>

      {/* Information Footer */}
      <div style={{
        marginTop: 16,
        padding: 12,
        background: '#f5f5f5',
        borderRadius: 4,
        fontSize: 12,
        color: '#666'
      }}>
        <strong>What happens during import:</strong>
        <ul style={{ margin: '8px 0 0 0', paddingLeft: 20 }}>
          <li>File is uploaded to secure Azure File Storage</li>
          <li>Data is parsed according to selected parser configuration</li>
          <li>Analysis timestamps (Start/End) are extracted and updated</li>
          <li>QC results (SSC, ICV, Internal Standards) are extracted and validated</li>
          <li>Sample results are stored and linked to the analytical batch</li>
          <li>All actions are logged in the audit trail</li>
        </ul>
      </div>
    </Modal>
  );
};

export default ImportRawDataModal;
