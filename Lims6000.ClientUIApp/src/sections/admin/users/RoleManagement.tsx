import React, { useState, useEffect, useRef } from 'react';
import { SearchOutlined, PlusOutlined, UserOutlined, SaveOutlined, DownOutlined, RightOutlined, DeleteOutlined, EditOutlined } from '@ant-design/icons';
import {
  Typography,
  Spin,
  Alert,
  Button,
  Input,
  Space,
  message,
  Tag,
  Table,
  Modal,
  Form,
  Divider,
  Popconfirm,
} from 'antd';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';

import { fetchRoles, upsertRoles, deleteRole } from './userAdminService';
import { RoleRs, RoleClaimRs } from './types';

const { Text } = Typography;

const RoleManagement: React.FC = () => {
  const [roles, setRoles] = useState<RoleRs[]>([]);
  const [originalRoles, setOriginalRoles] = useState<RoleRs[]>([]);
  const [changedRoleIds, setChangedRoleIds] = useState<Set<number>>(new Set());
  const [roleClaims, setRoleClaims] = useState<RoleClaimRs[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredRoles, setFilteredRoles] = useState<RoleRs[]>([]);
  const [hasChanges, setHasChanges] = useState<boolean>(false);
  const [expandedRowKeys, setExpandedRowKeys] = useState<(string | number)[]>([]);
  const [editingRoleClaim, setEditingRoleClaim] = useState<{ roleId: number, claim: RoleClaimRs | null }>({ roleId: 0, claim: null });
  const [claimModalVisible, setClaimModalVisible] = useState<boolean>(false);
  const [claimForm] = Form.useForm();
  const [editingRole, setEditingRole] = useState<RoleRs | null>(null);
  const [roleModalVisible, setRoleModalVisible] = useState<boolean>(false);
  const [roleForm] = Form.useForm();

  // Load roles
  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const rolesData = await fetchRoles();
      
      // Extract role claims from the roles data
      const allRoleClaims = rolesData.flatMap(role => 
        role.roleClaimRss?.map(claim => ({
          ...claim,
          roleId: role.id
        })) || []
      );
      
      setRoles(rolesData);
      setOriginalRoles(JSON.parse(JSON.stringify(rolesData))); // Deep copy for comparison
      setRoleClaims(allRoleClaims);
      setFilteredRoles(rolesData);
      setChangedRoleIds(new Set());
      setError(null);
      setHasChanges(false);
    } catch (err: any) {
      setError(err.message || 'Failed to load roles');
      message.error('Failed to load roles');
    } finally {
      setLoading(false);
    }
  };

  // Filter roles based on search text
  useEffect(() => {
    if (!roles.length) return;

    let filtered = [...roles];

    // Filter by search text if provided
    if (searchText) {
      filtered = filtered.filter(role =>
        role.name?.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    setFilteredRoles(filtered);
  }, [searchText, roles]);

  // Calculate hasChanges based on modified roles
  useEffect(() => {
    const hasModifiedRoles = changedRoleIds.size > 0 || roles.some(role => role.id === 0);
    setHasChanges(hasModifiedRoles);
  }, [changedRoleIds, roles]);

  const markRoleAsChanged = (roleId: number) => {
    const newChangedIds = new Set(changedRoleIds);
    newChangedIds.add(roleId);
    setChangedRoleIds(newChangedIds);
  };

  const handleAddRole = () => {
    const newRole: RoleRs = {
      id: 0, // New record ID
      name: '',
      roleClaimRss: [],
    };

    setEditingRole(newRole);
    roleForm.resetFields();
    setRoleModalVisible(true);
  };

  const handleSaveRole = (record: RoleRs): Promise<void> => {
    return new Promise((resolve, reject) => {
      // Validate required fields
      if (!record.name?.trim()) {
        message.error('Role name is required');
        reject(new Error('Role name is required'));
        return;
      }

      // Check for duplicate names (excluding the current record)
      const isDuplicate = roles.some(
        role => role.id !== record.id && 
        role.name?.toLowerCase() === record.name?.toLowerCase()
      );

      if (isDuplicate) {
        message.error('Role name must be unique');
        reject(new Error('Role name must be unique'));
        return;
      }

      // Update the record in the roles array
      const updatedRoles = roles.map(role =>
        role.id === record.id ? { ...record } : role
      );

      setRoles(updatedRoles);
      markRoleAsChanged(record.id);
      message.success('Role updated successfully');
      resolve();
    });
  };

  const handleDeleteRole = (record: RoleRs) => {
    // Check if role has claims
    const roleClaimsForRole = (roleClaims || []).filter(claim => claim.roleId === record.id);
    const claimCount = roleClaimsForRole.length;
    
    if (claimCount > 0) {
      Modal.confirm({
        title: 'Delete Role with Claims',
        content: (
          <div>
            <p>This role has <strong>{claimCount} claim{claimCount > 1 ? 's' : ''}</strong> associated with it.</p>
            <p>Deleting this role will also <strong>permanently delete all associated claims</strong>:</p>
            <ul style={{ marginTop: 8, marginBottom: 8 }}>
              {roleClaimsForRole.map((claim, index) => (
                <li key={index}>
                  <strong>{claim.claimType}:</strong> {claim.claimValue}
                </li>
              ))}
            </ul>
            <p>Are you sure you want to continue?</p>
          </div>
        ),
        okText: 'Yes, Delete Role and Claims',
        okType: 'danger',
        cancelText: 'Cancel',
        onOk: () => handleImmediateDelete(record),
      });
    } else {
      // No claims, proceed with simple confirmation
      Modal.confirm({
        title: 'Delete Role',
        content: 'Are you sure you want to delete this role?',
        okText: 'Yes, Delete',
        okType: 'danger',
        cancelText: 'Cancel',
        onOk: () => handleImmediateDelete(record),
      });
    }
  };

  const handleImmediateDelete = async (record: RoleRs) => {
    // If it's a new role (id === 0), just remove it from local state
    if (record.id === 0) {
      handleCancelRole(record);
      return;
    }

    try {
      setSaving(true);
      
      // Call the dedicated delete endpoint
      const updatedRoles = await deleteRole(record.id);
      
      // Update local state with the response from server
      setRoles(updatedRoles);
      setFilteredRoles(updatedRoles);
      
      // Extract role claims from the updated roles data
      const allRoleClaims = updatedRoles.flatMap(role => 
        role.roleClaimRss?.map(claim => ({
          ...claim,
          roleId: role.id
        })) || []
      );
      setRoleClaims(allRoleClaims);
      
      message.success('Role and associated claims deleted successfully');
    } catch (err: any) {
      message.error(err.message || 'Failed to delete role');
    } finally {
      setSaving(false);
    }
  };

  const handleCancelRole = (record: RoleRs) => {
    // Remove the role and its claims from both arrays
    const updatedRoles = roles.filter(role => role.id !== record.id);
    const updatedFilteredRoles = filteredRoles.filter(role => role.id !== record.id);
    
    // Also remove all claims for this role
    const updatedClaims = (roleClaims || []).filter(claim => claim.roleId !== record.id);
    
    setRoles(updatedRoles);
    setFilteredRoles(updatedFilteredRoles);
    setRoleClaims(updatedClaims);
    
    // No server call needed here - just local state update for new roles
    
    message.success('Role and associated claims marked for deletion');
  };

  const handleSaveAllChanges = async () => {
    try {
      setSaving(true);

      // Only get changed roles (new or modified)
      const rolesToSend = roles.filter(role => 
        role.id === 0 || changedRoleIds.has(role.id)
      );

      if (rolesToSend.length === 0) {
        message.info('No changes to save');
        setSaving(false);
        return;
      }

      // Validate roles to be sent before saving
      const validationErrors: string[] = [];
      const roleNames = new Set<string>();

      rolesToSend.forEach((role, index) => {
        if (!role.name?.trim()) {
          validationErrors.push(`Role ${index + 1}: Role name is required`);
        } else {
          const normalizedName = role.name.toLowerCase();
          // Check against all existing roles (not just changed ones) for uniqueness
          const existingRole = roles.find(r => 
            r.id !== role.id && 
            r.name?.toLowerCase() === normalizedName
          );
          if (existingRole) {
            validationErrors.push(`Role "${role.name}" already exists`);
          }
        }
      });

      // Validate role claims for roles to be sent
      rolesToSend.forEach((role, roleIndex) => {
        const roleClaimsForRole = (roleClaims || []).filter(claim => claim.roleId === role.id);
        roleClaimsForRole.forEach((claim, claimIndex) => {
          if (!claim.claimType?.trim()) {
            validationErrors.push(`Role "${role.name}" Claim ${claimIndex + 1}: Claim type is required`);
          }
          if (!claim.claimValue?.trim()) {
            validationErrors.push(`Role "${role.name}" Claim ${claimIndex + 1}: Claim value is required`);
          }
        });
      });

      if (validationErrors.length > 0) {
        message.error(`Validation failed:\n${validationErrors.join('\n')}`);
        return;
      }

      // Update roles with their current claim data before sending
      const finalRolesToSend = rolesToSend.map(role => {
        // Get current claims for this role from local state
        const roleClaimsForRole = (roleClaims || []).filter(claim => claim.roleId === role.id);
        return {
          ...role,
          roleClaimRss: roleClaimsForRole
        };
      });

      // Send roles with their claims to the backend
      const updatedRoles = await upsertRoles(finalRolesToSend);
      
      setRoles(updatedRoles);
      setFilteredRoles(updatedRoles);
      
      // Extract role claims from the updated roles data
      const allRoleClaims = updatedRoles.flatMap(role => 
        role.roleClaimRss?.map(claim => ({
          ...claim,
          roleId: role.id
        })) || []
      );
      setRoleClaims(allRoleClaims);
      setHasChanges(false);
      message.success('All changes saved successfully');
    } catch (err: any) {
      message.error(err.message || 'Failed to save changes');
    } finally {
      setSaving(false);
    }
  };

  // Role Claims Management Functions
  const handleAddRoleClaim = (roleId: number) => {
    const newClaim: RoleClaimRs = {
      roleClaimId: 0,
      roleId: roleId,
      claimType: '',
      claimValue: '',
    };
    
    setEditingRoleClaim({ roleId, claim: newClaim });
    claimForm.resetFields();
    setClaimModalVisible(true);
  };

  const handleEditRoleClaim = (roleId: number, claim: RoleClaimRs) => {
    // Store the original claim values for Identity service update operations
    const claimToEdit = {
      ...claim,
      // Store original values for the update operation
      originalClaimType: claim.claimType,
      originalClaimValue: claim.claimValue,
    };
    
    setEditingRoleClaim({ roleId, claim: claimToEdit });
    claimForm.setFieldsValue({
      claimType: claim.claimType,
      claimValue: claim.claimValue,
    });
    setClaimModalVisible(true);
  };

  const handleSaveRoleClaim = async () => {
    try {
      const values = await claimForm.validateFields();
      const { roleId, claim } = editingRoleClaim;
      
      if (!claim) return;

      // Check for duplicate claims within the same role
      const roleClaimsForRole = (roleClaims || []).filter(rc => rc.roleId === roleId);
      const isDuplicate = roleClaimsForRole.some(
        rc => rc.claimType.toLowerCase() === values.claimType.toLowerCase() &&
        rc.claimValue.toLowerCase() === values.claimValue.toLowerCase() &&
        // For editing existing claims, exclude the current claim by ID
        // For new claims (roleClaimId === 0), exclude by object reference
        (claim.roleClaimId > 0 ? rc.roleClaimId !== claim.roleClaimId : rc !== claim)
      );

      if (isDuplicate) {
        message.error('This claim already exists for this role');
        return;
      }

      const claimToSave: RoleClaimRs = {
        roleClaimId: claim.roleClaimId || 0, // Use existing ID or 0 for new
        roleId: roleId,
        claimType: values.claimType,
        claimValue: values.claimValue,
      };

      if (claim.roleClaimId === 0) {
        // Add new claim to local state (use 0 for new ID)
        const newClaim = {
          ...claimToSave,
          roleClaimId: 0, // New claim ID
        };
        setRoleClaims([...(roleClaims || []), newClaim]);
        
        // Also update the role's roleClaimRss array
        const updatedRoles = roles.map(role => {
          if (role.id === roleId) {
            return {
              ...role,
              roleClaimRss: [...(role.roleClaimRss || []), newClaim]
            };
          }
          return role;
        });
        setRoles(updatedRoles);
        setFilteredRoles(updatedRoles);
      } else {
        // Update existing claim in local state
        // For existing claims, we need to identify by role + original claim type/value
        const updatedClaims = (roleClaims || []).map(rc => {
          // Find the claim to update by role and current values
          if (rc.roleId === roleId && 
              rc.claimType === (claim as any).originalClaimType && 
              rc.claimValue === (claim as any).originalClaimValue) {
            return {
              ...claimToSave,
              roleClaimId: rc.roleClaimId, // Keep the original ID for tracking
              // Store original values for server update
              originalClaimType: (claim as any).originalClaimType,
              originalClaimValue: (claim as any).originalClaimValue,
            };
          }
          return rc;
        });
        setRoleClaims(updatedClaims);
        
        // Also update the role's roleClaimRss array
        const updatedRoles = roles.map(role => {
          if (role.id === roleId) {
            return {
              ...role,
              roleClaimRss: (role.roleClaimRss || []).map(rc => {
                if (rc.claimType === (claim as any).originalClaimType && 
                    rc.claimValue === (claim as any).originalClaimValue) {
                  return {
                    ...claimToSave,
                    roleClaimId: rc.roleClaimId
                  };
                }
                return rc;
              })
            };
          }
          return role;
        });
        setRoles(updatedRoles);
        setFilteredRoles(updatedRoles);
      }

      setClaimModalVisible(false);
      setEditingRoleClaim({ roleId: 0, claim: null });
      markRoleAsChanged(roleId);
      message.success(claim.roleClaimId === 0 ? 'Role claim added successfully' : 'Role claim updated successfully');
    } catch (error: any) {
      console.error('Failed to save role claim:', error);
    }
  };

  const handleDeleteRoleClaim = (roleId: number, claimType: string, claimValue: string) => {
    // Remove claim from local state
    const updatedClaims = (roleClaims || []).filter(rc => 
      !(rc.roleId === roleId && rc.claimType === claimType && rc.claimValue === claimValue)
    );
    setRoleClaims(updatedClaims);
    
    // Also update the role's roleClaimRss array
    const updatedRoles = roles.map(role => {
      if (role.id === roleId) {
        return {
          ...role,
          roleClaimRss: (role.roleClaimRss || []).filter(claim => 
            !(claim.claimType === claimType && claim.claimValue === claimValue)
          )
        };
      }
      return role;
    });
    setRoles(updatedRoles);
    setFilteredRoles(updatedRoles);
    
    markRoleAsChanged(roleId);
    message.success('Role claim removed - click "Save All Changes" to confirm');
  };

  const handleCancelRoleClaim = () => {
    setClaimModalVisible(false);
    setEditingRoleClaim({ roleId: 0, claim: null });
    claimForm.resetFields();
  };

  // Role editing functions
  const handleEditRole = (role: RoleRs) => {
    setEditingRole(role);
    roleForm.setFieldsValue({
      name: role.name,
    });
    setRoleModalVisible(true);
  };

  const handleSaveRoleModal = async () => {
    try {
      const values = await roleForm.validateFields();
      
      if (!editingRole) return;

      // Check for duplicate names (excluding the current record)
      const isDuplicate = roles.some(
        role => role.id !== editingRole.id && 
        role.name?.toLowerCase() === values.name?.toLowerCase()
      );

      if (isDuplicate) {
        message.error('Role name must be unique');
        return;
      }

      if (editingRole.id === 0) {
        // New role - add to the arrays
        const newRole = { ...editingRole, name: values.name };
        const updatedRoles = [newRole, ...roles];
        setRoles(updatedRoles);
        setFilteredRoles([newRole, ...filteredRoles]);
        markRoleAsChanged(0);
        message.success('Role added successfully');
      } else {
        // Existing role - update in the arrays
        const updatedRoles = roles.map(role =>
          role.id === editingRole.id ? { ...role, name: values.name } : role
        );
        setRoles(updatedRoles);
        setFilteredRoles(updatedRoles);
        markRoleAsChanged(editingRole.id);
        message.success('Role updated successfully');
      }

      setRoleModalVisible(false);
      setEditingRole(null);
    } catch (error) {
      console.error('Validation failed:', error);
    }
  };

  const handleCancelRoleModal = () => {
    setRoleModalVisible(false);
    setEditingRole(null);
    roleForm.resetFields();
  };

  const columns = [
    {
      title: 'Role Name',
      dataIndex: 'name',
      key: 'name',
      render: (text: string, record: RoleRs) => (
        <div style={{ display: 'flex', alignItems: 'center' }}>
          <Text>{text || 'Unnamed Role'}</Text>
          {record.id === 0 && (
            <Tag color="green" style={{ marginLeft: 8 }}>
              NEW
            </Tag>
          )}
        </div>
      ),
    },
    {
      title: 'Claims',
      key: 'claimsCount',
      width: 100,
      render: (_, record: RoleRs) => {
        // Count claims from the roleClaims state for this specific role
        const claimCount = (roleClaims || []).filter(claim => claim.roleId === record.id).length;
        return (
          <Tag color="blue">
            {claimCount} claims
          </Tag>
        );
      },
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 250,
      render: (_, record: RoleRs) => (
        <Space size="small">
          <Button
            size="small"
            type="primary"
            icon={<EditOutlined />}
            onClick={() => handleEditRole(record)}
          >
            Edit
          </Button>
          <Button
            size="small"
            type="primary"
            onClick={() => handleAddRoleClaim(record.id)}
          >
            Add Claim
          </Button>
          <Button
            size="small"
            type="text"
            danger
            icon={<DeleteOutlined />}
            onClick={() => handleDeleteRole(record)}
          />
        </Space>
      ),
    },
  ];

  const expandedRowRender = (record: RoleRs) => {
    // Get claims for this specific role
    const roleClaimsForRole = (roleClaims || []).filter(claim => claim.roleId === record.id);

    const claimsColumns = [
      {
        title: 'Claim Type',
        dataIndex: 'claimType',
        key: 'claimType',
      },
      {
        title: 'Claim Value',
        dataIndex: 'claimValue',
        key: 'claimValue',
      },
      {
        title: 'Actions',
        key: 'actions',
        render: (_, claim: RoleClaimRs) => (
          <Space size="small">
            <Button
              size="small"
              type="primary"
              icon={<EditOutlined />}
              onClick={() => handleEditRoleClaim(record.id, claim)}
            >
              Edit
            </Button>
            <Popconfirm
              title="Are you sure you want to delete this claim?"
              onConfirm={() => handleDeleteRoleClaim(record.id, claim.claimType, claim.claimValue)}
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

    return (
      <div style={{ padding: '16px', backgroundColor: '#fafafa' }}>
        <div style={{ marginBottom: '8px' }}>
          <Text strong>Role Claims for "{record.name}"</Text>
        </div>
        <Table
          dataSource={roleClaimsForRole}
          columns={claimsColumns}
          rowKey={(record) => `${record.roleId}-${record.claimType}-${record.claimValue}`}
          pagination={false}
          size="small"
          locale={{
            emptyText: 'No claims assigned to this role',
          }}
        />
      </div>
    );
  };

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
        message="Error Loading Roles"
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
        title="Role Management"
        subtitle="Manage user roles and permissions"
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
        title="Roles"
        icon={<UserOutlined />}
        extra={
          <Space>
            <Input
              placeholder="Search roles..."
              prefix={<SearchOutlined />}
              value={searchText}
              onChange={(e) => setSearchText(e.target.value)}
              style={{ width: 200 }}
            />
            <Button
              type="primary"
              icon={<PlusOutlined />}
              onClick={handleAddRole}
              style={stylePresets.primaryButton}
            >
              Add Role
            </Button>
          </Space>
        }
      >
        <Table<RoleRs>
          dataSource={filteredRoles}
          columns={columns}
          rowKey="id"
          loading={saving}
          expandable={{
            expandedRowRender,
            expandedRowKeys,
            onExpand: (expanded, record) => {
              if (expanded) {
                setExpandedRowKeys([...expandedRowKeys, record.id]);
              } else {
                setExpandedRowKeys(expandedRowKeys.filter(key => key !== record.id));
              }
            },
            expandIcon: ({ expanded, onExpand, record }) => (
              expanded ? (
                <DownOutlined onClick={e => onExpand(record, e)} style={{ cursor: 'pointer' }} />
              ) : (
                <RightOutlined onClick={e => onExpand(record, e)} style={{ cursor: 'pointer' }} />
              )
            ),
          }}
          pagination={{
            pageSize: 10,
            showSizeChanger: true,
            showQuickJumper: true,
            showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} roles`,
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

      {/* Role Edit Modal */}
      <Modal
        title={editingRole?.id === 0 ? 'Add Role' : 'Edit Role'}
        open={roleModalVisible}
        onOk={handleSaveRoleModal}
        onCancel={handleCancelRoleModal}
        width={500}
        okText={editingRole?.id === 0 ? 'Add Role' : 'Save Role'}
        cancelText="Cancel"
      >
        <Form
          form={roleForm}
          layout="vertical"
          initialValues={{
            name: '',
          }}
        >
          <Form.Item
            label="Role Name"
            name="name"
            rules={[
              { required: true, message: 'Role name is required' },
              { max: 125, message: 'Role name cannot exceed 125 characters' },
            ]}
          >
            <Input placeholder="Enter role name" />
          </Form.Item>
        </Form>
      </Modal>

      {/* Role Claim Edit Modal */}
      <Modal
        title={editingRoleClaim.claim?.roleClaimId && editingRoleClaim.claim.roleClaimId > 0 ? 'Edit Role Claim' : 'Add Role Claim'}
        open={claimModalVisible}
        onOk={handleSaveRoleClaim}
        onCancel={handleCancelRoleClaim}
        width={600}
      >
        <Form
          form={claimForm}
          layout="vertical"
          initialValues={{
            claimType: '',
            claimValue: '',
          }}
        >
          <Form.Item
            label="Claim Type"
            name="claimType"
            rules={[
              { required: true, message: 'Claim type is required' },
              { max: 125, message: 'Claim type cannot exceed 125 characters' },
            ]}
            help="Examples: permission, role, capability"
          >
            <Input placeholder="Enter claim type (e.g., permission)" />
          </Form.Item>

          <Form.Item
            label="Claim Value"
            name="claimValue"
            rules={[
              { required: true, message: 'Claim value is required' },
              { max: 125, message: 'Claim value cannot exceed 125 characters' },
            ]}
            help="Examples: CanManageUsers, CanApproveResults, CanViewReports"
          >
            <Input placeholder="Enter claim value (e.g., CanManageUsers)" />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default RoleManagement;