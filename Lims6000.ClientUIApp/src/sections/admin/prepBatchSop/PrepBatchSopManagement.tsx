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
import ValidatedEditableTable from '../../shared/components/ValidatedEditableTable';
import { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';
import ValidationSummary from '../../shared/components/ValidationSummary';
import { ValidationProvider, useValidation } from '../../shared/contexts/ValidationContext';

import prepBatchSopService from './prepBatchSopService';
import { PrepBatchSopSelectionRs } from './types';

const { Text } = Typography;

const PrepBatchSopManagementContent: React.FC = () => {
  const { addErrors, clearAllErrors } = useValidation();
  const navigate = useNavigate();
  const [prepBatchSops, setPrepBatchSops] = useState<PrepBatchSopSelectionRs[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredSops, setFilteredSops] = useState<PrepBatchSopSelectionRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);

  // Load prep batch SOPs
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        const sopsData = await prepBatchSopService.fetchBatchSopSelections();
        setPrepBatchSops(sopsData);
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
    if (!prepBatchSops.length) return;

    let filtered = [...prepBatchSops];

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
  }, [searchText, prepBatchSops, showInactive]);

  // Handle saving a batch SOP record
  const handleSaveSop = async (record: PrepBatchSopSelectionRs) => {
    // Clear any existing validation errors
    clearAllErrors();
    
    // Perform validation
    const errors = [];
    
    // Validate required fields
    if (!record.name || record.name.trim() === '') {
      errors.push({
        field: 'name',
        message: 'Name is required',
        rowKey: record.batchSopId,
        severity: 'error' as const,
      });
    }
    
    if (!record.sop || record.sop.trim() === '') {
      errors.push({
        field: 'sop',
        message: 'SOP identifier is required',
        rowKey: record.batchSopId,
        severity: 'error' as const,
      });
    }
    
    if (!record.version || record.version.trim() === '') {
      errors.push({
        field: 'version',
        message: 'Version is required',
        rowKey: record.batchSopId,
        severity: 'error' as const,
      });
    }
    
    if (!record.sopGroup || record.sopGroup.trim() === '') {
      errors.push({
        field: 'sopGroup',
        message: 'SOP Group is required',
        rowKey: record.batchSopId,
        severity: 'error' as const,
      });
    }
    
    // If there are validation errors, add them and throw
    if (errors.length > 0) {
      addErrors(errors);
      throw new Error('Validation failed');
    }
    
    // Simulate async operation
    return new Promise<void>((resolve, reject) => {
      setTimeout(() => {
        try {
          message.success(`Updated Prep SOP: ${record.name}`);

          // If it's a new record (negative ID), assign a proper ID
          const isNew = record.batchSopId < 0;
          const updatedRecord = isNew
            ? { ...record, batchSopId: Math.floor(Math.random() * 1000) + 100 }
            : record;

          // Update the local state
          setPrepBatchSops(prevSops => {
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
        } catch (error) {
          reject(error);
        }
      }, 500); // Simulate network delay
    });
  };

  // Handle toggling active status (soft delete)
  const handleToggleActive = (record: PrepBatchSopSelectionRs) => {
    const updatedRecord = { ...record, active: !record.active };
    
    // Update the record with new active status
    handleSaveSop(updatedRecord).then(() => {
      const action = updatedRecord.active ? 'activated' : 'deactivated';
      message.success(`Prep SOP ${action}: ${record.name}`);
    });
  };

  // Handle adding a new SOP
  const handleAddSop = () => {
    // Create a new SOP with default values
    const newSop: PrepBatchSopSelectionRs = {
      batchSopId: -Date.now(), // Temporary negative ID
      name: 'New Prep SOP',
      sop: '',
      version: '1.0',
      sopGroup: 'Default',
      labId: 1001, // Default lab ID
      batchCount: 0,
      active: true,
      $type: 'PrepBatchSopSelectionRs',
      manifestSamplePrepBatchSopRss: [],
    };

    // Add to the array
    setPrepBatchSops([newSop, ...prepBatchSops]);
    setFilteredSops([newSop, ...filteredSops]);
  };

  // Handle navigation to the detail page
  const handleViewDetails = (record: PrepBatchSopSelectionRs) => {
    navigate(`/client/admin/prep-batch-sop/${record.batchSopId}`);
  };

  // Table columns for the main prep batch SOP list
  const columns: EditableColumn[] = [
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      editable: true,
      inputType: 'text',
      render: (text: string) => <Text strong>{text}</Text>,
      sorter: (a: PrepBatchSopSelectionRs, b: PrepBatchSopSelectionRs) =>
        a.name.localeCompare(b.name),
      rules: [
        { required: true, message: 'Please enter the Prep SOP name' },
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
      render: (_: any, record: PrepBatchSopSelectionRs) => {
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
      title="Prep Batch SOP Management"
      subtitle="Configure and manage standard operating procedures for sample preparation batch processing"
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

    <ValidationSummary
      defaultExpanded={false}
      onClose={() => clearAllErrors()}
    />

    <CardSection
      icon={<UnorderedListOutlined />}
      title="Prep Batch SOPs"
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
            Add Prep Batch SOP
          </Button>
        </Space>
      }
    >
      <Spin spinning={loading}>
        <ValidatedEditableTable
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
          autoEditNewRecords={true}
        />
      </Spin>
    </CardSection>

    <ValidationSummary
      floating
      defaultExpanded={false}
    />
          </>
  );
};

const PrepBatchSopManagement: React.FC = () => {
  return (
    <ValidationProvider>
      <PrepBatchSopManagementContent />
    </ValidationProvider>
  );
};

export default PrepBatchSopManagement;
