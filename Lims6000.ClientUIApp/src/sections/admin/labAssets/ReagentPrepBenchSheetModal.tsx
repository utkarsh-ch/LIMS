import React, { useState, useEffect } from 'react';
import {
  Modal,
  Form,
  Input,
  DatePicker,
  Button,
  Space,
  Row,
  Col,
  Typography,
  Divider,
  Card,
  Select,
  message,
  Checkbox,
} from 'antd';
import { SaveOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';
import { PreparedReagentLabAssetRs } from './types';

const { Title, Text, Paragraph } = Typography;
const { TextArea } = Input;
const { Option } = Select;

interface ReagentPrepBenchSheetModalProps {
  visible: boolean;
  onCancel: () => void;
  onSave: (data: PreparedReagentLabAssetRs) => Promise<void>;
  editingAsset: PreparedReagentLabAssetRs | null;
  assetTypeName: string;
  isEditing: boolean;
}

interface SopField {
  id: string;
  name: string;
  displayName: string;
  fieldType: 'text' | 'date' | 'select' | 'number';
  required: boolean;
  options?: Array<{ key: string; value: string }>;
  value?: any;
  row: number;
  column: number;
  readOnly?: boolean;
}

interface ProcedureItem {
  itemNumber: string;
  text: string;
  indentLevel: number;
}

const ReagentPrepBenchSheetModal: React.FC<ReagentPrepBenchSheetModalProps> = ({
  visible,
  onCancel,
  onSave,
  editingAsset,
  assetTypeName,
  isEditing,
}) => {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const [analystNotes, setAnalystNotes] = useState('');

  // Mock SOP fields - in a real implementation, these would come from the server
  const [sopFields] = useState<SopField[]>([
    {
      id: 'preparationDate',
      name: 'preparationDate',
      displayName: 'Preparation Date',
      fieldType: 'date',
      required: true,
      row: 1,
      column: 1,
    },
    {
      id: 'preparedBy',
      name: 'preparedBy',
      displayName: 'Prepared By',
      fieldType: 'text',
      required: true,
      row: 1,
      column: 2,
    },
    {
      id: 'batchSize',
      name: 'batchSize',
      displayName: 'Batch Size (mL)',
      fieldType: 'number',
      required: true,
      row: 2,
      column: 1,
    },
    {
      id: 'solvent',
      name: 'solvent',
      displayName: 'Solvent',
      fieldType: 'select',
      required: true,
      options: [
        { key: 'Methanol', value: 'methanol' },
        { key: 'Acetonitrile', value: 'acetonitrile' },
        { key: 'Water', value: 'water' },
        { key: 'Ethanol', value: 'ethanol' },
      ],
      row: 2,
      column: 2,
    },
    {
      id: 'concentration',
      name: 'concentration',
      displayName: 'Concentration (mg/mL)',
      fieldType: 'number',
      required: false,
      row: 3,
      column: 1,
    },
    {
      id: 'storageConditions',
      name: 'storageConditions',
      displayName: 'Storage Conditions',
      fieldType: 'select',
      required: true,
      options: [
        { key: 'Room Temperature', value: 'room_temp' },
        { key: 'Refrigerated (2-8°C)', value: 'refrigerated' },
        { key: 'Frozen (-20°C)', value: 'frozen' },
        { key: 'Frozen (-80°C)', value: 'ultra_frozen' },
      ],
      row: 3,
      column: 2,
    },
  ]);

  // Mock procedure items - in a real implementation, these would come from the server
  const procedureItems: ProcedureItem[] = [
    { itemNumber: '1', text: 'Verify all materials and equipment are available and in good working condition.', indentLevel: 0 },
    { itemNumber: '2', text: 'Weigh the required amount of reagent using an analytical balance.', indentLevel: 0 },
    { itemNumber: '2.1', text: 'Record the exact weight in the batch record.', indentLevel: 1 },
    { itemNumber: '2.2', text: 'Ensure balance calibration is current.', indentLevel: 1 },
    { itemNumber: '3', text: 'Add solvent gradually while mixing to dissolve the reagent completely.', indentLevel: 0 },
    { itemNumber: '4', text: 'Transfer to appropriate volumetric flask and dilute to final volume.', indentLevel: 0 },
    { itemNumber: '5', text: 'Mix thoroughly and allow to equilibrate to room temperature.', indentLevel: 0 },
    { itemNumber: '6', text: 'Label container with NCTL ID, concentration, preparation date, and expiration date.', indentLevel: 0 },
    { itemNumber: '7', text: 'Store under appropriate conditions as specified.', indentLevel: 0 },
  ];

  useEffect(() => {
    if (visible && editingAsset) {
      form.setFieldsValue({
        nctlId: editingAsset.nctlId,
        expiresOn: editingAsset.expiresOn ? dayjs(editingAsset.expiresOn) : null,
        active: editingAsset.active !== false,
      });
      setAnalystNotes('');
    } else if (visible && !editingAsset) {
      form.resetFields();
      form.setFieldsValue({ active: true });
      setAnalystNotes('');
    }
  }, [visible, editingAsset, form]);

  const handleSave = async () => {
    try {
      setLoading(true);
      const values = await form.validateFields();
      
      const reagentData: PreparedReagentLabAssetRs = {
        preparedReagentLabAssetId: editingAsset?.preparedReagentLabAssetId || -Date.now(),
        nctlId: values.nctlId,
        expiresOn: values.expiresOn?.toDate() || null,
        effectiveOn: values.preparationDate?.toDate() || new Date(),
        active: values.active,
        labAssetTypeId: editingAsset?.labAssetTypeId || 0,
        // Add SOP field values
        sopFieldValues: sopFields.reduce((acc, field) => {
          const value = values[field.name];
          if (value !== undefined && value !== null) {
            acc[field.name] = value;
          }
          return acc;
        }, {} as any),
        analystNotes,
      };

      await onSave(reagentData);
      message.success('Reagent prepared successfully');
      onCancel();
    } catch (error) {
      console.error('Error saving reagent:', error);
      message.error('Failed to save reagent preparation');
    } finally {
      setLoading(false);
    }
  };

  const renderSopField = (field: SopField) => {
    const baseProps = {
      placeholder: `Enter ${field.displayName.toLowerCase()}`,
      disabled: field.readOnly,
    };

    switch (field.fieldType) {
      case 'text':
        return <Input {...baseProps} />;
      
      case 'number':
        return <Input {...baseProps} type="number" />;
      
      case 'date':
        return (
          <DatePicker 
            style={{ width: '100%' }} 
            format="MM/DD/YYYY"
            disabled={field.readOnly}
          />
        );
      
      case 'select':
        return (
          <Select 
            {...baseProps} 
            placeholder={`Select ${field.displayName.toLowerCase()}`}
            disabled={field.readOnly}
          >
            {field.options?.map(option => (
              <Option key={option.value} value={option.value}>
                {option.key}
              </Option>
            ))}
          </Select>
        );
      
      default:
        return <Input {...baseProps} />;
    }
  };

  // Group fields by row for layout
  const fieldsByRow = sopFields.reduce((acc, field) => {
    if (!acc[field.row]) acc[field.row] = [];
    acc[field.row].push(field);
    return acc;
  }, {} as Record<number, SopField[]>);

  return (
    <Modal
      title={
        <Space direction="vertical" size={0}>
          <Title level={4} style={{ margin: 0 }}>
            {isEditing ? 'Edit' : 'Add'} Prepared Reagent
          </Title>
          <Text type="secondary">{assetTypeName}</Text>
        </Space>
      }
      open={visible}
      onCancel={onCancel}
      width="80vw"
      style={{ top: 20 }}
      footer={[
        <Button key="cancel" onClick={onCancel} disabled={loading}>
          Cancel
        </Button>,
        <Button
          key="save"
          type="primary"
          icon={<SaveOutlined />}
          onClick={handleSave}
          loading={loading}
        >
          Save
        </Button>,
      ]}
      destroyOnClose
    >
      <div style={{ maxHeight: '70vh', overflowY: 'auto' }}>
        <Form
          form={form}
          layout="vertical"
          initialValues={{ active: true }}
          style={{ padding: '16px 0' }}
        >
          {/* Basic Information Section */}
          <Card title="Basic Information" size="small" style={{ marginBottom: 16 }}>
            <Row gutter={16}>
              <Col span={8}>
                <Form.Item
                  label="NCTL ID"
                  name="nctlId"
                  rules={[
                    { required: true, message: 'NCTL ID is required' },
                    { max: 50, message: 'NCTL ID cannot exceed 50 characters' },
                  ]}
                >
                  <Input placeholder="Enter NCTL ID" />
                </Form.Item>
              </Col>
              <Col span={8}>
                <Form.Item
                  label="Expires On"
                  name="expiresOn"
                  rules={[{ required: true, message: 'Expiration date is required' }]}
                >
                  <DatePicker style={{ width: '100%' }} format="MM/DD/YYYY" />
                </Form.Item>
              </Col>
              <Col span={8}>
                <Form.Item
                  label="Active"
                  name="active"
                  valuePropName="checked"
                >
                  <Checkbox>Asset is active</Checkbox>
                </Form.Item>
              </Col>
            </Row>
          </Card>

          {/* SOP Fields Section */}
          <Card title="Preparation Parameters" size="small" style={{ marginBottom: 16 }}>
            {Object.entries(fieldsByRow)
              .sort(([a], [b]) => parseInt(a) - parseInt(b))
              .map(([rowNumber, fields]) => (
                <Row key={rowNumber} gutter={16} style={{ marginBottom: 8 }}>
                  {fields
                    .sort((a, b) => a.column - b.column)
                    .map(field => (
                      <Col key={field.id} span={12}>
                        <Form.Item
                          label={field.displayName}
                          name={field.name}
                          rules={field.required ? [{ required: true, message: `${field.displayName} is required` }] : []}
                        >
                          {renderSopField(field)}
                        </Form.Item>
                      </Col>
                    ))}
                </Row>
              ))}
          </Card>

          {/* Procedure Section */}
          <Card title="Preparation Procedure" size="small" style={{ marginBottom: 16 }}>
            <div style={{ maxHeight: 200, overflowY: 'auto', padding: '8px 0' }}>
              {procedureItems.map((item, index) => (
                <div
                  key={index}
                  style={{
                    marginLeft: item.indentLevel * 20,
                    marginBottom: 8,
                    display: 'flex',
                    alignItems: 'flex-start',
                  }}
                >
                  <Text strong style={{ minWidth: 40, marginRight: 8 }}>
                    {item.itemNumber && `${item.itemNumber}.`}
                  </Text>
                  <Text>{item.text}</Text>
                </div>
              ))}
            </div>
          </Card>

          {/* Analyst Notes Section */}
          <Card title="Analyst Notes" size="small">
            <TextArea
              rows={4}
              value={analystNotes}
              onChange={(e) => setAnalystNotes(e.target.value)}
              placeholder="Enter any additional notes about the preparation..."
              style={{ width: '100%' }}
            />
          </Card>
        </Form>
      </div>
    </Modal>
  );
};

export default ReagentPrepBenchSheetModal;