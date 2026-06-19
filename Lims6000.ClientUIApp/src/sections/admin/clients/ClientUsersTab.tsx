import React, { useState } from 'react';
import {
  Button,
  Table,
  Tag,
  Space,
  Modal,
  Form,
  Input,
  Select,
  Switch,
  message,
  Typography,
  Alert,
  Tooltip,
  Popconfirm,
} from 'antd';
import {
  PlusOutlined,
  EditOutlined,
  DeleteOutlined,
  KeyOutlined,
} from '@ant-design/icons';

import { DropDownItem } from '../../shared/types/common';
import { ClientUser } from './types';
import { resetClientUserPassword } from './clientService';

const { Text } = Typography;

interface ClientUsersTabProps {
  users: ClientUser[];
  clientId?: number;
  clientRoles: DropDownItem[];
  onUsersChange: (users: ClientUser[]) => void;
}

interface UserEditModalProps {
  visible: boolean;
  user?: ClientUser | null;
  clientRoles: DropDownItem[];
  onOk: (user: ClientUser) => void;
  onCancel: () => void;
  clientId?: number;
}

const UserEditModal: React.FC<UserEditModalProps> = ({
  visible,
  user,
  clientRoles,
  onOk,
  onCancel,
  clientId,
}) => {
  const [form] = Form.useForm();
  const isNew = !user || user.clientUserId < 0;

  React.useEffect(() => {
    if (visible) {
      if (user) {
        form.setFieldsValue({
          email: user.email,
          firstName: user.firstName,
          lastName: user.lastName,
          roleIds: user.roleIds || [],
          isActive: user.isActive !== false,
        });
      } else {
        form.resetFields();
        form.setFieldsValue({
          isActive: true,
          roleIds: [],
        });
      }
    }
  }, [visible, user, form]);

  const handleOk = async () => {
    try {
      const values = await form.validateFields();
      const updatedUser: ClientUser = {
        clientUserId: user?.clientUserId || -1,  // Use -1 for new users
        clientId: clientId || 0,
        emailConfirmed: user?.emailConfirmed || false,
        lastLoginDate: user?.lastLoginDate,
        ...values,
      };
      onOk(updatedUser);
      form.resetFields();
    } catch (error) {
      console.error('Validation failed:', error);
    }
  };

  return (
    <Modal
      title={isNew ? 'Add New User' : 'Edit User'}
      open={visible}
      onOk={handleOk}
      onCancel={() => {
        form.resetFields();
        onCancel();
      }}
      width={600}
    >
      <Form
        form={form}
        layout="vertical"
        initialValues={{
          isActive: true,
        }}
      >
        <Form.Item
          name="email"
          label="Email"
          rules={[
            { required: true, message: 'Please enter email' },
            { type: 'email', message: 'Please enter a valid email' },
            { max: 256, message: 'Email cannot exceed 256 characters' },
          ]}
        >
          <Input placeholder="user@example.com" />
        </Form.Item>

        <Form.Item
          name="firstName"
          label="First Name"
          rules={[
            { required: true, message: 'Please enter first name' },
            { max: 100, message: 'First name cannot exceed 100 characters' },
          ]}
        >
          <Input placeholder="John" />
        </Form.Item>

        <Form.Item
          name="lastName"
          label="Last Name"
          rules={[
            { required: true, message: 'Please enter last name' },
            { max: 100, message: 'Last name cannot exceed 100 characters' },
          ]}
        >
          <Input placeholder="Doe" />
        </Form.Item>

        <Form.Item
          name="roleIds"
          label="Roles"
          rules={[
            {
              validator: (_, value) => {
                if (!value || value.length === 0) {
                  return Promise.reject('Please select at least one role');
                }
                return Promise.resolve();
              },
            },
          ]}
        >
          <Select
            mode="multiple"
            placeholder="Select roles"
            options={clientRoles.map(role => ({
              value: role.id,
              label: role.label,
            }))}
          />
        </Form.Item>

        <Form.Item
          name="isActive"
          label="Active"
          valuePropName="checked"
        >
          <Switch />
        </Form.Item>
      </Form>

      {isNew && (
        <Alert
          message="Default Password"
          description="New user will be created with the default password: Password123"
          type="info"
          showIcon
          style={{ marginTop: 16 }}
        />
      )}
    </Modal>
  );
};

const ClientUsersTab: React.FC<ClientUsersTabProps> = ({
  users,
  clientId,
  clientRoles,
  onUsersChange,
}) => {
  const [editModalVisible, setEditModalVisible] = useState(false);
  const [editingUser, setEditingUser] = useState<ClientUser | null>(null);

  // Log what we receive for debugging
  console.log('ClientUsersTab received clientRoles:', clientRoles);
  console.log('ClientUsersTab users:', users);

  const handleAddUser = () => {
    setEditingUser(null);
    setEditModalVisible(true);
  };

  const handleEditUser = (user: ClientUser) => {
    setEditingUser(user);
    setEditModalVisible(true);
  };

  const handleDeleteUser = (user: ClientUser) => {
    if (user.clientUserId < 0) {
      // Remove new users completely
      onUsersChange(users.filter(u => u.clientUserId !== user.clientUserId));
      message.success('User removed');
    } else {
      // Deactivate existing users
      const updatedUsers = users.map(u =>
        u.clientUserId === user.clientUserId ? { ...u, isActive: false } : u
      );
      onUsersChange(updatedUsers);
      message.success('User deactivated');
    }
  };

  const handleSaveUser = (user: ClientUser) => {
    // Check for duplicate emails
    const duplicateEmail = users.find(
      u => u.email.toLowerCase() === user.email.toLowerCase() && 
           u.clientUserId !== user.clientUserId
    );
    
    if (duplicateEmail) {
      message.error('Email address already exists for another user');
      return;
    }

    // Ensure roleIds is an array
    if (!user.roleIds) {
      user.roleIds = [];
    }

    const userIndex = users.findIndex(u => u.clientUserId === user.clientUserId);
    const updatedUsers = [...users];
    
    if (userIndex > -1) {
      updatedUsers[userIndex] = user;
    } else {
      updatedUsers.push(user);
    }

    onUsersChange(updatedUsers);
    setEditModalVisible(false);
    message.success(userIndex > -1 ? 'User updated' : 'User added');
  };

  const handleResetPassword = async (user: ClientUser) => {
    if (user.clientUserId < 0) {
      message.info('Default password will be set when the client is saved');
      return;
    }

    Modal.confirm({
      title: 'Reset Password',
      content: (
        <div>
          <p>Are you sure you want to reset the password for <strong>{user.email}</strong>?</p>
          <p>The password will be reset to the default password: <strong>Password123</strong></p>
        </div>
      ),
      onOk: async () => {
        try {
          await resetClientUserPassword(user.clientUserId);
          message.success('Password reset to default password (Password123)');
        } catch (error) {
          message.error('Failed to reset password');
          console.error('Error resetting password:', error);
        }
      },
    });
  };

  // Define table columns
  const columns = [
    {
      title: 'Email',
      dataIndex: 'email',
      key: 'email',
      width: 250,
      render: (email: string) => email || <Text type="secondary">Not set</Text>,
    },
    {
      title: 'First Name',
      dataIndex: 'firstName',
      key: 'firstName',
      width: 150,
    },
    {
      title: 'Last Name',
      dataIndex: 'lastName',
      key: 'lastName',
      width: 150,
    },
    {
      title: 'Roles',
      dataIndex: 'roleIds',
      key: 'roleIds',
      width: 200,
      render: (roleIds: number[]) => {
        if (!roleIds || roleIds.length === 0) {
          return <Text type="secondary">No roles assigned</Text>;
        }
        return (
          <Space size="small" wrap>
            {roleIds.map(roleId => {
              const role = clientRoles.find(r => r.id === roleId);
              return role ? (
                <Tag key={roleId} color="blue">
                  {role.label}
                </Tag>
              ) : null;
            })}
          </Space>
        );
      },
    },
    {
      title: 'Status',
      dataIndex: 'isActive',
      key: 'isActive',
      width: 100,
      render: (isActive: boolean) => (
        <Tag color={isActive ? 'green' : 'red'}>
          {isActive ? 'Active' : 'Inactive'}
        </Tag>
      ),
    },
    {
      title: 'Email Confirmed',
      dataIndex: 'emailConfirmed',
      key: 'emailConfirmed',
      width: 130,
      render: (confirmed: boolean) => (
        <Tag color={confirmed ? 'green' : 'orange'}>
          {confirmed ? 'Confirmed' : 'Pending'}
        </Tag>
      ),
    },
    {
      title: 'Last Login',
      dataIndex: 'lastLoginDate',
      key: 'lastLoginDate',
      width: 120,
      render: (date?: string) => (
        <Text type={date ? undefined : 'secondary'}>
          {date ? new Date(date).toLocaleDateString() : 'Never'}
        </Text>
      ),
    },
    {
      title: 'Actions',
      key: 'actions',
      fixed: 'right',
      width: 150,
      render: (_: any, record: ClientUser) => (
        <Space size="small">
          <Tooltip title="Edit">
            <Button
              type="text"
              icon={<EditOutlined />}
              size="small"
              onClick={() => handleEditUser(record)}
            />
          </Tooltip>
          {record.clientUserId > 0 && (
            <Tooltip title="Reset Password">
              <Button
                type="text"
                icon={<KeyOutlined />}
                size="small"
                onClick={() => handleResetPassword(record)}
              />
            </Tooltip>
          )}
          <Tooltip title={record.clientUserId < 0 ? "Delete" : "Deactivate"}>
            <Popconfirm
              title={record.clientUserId < 0 ? 
                "Are you sure you want to delete this user?" : 
                "Are you sure you want to deactivate this user?"}
              onConfirm={() => handleDeleteUser(record)}
              okText="Yes"
              cancelText="No"
            >
              <Button
                type="text"
                danger
                icon={<DeleteOutlined />}
                size="small"
              />
            </Popconfirm>
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Check for new users
  const hasNewUsers = users.some(u => u.clientUserId < 0);

  return (
    <>
      {/* Show info about default password for new users */}
      {hasNewUsers && (
        <Alert
          message="New User Information"
          description={
            <Space direction="vertical">
              <Text>New users will be created with the default password: <strong>Password123</strong></Text>
              <Text type="warning">
                Please inform new users to change their password after first login.
              </Text>
            </Space>
          }
          type="info"
          showIcon
          style={{ marginBottom: 16 }}
        />
      )}

      {/* Note about roles */}
      {clientRoles.length === 0 && (
        <Alert
          message="Role Configuration"
          description="No client roles are configured. Please contact the system administrator to set up client roles."
          type="warning"
          showIcon
          style={{ marginBottom: 16 }}
        />
      )}

      <Button
        type="primary"
        icon={<PlusOutlined />}
        onClick={handleAddUser}
        style={{ marginBottom: 16 }}
      >
        Add User
      </Button>

      <Table
        columns={columns}
        dataSource={users}
        rowKey="clientUserId"
        pagination={false}
        size="small"
        scroll={{ x: 1200 }}
      />

      <UserEditModal
        visible={editModalVisible}
        user={editingUser}
        clientRoles={clientRoles}
        clientId={clientId}
        onOk={handleSaveUser}
        onCancel={() => {
          setEditModalVisible(false);
          setEditingUser(null);
        }}
      />
    </>
  );
};

export default ClientUsersTab;