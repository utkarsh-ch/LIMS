import React, { useState, useEffect } from 'react';
import { SearchOutlined, PlusOutlined, KeyOutlined, SaveOutlined, DeleteOutlined, EditOutlined } from '@ant-design/icons';
import {
  Typography,
  Spin,
  Alert,
  Button,
  Input,
  Space,
  message,
  Tag,
  Select,
  DatePicker,
  Popconfirm,
  Modal,
  Form,
  Table,
} from 'antd';
import dayjs from 'dayjs';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
// import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';
import { useLabContext } from '../auth/useLabContext';

import { fetchUserPermissions, upsertUserPermissions, fetchUsers, fetchAdminSelectors, AdminSelectors } from './userAdminService';
import { UserLabPermissionRs, UserRs } from './types';

const { Text } = Typography;

const PermissionManagement: React.FC = () => {
  const [permissions, setPermissions] = useState<UserLabPermissionRs[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredPermissions, setFilteredPermissions] = useState<UserLabPermissionRs[]>([]);
  const [hasChanges, setHasChanges] = useState<boolean>(false);
  const [users, setUsers] = useState<UserRs[]>([]);
  const [dialogVisible, setDialogVisible] = useState<boolean>(false);
  const [editingPermission, setEditingPermission] = useState<UserLabPermissionRs | null>(null);
  const [dialogForm] = Form.useForm();
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);

  const { currentLab } = useLabContext();

  // Common permission names for dropdown
  const commonPermissions = [
    'CanViewReports',
    'CanEditReports',
    'CanDeleteReports',
    'CanManageUsers',
    'CanManageRoles',
    'CanManagePermissions',
    'CanViewAuditLogs',
    'CanManageSystemSettings',
    'CanAccessDebugTools',
    'CanManageClients',
    'CanManageLabAssets',
    'CanManageInstruments',
    'CanManageBatchSOPs',
    'CanViewAllLabs',
    'CanSwitchLabs',
    'CanManageNavigation',
    'CanViewSensitiveData',
    'CanExportData',
    'CanImportData',
    'CanManageCompounds',
  ];

  // Load permissions when lab changes
  useEffect(() => {
    if (currentLab?.labId) {
      loadData();
    }
  }, [currentLab?.labId]);

  const loadData = async () => {
    if (!currentLab?.labId) return;
    
    try {
      setLoading(true);
      
      // Load selectors first to get all available labs
      const selectorsData = await fetchAdminSelectors(currentLab.labId);
      
      // Get all available labs from selectors
      const allLabs = selectorsData.labs || [];
      
      // Fetch permissions for all labs, not just current lab
      const permissionPromises = allLabs.map(lab => 
        fetchUserPermissions(lab.value).catch(err => {
          console.warn(`Failed to fetch permissions for lab ${lab.label}:`, err);
          return []; // Return empty array if fetch fails for a lab
        })
      );
      
      const [allPermissionsArrays, usersData] = await Promise.all([
        Promise.all(permissionPromises),
        fetchUsers(currentLab.labId),
      ]);
      
      // Flatten all permissions from all labs into a single array
      const allPermissions = allPermissionsArrays.flat();
      
      setPermissions(allPermissions);
      setUsers(usersData);
      setSelectors(selectorsData);
      setError(null);
      setHasChanges(false);
    } catch (err: any) {
      setError(err.message || 'Failed to load data');
      message.error('Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  // Filter and group permissions based on search text
  useEffect(() => {
    if (!permissions.length) return;

    let filtered = [...permissions];

    // Filter by search text if provided
    if (searchText) {
      filtered = filtered.filter(permission =>
        permission.permissionName?.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    // Group permissions by user + lab combination (exclude deletion markers from display)
    const visiblePermissions = filtered.filter(permission => permission.permissionName !== '');
    const groupedPermissions = visiblePermissions.reduce((acc, permission) => {
      const key = `${permission.userId}-${permission.labId}`;
      
      // Split comma-separated permissions
      const permissionNames = permission.permissionName 
        ? permission.permissionName.split(',').map(p => p.trim()).filter(p => p)
        : [];
      
      if (!acc[key]) {
        acc[key] = {
          id: permission.id,
          userId: permission.userId,
          labId: permission.labId,
          permissionName: permission.permissionName,
          grantedDate: permission.grantedDate,
          expiresDate: permission.expiresDate,
          permissionNames: [...permissionNames],
        };
      } else {
        // Combine permission names (avoid duplicates)
        permissionNames.forEach(perm => {
          if (perm && !acc[key].permissionNames.includes(perm)) {
            acc[key].permissionNames.push(perm);
          }
        });
        acc[key].permissionName = acc[key].permissionNames.join(', ');
        
        // Use the most recent granted date
        if (permission.grantedDate && (!acc[key].grantedDate || permission.grantedDate > acc[key].grantedDate)) {
          acc[key].grantedDate = permission.grantedDate;
        }
        // Use the earliest expiration date (most restrictive)
        if (permission.expiresDate && (!acc[key].expiresDate || permission.expiresDate < acc[key].expiresDate)) {
          acc[key].expiresDate = permission.expiresDate;
        }
      }
      
      return acc;
    }, {} as Record<string, any>);

    setFilteredPermissions(Object.values(groupedPermissions));
  }, [searchText, permissions]);

  const handleAddPermission = () => {
    if (!currentLab?.labId) return;

    setEditingPermission(null);
    dialogForm.resetFields();
    dialogForm.setFieldsValue({
      grantedDate: dayjs(),
    });
    setDialogVisible(true);
  };

  const handleSavePermission = (record: UserLabPermissionRs): Promise<void> => {
    return new Promise((resolve, reject) => {
      // Validate required fields
      if (!record.permissionName?.trim()) {
        message.error('Permission name is required');
        reject(new Error('Permission name is required'));
        return;
      }

      if (!record.userId) {
        message.error('User ID is required');
        reject(new Error('User ID is required'));
        return;
      }

      // Check for duplicate permissions (same user, lab, and permission name)
      const isDuplicate = permissions.some(
        perm => perm.id !== record.id && 
        perm.userId === record.userId &&
        perm.labId === record.labId &&
        perm.permissionName?.toLowerCase() === record.permissionName?.toLowerCase()
      );

      if (isDuplicate) {
        message.error('This permission has already been granted to this user');
        reject(new Error('This permission has already been granted to this user'));
        return;
      }

      // Update the record in the permissions array
      const updatedPermissions = permissions.map(perm =>
        perm.id === record.id ? { ...record } : perm
      );

      setPermissions(updatedPermissions);
      setHasChanges(true);
      message.success('Permission updated successfully');
      resolve();
    });
  };

  const handleEditPermission = (permission: UserLabPermissionRs) => {
    setEditingPermission(permission);
    
    // Split comma-separated permissions into individual permissions for editing
    const individualPermissions = permission.permissionName 
      ? permission.permissionName.split(',').map(p => p.trim()).filter(p => p)
      : [];
    
    dialogForm.setFieldsValue({
      userId: permission.userId,
      labId: permission.labId,
      permissionNames: individualPermissions, // Split permissions into separate tags
      grantedDate: permission.grantedDate ? dayjs(permission.grantedDate) : null,
      expiresDate: permission.expiresDate ? dayjs(permission.expiresDate) : null,
    });
    setDialogVisible(true);
  };

  const handleDialogSave = async () => {
    try {
      const values = await dialogForm.validateFields() as any;
      
      // Additional validation after form validation
      if (!values.permissionNames || values.permissionNames.length === 0) {
        message.error('At least one permission must be selected');
        return;
      }

      // Trim all permission names and filter out empty ones
      const trimmedPermissionNames = values.permissionNames
        .map((name: string) => name.trim())
        .filter((name: string) => name.length > 0);

      if (trimmedPermissionNames.length === 0) {
        message.error('Permission names cannot be empty');
        return;
      }

      // Check for duplicates in the cleaned array
      const lowerCaseNames = trimmedPermissionNames.map((name: string) => name.toLowerCase());
      const uniqueNames = [...new Set(lowerCaseNames)];
      if (lowerCaseNames.length !== uniqueNames.length) {
        message.error('Duplicate permission names are not allowed');
        return;
      }
      
      if (editingPermission) {
        // For editing, also handle multiple permissions with comma separation
        const permissionNamesString = trimmedPermissionNames.join(',');
        
        // Update existing permission with comma-separated permission names
        const updatedPermission: UserLabPermissionRs = {
          ...editingPermission,
          userId: values.userId,
          labId: values.labId,
          permissionName: permissionNamesString, // All permissions as comma-separated string
          grantedDate: values.grantedDate ? values.grantedDate.toDate() : undefined,
          expiresDate: values.expiresDate ? values.expiresDate.toDate() : undefined,
        };

        const updatedPermissions = permissions.map(permission =>
          permission.id === editingPermission.id ? updatedPermission : permission
        );
        
        setPermissions(updatedPermissions);
        setFilteredPermissions(updatedPermissions);
        message.success('Permissions updated successfully');
      } else {
        // Add new permission with comma-separated permission names
        const permissionNamesString = trimmedPermissionNames.join(',');
        
        const newPermission: UserLabPermissionRs = {
          id: 0, // New record ID
          userId: values.userId,
          labId: values.labId,
          permissionName: permissionNamesString, // All permissions as comma-separated string
          grantedDate: values.grantedDate ? values.grantedDate.toDate() : new Date(),
          expiresDate: values.expiresDate ? values.expiresDate.toDate() : undefined,
        };

        const updatedPermissions = [newPermission, ...permissions];
        setPermissions(updatedPermissions);
        setFilteredPermissions(updatedPermissions);
        message.success('Permissions added successfully');
      }

      setHasChanges(true);
      setDialogVisible(false);
      setEditingPermission(null);
      dialogForm.resetFields();
    } catch (error) {
      console.error('Validation failed:', error);
      // Form validation errors will be displayed automatically by Ant Design
    }
  };

  const handleDialogCancel = () => {
    setDialogVisible(false);
    setEditingPermission(null);
    dialogForm.resetFields();
  };

  const handleCancelPermission = (record: UserLabPermissionRs) => {
    // Remove the canceled new record from both arrays
    const updatedPermissions = permissions.filter(perm => perm.id !== record.id);
    const updatedFilteredPermissions = filteredPermissions.filter(perm => perm.id !== record.id);
    
    setPermissions(updatedPermissions);
    setFilteredPermissions(updatedFilteredPermissions);
    
    // Only set changes if we're removing an existing record, not a new one
    if (record.id > 0) {
      setHasChanges(true);
    }
  };

  const handleDeletePermission = (record: UserLabPermissionRs) => {
    // Mark all permissions for this user+lab combination for deletion
    // Add a deletion marker to be processed on "Save All Changes"
    const deletionRecord: UserLabPermissionRs = {
      id: 0, // New record ID for deletion marker
      userId: record.userId,
      labId: record.labId,
      permissionName: '', // Empty permission name signals deletion of all permissions
      grantedDate: new Date(),
      expiresDate: undefined,
    };

    // Remove existing permissions for this user+lab from local state
    const filteredPermissions = permissions.filter(perm => 
      !(perm.userId === record.userId && perm.labId === record.labId)
    );
    
    // Add the deletion marker
    const updatedPermissions = [...filteredPermissions, deletionRecord];
    
    setPermissions(updatedPermissions);
    setHasChanges(true);
    message.success('Permissions marked for deletion - click "Save All Changes" to confirm');
  };

  const handleSaveAllChanges = async () => {
    try {
      setSaving(true);

      // Validate all permissions before saving (skip deletion markers)
      const validationErrors: string[] = [];

      permissions.forEach((permission, index) => {
        // Skip validation for deletion markers (empty permission names)
        if (permission.permissionName === '') return;
        
        if (!permission.permissionName?.trim()) {
          validationErrors.push(`Row ${index + 1}: Permission name is required`);
        }
        if (!permission.userId) {
          validationErrors.push(`Row ${index + 1}: User ID is required`);
        }
        if (!permission.labId) {
          validationErrors.push(`Row ${index + 1}: Lab ID is required`);
        }
      });

      if (validationErrors.length > 0) {
        message.error(`Validation failed:\n${validationErrors.join('\n')}`);
        return;
      }

      // Group permissions by lab ID and save to each lab
      const permissionsByLab = permissions.reduce((acc, permission) => {
        const labId = permission.labId || currentLab?.labId || 0;
        if (!acc[labId]) {
          acc[labId] = [];
        }
        acc[labId].push(permission);
        return acc;
      }, {} as Record<number, UserLabPermissionRs[]>);

      // Save permissions to each lab
      const savePromises = Object.entries(permissionsByLab).map(([labId, labPermissions]) =>
        upsertUserPermissions(labPermissions, parseInt(labId))
      );

      await Promise.all(savePromises);

      // Reload all permissions after saving
      await loadData();
      
      setHasChanges(false);
      message.success('All changes saved successfully');
    } catch (err: any) {
      message.error(err.message || 'Failed to save changes');
    } finally {
      setSaving(false);
    }
  };

  // Helper function to get user display name
  const getUserDisplayName = (userId: number | undefined): string => {
    if (!userId) return 'No user selected';
    const user = users.find(u => u.userId === userId);
    if (!user) return `User ID: ${userId}`;
    return `${user.firstName} ${user.lastName} (${user.userName})`;
  };

  const columns = [
    {
      title: 'User',
      dataIndex: 'userId',
      key: 'userId',
      width: 200,
      render: (userId: number | undefined) => {
        if (!userId) return <Text type="secondary">Select User</Text>;
        const user = users.find(u => u.userId === userId);
        return user ? (
          <Text>{user.firstName} {user.lastName} ({user.userName})</Text>
        ) : (
          <Text type="secondary">User ID: {userId}</Text>
        );
      },
    },
    {
      title: 'Lab',
      dataIndex: 'labId',
      key: 'labId',
      width: 150,
      render: (labId: number) => {
        const lab = selectors?.labs.find(lab => lab.value === labId);
        return lab ? lab.label : `Lab ID: ${labId}`;
      },
    },
    {
      title: 'Permissions',
      dataIndex: 'permissionName',
      key: 'permissionName',
      width: 300,
      render: (permissionName: string, record: any) => {
        if (record.permissionNames && record.permissionNames.length > 1) {
          return (
            <div>
              {record.permissionNames.map((perm: string, index: number) => (
                <Tag key={index} style={{ marginBottom: '2px' }}>
                  {perm}
                </Tag>
              ))}
            </div>
          );
        }
        return permissionName;
      },
    },
    {
      title: 'Granted Date',
      dataIndex: 'grantedDate',
      key: 'grantedDate',
      width: 120,
      render: (value: Date) => value ? dayjs(value).format('MM/DD/YYYY') : '',
    },
    {
      title: 'Expires Date',
      dataIndex: 'expiresDate',
      key: 'expiresDate',
      width: 120,
      render: (value: Date) => value ? dayjs(value).format('MM/DD/YYYY') : 'Never',
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 150,
      render: (_, record: UserLabPermissionRs) => (
        <Space size="small">
          <Button
            size="small"
            type="primary"
            icon={<EditOutlined />}
            onClick={() => handleEditPermission(record)}
          >
            Edit
          </Button>
          <Popconfirm
            title="Are you sure you want to delete ALL permissions for this user and lab?"
            onConfirm={() => handleDeletePermission(record)}
            okText="Yes"
            cancelText="No"
          >
            <Button
              size="small"
              type="text"
              danger
              icon={<DeleteOutlined />}
            />
          </Popconfirm>
        </Space>
      ),
    },
  ];

  if (loading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  if (error) {
    return (
      <Alert
        message="Error Loading Permissions"
        description={error}
        type="error"
        showIcon
        action={
          <Button size="small" danger onClick={loadData}>
            Retry
          </Button>
        }
      />
    );
  }

  return (
    <div>
      <PageHeader
        title="Permission Management"
        subtitle={`Manage user permissions for ${currentLab?.name || 'laboratory'}`}
        action={
          <Button
            type="primary"
            icon={<SaveOutlined />}
            loading={saving}
            disabled={!hasChanges}
            onClick={handleSaveAllChanges}
            style={stylePresets.primaryButton}
          >
            Save All Changes {hasChanges && '(*)'}
          </Button>
        }
      />

      <CardSection
        title="User Permissions"
        icon={<KeyOutlined />}
        extra={
          <Space>
            <Input
              placeholder="Search permissions..."
              prefix={<SearchOutlined />}
              value={searchText}
              onChange={(e) => setSearchText(e.target.value)}
              style={{ width: 200 }}
            />
            <Button
              type="primary"
              icon={<PlusOutlined />}
              onClick={handleAddPermission}
              style={stylePresets.primaryButton}
            >
              Add Permission
            </Button>
          </Space>
        }
      >
        <Table<UserLabPermissionRs>
          dataSource={filteredPermissions}
          columns={columns}
          rowKey="id"
          loading={loading}
          scroll={{ x: 800 }}
          pagination={{
            pageSize: 10,
            showSizeChanger: true,
            showQuickJumper: true,
            showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} permissions`,
          }}
        />
      </CardSection>

      {hasChanges && (
        <div style={{ marginTop: 16, textAlign: 'center' }}>
          <Button
            type="primary"
            size="large"
            icon={<SaveOutlined />}
            loading={saving}
            onClick={handleSaveAllChanges}
            style={stylePresets.primaryButton}
          >
            Save All Changes
          </Button>
        </div>
      )}

      {/* Permission Edit Dialog */}
      <Modal
        title={editingPermission ? 'Edit Permission' : 'Add Permission'}
        open={dialogVisible}
        onOk={handleDialogSave}
        onCancel={handleDialogCancel}
        width={600}
        okText={editingPermission ? 'Update Permission' : 'Add Permission'}
        cancelText="Cancel"
      >
        <Form
          form={dialogForm}
          layout="vertical"
          initialValues={{
            grantedDate: dayjs(),
          }}
        >
          <Form.Item
            label="User"
            name="userId"
            rules={[
              { required: true, message: 'Please select a user' },
            ]}
          >
            <Select
              showSearch
              placeholder="Select a user..."
              optionFilterProp="children"
              filterOption={(input, option) =>
                String(option?.children || '').toLowerCase().includes(input.toLowerCase())
              }
            >
              {users.map(user => (
                <Select.Option key={user.userId} value={user.userId}>
                  {user.firstName} {user.lastName} ({user.userName})
                </Select.Option>
              ))}
            </Select>
          </Form.Item>

          <Form.Item
            label="Lab"
            name="labId"
            rules={[
              { required: true, message: 'Please select a lab' },
            ]}
            help={editingPermission ? 'Lab cannot be changed when editing. Delete and recreate to change lab.' : undefined}
          >
            <Select
              showSearch
              placeholder="Select a lab..."
              optionFilterProp="children"
              filterOption={(input, option) =>
                String(option?.children || '').toLowerCase().includes(input.toLowerCase())
              }
              disabled={!!editingPermission}
            >
              {/* Show all available labs from selectors, not filtered by user */}
              {selectors?.labs.map(lab => (
                <Select.Option key={lab.value} value={lab.value}>
                  {lab.label}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>

          <Form.Item
            label="Permissions"
            name="permissionNames"
            rules={[
              { required: true, message: 'Please select at least one permission' },
              {
                validator: (_, value) => {
                  if (!value || value.length === 0) {
                    return Promise.reject(new Error('At least one permission is required'));
                  }
                  
                  // Validate each permission name
                  for (const permission of value) {
                    if (!permission || permission.trim() === '') {
                      return Promise.reject(new Error('Permission names cannot be empty or contain only spaces'));
                    }
                    
                    if (permission.trim().length < 3) {
                      return Promise.reject(new Error('Permission names must be at least 3 characters long'));
                    }
                    
                    if (permission.trim().length > 100) {
                      return Promise.reject(new Error('Permission names cannot exceed 100 characters'));
                    }
                    
                    // Check for invalid characters (only allow letters, numbers, underscores, and periods)
                    if (!/^[a-zA-Z0-9_.]+$/.test(permission.trim())) {
                      return Promise.reject(new Error('Permission names can only contain letters, numbers, underscores, and periods'));
                    }
                  }
                  
                  // Check for duplicate permission names
                  const trimmedValues = value.map((v: string) => v.trim().toLowerCase());
                  const uniqueValues = [...new Set(trimmedValues)];
                  if (trimmedValues.length !== uniqueValues.length) {
                    return Promise.reject(new Error('Duplicate permission names are not allowed'));
                  }
                  
                  return Promise.resolve();
                }
              }
            ]}
          >
            <Select
              mode="tags"
              showSearch
              placeholder="Select or enter permissions..."
              allowClear
              optionFilterProp="children"
              filterOption={(input, option) =>
                String(option?.children || '').toLowerCase().includes(input.toLowerCase())
              }
              maxTagCount="responsive"
            >
              {commonPermissions.map(permission => (
                <Select.Option key={permission} value={permission}>
                  {permission}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>

          <Form.Item
            label="Granted Date"
            name="grantedDate"
            rules={[
              { required: true, message: 'Please select a granted date' },
            ]}
          >
            <DatePicker style={{ width: '100%' }} />
          </Form.Item>

          <Form.Item
            label="Expires Date (Optional)"
            name="expiresDate"
            help="Leave empty if permission never expires"
          >
            <DatePicker style={{ width: '100%' }} />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default PermissionManagement;