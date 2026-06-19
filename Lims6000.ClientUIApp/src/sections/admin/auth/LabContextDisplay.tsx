// src/features/auth/LabContextDisplay.tsx
import React, { useEffect, useState } from 'react';

import {
  InfoCircleOutlined,
  ExperimentOutlined,
  EnvironmentOutlined,
  UserOutlined,
  SafetyCertificateOutlined,
  KeyOutlined,
} from '@ant-design/icons';
import { Card, Descriptions, Typography, Tag, Space, Alert } from 'antd';

import { useAuth } from './AuthContext';
import authService from './authService';
import { UserLabAuthorizationRs } from './authTypes';

const { Title, Text } = Typography;

interface LabContextDisplayProps {
  style?: React.CSSProperties;
  showUserInfo?: boolean;
  compact?: boolean;
  expanded?: boolean; // New prop to show detailed auth info
}

/**
 * Component for displaying current user and lab context information
 */
const LabContextDisplay: React.FC<LabContextDisplayProps> = ({
  style,
  showUserInfo = true,
  compact = false,
  expanded = false,
}) => {
  const { user, currentLab, currentStateId, userLabs } = useAuth();
  const [labPermissions, setLabPermissions] = useState<UserLabAuthorizationRs | null>(null);

  // Fetch lab permissions when expanded and lab context changes
  useEffect(() => {
    if (expanded && currentLab) {
      const permissions = authService.getLabPermissions() as UserLabAuthorizationRs | null;
      setLabPermissions(permissions);
    }
  }, [expanded, currentLab]);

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
            <Text strong>{user.username}</Text>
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

  return (
    <Card
      title={
        <Space>
          <InfoCircleOutlined />
          <span>{expanded ? 'User & Context Details' : 'Current Context'}</span>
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
                <Text strong>{user.username}</Text>
                {user.email && <Text type="secondary">({user.email})</Text>}
              </Space>
            </Descriptions.Item>

            {expanded && (
              <>
                <Descriptions.Item label="User Claims" span={2}>
                  <Space wrap>
                    {user.userClaims && user.userClaims.length > 0 ? (
                      user.userClaims.map((claim, index) => (
                        <Tag key={index} color="blue">
                          {claim.type}: {claim.value}
                        </Tag>
                      ))
                    ) : (
                      <Text type="secondary">No user claims</Text>
                    )}
                  </Space>
                </Descriptions.Item>

                <Descriptions.Item label="Role Claims" span={2}>
                  <div>
                    {user.roles && user.roles.length > 0 ? (
                      user.roles.map(role => (
                        <div key={role.id} style={{ marginBottom: 12 }}>
                          <div style={{ marginBottom: 4 }}>
                            <Tag color="green" style={{ marginBottom: 4 }}>
                              <strong>{role.name}</strong>
                            </Tag>
                          </div>
                          <div style={{ paddingLeft: 16 }}>
                            {role.claims && role.claims.length > 0 ? (
                              <Space wrap size="small">
                                {role.claims.map((claim, index) => (
                                  <Tag key={index} color="purple" size="small">
                                    {claim.type}: {claim.value}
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
                      ))
                    ) : (
                      <Text type="secondary">No roles assigned</Text>
                    )}
                  </div>
                </Descriptions.Item>

                {/* Lab-specific roles */}
                {labPermissions && labPermissions.labRoles && labPermissions.labRoles.length > 0 && (
                  <Descriptions.Item label="Lab-Specific Roles" span={2}>
                    <div>
                      {labPermissions.labRoles.map(role => (
                        <div key={role.id} style={{ marginBottom: 12 }}>
                          <div style={{ marginBottom: 4 }}>
                            <Tag color="orange" style={{ marginBottom: 4 }}>
                              <SafetyCertificateOutlined style={{ marginRight: 4 }} />
                              <strong>{role.name}</strong>
                            </Tag>
                          </div>
                          <div style={{ paddingLeft: 16 }}>
                            {role.claims && role.claims.length > 0 ? (
                              <Space wrap size="small">
                                {role.claims.map((claim, index) => (
                                  <Tag key={index} color="volcano" size="small">
                                    {claim.type}: {claim.value}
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
                    </div>
                  </Descriptions.Item>
                )}

                {/* Lab-specific permissions */}
                {labPermissions && labPermissions.labPermissions && labPermissions.labPermissions.length > 0 && (
                  <Descriptions.Item label="Lab-Specific Permissions" span={2}>
                    <Space wrap>
                      {labPermissions.labPermissions.map((permission) => {
                        const isExpired = permission.expiresDate && new Date(permission.expiresDate) < new Date();
                        return (
                          <Tag 
                            key={permission.id} 
                            color={isExpired ? "red" : "cyan"}
                            icon={<KeyOutlined />}
                          >
                            {permission.permissionName}
                            {permission.expiresDate && (
                              <Text type="secondary" style={{ fontSize: '11px', marginLeft: 4 }}>
                                ({isExpired ? 'Expired' : `Until ${new Date(permission.expiresDate).toLocaleDateString()}`})
                              </Text>
                            )}
                          </Tag>
                        );
                      })}
                    </Space>
                  </Descriptions.Item>
                )}

                {/* Effective permissions summary */}
                {labPermissions && labPermissions.effectivePermissions && labPermissions.effectivePermissions.length > 0 && (
                  <Descriptions.Item label="Effective Permissions" span={2}>
                    <Space wrap>
                      {labPermissions.effectivePermissions.map((permission, index) => (
                        <Tag key={index} color="success">
                          {permission}
                        </Tag>
                      ))}
                    </Space>
                  </Descriptions.Item>
                )}
              </>
            )}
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
          <Descriptions.Item label="Available Labs">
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
    </Card>
  );
};

export default LabContextDisplay;
