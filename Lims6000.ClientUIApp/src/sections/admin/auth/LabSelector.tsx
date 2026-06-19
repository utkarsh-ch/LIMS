// src/features/auth/LabSelector.tsx
import React from 'react';

import { ExperimentOutlined, ReloadOutlined, CheckCircleOutlined } from '@ant-design/icons';
import { Select, Button, Space, Tag, Tooltip, message, theme } from 'antd';

import { useNavigationProtection } from '../../../contexts/NavigationProtectionContext';

import { useAuth } from './AuthContext';

const { Option } = Select;

interface LabSelectorProps {
  style?: React.CSSProperties;
  showRefreshButton?: boolean;
  size?: 'small' | 'middle' | 'large';
}

/**
 * Component for selecting and switching between available laboratories
 * Now includes protection for unsaved changes
 */
const LabSelector: React.FC<LabSelectorProps> = ({
  style,
  showRefreshButton = true,
  size = 'middle',
}) => {
  const { token } = theme.useToken();
  const { currentLab, userLabs, refreshUserLabs, isLoading } = useAuth();
  const { protectedSwitchLab } = useNavigationProtection();

  // Handle lab change with protection - this is the key change!
  const handleLabChange = (labId: number) => {
    protectedSwitchLab(labId);
  };

  // Handle refresh labs
  const handleRefreshLabs = async () => {
    try {
      await refreshUserLabs();
      message.success('Laboratory list refreshed');
    } catch (error) {
      message.error('Failed to refresh laboratory list');
    }
  };

  // Don't render if no labs available
  if (!userLabs || userLabs.length === 0) {
    return null;
  }

  return (
    <Space style={style} size={8} align="center">
      <Select
        value={currentLab?.labId}
        onChange={handleLabChange}
        style={{
          minWidth: 280,
          height: 40,
        }}
        size={size}
        loading={isLoading}
        placeholder="Select Laboratory"
        suffixIcon={<ExperimentOutlined style={{ color: token.colorTextSecondary }} />}
      >
        {userLabs.map(lab => (
          <Option key={lab.labId} value={lab.labId}>
            <Space size={8} align="center">
              <span style={{ fontWeight: 500 }}>{lab.labName}</span>
              <Tag color="blue" style={{ margin: 0 }}>{lab.stateAbbreviation}</Tag>
              {lab.isDefaultLab && (
                <Tooltip title="Default Laboratory">
                  <CheckCircleOutlined style={{ color: '#52c41a' }} />
                </Tooltip>
              )}
            </Space>
          </Option>
        ))}
      </Select>

      {showRefreshButton && (
        <Tooltip title="Refresh laboratory list">
          <Button
            icon={<ReloadOutlined />}
            size={size}
            onClick={handleRefreshLabs}
            loading={isLoading}
            type="text"
            style={{
              height: size === 'small' ? 24 : 32,
              width: size === 'small' ? 24 : 32,
              padding: 0,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
            }}
          />
        </Tooltip>
      )}
    </Space>
  );
};

export default LabSelector;
