import React, { useState, useEffect } from 'react';

import {
  InboxOutlined,
  CheckCircleOutlined,
  DatabaseOutlined,
  ReloadOutlined,
  InfoCircleOutlined,
} from '@ant-design/icons';
import { Tabs, Button, message, Space } from 'antd';

import PageHeader from '../shared/components/PageHeader';
import metrcReceivingService from './metrcReceivingService';

import PendingManifeststTab from './PendingManifeststTab';
import ActiveManifeststTab from './ActiveManifeststTab';
import ArchivedManifeststTab from './ArchivedManifeststTab';

const METRC_RECEIVING_TAB_KEY = 'metrcReceivingActiveTab';

const MetrcReceiving: React.FC = () => {
  const [activeTab, setActiveTab] = useState(() => {
    // Load saved tab from localStorage, default to 'pending'
    return localStorage.getItem(METRC_RECEIVING_TAB_KEY) || 'pending';
  });
  const [refreshing, setRefreshing] = useState(false);
  const [pendingRefreshTrigger, setPendingRefreshTrigger] = useState(0);
  const [activeRefreshTrigger, setActiveRefreshTrigger] = useState(0);

  // Save active tab to localStorage whenever it changes
  useEffect(() => {
    localStorage.setItem(METRC_RECEIVING_TAB_KEY, activeTab);
  }, [activeTab]);

  // Handle refresh of METRC manifests
  const handleRefresh = async () => {
    try {
      setRefreshing(true);
      const result = await metrcReceivingService.refreshMetrcManifests();
      
      if (result.success) {
        // Success - show message and refresh pending tab
        message.success(result.message);
        setPendingRefreshTrigger(prev => prev + 1);
      } else {
        // Error - show error message from API
        message.error(result.message);
      }
    } catch (error: any) {
      console.error('Error refreshing METRC manifests:', error);
      message.error(error.userMessage || 'Failed to refresh METRC manifests');
    } finally {
      setRefreshing(false);
    }
  };

  return (
    <div className="page-container">
      <PageHeader
        title="METRC Receiving"
        subtitle="Manage manifest imports from METRC"
        extra={
          <Space>
            <Button 
              type="primary" 
              icon={<ReloadOutlined />} 
              onClick={handleRefresh}
              loading={refreshing}
            >
              Refresh from METRC
            </Button>
          </Space>
        }
      />

      <Tabs activeKey={activeTab} onChange={setActiveTab}>
        <Tabs.TabPane
          tab={
            <span>
              <InboxOutlined /> Pending <InfoCircleOutlined />
            </span>
          }
          key="pending"
        >
          <PendingManifeststTab
            refreshTrigger={pendingRefreshTrigger}
            onManifestReceived={() => setActiveRefreshTrigger(prev => prev + 1)}
          />
        </Tabs.TabPane>

        <Tabs.TabPane
          tab={
            <span>
              <CheckCircleOutlined /> Active
            </span>
          }
          key="active"
        >
          <ActiveManifeststTab refreshTrigger={activeRefreshTrigger} />
        </Tabs.TabPane>

        <Tabs.TabPane
          tab={
            <span>
              <DatabaseOutlined /> Archive <InfoCircleOutlined />
            </span>
          }
          key="archive"
        >
          <ArchivedManifeststTab />
        </Tabs.TabPane>
      </Tabs>
    </div>
  );
};

export default MetrcReceiving;