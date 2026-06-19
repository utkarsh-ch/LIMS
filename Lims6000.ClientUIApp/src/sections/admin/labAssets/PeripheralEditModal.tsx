import React, { useState, useEffect } from 'react';
import {
  Modal,
  Form,
  Select,
  App,
  Table,
  Radio,
  Space,
  Tag,
  Row,
  Col,
} from 'antd';
import { InstrumentPeripheralRs, DurableLabAssetRs, LabAssetTypeRs } from './types';
import { AdminSelectors } from '../../shared/types/common';
import { fetchLabAssetTypes, fetchDurableLabAssets } from './labAssetService';
import { useLabContext } from '../auth/useLabContext';
import type { ColumnsType } from 'antd/es/table';

const { Option } = Select;

interface PeripheralEditModalProps {
  /** Whether the modal is visible */
  visible: boolean;
  /** Callback when modal should close */
  onClose: () => void;
  /** Peripheral being edited (null for new) */
  peripheral: InstrumentPeripheralRs | null;
  /** Instrument name for display */
  instrumentName: string;
  /** Available selectors for durable lab assets */
  selectors: AdminSelectors | null;
  /** Callback when peripheral is saved */
  onSave: (peripheral: InstrumentPeripheralRs) => void;
}

const PeripheralEditModal: React.FC<PeripheralEditModalProps> = ({
  visible,
  onClose,
  peripheral,
  instrumentName,
  selectors,
  onSave,
}) => {
  const { message } = App.useApp();
  const { currentLab } = useLabContext();
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);
  const [loadingAssetTypes, setLoadingAssetTypes] = useState(false);
  const [labAssetTypes, setLabAssetTypes] = useState<LabAssetTypeRs[]>([]);
  const [durableAssets, setDurableAssets] = useState<DurableLabAssetRs[]>([]);
  const [selectedAssetId, setSelectedAssetId] = useState<number | null>(null);
  const [peripheralTypeError, setPeripheralTypeError] = useState<string>('');
  const [assetSelectionError, setAssetSelectionError] = useState<string>('');

  const isNew = !peripheral || peripheral.instrumentPeripheralId <= 0;

  // Load lab asset types when modal opens
  useEffect(() => {
    if (visible && currentLab?.labId) {
      loadLabAssetTypes();
    }
  }, [visible, currentLab?.labId]);

  // Initialize form when modal opens or peripheral changes
  useEffect(() => {
    if (visible) {
      form.resetFields();
      if (peripheral) {
        form.setFieldsValue({
          peripheralType: peripheral.peripheralType || '',
        });
        setSelectedAssetId(peripheral.durableLabAssetId || null);
      } else {
        // For new peripheral, clear the form
        form.setFieldsValue({
          peripheralType: '',
        });
        setSelectedAssetId(null);
      }
    }
  }, [visible, peripheral, form]);

  // Reset form when modal closes
  useEffect(() => {
    if (!visible) {
      form.resetFields();
      setSelectedAssetId(null);
      setPeripheralTypeError('');
      setAssetSelectionError('');
    }
  }, [visible, form]);

  const loadLabAssetTypes = async () => {
    try {
      if (!currentLab) {
        console.warn('No current lab context available');
        return;
      }
      
      setLoadingAssetTypes(true);
      const types = await fetchLabAssetTypes(currentLab.labId);
      
      // Debug asset types
      console.log('All asset types received:', types.length);
      if (types.length > 0) {
        console.log('Sample asset type:', types[0]);
        console.log('All asset type values:', [...new Set(types.map(t => t.assetType))]);
      }
      
      // Try different possible values for durable asset type
      const possibleValues = ['Durable Asset', 'DurableAsset', 'durable asset', 'DURABLE_ASSET'];
      let durableTypes: any[] = [];
      
      for (const value of possibleValues) {
        durableTypes = types.filter(t => t.assetType === value);
        if (durableTypes.length > 0) {
          console.log(`Found ${durableTypes.length} durable assets with value: "${value}"`);
          break;
        }
      }
      
      if (durableTypes.length === 0 && types.length > 0) {
        console.log('No durable assets found with any expected value. Showing all types for debugging.');
        message.warning('No durable asset types found - showing all asset types for debugging');
        durableTypes = types; // Show all for debugging
      }
      
      setLabAssetTypes(durableTypes);
      
      if (types.length === 0) {
        message.error('No asset types returned from API');
      } else if (durableTypes.length === 0) {
        message.warning('No durable asset types found for this lab');
      }
    } catch (error) {
      console.error('Error loading lab asset types:', error);
      message.error('Failed to load lab asset types');
    } finally {
      setLoadingAssetTypes(false);
    }
  };

  const loadDurableAssets = async (labAssetTypeId: number) => {
    try {
      if (!currentLab) return [];
      
      const assets = await fetchDurableLabAssets(currentLab.labId);
      const filteredAssets = assets.filter(a => a.labAssetTypeId === labAssetTypeId);
      return filteredAssets;
    } catch (error) {
      console.error('Error loading durable assets:', error);
      message.error('Failed to load durable assets');
      return [];
    }
  };

  const handleSave = async () => {
    try {
      setLoading(true);
      const values = await form.validateFields();
      
      // Validate peripheral type
      if (!values.peripheralType) {
        setPeripheralTypeError('Peripheral type is required');
        return;
      }
      
      // Validate asset selection
      if (!selectedAssetId) {
        setAssetSelectionError('At least one lab asset must be selected');
        return;
      }
      
      const updatedPeripheral: InstrumentPeripheralRs = {
        ...peripheral!,
        peripheralType: values.peripheralType,
        durableLabAssetId: selectedAssetId,
      };

      onSave(updatedPeripheral);
      onClose();
      message.success(`Peripheral ${isNew ? 'created' : 'updated'} successfully`);
    } catch (error) {
      console.error('Form validation failed:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleExpand = async (expanded: boolean, record: LabAssetTypeRs) => {
    if (expanded) {
      // Load durable assets for this type
      const assets = await loadDurableAssets(record.labAssetTypeId);
      setDurableAssets(prevAssets => {
        // Remove any existing assets for this type and add new ones
        const filteredPrev = prevAssets.filter(a => a.labAssetTypeId !== record.labAssetTypeId);
        return [...filteredPrev, ...assets];
      });
    }
  };

  const handleAssetSelect = (assetId: number) => {
    setSelectedAssetId(assetId);
    setAssetSelectionError('');
  };

  // Define columns for lab asset types table
  const assetTypeColumns: ColumnsType<LabAssetTypeRs> = [
    {
      title: 'Category',
      dataIndex: 'category',
      key: 'category',
      width: 200,
    },
    {
      title: 'Sub Category',
      dataIndex: 'subCategory',
      key: 'subCategory',
      width: 200,
    },
    {
      title: 'Sub Sub Category',
      dataIndex: 'subSubCategory',
      key: 'subSubCategory',
      width: 200,
    },
    {
      title: 'Asset Type',
      dataIndex: 'assetType',
      key: 'assetType',
      width: 150,
    },
  ];

  // Define columns for durable assets table
  const durableAssetColumns: ColumnsType<DurableLabAssetRs> = [
    {
      title: 'Select',
      key: 'select',
      width: 80,
      render: (_, record) => (
        <Radio
          checked={selectedAssetId === record.durableLabAssetId}
          onChange={() => handleAssetSelect(record.durableLabAssetId)}
        />
      ),
    },
    {
      title: 'NCTL ID',
      dataIndex: 'nctlId',
      key: 'nctlId',
      width: 120,
    },
    {
      title: 'Out of Service',
      dataIndex: 'outOfService',
      key: 'outOfService',
      width: 120,
      render: (outOfService: boolean) => (
        <Tag color={outOfService ? 'red' : 'green'}>
          {outOfService ? 'Yes' : 'No'}
        </Tag>
      ),
    },
    {
      title: 'Last Calibration',
      dataIndex: 'lastCalibratedOn',
      key: 'lastCalibratedOn',
      width: 140,
      render: (date: string) => date ? new Date(date).toLocaleDateString() : '',
    },
    {
      title: 'Next Calibration',
      dataIndex: 'nextCalibrationOn',
      key: 'nextCalibrationOn',
      width: 140,
      render: (date: string) => date ? new Date(date).toLocaleDateString() : '',
    },
    {
      title: 'Location',
      dataIndex: 'location',
      key: 'location',
      width: 150,
    },
    {
      title: 'Model',
      dataIndex: 'model',
      key: 'model',
      width: 150,
    },
    {
      title: 'Manufacturer',
      dataIndex: 'manufacturer',
      key: 'manufacturer',
      width: 150,
    },
    {
      title: 'Serial #',
      dataIndex: 'serialNr',
      key: 'serialNr',
      width: 120,
    },
  ];

  // Expandable row render function
  const expandedRowRender = (record: LabAssetTypeRs) => {
    const assetsForType = durableAssets.filter(a => a.labAssetTypeId === record.labAssetTypeId);
    
    return (
      <Table
        columns={durableAssetColumns}
        dataSource={assetsForType}
        pagination={false}
        size="small"
        rowKey="durableLabAssetId"
        locale={{ emptyText: 'No durable assets found for this type' }}
      />
    );
  };

  const handleCancel = () => {
    form.resetFields();
    onClose();
  };

  return (
    <Modal
      title={`${isNew ? 'Add' : 'Edit'} Peripheral - ${instrumentName}`}
      open={visible}
      onOk={handleSave}
      onCancel={handleCancel}
      width={1200}
      confirmLoading={loading}
      destroyOnClose
    >
      <Form form={form} layout="vertical">
        <Row gutter={16}>
          <Col span={8}>
            <Form.Item
              label={`Peripheral Type (${selectors?.peripheralTypes?.length || 0} available)`}
              name="peripheralType"
              validateStatus={peripheralTypeError ? 'error' : ''}
              help={peripheralTypeError}
            >
              <Select 
                placeholder="Select peripheral type"
                showSearch
                filterOption={(input, option) =>
                  (option?.children as unknown as string)?.toLowerCase().includes(input.toLowerCase())
                }
                onChange={() => setPeripheralTypeError('')}
              >
                {selectors?.peripheralTypes?.length > 0 ? (
                  selectors.peripheralTypes.map((type, index) => (
                    <Option key={`type-${type.id}-${index}`} value={type.label}>
                      {type.label}
                    </Option>
                  ))
                ) : (
                  <Option disabled value="">
                    {selectors ? 'No peripheral types available' : 'Loading peripheral types...'}
                  </Option>
                )}
              </Select>
            </Form.Item>
          </Col>
        </Row>
        
        <Row>
          <Col span={24}>
            <Form.Item
              label={`Lab Asset Selection (${labAssetTypes.length} types loaded)`}
              validateStatus={assetSelectionError ? 'error' : ''}
              help={assetSelectionError}
            >
              {/* Debug info */}
              {labAssetTypes.length > 0 && (
                <div style={{ marginBottom: 8, fontSize: '12px', color: '#666' }}>
                  Sample data: {labAssetTypes[0].category} - {labAssetTypes[0].assetType}
                </div>
              )}
              <Table
                columns={assetTypeColumns}
                dataSource={labAssetTypes}
                pagination={false}
                size="small"
                rowKey="labAssetTypeId"
                loading={loadingAssetTypes}
                expandable={{
                  expandedRowRender,
                  onExpand: handleExpand,
                }}
                locale={{ emptyText: loadingAssetTypes ? 'Loading...' : 'No lab asset types found' }}
                scroll={{ y: 400 }}
              />
            </Form.Item>
          </Col>
        </Row>
        
        {selectedAssetId && (
          <Row>
            <Col span={24}>
              <Space>
                <strong>Selected Asset ID:</strong>
                <Tag color="blue">{selectedAssetId}</Tag>
              </Space>
            </Col>
          </Row>
        )}
      </Form>
    </Modal>
  );
};

export default PeripheralEditModal;