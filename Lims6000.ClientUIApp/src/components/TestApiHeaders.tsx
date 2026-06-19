import React, { useState } from 'react';
import { Button, Card, Typography, Space, Tag, theme } from 'antd';
import { apiClient } from '../api/client';
import { authService } from '../sections/admin/auth/authService';

const { Title, Text } = Typography;

export const TestApiHeaders: React.FC = () => {
  const { token } = theme.useToken();
  const [requestHeaders, setRequestHeaders] = useState<any>(null);
  const [currentLabInfo, setCurrentLabInfo] = useState<any>(null);

  const testApiCall = async () => {
    try {
      // Get current lab info
      const currentLab = authService.getCurrentLab();
      setCurrentLabInfo(currentLab);

      // Make a test API call and capture the request config
      const response = await apiClient.get('/test-endpoint', {
        // Use a request interceptor to capture headers
        transformRequest: [(data, headers) => {
          setRequestHeaders(headers);
          return data;
        }]
      });
    } catch (error: any) {
      // Even if the endpoint doesn't exist, we can still see the headers
      if (error.config && error.config.headers) {
        setRequestHeaders(error.config.headers);
      }
    }
  };

  return (
    <Card title="API Headers Test" style={{ margin: 20 }}>
      <Space direction="vertical" style={{ width: '100%' }}>
        <Button type="primary" onClick={testApiCall}>
          Test API Headers
        </Button>

        {currentLabInfo && (
          <div>
            <Title level={5}>Current Lab Context:</Title>
            <Text>Lab ID: {currentLabInfo.labId}</Text><br />
            <Text>Lab Name: {currentLabInfo.labName}</Text><br />
            <Text>State ID: {currentLabInfo.stateId}</Text><br />
            <Text>State: {currentLabInfo.stateAbbreviation}</Text>
          </div>
        )}

        {requestHeaders && (
          <div>
            <Title level={5}>Request Headers:</Title>
            <div>
              <Tag color="blue">X-Lab-Id: {requestHeaders['X-Lab-Id'] || 'Not set'}</Tag>
              <Tag color="green">X-State-Id: {requestHeaders['X-State-Id'] || 'Not set'}</Tag>
            </div>
            <pre style={{ marginTop: 10, background: token.colorBgLayout, padding: 10, borderRadius: token.borderRadius }}>
              {JSON.stringify(requestHeaders, null, 2)}
            </pre>
          </div>
        )}
      </Space>
    </Card>
  );
};