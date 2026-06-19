import React, { useState, useEffect } from 'react';
import {
  Modal,
  Form,
  Input,
  DatePicker,
  InputNumber,
  Checkbox,
  Select,
  Upload,
  Button,
  Space,
  App,
  Typography,
  Alert,
} from 'antd';
import { UploadOutlined, DeleteOutlined } from '@ant-design/icons';
import type { UploadFile } from 'antd/es/upload/interface';
import dayjs from 'dayjs';
import { AdminSelectors } from '../../shared/types/common';
import { AddInstrumentCalibrationRequest, DocumentUploadRequest } from './types';

const { Text, Paragraph } = Typography;
const { Option } = Select;
const { TextArea } = Input;

interface InstrumentCalibrationModalProps {
  /** Whether the modal is visible */
  visible: boolean;
  /** Callback when modal should close */
  onClose: () => void;
  /** Instrument ID */
  instrumentId: number;
  /** Instrument name for display */
  instrumentName: string;
  /** Lab ID for context */
  labId: number;
  /** Selectors for dropdowns */
  selectors: AdminSelectors | null;
  /** Callback when calibration is saved */
  onSave: (request: AddInstrumentCalibrationRequest) => Promise<void>;
}

const AFFIRMATION_TEXT = 'This calibration meets all North Coast calibration and data integrity requirements.';

const InstrumentCalibrationModal: React.FC<InstrumentCalibrationModalProps> = ({
  visible,
  onClose,
  instrumentId,
  instrumentName,
  labId,
  selectors,
  onSave,
}) => {
  const { message } = App.useApp();
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const [fileList, setFileList] = useState<UploadFile[]>([]);
  const [affirmationChecked, setAffirmationChecked] = useState(false);

  // Reset form when modal opens/closes
  useEffect(() => {
    if (visible) {
      form.resetFields();
      setFileList([]);
      setAffirmationChecked(false);
      // Set default calibration date to now
      form.setFieldsValue({
        calibrationDate: dayjs(),
      });
    }
  }, [visible, form]);

  const handleFileChange = ({ fileList: newFileList }: any) => {
    setFileList(newFileList);
  };

  const beforeUpload = (file: File) => {
    // Prevent auto-upload, we'll handle files manually
    return false;
  };

  const handleRemoveFile = (file: UploadFile) => {
    const index = fileList.indexOf(file);
    const newFileList = fileList.slice();
    newFileList.splice(index, 1);
    setFileList(newFileList);
  };

  const convertFileToBase64 = (file: File): Promise<string> => {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(file);
      reader.onload = () => {
        if (typeof reader.result === 'string') {
          // Remove data URL prefix (e.g., "data:image/png;base64,")
          const base64 = reader.result.split(',')[1];
          resolve(base64);
        } else {
          reject(new Error('Failed to convert file to base64'));
        }
      };
      reader.onerror = error => reject(error);
    });
  };

  const handleSave = async () => {
    try {
      setLoading(true);

      // Validate form fields
      const values = await form.validateFields();

      // Validate files
      if (fileList.length === 0) {
        message.error('At least one file must be uploaded');
        return;
      }

      // Validate affirmation
      if (!affirmationChecked) {
        message.error('You must affirm that the calibration meets all requirements');
        return;
      }

      // Convert files to base64 for upload
      const documents: DocumentUploadRequest[] = await Promise.all(
        fileList.map(async (file) => {
          const base64Content = await convertFileToBase64(file.originFileObj as File);
          return {
            entityType: 'Instrument' as const,
            entityId: instrumentId,
            folder: 'Calibrations',
            documentType: 'Calibration',
            name: `Calibration - ${dayjs(values.calibrationDate).format('YYYY-MM-DD HH:mm')}`,
            version: '1.0',
            effectiveOn: values.calibrationDate.toISOString(),
            fileContent: base64Content,
            fileName: file.name,
            labId: labId,
          };
        })
      );

      const request: AddInstrumentCalibrationRequest = {
        instrumentId: instrumentId,
        calibrationDate: values.calibrationDate.toISOString(),
        correlationCoefficient: values.correlationCoefficient,
        performedByUserId: values.performedByUserId,
        electronicSignatureName: values.electronicSignatureName,
        affirmationText: AFFIRMATION_TEXT,
        labId: labId,
        documents: documents,
      };

      await onSave(request);
      message.success('Calibration record created successfully');
      onClose();
    } catch (error: any) {
      console.error('Form validation or save failed:', error);
      if (error.errorFields) {
        message.error('Please fill in all required fields');
      } else {
        message.error(`Failed to save calibration: ${error.message || 'Unknown error'}`);
      }
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = () => {
    form.resetFields();
    setFileList([]);
    setAffirmationChecked(false);
    onClose();
  };

  return (
    <Modal
      title={`Add Calibration - ${instrumentName}`}
      open={visible}
      onOk={handleSave}
      onCancel={handleCancel}
      width={700}
      confirmLoading={loading}
      destroyOnClose
      okText="Save Calibration"
      cancelText="Cancel"
    >
      <Alert
        message="Calibration Record"
        description="This record is permanent and cannot be edited after creation. Please ensure all information is accurate."
        type="info"
        showIcon
        style={{ marginBottom: 16 }}
      />

      <Form form={form} layout="vertical">
        {/* Calibration Date/Time */}
        <Form.Item
          label="Calibration Completed Date/Time"
          name="calibrationDate"
          rules={[{ required: true, message: 'Please select when the calibration was completed' }]}
        >
          <DatePicker
            showTime
            style={{ width: '100%' }}
            format="MM/DD/YYYY HH:mm"
            placeholder="Select date and time"
          />
        </Form.Item>

        {/* Correlation Coefficient (R²) */}
        <Form.Item
          label="Correlation Coefficient (R²)"
          name="correlationCoefficient"
          rules={[
            { required: true, message: 'Please enter the correlation coefficient' },
            {
              type: 'number',
              min: 0,
              max: 1,
              message: 'R² must be between 0 and 1',
            },
          ]}
          extra="Enter a value between 0.0 and 1.0"
        >
          <InputNumber
            style={{ width: '100%' }}
            placeholder="e.g., 0.9995"
            step={0.0001}
            precision={4}
            min={0}
            max={1}
          />
        </Form.Item>

        {/* Performed By User */}
        <Form.Item
          label="Performed By"
          name="performedByUserId"
          rules={[{ required: true, message: 'Please select who performed the calibration' }]}
        >
          <Select
            placeholder="Select user"
            showSearch
            filterOption={(input, option) =>
              (option?.children as string).toLowerCase().includes(input.toLowerCase())
            }
          >
            {selectors?.userLabs?.map((user) => (
              <Option key={user.id} value={user.id}>
                {user.label}
              </Option>
            ))}
          </Select>
        </Form.Item>

        {/* Electronic Signature */}
        <Form.Item
          label="Electronic Signature"
          name="electronicSignatureName"
          rules={[
            { required: true, message: 'Please enter your name for electronic signature' },
            { max: 250, message: 'Name cannot exceed 250 characters' },
          ]}
          extra="Type your full name to electronically sign this calibration record"
        >
          <Input placeholder="Enter your full name" autoComplete="off" />
        </Form.Item>

        {/* File Upload */}
        <Form.Item
          label="Calibration Files"
          required
          extra="Upload at least one file (Excel workbook, PDF, image, etc.)"
        >
          <Upload
            fileList={fileList}
            onChange={handleFileChange}
            beforeUpload={beforeUpload}
            onRemove={handleRemoveFile}
            multiple
          >
            <Button icon={<UploadOutlined />}>Select Files</Button>
          </Upload>
          {fileList.length === 0 && (
            <Text type="danger" style={{ fontSize: 12, marginTop: 4, display: 'block' }}>
              At least one file is required
            </Text>
          )}
        </Form.Item>

        {/* Affirmation Checkbox */}
        <Form.Item>
          <Checkbox
            checked={affirmationChecked}
            onChange={(e) => setAffirmationChecked(e.target.checked)}
          >
            <Text strong>{AFFIRMATION_TEXT}</Text>
          </Checkbox>
          {!affirmationChecked && (
            <Text type="danger" style={{ fontSize: 12, marginTop: 4, display: 'block' }}>
              You must affirm this statement to proceed
            </Text>
          )}
        </Form.Item>
      </Form>

      <Alert
        message="Record Information"
        description="The system will automatically record the date, time, and user creating this calibration record."
        type="warning"
        showIcon
        style={{ marginTop: 16 }}
      />
    </Modal>
  );
};

export default InstrumentCalibrationModal;
