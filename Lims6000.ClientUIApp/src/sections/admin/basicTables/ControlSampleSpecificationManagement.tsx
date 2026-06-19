import React, { useState, useEffect } from 'react';

import { SearchOutlined, PlusOutlined, ExperimentOutlined, SaveOutlined } from '@ant-design/icons';
import { Typography, Spin, Alert, Button, Input, Space, message, Checkbox } from 'antd';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import PageHeader from '../../shared/components/PageHeader';
import { useAuth } from '../auth/AuthContext';

import { fetchControlSampleSpecifications, upsertControlSampleSpecifications } from './basicTableService';
import { ControlSampleSpecificationRs } from './types';
import { fetchSelectors } from '../../shared/sharedService';
import { AdminSelectors } from '../../shared/types/common';

const { Text } = Typography;

const ControlSampleSpecificationManagement: React.FC = () => {
  const [specifications, setSpecifications] = useState<ControlSampleSpecificationRs[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredSpecifications, setFilteredSpecifications] = useState<ControlSampleSpecificationRs[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);
  const [hasChanges, setHasChanges] = useState<boolean>(false);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);

  // Get authentication context
  const { currentLab, getEffectiveLabId } = useAuth();

  // Load specifications and selectors
  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      
      // Get effective lab ID
      const effectiveLabId = getEffectiveLabId();
      if (!effectiveLabId) {
        throw new Error('No lab context available');
      }
      
      const [specificationsData, selectorsData] = await Promise.all([
        fetchControlSampleSpecifications(),
        fetchSelectors(effectiveLabId)
      ]);
      setSpecifications(specificationsData);
      setFilteredSpecifications(specificationsData);
      setSelectors(selectorsData);
      setError(null);
      setHasChanges(false);
    } catch (err: any) {
      setError(err.message || 'Failed to load control sample specifications');
      message.error('Failed to load control sample specifications');
    } finally {
      setLoading(false);
    }
  };

  // Filter specifications based on search text and active status
  useEffect(() => {
    if (!specifications.length) return;

    let filtered = [...specifications];

    // Filter by active status if not showing inactive
    if (!showInactive) {
      filtered = filtered.filter(spec => spec.active !== false);
    }

    // Filter by search text if provided
    if (searchText) {
      filtered = filtered.filter(
        spec =>
          spec.controlSampleType.toLowerCase().includes(searchText.toLowerCase()) ||
          (spec.description && spec.description.toLowerCase().includes(searchText.toLowerCase())) ||
          spec.category.toLowerCase().includes(searchText.toLowerCase()) ||
          spec.analysisType.toLowerCase().includes(searchText.toLowerCase())
      );
    }

    setFilteredSpecifications(filtered);
  }, [searchText, specifications, showInactive]);

  // Handle saving a specification (single row edit in the table)
  const handleSaveSpecification = (record: ControlSampleSpecificationRs) => {
    return new Promise<void>((resolve, reject) => {
      // Validate required fields
      if (!record.controlSampleType.trim()) {
        message.error('Control sample type cannot be empty');
        reject('Control sample type is required');
        return;
      }

      if (!record.category.trim()) {
        message.error('Category is required');
        reject('Category is required');
        return;
      }

      if (!record.analysisType.trim()) {
        message.error('Analysis type is required');
        reject('Analysis type is required');
        return;
      }

      if (!record.qcSource.trim()) {
        message.error('QC source is required');
        reject('QC source is required');
        return;
      }

      if (!record.passCriteria.trim()) {
        message.error('Pass criteria is required');
        reject('Pass criteria is required');
        return;
      }

      if (!record.qcCondition.trim()) {
        message.error('QC condition is required');
        reject('QC condition is required');
        return;
      }

      // Validate uniqueness of controlSampleType (per lab)
      const hasDuplicateType = specifications.some(
        spec =>
          spec.controlSampleSpecificationId !== record.controlSampleSpecificationId &&
          spec.controlSampleType === record.controlSampleType
      );

      if (hasDuplicateType) {
        message.error('This control sample type already exists');
        reject('Duplicate control sample type');
        return;
      }

      // Update the specifications array
      setSpecifications(prevSpecs => {
        const updatedSpecs = prevSpecs.map(spec =>
          spec.controlSampleSpecificationId === record.controlSampleSpecificationId ? record : spec
        );

        // If it's a new record (not found in the array), add it
        if (!prevSpecs.some(spec => spec.controlSampleSpecificationId === record.controlSampleSpecificationId)) {
          updatedSpecs.push(record);
        }

        return updatedSpecs;
      });

      // Mark that we have unsaved changes
      setHasChanges(true);

      // Show success message and resolve the promise
      message.success(`Updated control sample specification: ${record.controlSampleType}`);
      resolve();
    });
  };

  // Handle deleting a specification
  const handleDeleteSpecification = (record: ControlSampleSpecificationRs) => {
    // Only allow deleting temporary records (negative IDs)
    if (record.controlSampleSpecificationId >= 0) {
      message.info('Existing specifications cannot be deleted. You can mark them as inactive instead.');
      return;
    }

    // Remove from specifications array
    setSpecifications(prevSpecs => 
      prevSpecs.filter(s => s.controlSampleSpecificationId !== record.controlSampleSpecificationId)
    );

    // Mark that we have changes
    setHasChanges(true);

    message.success(`Deleted control sample specification: ${record.controlSampleType}`);
  };

  // Determine if delete button should be shown for a record
  const showDeleteButton = (record: ControlSampleSpecificationRs) => {
    // Only show delete button for temporary records (negative IDs)
    return record.controlSampleSpecificationId < 0;
  };

  // Handle adding a new specification
  const handleAddSpecification = () => {
    // Create a new specification with default values and temporary negative ID
    const newSpecification: ControlSampleSpecificationRs = {
      controlSampleSpecificationId: -Date.now(), // Temporary negative ID
      controlSampleType: '',
      description: null,
      category: '',
      analysisType: '',
      qcSource: '',
      passCriteria: '',
      qcCondition: '',
      labId: 0, // Will be set by server based on lab context
      active: true, // New specifications are active by default
    };

    // Add to the specifications array
    setSpecifications(prevSpecs => [newSpecification, ...prevSpecs]);

    // Mark that we have changes
    setHasChanges(true);
  };

  // Save all changes to the server
  const handleSaveAllChanges = async () => {
    try {
      setSaving(true);

      // Call the API to save all specifications
      const savedSpecifications = await upsertControlSampleSpecifications(specifications);

      // Update local state with saved data from server
      setSpecifications(savedSpecifications);

      // Reset changes flag
      setHasChanges(false);

      message.success('All control sample specifications saved successfully');
    } catch (err: any) {
      console.error('Error saving control sample specifications:', err);
      message.error(`Failed to save specifications: ${err.message || 'Unknown error'}`);
    } finally {
      setSaving(false);
    }
  };

  // Toggle showing inactive specifications
  const handleShowInactiveChange = (checked: boolean) => {
    setShowInactive(checked);
  };

  // Table columns for the specifications list
  const columns: EditableColumn[] = [
    {
      title: 'Control Sample Type',
      dataIndex: 'controlSampleType',
      key: 'controlSampleType',
      editable: true,
      inputType: 'text',
      render: (text: string, record: ControlSampleSpecificationRs) => (
        <Text strong style={{ opacity: record.active === false ? 0.5 : 1 }}>
          {text || 'New Specification'}
        </Text>
      ),
      sorter: (a: ControlSampleSpecificationRs, b: ControlSampleSpecificationRs) => 
        a.controlSampleType.localeCompare(b.controlSampleType),
      rules: [
        { required: true, message: 'Please enter the control sample type' },
        { max: 100, message: 'Control sample type cannot exceed 100 characters' },
      ],
    },
    {
      title: 'Description',
      dataIndex: 'description',
      key: 'description',
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [
        { max: 250, message: 'Description cannot exceed 250 characters' },
      ],
    },
    {
      title: 'Category',
      dataIndex: 'category',
      key: 'category',
      editable: true,
      inputType: 'select',
      options: selectors?.controlSampleCategories?.map(cat => ({
        value: cat.label,
        label: cat.label
      })) || [],
      rules: [
        { required: true, message: 'Please select a category' },
      ],
    },
    {
      title: 'Analysis Type',
      dataIndex: 'analysisType',
      key: 'analysisType',
      editable: true,
      inputType: 'select',
      options: selectors?.controlSampleAnalyses?.map(analysis => ({
        value: analysis.label,
        label: analysis.label
      })) || [],
      rules: [
        { required: true, message: 'Please select an analysis type' },
      ],
    },
    {
      title: 'QC Source',
      dataIndex: 'qcSource',
      key: 'qcSource',
      editable: true,
      inputType: 'select',
      options: selectors?.controlSampleQCSources?.map(source => ({
        value: source.label,
        label: source.label
      })) || [],
      rules: [
        { required: true, message: 'Please select a QC source' },
      ],
    },
    {
      title: 'Pass Criteria',
      dataIndex: 'passCriteria',
      key: 'passCriteria',
      editable: true,
      inputType: 'select',
      options: selectors?.controlSamplePassCriteria?.map(criteria => ({
        value: criteria.label,
        label: criteria.label
      })) || [],
      rules: [
        { required: true, message: 'Please select pass criteria' },
      ],
    },
    {
      title: 'QC Condition',
      dataIndex: 'qcCondition',
      key: 'qcCondition',
      editable: true,
      inputType: 'select',
      options: selectors?.qCConditions?.map(condition => ({
        value: condition.label,
        label: condition.label
      })) || [],
      rules: [
        { required: true, message: 'Please select a QC condition' },
      ],
    },
    {
      title: 'Active',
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
  ];

  return (
    <>
    <PageHeader
      title="Control Sample Specification Management"
      subtitle="Manage control sample specifications for quality control"
      extra={
        hasChanges && (
          <Button
            type="primary"
            icon={<SaveOutlined />}
            onClick={handleSaveAllChanges}
            loading={saving}
            disabled={loading}
          >
            Save All Changes
          </Button>
        )
      }
    />

    {error && (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        style={{ marginBottom: 16 }}
        action={
          <Button type="primary" onClick={loadData}>
            Retry
          </Button>
        }
      />
    )}

    <CardSection
      icon={<ExperimentOutlined />}
      title="Control Sample Specifications"
      extra={
        <Space>
          <Input
            placeholder="Search specifications"
            prefix={<SearchOutlined />}
            value={searchText}
            onChange={e => setSearchText(e.target.value)}
            style={{ width: 250 }}
            allowClear
          />
          <Checkbox
            checked={showInactive}
            onChange={e => handleShowInactiveChange(e.target.checked)}
          >
            Show Inactive
          </Checkbox>
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={handleAddSpecification}
            disabled={loading || saving}
          >
            Add Specification
          </Button>
        </Space>
      }
      style={stylePresets.contentCard}
    >
      <Spin spinning={loading || saving}>
        <EditableTable
          columns={columns}
          dataSource={filteredSpecifications}
          rowKey="controlSampleSpecificationId"
          onSave={handleSaveSpecification}
          onDelete={handleDeleteSpecification}
          editable={!saving}
          size="small"
          pagination={{ pageSize: 10 }}
          rowClassName={record => (record.active === false ? 'inactive-row' : '')}
          showDeleteButton={showDeleteButton}
        />
      </Spin>

      {hasChanges && (
        <div style={{ marginTop: 16, textAlign: 'right' }}>
          <Button
            type="primary"
            icon={<SaveOutlined />}
            onClick={handleSaveAllChanges}
            loading={saving}
            disabled={loading}
          >
            Save All Changes
          </Button>
        </div>
      )}
    </CardSection>
    </>
  );
};

export default ControlSampleSpecificationManagement;