import React, { useState, useEffect, useCallback, useMemo, useRef } from 'react';
import {
  SearchOutlined,
  PlusOutlined,
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  DeleteOutlined,
  ShopOutlined,
  PaperClipOutlined,
} from '@ant-design/icons';
import {
  Typography,
  Spin,
  Alert,
  Input,
  Button,
  Space,
  message,
  Checkbox,
  Table,
  Modal,
  Form,
  Select,
  Popconfirm,
  Tooltip,
} from 'antd';
import type { ColumnsType } from 'antd/es/table';

import { useUnsavedChanges } from '../../../contexts/NavigationProtectionContext';
import { AdminSelectors } from '../../shared/types/common';
import CardSection from '../../shared/components/CardSection';
import PageHeader from '../../shared/components/PageHeader';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import { fetchLabAssetVendors, upsertLabAssetVendors } from './labAssetService';
import { LabAssetVendorRs } from './types';
import DocumentManagerModal from './DocumentManagerModal';

const { Text } = Typography;

const LabAssetVendorManagement: React.FC = () => {
  const { currentLab } = useLabContext();
  const [vendors, setVendors] = useState<LabAssetVendorRs[]>([]);
  const [originalVendors, setOriginalVendors] = useState<LabAssetVendorRs[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredVendors, setFilteredVendors] = useState<LabAssetVendorRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Edit mode state
  const [editMode, setEditMode] = useState<boolean>(false);

  // Modal state for adding/editing vendors
  const [modalVisible, setModalVisible] = useState<boolean>(false);
  const [editingVendor, setEditingVendor] = useState<LabAssetVendorRs | null>(null);
  const [form] = Form.useForm();

  // Document manager modal state
  const [documentModalVisible, setDocumentModalVisible] = useState<boolean>(false);
  const [documentEntityId, setDocumentEntityId] = useState<number>(0);
  const [documentEntityName, setDocumentEntityName] = useState<string>('');
  const [documentEntityType, setDocumentEntityType] = useState<'LabAssetType' | 'LabAsset'>('LabAsset');

  // Enhanced change detection: Edit mode OR actual data changes
  const hasDataChanges = useMemo(() => {
    // Only check for changes if both arrays have been loaded
    if (originalVendors.length === 0 && vendors.length === 0) return false;
    return JSON.stringify(originalVendors) !== JSON.stringify(vendors);
  }, [originalVendors, vendors]);
  
  const hasUnsavedChanges = useMemo(() => {
    return editMode || hasDataChanges;
  }, [editMode, hasDataChanges]);

  // Save function
  const saveAllChanges = useCallback(async (): Promise<boolean> => {
    try {
      setSaving(true);

      // Validation
      const validationErrors: string[] = [];
      vendors.forEach((vendor, index) => {
        if (!vendor.name?.trim()) {
          validationErrors.push(`Vendor #${index + 1}: Name is required`);
        }
        if (!vendor.status?.trim()) {
          validationErrors.push(`${vendor.name || `Vendor #${index + 1}`}: Status is required`);
        }
        if (vendor.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(vendor.email)) {
          validationErrors.push(`${vendor.name || `Vendor #${index + 1}`}: Invalid email format`);
        }
      });

      // Check for duplicate names
      const names = vendors.filter(v => v.name?.trim()).map(v => v.name?.trim().toLowerCase());
      const duplicates = names.filter((name, index) => names.indexOf(name) !== index);
      if (duplicates.length > 0) {
        validationErrors.push(`Duplicate vendor names found: ${Array.from(new Set(duplicates)).join(', ')}`);
      }

      if (validationErrors.length > 0) {
        message.error(`Cannot save: ${validationErrors.join(', ')}`);
        return false;
      }

      // Filter to only new and changed vendors
      const itemsToSave = vendors.filter(vendor => {
        // Include new vendors (negative IDs or 0)
        if (vendor.labAssetVendorId <= 0) return true;

        // Include changed existing vendors
        const originalVendor = originalVendors.find(
          orig => orig.labAssetVendorId === vendor.labAssetVendorId
        );
        return originalVendor && JSON.stringify(originalVendor) !== JSON.stringify(vendor);
      });

      if (itemsToSave.length === 0 && !editMode) {
        message.info('No changes to save');
        return true;
      }

      // Validate vendors before saving
      const validVendors = itemsToSave.filter(v => v && v.name?.trim() && v.status?.trim());
      
      if (validVendors.length === 0) {
        message.error('No valid vendors to save');
        return false;
      }

      // Save only new and changed vendors
      const savedVendors = await upsertLabAssetVendors(validVendors);

      // Update state by merging saved vendors back into the full list
      let updatedVendors = [...vendors];

      savedVendors.forEach(savedVendor => {
        const index = updatedVendors.findIndex(
          vendor =>
            vendor.labAssetVendorId === savedVendor.labAssetVendorId ||
            (vendor.labAssetVendorId <= 0 && vendor.name === savedVendor.name)
        );

        if (index >= 0) {
          updatedVendors[index] = savedVendor;
        }
      });

      setVendors(updatedVendors);
      setOriginalVendors(JSON.parse(JSON.stringify(updatedVendors)));
      setEditMode(false);

      message.success(`Successfully saved ${validVendors.length} vendor(s)`);
      return true;
    } catch (error: any) {
      console.error('Save failed:', error);
      message.error(`Failed to save changes: ${error.message}`);
      return false;
    } finally {
      setSaving(false);
    }
  }, [vendors, originalVendors, editMode]);

  // Register for navigation protection
  useUnsavedChanges(hasUnsavedChanges, saveAllChanges, 'LabAssetVendorManagement');

  // Handle entering edit mode
  const handleStartEdit = () => {
    setEditMode(true);
  };

  // Handle canceling edit mode
  const handleCancelEdit = () => {
    setVendors(JSON.parse(JSON.stringify(originalVendors)));
    setEditMode(false);
    setModalVisible(false);
    setEditingVendor(null);
    form.resetFields();
    message.info('Changes discarded');
  };

  // Load vendors
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        const [vendorsData, selectorsData] = await Promise.all([
          fetchLabAssetVendors(),
          fetchSelectors(currentLab.labId),
        ]);

        // console.log('📊 Loaded data:', {
        //   vendorsCount: vendorsData.length,
        //   hasSelectors: !!selectorsData,
        // });

        setVendors(vendorsData);
        setOriginalVendors(JSON.parse(JSON.stringify(vendorsData)));
        setFilteredVendors(vendorsData);
        setSelectors(selectorsData);
        setError(null);
      } catch (err: any) {
        setError(err.message || 'Failed to load lab asset vendors');
        message.error('Failed to load lab asset vendors');
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  // Filter vendors based on search text and active status
  useEffect(() => {
    if (!vendors.length) return;

    let filtered = [...vendors];

    if (!showInactive) {
      filtered = filtered.filter(vendor => vendor.active !== false);
    }

    if (searchText) {
      filtered = filtered.filter(
        vendor =>
          vendor.name?.toLowerCase().includes(searchText.toLowerCase()) ||
          vendor.contactName?.toLowerCase().includes(searchText.toLowerCase()) ||
          vendor.email?.toLowerCase().includes(searchText.toLowerCase()) ||
          vendor.status?.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    setFilteredVendors(filtered);
  }, [searchText, vendors, showInactive]);

  // Handle adding new vendor
  const handleAddVendor = () => {
    if (!editMode) {
      message.warning('Enter edit mode to add new vendors');
      return;
    }

    if (!selectors) {
      message.warning('Loading configuration data, please wait...');
      return;
    }

    setEditingVendor(null);
    form.resetFields();
    setModalVisible(true);
  };

  // Handle editing vendor
  const handleEditVendor = (vendor: LabAssetVendorRs) => {
    if (!editMode) {
      message.warning('Enter edit mode to edit vendors');
      return;
    }

    if (!selectors) {
      message.warning('Loading configuration data, please wait...');
      return;
    }

    setEditingVendor(vendor);
    form.setFieldsValue({
      name: vendor.name,
      address1: vendor.address1,
      address2: vendor.address2,
      city: vendor.city,
      state: vendor.state,
      postalCode: vendor.postalCode,
      country: vendor.country,
      phone: vendor.phone,
      fax: vendor.fax,
      contactName: vendor.contactName,
      email: vendor.email,
      website: vendor.website,
      status: vendor.status,
      active: vendor.active,
    });
    setModalVisible(true);
  };

  // Handle deleting vendor
  const handleDeleteVendor = (vendorId: number) => {
    if (!editMode) {
      message.warning('Enter edit mode to delete vendors');
      return;
    }

    const vendor = vendors.find(v => v.labAssetVendorId === vendorId);
    if (!vendor) {
      message.error('Vendor not found');
      return;
    }

    if (vendorId >= 0) {
      // Existing vendor - mark as inactive
      const updatedVendors = vendors.map(v =>
        v.labAssetVendorId === vendorId ? { ...v, active: false } : v
      );
      setVendors(updatedVendors);
      message.success('Vendor marked as inactive');
    } else {
      // New vendor - remove from list
      const updatedVendors = vendors.filter(v => v.labAssetVendorId !== vendorId);
      setVendors(updatedVendors);
      message.success('Vendor deleted successfully');
    }
  };

  // Handle modal OK
  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();

      // Validate required fields
      if (!values.name?.trim()) {
        message.error('Vendor name is required');
        return;
      }
      if (!values.status?.trim()) {
        message.error('Vendor status is required');
        return;
      }
      if (!currentLab?.labId) {
        message.error('No lab context available');
        return;
      }

      const vendorData: LabAssetVendorRs = {
        labAssetVendorId: editingVendor?.labAssetVendorId || 0,
        name: values.name.trim(),
        address1: values.address1?.trim() || null,
        address2: values.address2?.trim() || null,
        city: values.city?.trim() || null,
        state: values.state?.trim() || null,
        postalCode: values.postalCode?.trim() || null,
        country: values.country?.trim() || null,
        phone: values.phone?.trim() || null,
        fax: values.fax?.trim() || null,
        contactName: values.contactName?.trim() || null,
        email: values.email?.trim() || null,
        website: values.website?.trim() || null,
        status: values.status.trim(),
        active: values.active !== false,
        labId: currentLab.labId,
      };

      if (editingVendor) {
        // Update existing vendor
        const updatedVendors = vendors.map(v =>
          v.labAssetVendorId === editingVendor.labAssetVendorId ? vendorData : v
        );
        setVendors(updatedVendors);
        message.success('Vendor updated successfully');
      } else {
        // Add new vendor
        setVendors(prev => [...prev, vendorData]);
        message.success('Vendor added successfully');
      }

      setModalVisible(false);
      setEditingVendor(null);
      form.resetFields();
    } catch (error) {
      console.error('Form validation failed:', error);
    }
  };

  // Handle modal cancel
  const handleModalCancel = () => {
    setModalVisible(false);
    setEditingVendor(null);
    form.resetFields();
  };

  // Handle toggling inactive items
  const handleShowInactiveChange = (checked: boolean) => {
    setShowInactive(checked);
  };

  // Document manager handlers
  const handleShowDocuments = (entityId: number, entityName: string, entityType: 'LabAssetType' | 'LabAsset' = 'LabAsset') => {
    setDocumentEntityId(entityId);
    setDocumentEntityName(entityName);
    setDocumentEntityType(entityType);
    setDocumentModalVisible(true);
  };

  const handleDocumentModalClose = (visible: boolean) => {
    setDocumentModalVisible(visible);
    if (!visible) {
      setDocumentEntityId(0);
      setDocumentEntityName('');
      setDocumentEntityType('LabAsset');
    }
  };

  // Table columns
  const columns: ColumnsType<LabAssetVendorRs> = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      sorter: (a, b) => (a.name || '').localeCompare(b.name || ''),
      render: (text, record) => (
        <span style={{ opacity: record.active === false ? 0.5 : 1 }}>
          {text}
          {record.active === false && <Text type="secondary"> (Inactive)</Text>}
        </span>
      ),
    },
    {
      title: 'Contact',
      dataIndex: 'contactName',
      key: 'contactName',
      sorter: (a, b) => (a.contactName || '').localeCompare(b.contactName || ''),
    },
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
      sorter: (a, b) => (a.email || '').localeCompare(b.email || ''),
    },
    {
      title: 'Phone',
      dataIndex: 'phone',
      key: 'phone',
    },
    {
      title: 'Status',
      dataIndex: 'status',
      key: 'status',
      sorter: (a, b) => (a.status || '').localeCompare(b.status || ''),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 160,
      render: (_, record) => (
        <Space size="small">
          <Tooltip title="Edit Vendor">
            <Button
              type="link"
              icon={<EditOutlined />}
              onClick={() => handleEditVendor(record)}
              disabled={!editMode}
              size="small"
              style={{ 
                color: editMode ? '#1890ff' : '#d9d9d9',
                cursor: editMode ? 'pointer' : 'not-allowed'
              }}
            />
          </Tooltip>
          {record.labAssetVendorId > 0 && (
            <Tooltip title="Manage Documents">
              <Button
                type="link"
                icon={<PaperClipOutlined />}
                onClick={() => handleShowDocuments(record.labAssetVendorId, record.name, 'LabAsset')}
                size="small"
                style={{ color: '#1890ff' }}
              />
            </Tooltip>
          )}
          <Tooltip title={record.labAssetVendorId >= 0 ? 'Deactivate Vendor' : 'Delete Vendor'}>
            <Popconfirm
              title={`Are you sure you want to ${record.labAssetVendorId >= 0 ? 'deactivate' : 'delete'} this vendor?`}
              onConfirm={() => handleDeleteVendor(record.labAssetVendorId)}
              okText="Yes"
              cancelText="No"
              disabled={!editMode}
            >
              <Button
                type="link"
                icon={<DeleteOutlined />}
                danger
                disabled={!editMode}
                size="small"
              />
            </Popconfirm>
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Render edit mode controls
  const renderEditModeControls = () => {
    if (editMode) {
      return (
        <Space>
          <Button
            type="primary"
            icon={<SaveOutlined />}
            onClick={saveAllChanges}
            loading={saving}
            style={{ backgroundColor: '#52c41a', borderColor: '#52c41a' }}
          >
            Save All Changes
          </Button>
          <Button icon={<CloseOutlined />} onClick={handleCancelEdit} disabled={saving}>
            Cancel
          </Button>
        </Space>
      );
    }

    return (
      <Button type="primary" icon={<EditOutlined />} onClick={handleStartEdit}>
        Edit
      </Button>
    );
  };

  const actionsExtra = (
    <Space>
      <Input
        placeholder="Search vendors"
        prefix={<SearchOutlined />}
        value={searchText}
        onChange={e => setSearchText(e.target.value)}
        style={{ width: 250 }}
        allowClear
        disabled={saving}
      />
      <Button
        type="primary"
        icon={<PlusOutlined />}
        onClick={handleAddVendor}
        disabled={!editMode}
      >
        Add Vendor
      </Button>
      {renderEditModeControls()}
    </Space>
  );

  return (
    <>
    <PageHeader
      title="Lab Asset Vendors"
      subtitle="Manage vendors for laboratory assets and equipment"
      extra={
        hasUnsavedChanges ? (
          <div
            style={{
              padding: '8px 16px',
              background: editMode ? '#fff7e6' : '#fffbe6',
              border: `1px solid ${editMode ? '#ffd591' : '#ffe58f'}`,
              borderRadius: '4px',
            }}
          >
            <Text type="warning">
              {editMode ? '✏️ Edit Mode Active' : '⚠️ You have unsaved changes'}
            </Text>
          </div>
        ) : null
      }
    />

    {error && (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        style={{ marginBottom: 16 }}
      />
    )}

    <CardSection title="Lab Asset Vendors" extra={actionsExtra}>
      <div style={{ marginBottom: 16, textAlign: 'right' }}>
        <Checkbox
          checked={showInactive}
          onChange={e => handleShowInactiveChange(e.target.checked)}
        >
          Show Inactive
        </Checkbox>
      </div>

      <Spin spinning={loading}>
        <Table
          columns={columns}
          dataSource={filteredVendors}
          rowKey="labAssetVendorId"
          pagination={{
            showSizeChanger: true,
            showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} vendors`,
          }}
          size="middle"
        />
      </Spin>
    </CardSection>

    <Modal
      title={editingVendor ? 'Edit Vendor' : 'Add New Vendor'}
      open={modalVisible}
      onOk={handleModalOk}
      onCancel={handleModalCancel}
      width={600}
      destroyOnClose
      confirmLoading={saving}
    >
      <Form
        form={form}
        layout="vertical"
        initialValues={{
          active: true,
          status: 'Approved',
        }}
      >
        <Form.Item
          name="name"
          label="Vendor Name"
          rules={[{ required: true, message: 'Please enter vendor name' }]}
        >
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="contactName" label="Contact Name">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="email" label="Email" rules={[{ type: 'email', message: 'Invalid email format' }]}>
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="phone" label="Phone">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="fax" label="Fax">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="address1" label="Address Line 1">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="address2" label="Address Line 2">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="city" label="City">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="state" label="State/Province">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="postalCode" label="Postal Code">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="country" label="Country">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item name="website" label="Website">
          <Input maxLength={250} />
        </Form.Item>

        <Form.Item
          name="status"
          label="Status"
          rules={[{ required: true, message: 'Please select status' }]}
        >
          <Select>
            {selectors?.labAssetVendorStatus?.map(status => (
              <Select.Option key={status.id} value={status.label}>
                {status.label}
              </Select.Option>
            )) || [
              <Select.Option key="Active" value="Active">Active</Select.Option>,
              <Select.Option key="Inactive" value="Inactive">Inactive</Select.Option>
            ]}
          </Select>
        </Form.Item>

        <Form.Item name="active" label="Active" valuePropName="checked">
          <Checkbox>Active</Checkbox>
        </Form.Item>
      </Form>
    </Modal>

    {/* Document Manager Modal */}
    <DocumentManagerModal
      visible={documentModalVisible}
      onVisibleChange={handleDocumentModalClose}
      entityType={documentEntityType}
      entityId={documentEntityId}
      entityName={documentEntityName}
    />
    </>
  );
};

export default LabAssetVendorManagement;