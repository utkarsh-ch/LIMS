import React from 'react';
import { Card, Typography, Row, Col } from 'antd';

const { Title, Text } = Typography;

interface BenchsheetHeaderProps {
  vm: {
    batchId: number;
    labBatchId: string;
    sopName: string;
    version: string;
  };
}

/**
 * Header component for benchsheets showing batch info and SOP details
 * Following the Preliminary Plan architecture
 */
export const BenchsheetHeader: React.FC<BenchsheetHeaderProps> = ({ vm }) => {
  return (
    <Card className="benchsheet-header" style={{ marginBottom: '16px' }}>
      <Row gutter={[24, 16]} align="middle">
        <Col span={12}>
          <Title level={3} style={{ margin: 0, color: '#1890ff' }}>
            {vm.sopName}
          </Title>
          <Text type="secondary">Version {vm.version}</Text>
        </Col>
        
        <Col span={12} style={{ textAlign: 'right' }}>
          <div>
            <Text strong>Batch ID: </Text>
            <Text code>{vm.labBatchId}</Text>
          </div>
          <div style={{ marginTop: '4px' }}>
            <Text type="secondary">Internal ID: {vm.batchId}</Text>
          </div>
        </Col>
      </Row>
    </Card>
  );
};