// src/sections/main/PlaceholderPage.tsx - Phase 3: Placeholder for new sections
import React from 'react';
import { Card, Alert } from 'antd';
import PageHeader from '../shared/components/PageHeader';

interface PlaceholderPageProps {
  title: string;
  subtitle?: string;
  description?: string;
}

const PlaceholderPage: React.FC<PlaceholderPageProps> = ({ 
  title, 
  subtitle = "This section is under development", 
  description = "This section will be implemented in future phases of the LIMS 6000 development."
}) => {
  return (
    <PageHeader title={title} subtitle={subtitle}>
      <Card>
        <Alert 
          message="Coming Soon" 
          description={description}
          type="info" 
          showIcon 
        />
      </Card>
    </PageHeader>
  );
};

export default PlaceholderPage;