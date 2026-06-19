import React, { useState, useEffect } from 'react';
import { SearchOutlined, PlusOutlined, UserOutlined, CheckCircleOutlined, CloseCircleOutlined, EditOutlined, DeleteOutlined, DownOutlined, RightOutlined } from '@ant-design/icons';
import {
  Typography,
  Spin,
  Alert,
  Button,
  Input,
  Space,
  message,
  Tag,
  Switch,
  DatePicker,
  Form,
  Modal,
  Descriptions,
  Tabs,
  Table,
  Popconfirm,
  Select,
  Divider,
  Checkbox,
} from 'antd';
import dayjs from 'dayjs';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';
import { useLabContext } from '../auth/useLabContext';

import { fetchUsers, upsertUser, upsertUserLabDetails, fetchAdminSelectors, AdminSelectors } from './userAdminService';
import { UserRs, UserLabRs, UserLabRoleRs, UserLabPermissionRs, UserClaimRs, UserRoleRs } from './types';

const { Text, Title } = Typography;
const { TabPane } = Tabs;

const UserManagement: React.FC = () => {
  const [users, setUsers] = useState<UserRs[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredUsers, setFilteredUsers] = useState<UserRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);
  const [selectedUser, setSelectedUser] = useState<UserRs | null>(null);
  const [userDetailVisible, setUserDetailVisible] = useState<boolean>(false);
  const [editUserVisible, setEditUserVisible] = useState<boolean>(false);
  const [editingUser, setEditingUser] = useState<UserRs | null>(null);
  const [editForm] = Form.useForm();
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [activeTabKey, setActiveTabKey] = useState<string>('1');
  const [detailsHasChanges, setDetailsHasChanges] = useState<boolean>(false);
  const [expandedRowKeys, setExpandedRowKeys] = useState<(string | number)[]>([]);

  const { currentLab } = useLabContext();


  // Load users when lab changes
  useEffect(() => {
    if (currentLab?.labId) {
      loadData();
    }
  }, [currentLab?.labId]);

  const loadData = async () => {
    if (!currentLab?.labId) return;
    
    try {
      setLoading(true);
      const usersData = await fetchUsers(currentLab.labId);
      
      // Try to load selectors, but don't fail if they're not available
      let selectorsData: AdminSelectors = {
        roles: [],
        labs: [],
        userLabs: []
      };
      
      try {
        selectorsData = await fetchAdminSelectors(currentLab.labId);
        console.log('Successfully loaded selectors:', selectorsData);
      } catch (selectorsError) {
        console.warn('Failed to load admin selectors:', selectorsError);
        message.warning('Admin selectors not available - role and lab assignment will be limited');
      }
      
      setUsers(usersData);
      setFilteredUsers(usersData);
      setSelectors(selectorsData);
      setError(null);
    } catch (err: any) {
      setError(err.message || 'Failed to load users');
      message.error('Failed to load users');
    } finally {
      setLoading(false);
    }
  };

  // Filter users based on search text and active status
  useEffect(() => {
    if (!users.length) return;

    let filtered = [...users];

    // Filter by active status
    if (!showInactive) {
      filtered = filtered.filter(user => user.active);
    }

    // Filter by search text if provided
    if (searchText) {
      filtered = filtered.filter(user =>
        user.firstName?.toLowerCase().includes(searchText.toLowerCase()) ||
        user.lastName?.toLowerCase().includes(searchText.toLowerCase()) ||
        user.email?.toLowerCase().includes(searchText.toLowerCase()) ||
        user.userName?.toLowerCase().includes(searchText.toLowerCase()) ||
        user.userInitials?.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    setFilteredUsers(filtered);
  }, [searchText, users, showInactive]);

  const handleAddUser = () => {
    if (!currentLab?.labId) return;

    const newUser: UserRs = {
      userId: 0, // Temporary ID for new records
      userName: '',
      email: '',
      firstName: '',
      lastName: '',
      userInitials: '',
      active: true,
      twoFactorEnabled: false,
      accessFailedCount: 0,
      userLabRss: [{
        userLabId: 0,
        userId: 0,
        labId: currentLab.labId,
        labName: currentLab.labName,
        stateId: currentLab.stateId || 0,
        stateAbbreviation: currentLab.stateAbbreviation || '',
        isDefaultLab: true,
      }],
      userLabRoleRss: [],
      userLabPermissionRss: [],
      userClaims: [],
      userRoles: [],
    };

    setEditingUser(newUser);
    editForm.setFieldsValue({
      firstName: newUser.firstName,
      lastName: newUser.lastName,
      email: newUser.email,
      userName: newUser.userName,
      userInitials: newUser.userInitials,
      phoneNumber: newUser.phoneNumber,
      active: newUser.active,
      twoFactorEnabled: newUser.twoFactorEnabled,
    });
    setEditUserVisible(true);
  };

  const handleSaveUser = (record: UserRs): Promise<void> => {
    return new Promise((resolve, reject) => {
      // Update the record in the users array
      const updatedUsers = users.map(user =>
        user.userId === record.userId ? { ...record } : user
      );

      setUsers(updatedUsers);
      message.success('User updated successfully');
      resolve();
    });
  };

  const handleCancelUser = (record: UserRs) => {
    // Remove the canceled new record from both arrays
    const updatedUsers = users.filter(user => user.userId !== record.userId);
    const updatedFilteredUsers = filteredUsers.filter(user => user.userId !== record.userId);
    
    setUsers(updatedUsers);
    setFilteredUsers(updatedFilteredUsers);
    
  };


  const handleViewDetails = (user: UserRs) => {
    setSelectedUser(user);
    setActiveTabKey('1'); // Reset to first tab
    setDetailsHasChanges(false); // Reset changes state
    setUserDetailVisible(true);
  };

  const handleSaveDetailsChanges = async () => {
    if (!selectedUser || !currentLab?.labId) return;

    // Validate that all role assignments have a role selected
    const unselectedRoles = selectedUser.userLabRoleRss.filter(role => !role.name || role.name.trim() === '');
    if (unselectedRoles.length > 0) {
      message.error('Please select a role for all role assignments before saving.');
      return;
    }

    try {
      setSaving(true);
      
      // Save only lab-specific data since Details popup only edits lab assignments, roles, and permissions
      const finalUser = await upsertUserLabDetails(selectedUser, currentLab.labId);

      // Update local state
      const updatedUsers = users.map(user =>
        user.userId === selectedUser.userId ? finalUser : user
      );
      
      setUsers(updatedUsers);
      setFilteredUsers(updatedUsers.filter(user => 
        showInactive ? true : user.active
      ));
      
      setSelectedUser(finalUser);
      setDetailsHasChanges(false);
      message.success('User details updated successfully');
    } catch (error: any) {
      console.error('Save failed:', error);
      message.error(error.message || 'Failed to save user details');
    } finally {
      setSaving(false);
    }
  };

  const handleEditUser = (user: UserRs) => {
    // Ensure userClaims and userRoles are initialized
    const editUser = {
      ...user,
      userClaims: user.userClaims || [],
      userRoles: user.userRoles || []
    };
    
    setEditingUser(editUser);
    editForm.setFieldsValue({
      firstName: user.firstName,
      lastName: user.lastName,
      email: user.email,
      userName: user.userName,
      userInitials: user.userInitials,
      phoneNumber: user.phoneNumber,
      active: user.active,
      twoFactorEnabled: user.twoFactorEnabled,
    });
    setEditUserVisible(true);
  };

  const handleSaveEditUser = async () => {
    if (!currentLab?.labId) return;

    try {
      const values = await editForm.validateFields();
      
      if (!editingUser) return;

      // Validate user claims - both claimType and claimValue are required
      const userClaims = editingUser.userClaims || [];
      for (const claim of userClaims) {
        if (!claim.claimType || claim.claimType.trim() === '') {
          message.error('Claim Type is required for all user claims');
          return;
        }
        if (!claim.claimValue || claim.claimValue.trim() === '') {
          message.error('Claim Value is required for all user claims');
          return;
        }
      }
      
      setSaving(true);
      
      const updatedUser: UserRs = {
        ...editingUser,
        ...values,
      };

      // First, save user + claims + roles using Identity service
      const savedUser = await upsertUser(updatedUser);

      // Then, save lab-specific data (user labs, user lab roles, user lab permissions)  
      const finalUser = await upsertUserLabDetails(savedUser, currentLab.labId);

      // Update local state with saved user
      let updatedUsers: UserRs[];
      if (editingUser.userId === 0) {
        // New user - replace the temporary user with saved user
        updatedUsers = [finalUser, ...users.filter(u => u.userId !== 0)];
      } else {
        // Existing user - update in place
        updatedUsers = users.map(user =>
          user.userId === editingUser.userId ? finalUser : user
        );
      }

      setUsers(updatedUsers);
      setFilteredUsers(updatedUsers.filter(user => 
        showInactive ? true : user.active
      ));
      
      setEditUserVisible(false);
      setEditingUser(null);
      editForm.resetFields();
      message.success(editingUser.userId === 0 ? 'User added successfully' : 'User updated successfully');
    } catch (error: any) {
      console.error('Save failed:', error);
      message.error(error.message || 'Failed to save user');
    } finally {
      setSaving(false);
    }
  };

  const handleCancelEditUser = () => {
    setEditUserVisible(false);
    setEditingUser(null);
    editForm.resetFields();
  };

  // Render lab-grouped role assignments
  const renderLabGroupedRoleAssignments = () => {
    if (!selectedUser || !selectors) return null;

    // Group roles by lab
    const rolesByLab = selectedUser.userLabRoleRss.reduce((acc, role) => {
      const labId = role.labId || 0;
      if (!acc[labId]) {
        acc[labId] = [];
      }
      acc[labId].push(role);
      return acc;
    }, {} as Record<number, UserLabRoleRs[]>);

    // Get all available labs for this user
    const availableLabs = selectedUser.userLabRss || [];

    return (
      <div>
        {availableLabs.map(userLab => {
          const labRoles = rolesByLab[userLab.labId] || [];
          
          return (
            <div key={userLab.labId} style={{ marginBottom: '16px', border: '1px solid #d9d9d9', borderRadius: '6px', padding: '12px' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '8px' }}>
                <Text strong>{userLab.labName} ({userLab.stateAbbreviation})</Text>
                <Button
                  type="primary"
                  size="small"
                  icon={<PlusOutlined />}
                  onClick={() => handleAddUserRoleForLab(userLab.labId)}
                  style={stylePresets.primaryButton}
                >
                  Add Role
                </Button>
              </div>
              
              {labRoles.length > 0 ? (
                <Table
                  dataSource={labRoles}
                  columns={getUserRoleColumns()}
                  rowKey={(record, index) => `${record.labId}-${index}`}
                  pagination={false}
                  size="small"
                />
              ) : (
                <Text type="secondary" style={{ fontStyle: 'italic' }}>No roles assigned for this lab</Text>
              )}
            </div>
          );
        })}
        
        {availableLabs.length === 0 && (
          <Alert
            message="No Lab Assignments"
            description="This user must be assigned to at least one lab before roles can be assigned."
            type="info"
            showIcon
          />
        )}
      </div>
    );
  };

  // Render user permissions as read-only display
  const renderUserPermissionsReadOnly = () => {
    if (!selectedUser) return null;

    // Get all permissions and group by lab
    const allPermissions = selectedUser.userLabPermissionRss || [];
    
    // Group permissions by lab ID
    const permissionsByLab = allPermissions.reduce((acc, permission) => {
      const labId = permission.labId || 0;
      if (!acc[labId]) {
        acc[labId] = [];
      }
      acc[labId].push(permission);
      return acc;
    }, {} as Record<number, typeof allPermissions>);

    // Convert to array format for table
    const groupedData = Object.entries(permissionsByLab).map(([labId, permissions]) => {
      const userLab = selectedUser?.userLabRss?.find(lab => lab.labId === parseInt(labId));
      
      return {
        id: `lab-${labId}`,
        labId: parseInt(labId),
        labName: userLab ? `${userLab.labName} (${userLab.stateAbbreviation})` : `Lab ID: ${labId}`,
        permissions: permissions,
        permissionNames: permissions.map(p => p.permissionName).filter(Boolean),
        grantedDate: permissions.length > 0 ? permissions[0].grantedDate : null,
        expiresDate: permissions.reduce((earliest, p) => {
          if (!p.expiresDate) return earliest;
          if (!earliest) return p.expiresDate;
          return p.expiresDate < earliest ? p.expiresDate : earliest;
        }, null as Date | null),
      };
    });

    return (
      <div>
        {groupedData.length > 0 ? (
          <Table
            dataSource={groupedData}
            columns={getGroupedPermissionColumns()}
            rowKey="id"
            pagination={false}
            size="small"
          />
        ) : (
          <Text type="secondary" style={{ fontStyle: 'italic' }}>
            No permissions assigned to this user
          </Text>
        )}
      </div>
    );
  };

  const handleAddUserLab = () => {
    if (!selectedUser) return;
    
    const newUserLab: UserLabRs = {
      userLabId: 0,
      userId: selectedUser.userId,
      labId: 0, // Will be selected by user
      labName: '', // Will be set when lab is selected
      stateId: 0,
      stateAbbreviation: '',
      isDefaultLab: false,
    };

    const updatedUser = {
      ...selectedUser,
      userLabRss: [...selectedUser.userLabRss, newUserLab]
    };

    setSelectedUser(updatedUser);
    setDetailsHasChanges(true);
    // Update the user in the main users array
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  const handleRemoveUserLab = (userLabId: number) => {
    if (!selectedUser) return;

    // Find the lab being removed to get its labId
    const labToRemove = selectedUser.userLabRss.find(ul => ul.userLabId === userLabId);
    if (!labToRemove) return;

    const updatedUser = {
      ...selectedUser,
      // Remove the user lab assignment
      userLabRss: selectedUser.userLabRss.filter(ul => ul.userLabId !== userLabId),
      // Remove all user lab roles associated with this lab
      userLabRoleRss: selectedUser.userLabRoleRss.filter(ulr => ulr.labId !== labToRemove.labId),
      // Remove all user lab permissions associated with this lab
      userLabPermissionRss: selectedUser.userLabPermissionRss.filter(ulp => ulp.labId !== labToRemove.labId)
    };

    setSelectedUser(updatedUser);
    setDetailsHasChanges(true);
    // Update the user in the main users array
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  const handleAddUserRoleForLab = (labId: number) => {
    if (!selectedUser || !selectors) return;
    
    const newUserRole: UserLabRoleRs = {
      id: 0,
      userId: selectedUser.userId,
      labId: labId,
      name: '', // Will be selected by user
    };

    const updatedUser = {
      ...selectedUser,
      userLabRoleRss: [...selectedUser.userLabRoleRss, newUserRole]
    };

    setSelectedUser(updatedUser);
    setDetailsHasChanges(true);
    // Update the user in the main users array
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  // Legacy method for backward compatibility
  const handleAddUserRole = () => {
    // Use current lab context as fallback
    if (currentLab?.labId) {
      handleAddUserRoleForLab(currentLab.labId);
    }
  };

  const handleRemoveUserRole = (labId: number, roleIndex: number) => {
    if (!selectedUser) return;

    // Find roles for this specific lab
    const labRoles = selectedUser.userLabRoleRss.filter(role => role.labId === labId);
    const targetRole = labRoles[roleIndex];
    
    if (!targetRole) return;

    // Find the exact index of this role in the complete array using object reference
    const globalIndex = selectedUser.userLabRoleRss.findIndex(role => role === targetRole);
    
    if (globalIndex === -1) return;

    const updatedUser = {
      ...selectedUser,
      userLabRoleRss: selectedUser.userLabRoleRss.filter((_, index) => index !== globalIndex)
    };

    setSelectedUser(updatedUser);
    setDetailsHasChanges(true);
    // Update the user in the main users array
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  const handleAddUserPermissionForLab = (labId: number) => {
    if (!selectedUser) return;
    
    const newUserPermission: UserLabPermissionRs = {
      id: 0,
      userId: selectedUser.userId,
      labId: labId,
      permissionName: '', // Will be selected by user
      grantedDate: new Date(),
    };

    const updatedUser = {
      ...selectedUser,
      userLabPermissionRss: [...(selectedUser.userLabPermissionRss || []), newUserPermission]
    };

    setSelectedUser(updatedUser);
    setDetailsHasChanges(true);
    // Update the user in the main users array
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  const handleRemoveUserPermission = (permissionId: number) => {
    if (!selectedUser) return;

    const updatedUser = {
      ...selectedUser,
      userLabPermissionRss: (selectedUser.userLabPermissionRss || []).filter(up => up.id !== permissionId)
    };

    setSelectedUser(updatedUser);
    setDetailsHasChanges(true);
    // Update the user in the main users array
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  // Column definitions for role assignments
  const getUserRoleColumns = () => [
    {
      title: 'Role',
      dataIndex: 'name',
      key: 'name',
      render: (value: string, record: UserLabRoleRs, index: number) => (
        <Select
          style={{ width: '100%' }}
          placeholder="Select role *"
          value={value || undefined}
          onChange={(newValue) => handleUserRoleChange(record.labId, index, newValue)}
          status={!value ? 'error' : undefined}
        >
          {selectors?.roles.map(role => (
            <Select.Option key={role.value} value={role.label}>
              {role.label}
            </Select.Option>
          ))}
        </Select>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 80,
      render: (_, record: UserLabRoleRs, index: number) => (
        <Popconfirm
          title="Remove this role assignment?"
          onConfirm={() => handleRemoveUserRole(record.labId, index)}
          okText="Yes"
          cancelText="No"
        >
          <Button size="small" danger icon={<CloseCircleOutlined />} />
        </Popconfirm>
      ),
    },
  ];

  // Column definitions for permission assignments  
  const getUserPermissionColumns = () => [
    {
      title: 'Permission',
      dataIndex: 'permissionName',
      key: 'permissionName',
      render: (value: string, record: UserLabPermissionRs) => (
        <Select
          style={{ width: '100%' }}
          placeholder="Select permission"
          value={value || undefined}
          onChange={(newValue) => handleUserPermissionChange(record.id, newValue)}
        >
          {commonPermissions.map(permission => (
            <Select.Option key={permission} value={permission}>
              {permission}
            </Select.Option>
          ))}
        </Select>
      ),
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
      width: 80,
      render: (_, record: UserLabPermissionRs) => (
        <Popconfirm
          title="Remove this permission assignment?"
          onConfirm={() => handleRemoveUserPermission(record.id)}
          okText="Yes"
          cancelText="No"
        >
          <Button size="small" danger icon={<CloseCircleOutlined />} />
        </Popconfirm>
      ),
    },
  ];

  // Read-only column definitions for permission display
  const getReadOnlyPermissionColumns = () => [
    {
      title: 'Lab',
      dataIndex: 'labId',
      key: 'labId',
      width: 150,
      render: (labId: number) => {
        const userLab = selectedUser?.userLabRss?.find(lab => lab.labId === labId);
        return userLab ? `${userLab.labName} (${userLab.stateAbbreviation})` : `Lab ID: ${labId}`;
      },
    },
    {
      title: 'Permission',
      dataIndex: 'permissionName',
      key: 'permissionName',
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
  ];

  const handleUserRoleChange = (labId: number, roleIndex: number, roleName: string) => {
    if (!selectedUser) return;

    // Find roles for this specific lab
    const labRoles = selectedUser.userLabRoleRss.filter(role => role.labId === labId);
    const targetRole = labRoles[roleIndex];
    
    if (!targetRole) return;

    const updatedUser = {
      ...selectedUser,
      userLabRoleRss: selectedUser.userLabRoleRss.map(role =>
        role.labId === targetRole.labId && 
        role.userId === targetRole.userId && 
        role.id === targetRole.id && 
        role.name === targetRole.name
          ? { ...role, name: roleName } 
          : role
      )
    };

    setSelectedUser(updatedUser);
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

  const handleUserPermissionChange = (permissionId: number, permissionName: string) => {
    if (!selectedUser) return;

    const updatedUser = {
      ...selectedUser,
      userLabPermissionRss: (selectedUser.userLabPermissionRss || []).map(permission =>
        permission.id === permissionId ? { ...permission, permissionName } : permission
      )
    };

    setSelectedUser(updatedUser);
    const updatedUsers = users.map(u => 
      u.userId === selectedUser.userId ? updatedUser : u
    );
    setUsers(updatedUsers);
  };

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

  // Expandable row render for user claims
  const expandedRowRender = (record: UserRs) => {
    // Get claims for this specific user
    const userClaimsForUser = record.userClaims || [];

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
    ];

    return (
      <div style={{ padding: '16px', backgroundColor: '#fafafa' }}>
        <div style={{ marginBottom: '8px' }}>
          <Text strong>User Claims for "{record.firstName} {record.lastName}"</Text>
        </div>
        <Table
          dataSource={userClaimsForUser}
          columns={claimsColumns}
          rowKey={(claim, index) => `${record.userId}-${claim.claimType}-${claim.claimValue}-${index}`}
          pagination={false}
          size="small"
          locale={{
            emptyText: 'No claims assigned to this user',
          }}
        />
      </div>
    );
  };

  const columns = [
    {
      title: 'First Name',
      dataIndex: 'firstName',
      key: 'firstName',
      width: 120,
    },
    {
      title: 'Last Name',
      dataIndex: 'lastName',
      key: 'lastName',
      width: 120,
    },
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
      width: 200,
    },
    {
      title: 'Username',
      dataIndex: 'userName',
      key: 'userName',
      width: 120,
    },
    {
      title: 'Initials',
      dataIndex: 'userInitials',
      key: 'userInitials',
      width: 80,
    },
    {
      title: 'Phone',
      dataIndex: 'phoneNumber',
      key: 'phoneNumber',
      width: 120,
    },
    {
      title: 'Active',
      dataIndex: 'active',
      key: 'active',
      width: 80,
      render: (value: boolean) => (
        <Tag color={value ? 'green' : 'red'}>
          {value ? <CheckCircleOutlined /> : <CloseCircleOutlined />}
          {value ? 'Active' : 'Inactive'}
        </Tag>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 150,
      render: (_, record: UserRs) => (
        <Space size="small">
          <Button
            size="small"
            type="primary"
            icon={<EditOutlined />}
            onClick={() => handleEditUser(record)}
          >
            Edit
          </Button>
          <Button
            size="small"
            type="link"
            onClick={() => handleViewDetails(record)}
          >
            Details
          </Button>
        </Space>
      ),
    },
  ];

  const userDetailColumns = [
    {
      title: 'Lab',
      dataIndex: 'labId',
      key: 'labId',
      render: (labId: number, record: UserLabRs) => {
        if (!selectors) {
          // Show the lab name from the record if selectors aren't available
          return record.labName || `Lab ID: ${labId}`;
        }
        
        return (
          <Select
            value={labId && labId > 0 ? labId : undefined}
            placeholder="Select lab"
            style={{ width: 350 }}
            onChange={(value) => {
              if (!selectedUser) return;
              const selectedLab = selectors.labs.find(l => l.value === value);
              const updatedUserLab = {
                ...record,
                labId: value,
                labName: selectedLab?.label || '',
                // You might also want to update stateId and stateAbbreviation if available
              };
              
              const updatedUser = {
                ...selectedUser,
                userLabRss: selectedUser.userLabRss.map(ul => 
                  ul.userLabId === record.userLabId ? updatedUserLab : ul
                )
              };
              
              setSelectedUser(updatedUser);
              const updatedUsers = users.map(u => 
                u.userId === selectedUser.userId ? updatedUser : u
              );
              setUsers(updatedUsers);
            }}
            showSearch
            optionFilterProp="children"
            filterOption={(input, option) =>
              option?.children?.toLowerCase().indexOf(input.toLowerCase()) >= 0
            }
          >
            {selectors.labs.map(lab => (
              <Select.Option key={lab.value} value={lab.value}>
                {lab.label}
              </Select.Option>
            ))}
          </Select>
        );
      },
    },
    {
      title: 'Default',
      dataIndex: 'isDefaultLab',
      key: 'isDefaultLab',
      render: (value: boolean, record: UserLabRs) => (
        <Switch
          checked={value}
          onChange={(checked) => {
            if (!selectedUser) return;
            const updatedUserLab = { ...record, isDefaultLab: checked };
            const updatedUser = {
              ...selectedUser,
              userLabRss: selectedUser.userLabRss.map(ul => 
                ul.userLabId === record.userLabId ? updatedUserLab : ul
              )
            };
            
            setSelectedUser(updatedUser);
            const updatedUsers = users.map(u => 
              u.userId === selectedUser.userId ? updatedUser : u
            );
            setUsers(updatedUsers);
          }}
        />
      ),
    },
    {
      title: 'State',
      dataIndex: 'stateAbbreviation',
      key: 'stateAbbreviation',
    },
    {
      title: 'Actions',
      key: 'actions',
      render: (_, record: UserLabRs) => (
        <Popconfirm
          title={
            <div>
              <div>Are you sure you want to remove this lab assignment?</div>
              <div style={{ color: '#ff4d4f', fontSize: '12px', marginTop: '4px' }}>
                ⚠️ Warning: This will also delete all lab-specific roles and permissions for this user in this lab.
              </div>
            </div>
          }
          onConfirm={() => handleRemoveUserLab(record.userLabId)}
          okText="Yes, Remove Lab"
          cancelText="Cancel"
        >
          <Button type="link" danger size="small">
            Remove
          </Button>
        </Popconfirm>
      ),
    },
  ];

  const userRoleColumns = [
    {
      title: 'Role',
      dataIndex: 'name',
      key: 'name',
      render: (name: string, record: UserLabRoleRs) => {
        if (!selectors) return name;
        
        return (
          <Select
            value={name || undefined}
            placeholder="Select role"
            style={{ width: 200 }}
            onChange={(value) => {
              if (!selectedUser) return;
              // Find the selected role to get both name and ID
              const selectedRole = selectors.roles.find(r => r.label === value);
              const updatedUserRole = { 
                ...record, 
                name: value,
                roleId: selectedRole?.value 
              };
              const updatedUser = {
                ...selectedUser,
                userLabRoleRss: selectedUser.userLabRoleRss.map(ur => 
                  ur.id === record.id ? updatedUserRole : ur
                )
              };
              
              setSelectedUser(updatedUser);
              const updatedUsers = users.map(u => 
                u.userId === selectedUser.userId ? updatedUser : u
              );
              setUsers(updatedUsers);
              markUserAsChanged(selectedUser.userId);
            }}
          >
            {selectors.roles.map(role => (
              <Select.Option key={role.value} value={role.label}>
                {role.label}
              </Select.Option>
            ))}
          </Select>
        );
      },
    },
    {
      title: 'Lab',
      dataIndex: 'labId',
      key: 'labId',
      render: (labId: number) => currentLab?.labId === labId ? currentLab.labName : labId,
    },
    {
      title: 'Actions',
      key: 'actions',
      render: (_, record: UserLabRoleRs) => (
        <Popconfirm
          title="Are you sure you want to remove this role assignment?"
          onConfirm={() => handleRemoveUserRole(record.id)}
          okText="Yes"
          cancelText="No"
        >
          <Button type="link" danger size="small">
            Remove
          </Button>
        </Popconfirm>
      ),
    },
  ];

  const userPermissionColumns = [
    {
      title: 'Permission',
      dataIndex: 'permissionName',
      key: 'permissionName',
    },
    {
      title: 'Granted Date',
      dataIndex: 'grantedDate',
      key: 'grantedDate',
      render: (value: Date) => value ? dayjs(value).format('MM/DD/YYYY') : '',
    },
    {
      title: 'Expires Date',
      dataIndex: 'expiresDate',
      key: 'expiresDate',
      render: (value: Date) => value ? dayjs(value).format('MM/DD/YYYY') : 'Never',
    },
  ];

  // Render user claims as expandable sub-grid
  const renderUserClaimsSubGrid = (user: UserRs) => {
    const claimsColumns = [
      {
        title: 'Claim Type',
        dataIndex: 'claimType',
        key: 'claimType',
        width: '40%',
      },
      {
        title: 'Claim Value',
        dataIndex: 'claimValue',
        key: 'claimValue',
        width: '60%',
      },
    ];

    return (
      <div style={{ margin: '16px 0', backgroundColor: '#fafafa', padding: '12px', borderRadius: '6px' }}>
        <div style={{ marginBottom: '8px', fontWeight: 'bold', color: '#1890ff' }}>
          User Claims ({user.userClaims?.length || 0})
        </div>
        {user.userClaims && user.userClaims.length > 0 ? (
          <Table
            dataSource={user.userClaims}
            columns={claimsColumns}
            rowKey={(record, index) => `claim-${user.userId}-${index}`}
            pagination={false}
            size="small"
            showHeader={true}
          />
        ) : (
          <div style={{ textAlign: 'center', color: '#8c8c8c', fontStyle: 'italic' }}>
            No user claims assigned
          </div>
        )}
      </div>
    );
  };

  const getGroupedPermissionColumns = () => [
    {
      title: 'Lab',
      dataIndex: 'labName',
      key: 'labName',
      width: 200,
    },
    {
      title: 'Permissions',
      dataIndex: 'permissionNames',
      key: 'permissionNames',
      render: (permissionNames: string[]) => (
        <div>
          {permissionNames.map((permission, index) => (
            <Tag key={index} color="blue" style={{ marginBottom: '4px' }}>
              {permission}
            </Tag>
          ))}
        </div>
      ),
    },
    {
      title: 'Granted Date',
      dataIndex: 'grantedDate',
      key: 'grantedDate',
      width: 120,
      render: (value: Date) => value ? dayjs(value).format('MM/DD/YYYY') : '',
    },
    {
      title: 'Earliest Expires',
      dataIndex: 'expiresDate',
      key: 'expiresDate',
      width: 120,
      render: (value: Date) => value ? dayjs(value).format('MM/DD/YYYY') : 'Never',
    },
  ];

  // Render user claims tab
  const renderUserClaimsTab = () => {
    if (!editingUser) return null;

    const userClaims = editingUser.userClaims || [];

    const handleAddUserClaim = () => {
      const newClaim: UserClaimRs = {
        userClaimId: 0,
        userId: editingUser.userId,
        claimType: '',
        claimValue: ''
      };

      const updatedUser = {
        ...editingUser,
        userClaims: [...userClaims, newClaim]
      };

      setEditingUser(updatedUser);
    };

    const handleRemoveUserClaim = (index: number) => {
      const updatedUser = {
        ...editingUser,
        userClaims: userClaims.filter((_, i) => i !== index)
      };

      setEditingUser(updatedUser);
    };

    const handleClaimChange = (index: number, field: string, value: string) => {
      const updatedClaims = userClaims.map((claim, i) => 
        i === index ? { ...claim, [field]: value } : claim
      );

      const updatedUser = {
        ...editingUser,
        userClaims: updatedClaims
      };

      setEditingUser(updatedUser);
    };

    const claimsColumns = [
      {
        title: 'Claim Type',
        dataIndex: 'claimType',
        key: 'claimType',
        render: (value: string, record: UserClaimRs, index: number) => (
          <Input
            value={value}
            placeholder="Enter claim type"
            onChange={(e) => handleClaimChange(index, 'claimType', e.target.value)}
          />
        ),
      },
      {
        title: 'Claim Value',
        dataIndex: 'claimValue',
        key: 'claimValue',
        render: (value: string, record: UserClaimRs, index: number) => (
          <Input
            value={value}
            placeholder="Enter claim value"
            onChange={(e) => handleClaimChange(index, 'claimValue', e.target.value)}
          />
        ),
      },
      {
        title: 'Actions',
        key: 'actions',
        render: (_, claim: UserClaimRs, index: number) => (
          <Button
            type="link"
            danger
            size="small"
            onClick={() => handleRemoveUserClaim(index)}
          >
            Remove
          </Button>
        ),
      },
    ];

    return (
      <div>
        <div style={{ marginBottom: 16 }}>
          <Button
            type="dashed"
            icon={<PlusOutlined />}
            onClick={handleAddUserClaim}
            style={{ width: '100%' }}
          >
            Add User Claim
          </Button>
        </div>

        {userClaims.length > 0 ? (
          <Table
            dataSource={userClaims.map((claim, index) => ({ ...claim, key: index }))}
            columns={claimsColumns}
            pagination={false}
            size="small"
          />
        ) : (
          <Text type="secondary" style={{ fontStyle: 'italic' }}>
            No user claims assigned
          </Text>
        )}
      </div>
    );
  };

  // Render user roles tab  
  const renderUserRolesTab = () => {
    if (!editingUser) return null;

    const userRoles = editingUser.userRoles || [];

    const handleAddUserRole = () => {
      const newRole: UserRoleRs = {
        userId: editingUser.userId,
        roleId: 0,
        roleName: ''
      };

      const updatedUser = {
        ...editingUser,
        userRoles: [...userRoles, newRole]
      };

      setEditingUser(updatedUser);
    };

    const handleRemoveUserRole = (index: number) => {
      const updatedUser = {
        ...editingUser,
        userRoles: userRoles.filter((_, i) => i !== index)
      };

      setEditingUser(updatedUser);
    };

    const handleRoleChange = (index: number, roleId: number, roleName: string) => {
      const updatedRoles = userRoles.map((role, i) => 
        i === index ? { ...role, roleId, roleName } : role
      );

      const updatedUser = {
        ...editingUser,
        userRoles: updatedRoles
      };

      setEditingUser(updatedUser);
    };

    const roleColumns = [
      {
        title: 'Role',
        dataIndex: 'roleName',
        key: 'roleName',
        render: (value: string, record: UserRoleRs, index: number) => (
          <Select
            value={value}
            placeholder="Select role"
            style={{ width: '100%' }}
            onChange={(roleValue) => {
              const selectedRole = selectors.roles.find(r => r.label === roleValue);
              if (selectedRole) {
                handleRoleChange(index, selectedRole.value, selectedRole.label);
              }
            }}
          >
            {selectors.roles.map(role => (
              <Select.Option key={role.value} value={role.label}>
                {role.label}
              </Select.Option>
            ))}
          </Select>
        ),
      },
      {
        title: 'Actions',
        key: 'actions',
        render: (_: any, record: UserRoleRs, index: number) => (
          <Button
            type="link"
            danger
            size="small"
            onClick={() => handleRemoveUserRole(index)}
          >
            Remove
          </Button>
        ),
      },
    ];

    return (
      <div>
        <div style={{ marginBottom: 16 }}>
          <Button
            type="dashed"
            icon={<PlusOutlined />}
            onClick={handleAddUserRole}
            style={{ width: '100%' }}
          >
            Add User Role
          </Button>
        </div>

        {userRoles.length > 0 ? (
          <Table
            dataSource={userRoles.map((role, index) => ({ ...role, key: index }))}
            columns={roleColumns}
            pagination={false}
            size="small"
          />
        ) : (
          <Text type="secondary" style={{ fontStyle: 'italic' }}>
            No user roles assigned
          </Text>
        )}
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
        message="Error Loading Users"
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
        title="User Management"
        subtitle={`Manage users for ${currentLab?.labName || 'laboratory'}`}
      />

      <CardSection
        title="Users"
        icon={<UserOutlined />}
        extra={
          <Space>
            <Text>Show Inactive:</Text>
            <Switch
              checked={showInactive}
              onChange={setShowInactive}
              size="small"
            />
            <Input
              placeholder="Search users..."
              prefix={<SearchOutlined />}
              value={searchText}
              onChange={(e) => setSearchText(e.target.value)}
              style={{ width: 200 }}
            />
            <Button
              type="primary"
              icon={<PlusOutlined />}
              onClick={handleAddUser}
              style={stylePresets.primaryButton}
            >
              Add User
            </Button>
          </Space>
        }
      >
        <Table<UserRs>
          dataSource={filteredUsers}
          columns={columns}
          rowKey="userId"
          loading={saving}
          scroll={{ x: 1000 }}
          size="small"
          expandable={{
            expandedRowRender,
            expandedRowKeys,
            onExpand: (expanded, record) => {
              if (expanded) {
                setExpandedRowKeys([...expandedRowKeys, record.userId]);
              } else {
                setExpandedRowKeys(expandedRowKeys.filter(key => key !== record.userId));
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
            showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} users`,
          }}
        />
      </CardSection>

      <Modal
        title={`User Details - ${selectedUser?.firstName} ${selectedUser?.lastName}`}
        open={userDetailVisible}
        onCancel={() => {
          setUserDetailVisible(false);
          setActiveTabKey('1'); // Reset to first tab when modal is closed
          setDetailsHasChanges(false); // Reset changes state
        }}
        footer={[
          <Button key="close" onClick={() => {
            setUserDetailVisible(false);
            setActiveTabKey('1'); // Reset to first tab when modal is closed
            setDetailsHasChanges(false); // Reset changes state
          }}>
            Close
          </Button>,
          ...(detailsHasChanges ? [
            <Button 
              key="save" 
              type="primary" 
              loading={saving}
              onClick={handleSaveDetailsChanges}
            >
              Save Changes
            </Button>
          ] : [])
        ]}
        width={800}
      >
        {selectedUser && (
          <Tabs 
            activeKey={activeTabKey}
            onChange={setActiveTabKey}
            defaultActiveKey="1"
          >
            <TabPane tab="Lab Assignments" key="1">
              <Space direction="vertical" style={{ width: '100%' }}>
                <Button
                  type="primary"
                  icon={<PlusOutlined />}
                  onClick={handleAddUserLab}
                  style={stylePresets.primaryButton}
                >
                  Add Lab Assignment
                </Button>
                <Table
                  dataSource={selectedUser.userLabRss}
                  columns={userDetailColumns}
                  rowKey="userLabId"
                  pagination={false}
                  size="small"
                />
              </Space>
            </TabPane>

            <TabPane tab="Role Assignments" key="2">
              <Space direction="vertical" style={{ width: '100%' }}>
                {renderLabGroupedRoleAssignments()}
              </Space>
            </TabPane>

            <TabPane tab="Permission Assignments" key="3">
              <Space direction="vertical" style={{ width: '100%' }}>
                {renderUserPermissionsReadOnly()}
              </Space>
            </TabPane>
          </Tabs>
        )}
      </Modal>

      {/* Edit User Modal */}
      <Modal
        title={editingUser?.userId === 0 ? 'Add User' : `Edit User - ${editingUser?.firstName} ${editingUser?.lastName}`}
        open={editUserVisible}
        onOk={handleSaveEditUser}
        onCancel={handleCancelEditUser}
        width={800}
        okText="Save"
        cancelText="Cancel"
      >
        <Tabs defaultActiveKey="1">
          <TabPane tab="Basic Information" key="1">
            <Form
              form={editForm}
              layout="vertical"
              initialValues={{
                active: true,
                twoFactorEnabled: false,
              }}
            >
          <Form.Item
            label="First Name"
            name="firstName"
            rules={[
              { required: true, message: 'First name is required' },
              { max: 125, message: 'First name cannot exceed 125 characters' },
              { pattern: /^[a-zA-Z\s'-]+$/, message: 'First name can only contain letters, spaces, hyphens, and apostrophes' }
            ]}
          >
            <Input placeholder="Enter first name" />
          </Form.Item>

          <Form.Item
            label="Last Name"
            name="lastName"
            rules={[
              { required: true, message: 'Last name is required' },
              { max: 125, message: 'Last name cannot exceed 125 characters' },
              { pattern: /^[a-zA-Z\s'-]+$/, message: 'Last name can only contain letters, spaces, hyphens, and apostrophes' }
            ]}
          >
            <Input placeholder="Enter last name" />
          </Form.Item>

          <Form.Item
            label="Email"
            name="email"
            rules={[
              { required: true, message: 'Email is required' },
              { 
                pattern: /\S+@\S+\.\S+/, 
                message: 'Please enter a valid email address' 
              },
              { max: 125, message: 'Email cannot exceed 125 characters' },
              {
                validator: (_, value) => {
                  if (!value) return Promise.resolve();
                  
                  // Check for duplicate email (excluding current record being edited)
                  const isDuplicate = users.some(user => 
                    user.email?.toLowerCase() === value.toLowerCase() && 
                    user.userId !== (editingUser?.userId || 0)
                  );
                  
                  if (isDuplicate) {
                    return Promise.reject(new Error('Email must be unique'));
                  }
                  return Promise.resolve();
                }
              }
            ]}
          >
            <Input placeholder="Enter email address" />
          </Form.Item>

          <Form.Item
            label="Username"
            name="userName"
            rules={[
              { required: true, message: 'Username is required' },
              { max: 125, message: 'Username cannot exceed 125 characters' },
              { min: 3, message: 'Username must be at least 3 characters' },
              { 
                pattern: /^[a-zA-Z0-9_.-]+$|^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/, 
                message: 'Username can contain letters, numbers, underscores, periods, hyphens, or be a valid email address' 
              },
              {
                validator: (_, value) => {
                  if (!value) return Promise.resolve();
                  
                  // Check for duplicate username (excluding current record being edited)
                  const isDuplicate = users.some(user => 
                    user.userName?.toLowerCase() === value.toLowerCase() && 
                    user.userId !== (editingUser?.userId || 0)
                  );
                  
                  if (isDuplicate) {
                    return Promise.reject(new Error('Username must be unique'));
                  }
                  return Promise.resolve();
                }
              }
            ]}
          >
            <Input placeholder="Enter username" />
          </Form.Item>

          <Form.Item
            label="User Initials"
            name="userInitials"
            rules={[
              { required: true, message: 'User initials are required' },
              { max: 10, message: 'User initials cannot exceed 10 characters' },
              { min: 2, message: 'User initials must be at least 2 characters' },
              { pattern: /^[A-Z]+$/, message: 'User initials must be uppercase letters only' },
              {
                validator: (_, value) => {
                  if (!value) return Promise.resolve();
                  
                  // Check for duplicate initials (excluding current record being edited)
                  const isDuplicate = users.some(user => 
                    user.userInitials?.toLowerCase() === value.toLowerCase() && 
                    user.userId !== (editingUser?.userId || 0)
                  );
                  
                  if (isDuplicate) {
                    return Promise.reject(new Error('User initials must be unique'));
                  }
                  return Promise.resolve();
                }
              }
            ]}
          >
            <Input placeholder="Enter user initials (e.g., JD)" />
          </Form.Item>

          <Form.Item
            label="Phone Number"
            name="phoneNumber"
            rules={[
              { max: 125, message: 'Phone number cannot exceed 125 characters' },
              { 
                pattern: /^[\+]?[\d\s\-\(\)\.]+$/, 
                message: 'Please enter a valid phone number' 
              }
            ]}
          >
            <Input placeholder="Enter phone number" />
          </Form.Item>


          <Form.Item
            name="active"
            valuePropName="checked"
          >
            <Checkbox>Active</Checkbox>
          </Form.Item>

          <Form.Item
            name="twoFactorEnabled"
            valuePropName="checked"
          >
            <Checkbox>Two-Factor Authentication Enabled</Checkbox>
          </Form.Item>
            </Form>
          </TabPane>

          <TabPane tab="User Claims" key="2">
            {renderUserClaimsTab()}
          </TabPane>

          <TabPane tab="User Roles" key="3">
            {renderUserRolesTab()}
          </TabPane>
        </Tabs>
      </Modal>
    </div>
  );
};

export default UserManagement;