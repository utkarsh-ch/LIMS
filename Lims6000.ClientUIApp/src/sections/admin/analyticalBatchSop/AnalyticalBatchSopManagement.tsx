import React, { useState, useEffect } from 'react';

import {
  ExperimentOutlined,
  DeleteOutlined,
  UnorderedListOutlined,
  EyeOutlined,
  PlusOutlined,
  SearchOutlined,
} from '@ant-design/icons';
import { Typography, Spin, Tag, Tooltip, Alert, Button, Input, Popconfirm, Space, Checkbox } from 'antd';
import { message } from 'antd';
import { useNavigate } from 'react-router-dom';

import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';

import analyticalBatchSopService from './analyticalBatchSopService';
import { AnalyticalBatchSopSelectionRs } from './types';

const { Text } = Typography;

const AnalyticalBatchSopManagement: React.FC = () => {
  const navigate = useNavigate();
  const [analyticalBatchSops, setAnalyticalBatchSops] = useState<AnalyticalBatchSopSelectionRs[]>(
    []
  );
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredSops, setFilteredSops] = useState<AnalyticalBatchSopSelectionRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Load analytical batch SOPs
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);

        const sopsData = await analyticalBatchSopService.fetchAnalyticalBatchSopSelections();
        setAnalyticalBatchSops(sopsData);
        setFilteredSops(sopsData);
        setError(null);
      } catch (err: any) {
        setError(err.message || 'Failed to load data');
        message.error('Failed to load data');
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  // Filter SOPs based on search text and active status
  useEffect(() => {
    if (!analyticalBatchSops.length) return;

    let filtered = [...analyticalBatchSops];

    // Filter by active status if not showing inactive
    if (!showInactive) {
      filtered = filtered.filter(sop => sop.active !== false);
    }

    // Filter by search text if provided
    if (searchText) {
      filtered = filtered.filter(
        sop =>
          sop.name.toLowerCase().includes(searchText.toLowerCase()) ||
          sop.sop.toLowerCase().includes(searchText.toLowerCase()) ||
          sop.version.toLowerCase().includes(searchText.toLowerCase()) ||
          sop.sopGroup.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    setFilteredSops(filtered);
  }, [searchText, analyticalBatchSops, showInactive]);

  // Handle saving a batch SOP record
  const handleSaveSop = (record: AnalyticalBatchSopSelectionRs) => {
    // Simulate async operation
    return new Promise<void>(resolve => {
      setTimeout(() => {
        message.success(`Updated Analytical SOP: ${record.name}`);

        // If it's a new record (negative ID), assign a proper ID
        const isNew = record.batchSopId < 0;
        const updatedRecord = isNew
          ? { ...record, batchSopId: Math.floor(Math.random() * 1000) + 100 }
          : record;

        // Update the local state
        setAnalyticalBatchSops(prevSops => {
          if (isNew) {
            // Replace the temp record with the "saved" one
            return [...prevSops.filter(sop => sop.batchSopId !== record.batchSopId), updatedRecord];
          } else {
            // Update existing record
            return prevSops.map(sop =>
              sop.batchSopId === record.batchSopId ? updatedRecord : sop
            );
          }
        });

        // Update filtered list
        setFilteredSops(prevFiltered => {
          if (isNew) {
            return [
              ...prevFiltered.filter(sop => sop.batchSopId !== record.batchSopId),
              updatedRecord,
            ];
          } else {
            return prevFiltered.map(sop =>
              sop.batchSopId === record.batchSopId ? updatedRecord : sop
            );
          }
        });

        resolve();
      }, 500); // Simulate network delay
    });
  };

  // Handle toggling active status (soft delete)
  const handleToggleActive = (record: AnalyticalBatchSopSelectionRs) => {
    const updatedRecord = { ...record, active: !record.active };
    
    // Update the record with new active status
    handleSaveSop(updatedRecord).then(() => {
      const action = updatedRecord.active ? 'activated' : 'deactivated';
      message.success(`Analytical SOP ${action}: ${record.name}`);
    });
  };

  // Handle adding a new SOP
  const handleAddSop = () => {
    // Create a new SOP with default values
    const newSop: AnalyticalBatchSopSelectionRs = {
      batchSopId: -Date.now(), // Temporary negative ID
      name: 'New Analytical SOP',
      sop: '',
      version: '1.0',
      sopGroup: 'Default',
      labId: 1001, // Default lab ID
      batchCount: 0,
      active: true,
      $type: 'AnalyticalBatchSopSelectionRs',
    };

    // Add to the array
    setAnalyticalBatchSops([newSop, ...analyticalBatchSops]);
    setFilteredSops([newSop, ...filteredSops]);
  };

  // Handle navigation to the detail page
  const handleViewDetails = (record: AnalyticalBatchSopSelectionRs) => {
    navigate(`/client/admin/analytical-batch-sop/${record.batchSopId}`);
  };

  // Table columns for the main analytical batch SOP list
  const columns: EditableColumn[] = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      editable: true,
      inputType: 'text',
      render: (text: string) => <Text strong>{text}</Text>,
      sorter: (a: AnalyticalBatchSopSelectionRs, b: AnalyticalBatchSopSelectionRs) =>
        a.name.localeCompare(b.name),
      rules: [
        { required: true, message: 'Please enter the Analytical SOP name' },
        { max: 150, message: 'Name cannot exceed 150 characters' },
      ],
    },
    {
      title: 'SOP',
      dataIndex: 'sop',
      key: 'sop',
      editable: true,
      inputType: 'text',
      render: (text: string) => (
        <Tag color="blue" icon={<ExperimentOutlined />}>
          {text}
        </Tag>
      ),
      rules: [
        { required: true, message: 'Please enter the SOP identifier' },
        { max: 50, message: 'SOP cannot exceed 50 characters' },
      ],
    },
    {
      title: 'Version',
      dataIndex: 'version',
      key: 'version',
      editable: true,
      inputType: 'text',
      render: (text: string) => <Tag color="green">{text}</Tag>,
      rules: [
        { required: true, message: 'Please enter the version' },
        { max: 10, message: 'Version cannot exceed 10 characters' },
      ],
    },
    {
      title: 'SOP Group',
      dataIndex: 'sopGroup',
      key: 'sopGroup',
      editable: true,
      inputType: 'text',
      rules: [
        { required: true, message: 'Please enter the SOP group' },
        { max: 50, message: 'SOP Group cannot exceed 50 characters' },
      ],
    },
    {
      title: 'Status',
      dataIndex: 'active',
      key: 'active',
      editable: true,
      inputType: 'select',
      options: [
        { value: 'true', label: 'Active' },
        { value: 'false', label: 'Inactive' },
      ],
      render: (active: boolean) =>
        active !== false ? (
          <Text type="success">Active</Text>
        ) : (
          <Text type="secondary">Inactive</Text>
        ),
    },
    {
      title: 'Batch Count',
      key: 'batchCount',
      dataIndex: 'batchCount',
      editable: false,
      render: (count: number) => {
        return (
          <Tooltip title={`${count} batch(es) using this SOP`}>
            <Tag color="volcano">{count}</Tag>
          </Tooltip>
        );
      },
    },
    {
      title: 'Actions',
      key: 'actions',
      dataIndex: 'actions',
      width: 120,
      render: (_: any, record: AnalyticalBatchSopSelectionRs) => {
        return (
          <Space>
            <Tooltip title="View Details">
              <Button
                type="text"
                icon={<EyeOutlined />}
                size="small"
                onClick={e => {
                  e.stopPropagation();
                  handleViewDetails(record);
                }}
              />
            </Tooltip>

            <Tooltip title={record.active ? "Deactivate" : "Activate"}>
              <Button
                type="text"
                icon={record.active ? <DeleteOutlined /> : <PlusOutlined />}
                size="small"
                danger={record.active}
                onClick={e => {
                  e.stopPropagation();
                  handleToggleActive(record);
                }}
              />
            </Tooltip>
          </Space>
        );
      },
    },
  ];

  return (
    <>
      <PageHeader
        title="Analytical Batch SOP Management"
        subtitle="Configure and manage standard operating procedures for analytical batch processing"
      />

      {error && (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        style={{ marginBottom: 16 }}
      />
    )}

    <CardSection
      icon={<UnorderedListOutlined />}
      title="Analytical Batch SOPs"
      extra={
        <Space>
          <Input
            placeholder="Search SOPs"
            prefix={<SearchOutlined />}
            value={searchText}
            onChange={e => setSearchText(e.target.value)}
            style={{ width: 250 }}
            allowClear
          />
          <Checkbox
            checked={showInactive}
            onChange={e => setShowInactive(e.target.checked)}
          >
            Show Inactive
          </Checkbox>
          <Button type="primary" icon={<PlusOutlined />} onClick={handleAddSop}>
            Add Analytical Batch SOP
          </Button>
        </Space>
      }
    >
      <Spin spinning={loading}>
        <EditableTable
          columns={columns}
          dataSource={filteredSops}
          rowKey="batchSopId"
          onSave={handleSaveSop}
          editable={true}
          size="small"
          onRow={record => ({
            onClick: () => handleViewDetails(record),
            style: { cursor: 'pointer' },
          })}
        />
      </Spin>
    </CardSection>
    </>
  );
};

export default AnalyticalBatchSopManagement;
