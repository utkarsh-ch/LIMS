import React, { useState } from 'react';
import {
  UploadOutlined,
  FileExcelOutlined,
  CheckCircleOutlined,
  ClearOutlined,
} from '@ant-design/icons';
import {
  Card,
  Upload,
  Button,
  message,
  Alert,
  Space,
  Typography,
} from 'antd';
import type { UploadFile, UploadProps } from 'antd/es/upload/interface';

import PageHeader from '../shared/components/PageHeader';
import metrcReceivingService from './metrcReceivingService';

const { Text } = Typography;

const ImportManifestFromFile: React.FC = () => {
  const [fileList, setFileList] = useState<UploadFile[]>([]);
  const [importing, setImporting] = useState(false);
  const [errors, setErrors] = useState<string[]>([]);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const handleUploadChange: UploadProps['onChange'] = ({ fileList }) => {
    // Only keep the last file
    const latestFile = fileList.slice(-1);
    setFileList(latestFile);
    setErrors([]);
    setSuccessMessage(null);
  };

  const handleReset = () => {
    setFileList([]);
    setErrors([]);
    setSuccessMessage(null);
  };

  const handleImport = async () => {
    if (fileList.length === 0 || !fileList[0].originFileObj) {
      message.error('Please select an Excel file to import');
      return;
    }

    const file = fileList[0].originFileObj;

    // Validate file size (10 bytes - 2MB)
    if (file.size < 10) {
      message.error('File is too small');
      return;
    }
    if (file.size > 2048000) {
      message.error('File is too large (max 2MB)');
      return;
    }

    setImporting(true);
    setErrors([]);
    setSuccessMessage(null);

    try {
      const result = await metrcReceivingService.importManifestFromFile(file);

      if (result.success) {
        setSuccessMessage(result.message || 'Manifest imported successfully');
        message.success('Manifest imported successfully');
        // Reset
        setFileList([]);
      } else {
        setErrors(result.data || [result.message]);
        message.error('Import failed - check errors below');
      }
    } catch (error: any) {
      console.error('Import error:', error);
      // Try to get the server error message from response
      const serverMessage = error.response?.data?.message;
      const errorMessage = serverMessage || error.userMessage || error.message || 'Failed to import manifest';
      setErrors([errorMessage]);
      message.error('Import failed - check errors below');
    } finally {
      setImporting(false);
    }
  };

  const uploadProps: UploadProps = {
    accept: '.xlsx',
    beforeUpload: (file) => {
      // Validate file size
      if (file.size < 10) {
        message.error('File is too small');
        return Upload.LIST_IGNORE;
      }
      if (file.size > 2048000) {
        message.error('File is too large (max 2MB)');
        return Upload.LIST_IGNORE;
      }
      return false; // Prevent auto upload
    },
    fileList,
    onChange: handleUploadChange,
    maxCount: 1,
  };

  return (
    <div className="page-container">
      <PageHeader
        title="Import Manifest from File"
        subtitle="Import METRC manifest data from an Excel file"
      />

      <Card>
        <div style={{ maxWidth: 600 }}>
          <div style={{ marginBottom: 16 }}>
            <Upload {...uploadProps}>
              <Button icon={<UploadOutlined />}>
                Select Excel File (.xlsx)
              </Button>
            </Upload>
            {fileList.length > 0 && (
              <div style={{ marginTop: 8 }}>
                <Space>
                  <FileExcelOutlined style={{ color: '#52c41a' }} />
                  <Text>{fileList[0].name}</Text>
                  <Text type="secondary">
                    ({(fileList[0].size! / 1024).toFixed(1)} KB)
                  </Text>
                </Space>
              </div>
            )}
            <div style={{ marginTop: 4 }}>
              <Text type="secondary">
                Select the .xlsx file exported from METRC (max 2MB)
              </Text>
            </div>
          </div>

          {errors.length > 0 && (
            <div style={{ marginBottom: 16 }}>
              <Alert
                type="error"
                message="Import Errors"
                description={
                  <ul style={{ margin: 0, paddingLeft: 20 }}>
                    {errors.map((error, index) => (
                      <li key={index} style={{ color: 'red' }}>{error}</li>
                    ))}
                  </ul>
                }
                showIcon
              />
            </div>
          )}

          {successMessage && (
            <div style={{ marginBottom: 16 }}>
              <Alert
                type="success"
                message={successMessage}
                icon={<CheckCircleOutlined />}
                showIcon
              />
            </div>
          )}

          <Space>
            <Button
              type="primary"
              onClick={handleImport}
              loading={importing}
              disabled={fileList.length === 0 || errors.length > 0}
              icon={<UploadOutlined />}
            >
              {importing ? 'Importing...' : 'Upload'}
            </Button>
            {(fileList.length > 0 || errors.length > 0) && (
              <Button
                onClick={handleReset}
                disabled={importing}
                icon={<ClearOutlined />}
              >
                Reset
              </Button>
            )}
          </Space>
        </div>
      </Card>
    </div>
  );
};

export default ImportManifestFromFile;
