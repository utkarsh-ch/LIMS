import React, { useState, useEffect } from 'react';

import { 
  Typography, 
  Table, 
  Alert, 
  Tag, 
  Descriptions, 
  Input, 
  InputNumber, 
  Select, 
  Switch, 
  Button,
  Space,
  Form,
  message
} from 'antd';
import { EditOutlined, SaveOutlined, CloseOutlined } from '@ant-design/icons';

import { stylePresets } from '../../../config/theme';
import {
  SopFieldRs,
  DoubleSopFieldRs,
  DateTimeSopFieldRs,
  LabAssetSopFieldRs,
  ReagentLabAssetSopFieldRs,
  TableColumnTextSopFieldRs,
  InstrumentTypeSopFieldRs,
  SopEnumSopFieldRs,
  UserSopFieldRs,
  TableColumnIntSopFieldRs,
  TableColumnDoubleSopFieldRs,
  TableColumnDateTimeFieldRs,
  TableColumnSopEnumFieldRs,
} from '../../shared/types/batchSops';
import { AdminSelectors, DropDownItem } from '../../shared/types/common';
import CardSection from '../components/CardSection';

// Create a generic SopData type that includes only the properties we need
interface SopData {
  sopFields: SopFieldRs[];
}

interface SopFieldsTabProps {
  sopData: SopData;
  editing: boolean;
  onFieldsChange?: (fields: SopFieldRs[]) => void;
  selectors?: Partial<AdminSelectors>;
}

/**
 * Component for displaying and editing SOP field definitions
 */
const SopFieldsTab: React.FC<SopFieldsTabProps> = ({ sopData, editing, onFieldsChange, selectors }) => {
  const [editingFieldId, setEditingFieldId] = useState<number | null>(null);
  const [form] = Form.useForm();
  const [localFields, setLocalFields] = useState<SopFieldRs[]>([]);

  // Sync local fields with sopData
  useEffect(() => {
    setLocalFields(sopData.sopFields || []);
  }, [sopData.sopFields]);

  /**
   * Helper function to get selector label from ID
   */
  const getSelectorLabel = (items: DropDownItem[] | undefined, id: number | null): string => {
    if (!id) return 'N/A';
    if (!items || items.length === 0) {
      return `ID: ${id}`;
    }
    const item = items.find(i => i.id === id);
    return item ? item.label : `ID: ${id}`;
  };

  /**
   * Start editing a field
   */
  const handleEditField = (field: SopFieldRs) => {
    setEditingFieldId(field.sopFieldId);
    form.setFieldsValue(field);
  };

  /**
   * Save field changes
   */
  const handleSaveField = async () => {
    try {
      const values = await form.validateFields();
      const updatedFields = localFields.map(field => {
        if (field.sopFieldId === editingFieldId) {
          return { ...field, ...values };
        }
        return field;
      });
      
      setLocalFields(updatedFields);
      if (onFieldsChange) {
        onFieldsChange(updatedFields);
      }
      
      setEditingFieldId(null);
      form.resetFields();
      message.success('Field updated successfully');
    } catch (error) {
      message.error('Please check the form for errors');
    }
  };

  /**
   * Cancel editing
   */
  const handleCancelEdit = () => {
    setEditingFieldId(null);
    form.resetFields();
  };
  // Define the columns for the SOP fields table
  const columns = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      width: '20%',
      render: (text: string) => <Typography.Text strong>{text}</Typography.Text>,
    },
    {
      title: 'Display Name',
      dataIndex: 'displayName',
      key: 'displayName',
      width: '20%',
    },
    {
      title: 'Section',
      dataIndex: 'section',
      key: 'section',
      width: '15%',
      render: (text: string) => text || <Typography.Text type="secondary">-</Typography.Text>,
    },
    {
      title: 'Type',
      dataIndex: '$type',
      key: 'type',
      width: '20%',
      render: (text: string) => {
        const typeLabel = text.replace('SopFieldRs', '').replace('TableColumn', 'Table:');
        let color = 'blue';
        if (text.includes('TableColumn')) color = 'purple';
        else if (text.includes('LabAsset')) color = 'green';
        else if (text.includes('DateTime')) color = 'orange';
        else if (text.includes('Double') || text.includes('Int')) color = 'cyan';
        return <Tag color={color}>{typeLabel}</Tag>;
      },
    },
    {
      title: 'Position',
      key: 'position',
      width: '10%',
      render: (_: any, record: SopFieldRs) => (
        <Typography.Text type="secondary">
          R{record.row || 0}:C{record.column || 0}
        </Typography.Text>
      ),
    },
    {
      title: 'Required',
      dataIndex: 'required',
      key: 'required',
      width: '10%',
      render: (value: boolean) => (value ? <Tag color="red">Required</Tag> : <Tag>Optional</Tag>),
    },
    {
      title: 'Read Only',
      dataIndex: 'readOnly',
      key: 'readOnly',
      width: '10%',
      render: (value: boolean) => value ? <Tag color="gray">Read Only</Tag> : null,
    },
  ];

  /**
   * Helper function to render editable form fields for specific field types
   */
  const renderEditableFieldProperties = (record: SopFieldRs) => {
    return (
      <Form form={form} layout="vertical" initialValues={record}>
        <Space direction="vertical" style={{ width: '100%' }}>
          {/* Common fields */}
          <Form.Item label="Display Name" name="displayName">
            <Input />
          </Form.Item>
          
          <Form.Item label="Section" name="section">
            <Input />
          </Form.Item>
          
          <Form.Item label="Required" name="required" valuePropName="checked">
            <Switch />
          </Form.Item>
          
          <Form.Item label="Read Only" name="readOnly" valuePropName="checked">
            <Switch />
          </Form.Item>

          {/* Type-specific fields */}
          {(record.$type === 'LabAssetSopFieldRs' || record.$type === 'ReagentLabAssetSopFieldRs') && (
            <Form.Item 
              label="Lab Asset Type" 
              name="labAssetTypeId"
              rules={[{ required: true, message: 'Please select a lab asset type' }]}
            >
              <Select
                showSearch
                optionFilterProp="label"
                placeholder="Select a lab asset type"
                options={selectors?.labAssetTypes?.map(item => ({
                  value: item.id,
                  label: item.label
                }))}
              />
            </Form.Item>
          )}

          {record.$type === 'InstrumentTypeSopFieldRs' && (
            <Form.Item 
              label="Instrument Type" 
              name="instrumentTypeId"
              rules={[{ required: true, message: 'Please select an instrument type' }]}
            >
              <Select
                showSearch
                optionFilterProp="label"
                placeholder="Select an instrument type"
                options={selectors?.instrumentTypes?.map(item => ({
                  value: item.id,
                  label: item.label
                }))}
              />
            </Form.Item>
          )}

          {record.$type === 'SopEnumSopFieldRs' && (
            <Form.Item 
              label="SOP Enum Type" 
              name="sopEnumTypeId"
              rules={[{ required: true, message: 'Please select a SOP enum type' }]}
            >
              <Select
                showSearch
                optionFilterProp="label"
                placeholder="Select a SOP enum type"
                options={selectors?.sopEnumTypes?.map(item => ({
                  value: item.id,
                  label: item.label
                }))}
              />
            </Form.Item>
          )}

          {record.$type === 'UserSopFieldRs' && (
            <>
              <Form.Item 
                label="Role" 
                name="role"
              >
                <Input placeholder="Enter role (e.g., Admin, Analyst)" />
              </Form.Item>
              <Form.Item 
                label="Permission" 
                name="permission"
              >
                <Input placeholder="Enter permission (optional)" />
              </Form.Item>
            </>
          )}

          {record.$type === 'DoubleSopFieldRs' && (
            <>
              <Form.Item label="Min Value" name="minDoubleValue">
                <InputNumber style={{ width: '100%' }} />
              </Form.Item>
              <Form.Item label="Max Value" name="maxDoubleValue">
                <InputNumber style={{ width: '100%' }} />
              </Form.Item>
              <Form.Item label="Precision" name="precision">
                <InputNumber min={0} max={10} style={{ width: '100%' }} />
              </Form.Item>
            </>
          )}

          {record.$type === 'DateTimeSopFieldRs' && (
            <Form.Item label="Date Part Only" name="datePartOnly" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}

          {/* Table column specific fields */}
          {record.$type?.includes('TableColumn') && (
            <>
              <Form.Item label="Table Name" name="tableName">
                <Input />
              </Form.Item>
              <Form.Item label="Column Width" name="columnWidth">
                <InputNumber min={50} max={500} style={{ width: '100%' }} />
              </Form.Item>
              <Form.Item label="VM Property Name" name="vmPropertyName">
                <Input />
              </Form.Item>
            </>
          )}

          {/* Action buttons */}
          <Space>
            <Button type="primary" icon={<SaveOutlined />} onClick={handleSaveField}>
              Save
            </Button>
            <Button icon={<CloseOutlined />} onClick={handleCancelEdit}>
              Cancel
            </Button>
          </Space>
        </Space>
      </Form>
    );
  };

  /**
   * Helper function to render field-specific properties in the expandable row
   */
  const renderFieldProperties = (record: SopFieldRs) => {
    // If this field is being edited, show the edit form
    if (editingFieldId === record.sopFieldId) {
      return renderEditableFieldProperties(record);
    }

    // Create a list of field properties based on the field type
    const properties: [string, any][] = [];

    // Add common properties for all field types
    properties.push(['Field Type', record.$type.replace('SopFieldRs', '')]);
    
    if (record.section) {
      properties.push(['Section', record.section]);
    }
    
    if (record.batchPropertyName) {
      properties.push(['Batch Property Name', record.batchPropertyName]);
    }
    
    properties.push(['Required', record.required ? 'Yes' : 'No']);
    properties.push(['Read Only', record.readOnly ? 'Yes' : 'No']);
    
    if (record.row !== null && record.row !== undefined) {
      properties.push(['Row Position', record.row]);
    }
    
    if (record.column !== null && record.column !== undefined) {
      properties.push(['Column Position', record.column]);
    }
    
    // Add validation messages if present
    if (record.requiredMessage) {
      properties.push(['Required Message', record.requiredMessage]);
    }
    
    if (record.minValueMessage) {
      properties.push(['Min Value Message', record.minValueMessage]);
    }
    
    if (record.maxValueMessage) {
      properties.push(['Max Value Message', record.maxValueMessage]);
    }
    
    if (record.regexMessage) {
      properties.push(['Regex Message', record.regexMessage]);
    }

    // Add type-specific properties
    switch (record.$type) {
      case 'DoubleSopFieldRs':
        const doubleField = record as DoubleSopFieldRs;
        if (doubleField.minDoubleValue !== null && doubleField.minDoubleValue !== undefined) {
          properties.push(['Min Value', doubleField.minDoubleValue]);
        }
        if (doubleField.maxDoubleValue !== null && doubleField.maxDoubleValue !== undefined) {
          properties.push(['Max Value', doubleField.maxDoubleValue]);
        }
        if (doubleField.precision !== null && doubleField.precision !== undefined) {
          properties.push(['Precision', doubleField.precision]);
        }
        break;
        
      case 'DateTimeSopFieldRs':
        const dateField = record as DateTimeSopFieldRs;
        properties.push(['Date Part Only', dateField.datePartOnly ? 'Yes' : 'No']);
        break;
        
      case 'LabAssetSopFieldRs':
        const labAssetField = record as LabAssetSopFieldRs;
        if (labAssetField.labAssetTypeId) {
          const labAssetTypeName = getSelectorLabel(selectors?.labAssetTypes, labAssetField.labAssetTypeId);
          properties.push(['Lab Asset Type', labAssetTypeName]);
        } else {
          properties.push(['Lab Asset Type', 'Not Set']);
        }
        break;
        
      case 'ReagentLabAssetSopFieldRs':
        const reagentField = record as LabAssetSopFieldRs;
        if (reagentField.labAssetTypeId) {
          const labAssetTypeName = getSelectorLabel(selectors?.labAssetTypes, reagentField.labAssetTypeId);
          properties.push(['Lab Asset Type', labAssetTypeName]);
        }
        properties.push(['Field Type Note', 'Reagent-specific lab asset field']);
        break;
        
      case 'InstrumentTypeSopFieldRs':
        const instrumentField = record as InstrumentTypeSopFieldRs;
        if (instrumentField.instrumentTypeId) {
          const instrumentTypeName = getSelectorLabel(selectors?.instrumentTypes, instrumentField.instrumentTypeId);
          properties.push(['Instrument Type', instrumentTypeName]);
        }
        break;
        
      case 'SopEnumSopFieldRs':
        const enumField = record as SopEnumSopFieldRs;
        if (enumField.sopEnumTypeId) {
          const sopEnumTypeName = getSelectorLabel(selectors?.sopEnumTypes, enumField.sopEnumTypeId);
          properties.push(['SOP Enum Type', sopEnumTypeName]);
        }
        break;
        
      case 'UserSopFieldRs':
        const userField = record as UserSopFieldRs;
        if (userField.role) {
          properties.push(['Role', userField.role]);
        }
        if (userField.permission) {
          properties.push(['Permission', userField.permission]);
        } else {
          properties.push(['Permission', 'Any']);
        }
        break;
        
      case 'TextSopFieldRs':
        // Text field has no additional specific properties beyond common ones
        break;
        
      // Table Column field types
      case 'TableColumnTextSopFieldRs':
        const textColField = record as TableColumnTextSopFieldRs;
        properties.push(['Table Name', textColField.tableName]);
        if (textColField.columnWidth) {
          properties.push(['Column Width', textColField.columnWidth]);
        }
        if (textColField.vmPropertyName) {
          properties.push(['VM Property Name', textColField.vmPropertyName]);
        }
        if (textColField.validationRegex) {
          properties.push(['Validation Regex', textColField.validationRegex]);
        }
        if (textColField.minLength !== null && textColField.minLength !== undefined) {
          properties.push(['Min Length', textColField.minLength]);
        }
        if (textColField.maxLength !== null && textColField.maxLength !== undefined) {
          properties.push(['Max Length', textColField.maxLength]);
        }
        break;
        
      case 'TableColumnIntSopFieldRs':
        const intColField = record as TableColumnIntSopFieldRs;
        properties.push(['Table Name', intColField.tableName]);
        if (intColField.columnWidth) {
          properties.push(['Column Width', intColField.columnWidth]);
        }
        if (intColField.vmPropertyName) {
          properties.push(['VM Property Name', intColField.vmPropertyName]);
        }
        if (intColField.minIntValue !== null && intColField.minIntValue !== undefined) {
          properties.push(['Min Value', intColField.minIntValue]);
        }
        if (intColField.maxIntValue !== null && intColField.maxIntValue !== undefined) {
          properties.push(['Max Value', intColField.maxIntValue]);
        }
        break;
        
      case 'TableColumnDoubleSopFieldRs':
        const doubleColField = record as TableColumnDoubleSopFieldRs;
        properties.push(['Table Name', doubleColField.tableName]);
        if (doubleColField.columnWidth) {
          properties.push(['Column Width', doubleColField.columnWidth]);
        }
        if (doubleColField.vmPropertyName) {
          properties.push(['VM Property Name', doubleColField.vmPropertyName]);
        }
        if (doubleColField.minDoubleValue !== null && doubleColField.minDoubleValue !== undefined) {
          properties.push(['Min Value', doubleColField.minDoubleValue]);
        }
        if (doubleColField.maxDoubleValue !== null && doubleColField.maxDoubleValue !== undefined) {
          properties.push(['Max Value', doubleColField.maxDoubleValue]);
        }
        if (doubleColField.precision !== null && doubleColField.precision !== undefined) {
          properties.push(['Precision', doubleColField.precision]);
        }
        break;
        
      case 'TableColumnDateTimeFieldRs':
        const dateColField = record as TableColumnDateTimeFieldRs;
        properties.push(['Table Name', dateColField.tableName]);
        if (dateColField.columnWidth) {
          properties.push(['Column Width', dateColField.columnWidth]);
        }
        if (dateColField.vmPropertyName) {
          properties.push(['VM Property Name', dateColField.vmPropertyName]);
        }
        properties.push(['Date Part Only', dateColField.datePartOnly ? 'Yes' : 'No']);
        break;
        
      case 'TableColumnSopEnumFieldRs':
        const enumColField = record as TableColumnSopEnumFieldRs;
        properties.push(['Table Name', enumColField.tableName]);
        if (enumColField.columnWidth) {
          properties.push(['Column Width', enumColField.columnWidth]);
        }
        if (enumColField.vmPropertyName) {
          properties.push(['VM Property Name', enumColField.vmPropertyName]);
        }
        break;
        
      default:
        properties.push(['Unknown Type', 'This field type is not recognized']);
        break;
    }

    return (
      <div>
        <Descriptions size="small" bordered column={2}>
          {properties.map(([label, value]) => (
            <Descriptions.Item key={label} label={label}>
              {value}
            </Descriptions.Item>
          ))}
        </Descriptions>
        {editing && (
          <div style={{ marginTop: 16 }}>
            <Button 
              icon={<EditOutlined />} 
              onClick={() => handleEditField(record)}
              type="primary"
            >
              Edit Field Properties
            </Button>
          </div>
        )}
      </div>
    );
  };

  return (
    <CardSection title="SOP Fields" style={stylePresets.contentCard}>
      {!localFields || localFields.length === 0 ? (
        <Alert
          message="No Fields Defined"
          description="This SOP does not have any custom fields defined."
          type="info"
          showIcon
        />
      ) : (
        <Table
          dataSource={localFields}
          rowKey="sopFieldId"
          size="small"
          columns={columns}
          expandable={{
            expandedRowRender: renderFieldProperties,
          }}
          pagination={false}
        />
      )}
    </CardSection>
  );
};

export default SopFieldsTab;
