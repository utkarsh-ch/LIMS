import React, { useState, useEffect } from 'react';

import { SearchOutlined, ExperimentOutlined, EditOutlined, PlusOutlined } from '@ant-design/icons';
import {
  Typography,
  Spin,
  Table,
  Tag,
  Button,
  Tooltip,
  message,
  Space,
  Input,
  Checkbox,
} from 'antd';

import CardSection from '../../shared/components/CardSection';
import PageHeader from '../../shared/components/PageHeader';
import { fetchSelectors } from '../../shared/sharedService';
import { AdminSelectors } from '../../shared/types/common';
import { useAuth } from '../auth/AuthContext';

import { fetchPanels, savePanels } from './basicTableService';
import PanelEditDrawer from './PanelEditDrawer';
import { PanelRs, ClientPricingRs } from './types';

import type { ColumnsType } from 'antd/es/table';

const { Text } = Typography;

const PanelManagement: React.FC = () => {
  const [panels, setPanels] = useState<PanelRs[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredPanels, setFilteredPanels] = useState<PanelRs[]>([]);
  const [editingPanel, setEditingPanel] = useState<PanelRs | null>(null);
  const [drawerVisible, setDrawerVisible] = useState<boolean>(false);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Get authentication context
  const { getEffectiveLabId } = useAuth();

  // Load panels and selectors
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        
        // Get effective lab ID
        const effectiveLabId = getEffectiveLabId();
        if (!effectiveLabId) {
          throw new Error('No lab context available');
        }
        
        // Fetch panels and selectors in parallel
        const [panelsData, selectorsData] = await Promise.all([fetchPanels(), fetchSelectors(effectiveLabId)]);

        setPanels(panelsData);
        setSelectors(selectorsData);

        // Apply initial filter if showInactive is false (which it is by default)
        if (!showInactive) {
          setFilteredPanels(panelsData.filter(panel => panel.active !== false));
        } else {
          setFilteredPanels(panelsData);
        }

        setError(null);
      } catch (err: any) {
        setError(err.message || 'Failed to load data');
        message.error('Failed to load panels');
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  // Filter panels based on search text, active tab and active status
  useEffect(() => {
    if (!panels.length) return;

    let filtered = [...panels];

    // First filter by active status if not showing inactive
    if (!showInactive) {
      filtered = filtered.filter(panel => panel.active !== false);
    }

    // Apply search filter if search text exists
    if (searchText) {
      filtered = filtered.filter(
        panel =>
          panel.name.toLowerCase().includes(searchText.toLowerCase()) ||
          panel.slug.toLowerCase().includes(searchText.toLowerCase()) ||
          (panel.ccCategoryName &&
            panel.ccCategoryName.toLowerCase().includes(searchText.toLowerCase()))
      );
    }


    setFilteredPanels(filtered);
  }, [searchText, panels, showInactive]);

  // Handle adding a new panel
  const handleAddPanel = () => {
    // Create a new panel with default values
    const newPanel: PanelRs = {
      panelId: -Date.now(), // Temporary negative ID
      name: 'New Panel',
      slug: '',
      subordinateToPanelGroup: false,
      panelGroupId: null,
      significantDigits: 2,
      decimalFormatType: null, // This is now allowed with updated interface
      panelType: 'Quantitative',
      qualitativeFirst: false,
      requiresMoistureContent: false,
      allowPartialAnalytes: false,
      plantSop: '',
      nonPlantSop: '',
      scaleFactor: 1.0,
      units: '',
      measuredUnits: '',
      limitUnits: '',
      defaultExtractionVolumeMl: null,
      defaultDilution: null,
      instrumentTypeId: null,
      ccTestPackageId: null,
      ccCategoryName: '',
      testCategoryId: null,
      sampleCount: 0,
      childPanels: [],
      price: null,
      minSampleSize: null,
      clientPricingRss: [],
      active: true, // Set active by default for new panels
    };

    // Add to the array
    setPanels([newPanel, ...panels]);
    setFilteredPanels([newPanel, ...filteredPanels]);

    // Open the edit drawer for the new panel
    setEditingPanel(newPanel);
    setDrawerVisible(true);
  };

  // Handle editing a panel
  const handleEditPanel = (panel: PanelRs) => {
    setEditingPanel(panel);
    setDrawerVisible(true);
  };

  // Handle saving a panel after editing
  const handleSavePanel = async (updatedPanel: PanelRs) => {
    try {
      // Ensure the panel has the correct labId
      const panelToSave = {
        ...updatedPanel,
        labId: 1001, // Use the lab ID from your API documentation
      };

      // Find the index of the panel being updated if it exists
      const existingPanelIndex = panels.findIndex(p => p.panelId === updatedPanel.panelId);

      // Create a copy of the panels array
      let panelsToSave = [...panels];

      if (existingPanelIndex >= 0) {
        // Update existing panel
        panelsToSave[existingPanelIndex] = panelToSave;
      } else {
        // Add new panel
        panelsToSave = [panelToSave, ...panelsToSave];
      }

      // Call the upsert endpoint with the full array of panels
      const savedPanels = await savePanels(panelsToSave);

      // Update state with the response from the server
      setPanels(savedPanels);
      setFilteredPanels(savedPanels); // Also update filtered panels

      setDrawerVisible(false);
      setEditingPanel(null);
      message.success(`Panel ${updatedPanel.name} saved successfully`);
    } catch (error: any) {
      console.error('Error saving panel:', error);
      message.error(error.message || 'Failed to save panel');
    }
  };

  // Table columns definition
  const columns: ColumnsType<PanelRs> = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      sorter: (a: PanelRs, b: PanelRs) => a.name.localeCompare(b.name),
      render: (text: string, record: PanelRs) => (
        <Space>
          <Text strong>{text}</Text>
          {record.active === false && <Tag color="red">Inactive</Tag>}
        </Space>
      ),
    },
    {
      title: 'Slug',
      dataIndex: 'slug',
      key: 'slug',
      width: 100,
      render: (text: string) => <Tag color="blue">{text}</Tag>,
    },
    {
      title: 'Type',
      dataIndex: 'panelType',
      key: 'panelType',
      width: 120,
      render: (text: string) => (
        <Tag color={text === 'Quantitative' ? 'green' : 'orange'}>{text}</Tag>
      ),
      filters: [
        { text: 'Quantitative', value: 'Quantitative' },
        { text: 'Qualitative', value: 'Qualitative' },
      ],
      onFilter: (value, record) => record.panelType === value,
    },
    {
      title: 'Panel Group',
      dataIndex: 'panelGroupId',
      key: 'panelGroupId',
      render: (id: number | null, record: PanelRs) => {
        if (!id || !selectors) return 'Not Assigned';
        const groupItem = selectors.panelGroupItems.find(item => item.id === id);
        return groupItem ? groupItem.label : 'Unknown Group';
      },
    },
    {
      title: 'Units',
      dataIndex: 'units',
      key: 'units',
      width: 100,
    },
    {
      title: 'Sample Count',
      dataIndex: 'sampleCount',
      key: 'sampleCount',
      width: 120,
      sorter: (a: PanelRs, b: PanelRs) => a.sampleCount - b.sampleCount,
      render: (count: number) => <Tag color={count > 0 ? 'volcano' : 'default'}>{count}</Tag>,
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 100,
      render: (_: any, record: PanelRs) => (
        <Space>
          <Tooltip title="Edit Panel">
            <Button type="text" icon={<EditOutlined />} onClick={() => handleEditPanel(record)} />
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Expandable row configuration to show more panel details
  const expandedRowRender = (record: PanelRs) => {
    return (
      <div style={{ padding: '0 20px' }}>
        <Tabs defaultActiveKey="basic">
          <TabPane tab="Basic Information" key="basic">
            <div className="panel-details">
              <Space size={[32, 16]} wrap>
                <div>
                  <Text type="secondary">Significant Digits:</Text> {record.significantDigits}
                </div>
                <div>
                  <Text type="secondary">Format Type:</Text>{' '}
                  {selectors?.decimalFormatTypes.find(t => t.label === record.decimalFormatType)
                    ?.label || record.decimalFormatType}
                </div>
                <div>
                  <Text type="secondary">Scale Factor:</Text> {record.scaleFactor}
                </div>
                <div>
                  <Text type="secondary">Requires Moisture:</Text>{' '}
                  {record.requiresMoistureContent ? 'Yes' : 'No'}
                </div>
                <div>
                  <Text type="secondary">Allow Partial Analytes:</Text>{' '}
                  {record.allowPartialAnalytes ? 'Yes' : 'No'}
                </div>
                <div>
                  <Text type="secondary">Qualitative First:</Text>{' '}
                  {record.qualitativeFirst ? 'Yes' : 'No'}
                </div>
              </Space>
            </div>
          </TabPane>
          <TabPane tab="SOPs" key="sops">
            <div className="panel-details">
              <Space size={[32, 16]} wrap>
                <div>
                  <Text type="secondary">Plant SOP:</Text> {record.plantSop}
                </div>
                <div>
                  <Text type="secondary">Non-Plant SOP:</Text> {record.nonPlantSop}
                </div>
              </Space>
            </div>
          </TabPane>
          <TabPane tab="Units & Measurements" key="units">
            <div className="panel-details">
              <Space size={[32, 16]} wrap>
                <div>
                  <Text type="secondary">Units:</Text> {record.units}
                </div>
                <div>
                  <Text type="secondary">Measured Units:</Text> {record.measuredUnits}
                </div>
                <div>
                  <Text type="secondary">Limit Units:</Text> {record.limitUnits}
                </div>
                <div>
                  <Text type="secondary">Default Extraction Volume:</Text>{' '}
                  {record.defaultExtractionVolumeMl} mL
                </div>
                <div>
                  <Text type="secondary">Default Dilution:</Text> {record.defaultDilution}x
                </div>
              </Space>
            </div>
          </TabPane>
          <TabPane tab="Child Panels" key="children">
            <div className="panel-details">
              {record.childPanels && record.childPanels.length > 0 ? (
                <Space size={[8, 8]} wrap>
                  {record.childPanels.map(slug => (
                    <Tag color="purple" key={slug}>
                      {slug}
                    </Tag>
                  ))}
                </Space>
              ) : (
                <Text type="secondary">No child panels associated</Text>
              )}
            </div>
          </TabPane>
        </Tabs>
      </div>
    );
  };

  return (
    <>
      <PageHeader
      title="Panel Management"
      subtitle="Manage analysis panels and their configurations"
    />

          <Space direction="vertical" style={{ width: '100%', marginBottom: 16 }}>
      <CardSection
        title="Panels"
        icon={<ExperimentOutlined />}
        extra={
          <Space>
            <Input
              placeholder="Search panels"
              value={searchText}
              onChange={e => setSearchText(e.target.value)}
              prefix={<SearchOutlined />}
              style={{ width: 250 }}
              allowClear
            />
            <Checkbox checked={showInactive} onChange={e => setShowInactive(e.target.checked)}>
              Show Inactive
            </Checkbox>
            <Button type="primary" icon={<PlusOutlined />} onClick={handleAddPanel}>
              Add Panel
            </Button>
          </Space>
        }
      >
        <Spin spinning={loading}>
          <Table
            columns={columns}
            dataSource={filteredPanels}
            rowKey="panelId"
            expandable={{
              expandedRowRender,
              expandRowByClick: true,
            }}
            size="middle"
            pagination={{ pageSize: 10 }}
            rowClassName={record => (record.active === false ? 'inactive-row' : '')}
          />
        </Spin>
      </CardSection>
    </Space>

    {/* Drawer for editing panels */}
    {selectors && (
      <PanelEditDrawer
        visible={drawerVisible}
        panel={editingPanel}
        selectors={selectors}
        onClose={() => setDrawerVisible(false)}
        onSave={handleSavePanel}
      />
    )}
    </>
  );
};

export default PanelManagement;
