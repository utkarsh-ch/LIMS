import React, { useState, useEffect } from 'react';

import {
  ExperimentOutlined,
  DeleteOutlined,
  UnorderedListOutlined,
  EyeOutlined,
  PlusOutlined,
  SearchOutlined,
  CalendarOutlined,
} from '@ant-design/icons';
import { Typography, Spin, Tag, Tooltip, Alert, Button, Input, Popconfirm, Space, DatePicker, Checkbox } from 'antd';
import { message } from 'antd';
import { useNavigate } from 'react-router-dom';
import dayjs from 'dayjs';

import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';
import { authService } from '../auth/authService';

import { ReagentPrepLogBatchSopService } from './reagentPrepLogBatchSopService';
import { ReagentPrepLogBatchSopRs } from './types';

const { Text } = Typography;

const ReagentPrepLogBatchSopManagement: React.FC = () => {
  const navigate = useNavigate();
  const [reagentPrepSops, setReagentPrepSops] = useState<ReagentPrepLogBatchSopRs[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredSops, setFilteredSops] = useState<ReagentPrepLogBatchSopRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Load reagent prep log batch SOPs
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        
        const sopsData = await ReagentPrepLogBatchSopService.fetchReagentPrepLogBatchSopRss();
        setReagentPrepSops(sopsData);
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
    if (!reagentPrepSops.length) return;

    let filtered = [...reagentPrepSops];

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
  }, [searchText, reagentPrepSops, showInactive]);

  // Handle saving a reagent prep SOP record
  const handleSaveSop = async (record: ReagentPrepLogBatchSopRs): Promise<void> => {
    try {
      const currentLab = authService.getCurrentLab();
      if (!currentLab) {
        throw new Error('No lab selected');
      }

      const isNew = record.reagentPrepLogBatchSopId < 0;
      
      // Prepare the record for saving
      const sopToSave: ReagentPrepLogBatchSopRs = {
        ...record,
        labId: currentLab.labId,
        $type: 'ReagentPrepLogBatchSopRs',
      };

      // Call the upsert API
      const updatedSops = await ReagentPrepLogBatchSopService.upsertReagentPrepLogBatchSopRss([sopToSave]);

      if (updatedSops && updatedSops.length > 0) {
        const updatedSop = updatedSops[0];
        
        // Update the local state
        setReagentPrepSops(prevSops => {
          if (isNew) {
            // Replace the temp record with the saved one
            return [...prevSops.filter(sop => sop.reagentPrepLogBatchSopId !== record.reagentPrepLogBatchSopId), updatedSop];
          } else {
            // Update existing record
            return prevSops.map(sop =>
              sop.reagentPrepLogBatchSopId === record.reagentPrepLogBatchSopId ? updatedSop : sop
            );
          }
        });

        // Update filtered list
        setFilteredSops(prevFiltered => {
          if (isNew) {
            return [
              ...prevFiltered.filter(sop => sop.reagentPrepLogBatchSopId !== record.reagentPrepLogBatchSopId),
              updatedSop,
            ];
          } else {
            return prevFiltered.map(sop =>
              sop.reagentPrepLogBatchSopId === record.reagentPrepLogBatchSopId ? updatedSop : sop
            );
          }
        });

        message.success(`Updated Reagent Prep SOP: ${record.name}`);
      }
    } catch (err: any) {
      message.error(err.message || 'Failed to save SOP');
      throw err;
    }
  };

  // Handle toggling active status (soft delete)
  const handleToggleActive = (record: ReagentPrepLogBatchSopRs) => {
    const updatedRecord = { ...record, active: !record.active };
    
    // Update the record with new active status
    handleSaveSop(updatedRecord).then(() => {
      const action = updatedRecord.active ? 'activated' : 'deactivated';
      message.success(`Reagent Prep SOP ${action}: ${record.name}`);
    }).catch(() => {
      // Error is already handled in handleSaveSop
    });
  };

  // Handle adding a new SOP
  const handleAddSop = () => {
    const currentLab = authService.getCurrentLab();
    if (!currentLab) {
      message.error('No lab selected');
      return;
    }

    // Create a new SOP with default values
    const newSop: ReagentPrepLogBatchSopRs = {
      reagentPrepLogBatchSopId: -Date.now(), // Temporary negative ID
      batchSopId: -Date.now(),
      name: 'New Reagent Prep SOP',
      sop: '',
      version: '1.0',
      sopGroup: 'Reagent Preparation',
      labId: currentLab.labId,
      labAssetTypeId: null,
      expiryDays: 30,
      effectiveOn: new Date(),
      active: true,
      $type: 'ReagentPrepLogBatchSopRs',
      significantDigits: 3,
      decimalFormatType: 'Standard',
      sopFields: [],
      sopProcedures: [],
    };

    // Add to the array
    setReagentPrepSops([newSop, ...reagentPrepSops]);
    setFilteredSops([newSop, ...filteredSops]);
  };

  // Handle navigation to the detail page
  const handleViewDetails = (record: ReagentPrepLogBatchSopRs) => {
    navigate(`/client/admin/reagent-prep-log-batch-sop/${record.reagentPrepLogBatchSopId}`);
  };

  // Table columns for the main reagent prep SOP list
  const columns: EditableColumn[] = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      editable: false, // Name is not editable according to the type definition
      inputType: 'text',
      render: (text: string) => <Text strong>{text}</Text>,
      sorter: (a: ReagentPrepLogBatchSopRs, b: ReagentPrepLogBatchSopRs) =>
        a.name.localeCompare(b.name),
    },
    {
      title: 'SOP',
      dataIndex: 'sop',
      key: 'sop',
      editable: true,
      inputType: 'text',
      render: (text: string) => (
        <Tag color="blue" icon={<ExperimentOutlined />}>
          {text || 'Not Set'}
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
      title: 'Lab Asset Type',
      dataIndex: 'labAssetTypeId',
      key: 'labAssetTypeId',
      editable: true,
      inputType: 'number',
      render: (value: number | null) => {
        if (value === null) {
          return <Tag color="default">Not Set</Tag>;
        }
        return <Tag color="purple">Asset Type #{value}</Tag>;
      },
      rules: [
        { type: 'number', min: 1, message: 'Please enter a valid asset type ID' },
      ],
    },
    {
      title: 'Expiry Days',
      dataIndex: 'expiryDays',
      key: 'expiryDays',
      editable: true,
      inputType: 'number',
      render: (value: number | null) => {
        if (value === null) {
          return <Tag color="default">Not Set</Tag>;
        }
        return (
          <Tooltip title={`Reagent expires after ${value} days`}>
            <Tag color="orange">{value} days</Tag>
          </Tooltip>
        );
      },
      rules: [
        { type: 'number', min: 1, message: 'Expiry days must be greater than 0' },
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
      title: 'Effective Date',
      dataIndex: 'effectiveOn',
      key: 'effectiveOn',
      editable: true,
      inputType: 'date',
      render: (value: Date | null) => {
        if (value === null) {
          return <Tag color="default">Not Set</Tag>;
        }
        return (
          <Tag color="cyan" icon={<CalendarOutlined />}>
            {dayjs(value).format('YYYY-MM-DD')}
          </Tag>
        );
      },
      rules: [
        { required: true, message: 'Please select an effective date' },
      ],
    },
    {
      title: 'Actions',
      key: 'actions',
      dataIndex: 'actions',
      width: 120,
      render: (_: any, record: ReagentPrepLogBatchSopRs) => {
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
        title="Reagent Prep Log Batch SOP Management"
        subtitle="Configure and manage standard operating procedures for reagent preparation"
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
        title="Reagent Prep Log Batch SOPs"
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
              Add Reagent Prep SOP
            </Button>
          </Space>
        }
      >
        <Spin spinning={loading}>
          <EditableTable
            columns={columns}
            dataSource={filteredSops}
            rowKey="reagentPrepLogBatchSopId"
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

export default ReagentPrepLogBatchSopManagement;