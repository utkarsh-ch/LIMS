// src/sections/main/MainDashboard.tsx - Phase 3: Main Dashboard for new navigation
import React from 'react';
import { Card, Row, Col } from 'antd';
import PageHeader from '../shared/components/PageHeader';

const MainDashboard: React.FC = () => {
  return (
    <PageHeader title="LIMS 6000" subtitle="Laboratory Information Management System">
      <Row gutter={[16, 16]}>
        <Col span={24}>
          <Card>
            <h2>Welcome to LIMS 6000</h2>
            <p>Navigate using the menu on the left to access different sections of the system.</p>
            <ul>
              <li><strong>Receiving:</strong> Import and manage manifests from Metrc or file uploads</li>
              <li><strong>Reporting:</strong> Generate laboratory reports and analytics</li>
              <li><strong>Prep - Pending:</strong> View samples pending preparation</li>
              <li><strong>Analysis-Pending:</strong> View samples pending analysis</li>
              <li><strong>Primary Review-Pending:</strong> Review completed analyses</li>
              <li><strong>Admin:</strong> System configuration and management</li>
            </ul>
          </Card>
        </Col>
      </Row>
    </PageHeader>
  );
};

export default MainDashboard;