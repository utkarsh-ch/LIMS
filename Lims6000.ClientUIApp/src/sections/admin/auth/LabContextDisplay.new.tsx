// Enhanced LabContextDisplay with Lab-Specific Roles and Permissions
import React from 'react';

import {
  InfoCircleOutlined,
  ExperimentOutlined,
  EnvironmentOutlined,
  UserOutlined,
  SafetyOutlined,
  KeyOutlined,
  GlobalOutlined,
  ShopOutlined,
} from '@ant-design/icons';
import { Card, Descriptions, Typography, Tag, Space, Alert, Divider, Collapse } from 'antd';

import { useAuth, usePermissions } from './AuthContext.new';

const { Title, Text } = Typography;
const { Panel } = Collapse;

interface LabContextDisplayProps {
  style?: React.CSSProperties;
  showUserInfo?: boolean;
  compact?: boolean;
  expanded?: boolean; // Show detailed auth info
}

/**
 * Enhanced component for displaying current user, lab context, and permissions
 */
const LabContextDisplay: React.FC<LabContextDisplayProps> = ({
  style,
  showUserInfo = true,
  compact = false,
  expanded = false,
}) => {
  const { user, currentLab, currentStateId, userLabs, permissionContext } = useAuth();
  const { getPermissions } = usePermissions();

  // Don't render if no context available
  if (!user || !currentLab) {
    return (
      <Alert
        message="No Context Available"
        description="User or laboratory context is not available"
        type="warning"
        showIcon
        style={style}
      />
    );
  }

  if (compact) {
    return (
      <Space style={style} size="middle">
        {showUserInfo && (
          <Space size="small">
            <UserOutlined />
            <Text strong>{user.userName}</Text>
          </Space>
        )}

        <Space size="small">
          <ExperimentOutlined />
          <Text strong>{currentLab.labName}</Text>
          <Tag color="blue">{currentLab.stateAbbreviation}</Tag>
        </Space>

        <Text type="secondary">
          ({userLabs.length} lab{userLabs.length !== 1 ? 's' : ''} available)
        </Text>
      </Space>
    );
  }

  // Render detailed view
  return (
    <Card
      title={
        <Space>
          <InfoCircleOutlined />
          <span>{expanded ? 'User, Context & Permissions Details' : 'Current Context'}</span>
        </Space>
      }
      size="small"
      style={style}
    >
      <Descriptions column={expanded ? 2 : 1} size="small">
        {showUserInfo && (
          <>
            <Descriptions.Item label="User">
              <Space>
                <Text strong>{user.userName}</Text>
                {user.email && <Text type="secondary">({user.email})</Text>}
              </Space>
            </Descriptions.Item>

            <Descriptions.Item label="Employee ID">
              <Text>{user.employeeId}</Text>
            </Descriptions.Item>
          </>
        )}

        <Descriptions.Item label="Laboratory">
          <Space>
            <ExperimentOutlined />
            <Text strong>{currentLab.labName}</Text>
            {currentLab.isDefaultLab && <Tag color="gold">Default</Tag>}
          </Space>
        </Descriptions.Item>

        <Descriptions.Item label="State">
          <Space>
            <EnvironmentOutlined />
            <Text>{currentLab.stateAbbreviation}</Text>
            <Text type="secondary">(ID: {currentStateId})</Text>
          </Space>
        </Descriptions.Item>

        <Descriptions.Item label="Lab Access">
          <Text>
            {userLabs.length} laborator{userLabs.length !== 1 ? 'ies' : 'y'} available
          </Text>
        </Descriptions.Item>

        {expanded && (
          <Descriptions.Item label="Available Labs" span={2}>
            <Space wrap>
              {userLabs.map(lab => (
                <Tag key={lab.labId} color={lab.labId === currentLab.labId ? "gold" : "default"}>
                  {lab.labName} ({lab.stateAbbreviation})
                  {lab.isDefaultLab && " - Default"}
                </Tag>
              ))}
            </Space>
          </Descriptions.Item>
        )}

        <Descriptions.Item label="Context IDs">
          <Text type="secondary">
            Lab ID: {currentLab.labId} | State ID: {currentStateId}
          </Text>
        </Descriptions.Item>
      </Descriptions>

      {expanded && permissionContext && (
        <>
          <Divider orientation="left">Authorization Details</Divider>
          
          <Collapse defaultActiveKey={['effective']} size="small">
            {/* Effective Permissions Summary */}
            <Panel 
              header={
                <Space>
                  <KeyOutlined />
                  <Text strong>Effective Permissions ({permissionContext.effectivePermissions.length})</Text>
                </Space>
              } 
              key="effective"
            >
              <Space wrap size="small">
                {permissionContext.effectivePermissions.map((permission, index) => (
                  <Tag key={index} color="green">
                    {permission}
                  </Tag>
                ))}
                {permissionContext.effectivePermissions.length === 0 && (
                  <Text type="secondary">No permissions assigned</Text>
                )}
              </Space>
            </Panel>

            {/* Global Roles */}
            <Panel 
              header={
                <Space>
                  <GlobalOutlined />
                  <Text>Global Roles ({permissionContext.globalRoles.length})</Text>
                </Space>
              } 
              key="global"
            >
              {permissionContext.globalRoles.map(role => (
                <div key={role.id} style={{ marginBottom: 16 }}>
                  <Space align="start" style={{ width: '100%' }}>
                    <Tag color="blue" style={{ marginBottom: 4 }}>
                      <strong>{role.name}</strong>
                    </Tag>
                  </Space>
                  <div style={{ paddingLeft: 16, marginTop: 8 }}>
                    {role.roleClaimRss.length > 0 ? (
                      <Space wrap size="small">
                        {role.roleClaimRss.map((claim, index) => (
                          <Tag key={index} color="cyan" size="small">
                            {claim.claimType}: {claim.claimValue}
                          </Tag>
                        ))}
                      </Space>
                    ) : (
                      <Text type="secondary" style={{ fontSize: '12px' }}>
                        No claims for this role
                      </Text>
                    )}
                  </div>
                </div>
              ))}
              {permissionContext.globalRoles.length === 0 && (
                <Text type="secondary">No global roles assigned</Text>
              )}
            </Panel>

            {/* Lab-Specific Roles */}
            <Panel 
              header={
                <Space>
                  <ShopOutlined />
                  <Text>Lab-Specific Roles ({permissionContext.labRoles.length})</Text>
                </Space>
              } 
              key="lab-roles"
            >
              {permissionContext.labRoles.map(role => (
                <div key={role.id} style={{ marginBottom: 16 }}>
                  <Space align="start" style={{ width: '100%' }}>
                    <Tag color="purple" style={{ marginBottom: 4 }}>
                      <strong>{role.name}</strong>
                    </Tag>
                    <Text type="secondary" style={{ fontSize: '12px' }}>
                      (Lab: {currentLab.labName})
                    </Text>
                  </Space>
                  <div style={{ paddingLeft: 16, marginTop: 8 }}>
                    {role.roleClaimRss.length > 0 ? (
                      <Space wrap size="small">
                        {role.roleClaimRss.map((claim, index) => (
                          <Tag key={index} color="magenta" size="small">
                            {claim.claimType}: {claim.claimValue}
                          </Tag>
                        ))}
                      </Space>
                    ) : (
                      <Text type="secondary" style={{ fontSize: '12px' }}>
                        No claims for this role
                      </Text>
                    )}
                  </div>
                </div>
              ))}
              {permissionContext.labRoles.length === 0 && (
                <Text type="secondary">No lab-specific roles assigned</Text>
              )}
            </Panel>

            {/* Direct Lab Permissions */}
            <Panel 
              header={
                <Space>
                  <SafetyOutlined />
                  <Text>Direct Lab Permissions ({permissionContext.labPermissions.length})</Text>
                </Space>
              } 
              key="lab-permissions"
            >
              {permissionContext.labPermissions.length > 0 ? (
                <Space direction="vertical" style={{ width: '100%' }}>
                  {permissionContext.labPermissions.map(permission => (
                    <div key={permission.id} style={{ marginBottom: 8 }}>
                      <Space>
                        <Tag color="orange">{permission.permissionName}</Tag>
                        {permission.grantedDate && (
                          <Text type="secondary" style={{ fontSize: '12px' }}>
                            Granted: {new Date(permission.grantedDate).toLocaleDateString()}
                          </Text>
                        )}
                        {permission.expiresDate && (
                          <Text type="warning" style={{ fontSize: '12px' }}>
                            Expires: {new Date(permission.expiresDate).toLocaleDateString()}
                          </Text>
                        )}
                      </Space>
                    </div>
                  ))}
                </Space>
              ) : (
                <Text type="secondary">No direct permissions assigned for this lab</Text>
              )}
            </Panel>

            {/* User Claims */}
            {user.userClaimRss && user.userClaimRss.length > 0 && (
              <Panel 
                header={
                  <Space>
                    <UserOutlined />
                    <Text>User Claims ({user.userClaimRss.length})</Text>
                  </Space>
                } 
                key="user-claims"
              >
                <Space wrap size="small">
                  {user.userClaimRss.map((claim, index) => (
                    <Tag key={index} color="geekblue">
                      {claim.claimType}: {claim.claimValue}
                    </Tag>
                  ))}
                </Space>
              </Panel>
            )}
          </Collapse>

          <div style={{ marginTop: 16 }}>
            <Text type="secondary" style={{ fontSize: '12px' }}>
              <InfoCircleOutlined /> Effective permissions combine global roles, lab-specific roles, and direct permissions
            </Text>
          </div>
        </>
      )}
    </Card>
  );
};

export default LabContextDisplay;