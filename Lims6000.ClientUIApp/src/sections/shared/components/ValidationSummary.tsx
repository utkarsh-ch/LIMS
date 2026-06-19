import React, { useState } from 'react';

import {
  ExclamationCircleOutlined,
  WarningOutlined,
  CloseOutlined,
  DownOutlined,
  RightOutlined,
} from '@ant-design/icons';
import { Alert, List, Typography, Button, Collapse, Space, Tag, Empty } from 'antd';

import { useValidation, ValidationError } from '../contexts/ValidationContext';

const { Text } = Typography;
const { Panel } = Collapse;

interface ValidationSummaryProps {
  onNavigateToError?: (error: ValidationError) => void;
  onClose?: () => void;
  floating?: boolean;
  defaultExpanded?: boolean;
}

const ValidationSummary: React.FC<ValidationSummaryProps> = ({
  onNavigateToError,
  onClose,
  floating = false,
  defaultExpanded = true,
}) => {
  const { validationState, clearAllErrors } = useValidation();
  const [collapsed, setCollapsed] = useState(!defaultExpanded);

  if (validationState.errors.length === 0) {
    return null;
  }

  const errorsByTab: Record<string, ValidationError[]> = {};
  const generalErrors: ValidationError[] = [];

  validationState.errors.forEach(error => {
    if (error.tab) {
      if (!errorsByTab[error.tab]) {
        errorsByTab[error.tab] = [];
      }
      errorsByTab[error.tab].push(error);
    } else {
      generalErrors.push(error);
    }
  });

  const errorCount = validationState.errors.length;
  const warningCount = validationState.errors.filter(e => e.severity === 'warning').length;
  const criticalCount = errorCount - warningCount;

  const renderError = (error: ValidationError) => {
    const icon = error.severity === 'warning' ? 
      <WarningOutlined style={{ color: '#faad14' }} /> : 
      <ExclamationCircleOutlined style={{ color: '#ff4d4f' }} />;

    const location = error.rowKey !== undefined ? 
      <Tag color="blue">Row: {error.rowIndex !== undefined ? error.rowIndex + 1 : error.rowKey}</Tag> : 
      null;

    return (
      <List.Item
        style={{ cursor: onNavigateToError ? 'pointer' : 'default' }}
        onClick={() => onNavigateToError?.(error)}
      >
        <Space>
          {icon}
          <div>
            <Text strong>{error.field}:</Text> {error.message}
            {location && <span style={{ marginLeft: 8 }}>{location}</span>}
          </div>
        </Space>
      </List.Item>
    );
  };

  const content = (
    <div style={{ maxHeight: 400, overflowY: 'auto' }}>
      {generalErrors.length > 0 && (
        <div style={{ marginBottom: 16 }}>
          <Text type="secondary" strong>General Errors</Text>
          <List
            size="small"
            dataSource={generalErrors}
            renderItem={renderError}
          />
        </div>
      )}

      {Object.entries(errorsByTab).map(([tab, errors]) => (
        <div key={tab} style={{ marginBottom: 16 }}>
          <Text type="secondary" strong>{tab} Tab</Text>
          <List
            size="small"
            dataSource={errors}
            renderItem={renderError}
          />
        </div>
      ))}
    </div>
  );

  const summary = (
    <Space>
      {criticalCount > 0 && (
        <span>
          <ExclamationCircleOutlined style={{ color: '#ff4d4f', marginRight: 4 }} />
          {criticalCount} Error{criticalCount !== 1 ? 's' : ''}
        </span>
      )}
      {warningCount > 0 && (
        <span>
          <WarningOutlined style={{ color: '#faad14', marginRight: 4 }} />
          {warningCount} Warning{warningCount !== 1 ? 's' : ''}
        </span>
      )}
    </Space>
  );

  if (floating) {
    return (
      <div
        style={{
          position: 'fixed',
          bottom: 20,
          right: 20,
          zIndex: 1000,
          maxWidth: 500,
          boxShadow: '0 4px 12px rgba(0,0,0,0.15)',
          borderRadius: 8,
          background: '#fff',
        }}
      >
        <div
          style={{
            padding: '12px 16px',
            borderBottom: '1px solid #f0f0f0',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            cursor: 'pointer',
            background: collapsed ? '#fff' : '#fafafa',
            borderRadius: collapsed ? 8 : '8px 8px 0 0',
          }}
          onClick={() => setCollapsed(!collapsed)}
        >
          <Space>
            {collapsed ? <RightOutlined /> : <DownOutlined />}
            <Text strong>Validation Issues</Text>
            {summary}
          </Space>
          <Space>
            {!collapsed && (
              <Button
                type="text"
                size="small"
                onClick={(e) => {
                  e.stopPropagation();
                  clearAllErrors();
                }}
              >
                Clear All
              </Button>
            )}
            {onClose && (
              <Button
                type="text"
                icon={<CloseOutlined />}
                size="small"
                onClick={(e) => {
                  e.stopPropagation();
                  onClose();
                }}
              />
            )}
          </Space>
        </div>
        {!collapsed && (
          <div style={{ padding: 16 }}>
            {content}
          </div>
        )}
      </div>
    );
  }

  return (
    <Alert
      message="Validation Issues"
      description={
        <Collapse defaultActiveKey={defaultExpanded ? ['1'] : []}>
          <Panel header={summary} key="1">
            {content}
          </Panel>
        </Collapse>
      }
      type="error"
      showIcon
      icon={<ExclamationCircleOutlined />}
      closable={onClose !== undefined}
      onClose={onClose}
      style={{ marginBottom: 16 }}
      action={
        <Button size="small" onClick={clearAllErrors}>
          Clear All
        </Button>
      }
    />
  );
};

export default ValidationSummary;