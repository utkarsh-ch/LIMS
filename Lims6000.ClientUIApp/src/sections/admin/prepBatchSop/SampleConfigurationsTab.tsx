import React from 'react';

import { PlusOutlined } from '@ant-design/icons';
import { Button, Alert, message } from 'antd';
import { Typography } from 'antd';
import dayjs from 'dayjs';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import { AdminSelectors } from '../../shared/types/common';

import { PrepBatchSopRs, ManifestSamplePrepBatchSopRs } from './types';

interface SampleConfigurationsTabProps {
  sopData: PrepBatchSopRs;
  selectors: AdminSelectors;
  editing: boolean;
  onSampleConfigChange: (samples: ManifestSamplePrepBatchSopRs[]) => void;
}

/**
 * Component for displaying and editing SOP sample type configurations
 */
const SampleConfigurationsTab: React.FC<SampleConfigurationsTabProps> = ({
  sopData,
  selectors,
  editing,
  onSampleConfigChange,
}) => {
  // Handle adding a new sample type configuration
  const handleAddSampleType = () => {
    // Create new sample type with default values
    const newSample = {
      manifestSamplePrepBatchSopId: -Date.now(), // Using negative ID for temporary records
      batchSopId: sopData.batchSopId,
      manifestSampleTypeId: null,
      panelGroupId: null,
      panels: '',
      effectiveDate: null,
    };

    // Update the sample configurations by calling the parent handler
    const updatedSamples = [...sopData.manifestSamplePrepBatchSopRss, newSample];
    onSampleConfigChange(updatedSamples);

    // Use setTimeout to ensure the state update completes before trying to edit
    setTimeout(() => {
      // Find and click the edit button for the new row
      const newRowEditButton = document.querySelector(
        `.ant-table-row[data-row-key="${newSample.manifestSamplePrepBatchSopId}"] .ant-btn`
      );
      if (newRowEditButton instanceof HTMLElement) {
        newRowEditButton.click();
      }
    }, 100);
  };

  // Handle saving a sample type
  const handleSaveSampleType = (sample: ManifestSamplePrepBatchSopRs) => {
    // TODO: Replace with actual API call
    message.success('Sample type configuration saved');
    
    // Update the parent component's state immediately
    // Server will assign proper IDs for new records
    onSampleConfigChange(
      sopData.manifestSamplePrepBatchSopRss.map(s =>
        s.manifestSamplePrepBatchSopId === sample.manifestSamplePrepBatchSopId ? sample : s
      )
    );
    
    return Promise.resolve();
  };

  // Handle deleting a sample type
  const handleDeleteSampleType = (sample: ManifestSamplePrepBatchSopRs) => {
    message.success('Sample type configuration deleted');

    // Update by filtering out the deleted sample
    const updatedSamples = sopData.manifestSamplePrepBatchSopRss.filter(
      s => s.manifestSamplePrepBatchSopId !== sample.manifestSamplePrepBatchSopId
    );

    onSampleConfigChange(updatedSamples);
  };

  // Define columns for the sample types table
  const sampleColumns: EditableColumn[] = [
    {
      title: 'Sample Type',
      dataIndex: 'manifestSampleTypeId',
      key: 'manifestSampleTypeId',
      editable: true,
      inputType: 'select',
      options: selectors.manifestSampleTypeItems?.map((item: any) => ({
        value: item.id,
        label: item.label,
      })),
      render: (id: number | null) => {
        console.log('Sample Type render - id:', id, 'selectors.manifestSampleTypeItems:', selectors.manifestSampleTypeItems);
        const item = selectors.manifestSampleTypeItems?.find((item: any) => item.id === id);
        console.log('Sample Type render - found item:', item);
        return item ? item.label : 'Not Selected';
      },
      rules: [{ required: true, message: 'Please select a sample type' }],
    },
    {
      title: 'Panel Group',
      dataIndex: 'panelGroupId',
      key: 'panelGroupId',
      editable: true,
      inputType: 'select',
      options: selectors.panelGroupItems?.map((item: any) => ({
        value: item.id,
        label: item.label,
      })),
      render: (id: number | null) => {
        console.log('Panel Group render - id:', id, 'selectors.panelGroupItems:', selectors.panelGroupItems);
        const item = selectors.panelGroupItems?.find((item: any) => item.id === id);
        console.log('Panel Group render - found item:', item);
        return item ? item.label : 'Not Selected';
      },
      rules: [{ required: true, message: 'Please select a panel group' }],
    },
    {
      title: 'Panels',
      dataIndex: 'panels',
      key: 'panels',
      editable: false,
      render: (text: string) => (
        <Typography.Text ellipsis={{ tooltip: text }}>{text || '-'}</Typography.Text>
      ),
    },
    {
      title: 'Effective Date',
      dataIndex: 'effectiveDate',
      key: 'effectiveDate',
      editable: true,
      inputType: 'date',
      render: (date: string | null) => {
        if (!date) return <span className="data-placeholder">Not set</span>;
        try {
          return dayjs(date).format('MM/DD/YYYY');
        } catch (e) {
          return 'Invalid date';
        }
      },
      rules: [{ required: true, message: 'Please select an effective date' }],
    },
  ];

  return (
    <CardSection title="Sample Types and Panel Groups" style={stylePresets.contentCard}>
      {editing && (
        <div style={{ marginBottom: 16 }}>
          <Button type="primary" icon={<PlusOutlined />} onClick={handleAddSampleType}>
            Add Sample Type
          </Button>
        </div>
      )}

      {sopData.manifestSamplePrepBatchSopRss?.length === 0 ? (
        <Alert
          message="No Sample Types Configured"
          description={
            editing
              ? "Click 'Add Sample Type' to configure sample types for this SOP."
              : "This SOP doesn't have any sample types configured."
          }
          type="info"
          showIcon
        />
      ) : (
        <EditableTable
          columns={sampleColumns}
          dataSource={sopData.manifestSamplePrepBatchSopRss}
          rowKey="manifestSamplePrepBatchSopId"
          pagination={false}
          size="small"
          onSave={handleSaveSampleType}
          onDelete={handleDeleteSampleType}
          editable={editing}
        />
      )}
    </CardSection>
  );
};

export default SampleConfigurationsTab;
