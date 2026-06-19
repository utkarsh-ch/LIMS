import React from 'react';
import { PlusOutlined, AppstoreOutlined } from '@ant-design/icons';
import { Button, Alert, message, Typography } from 'antd';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import { AdminSelectors } from '../../shared/types/common';

import { 
  PrepBatchSopControlSampleRs, 
  PrepBatchSopRs, 
  PrepBatchControlSampleAnalyteSopSpecificationRs 
} from './types';

const { Text } = Typography;

interface PrepBatchControlSamplesTabProps {
  sopData: PrepBatchSopRs;
  selectors: AdminSelectors | null;
  editing: boolean;
  onControlSamplesChange: (controlSamples: PrepBatchSopControlSampleRs[]) => void;
}

const PrepBatchControlSamplesTab: React.FC<PrepBatchControlSamplesTabProps> = ({
  sopData,
  selectors,
  editing,
  onControlSamplesChange,
}) => {
  if (!selectors) return null;

  // Handle adding a new control sample
  const handleAddControlSample = () => {
    const newControlSample: PrepBatchSopControlSampleRs = {
      prepBatchSopControlSampleId: -Date.now(),
      sopBatchPositionType: null,
      controlSampleOrder: null,
      qCFactor1: null,
      qCFactor2: null,
      qCTargetRangeLow: null,
      qCTargetRangeHigh: null,
      historicalDays: null,
      controlSampleSpecification: null,
      controlSampleAnalyteSpecificationRss: [],
    };

    onControlSamplesChange([...sopData.prepBatchSopControlSamples, newControlSample]);
  };

  // Handle saving a control sample
  const handleSaveControlSample = (controlSample: PrepBatchSopControlSampleRs) => {
    return new Promise<void>(resolve => {
      setTimeout(() => {
        message.success('Control sample saved successfully');

        // Update the control samples by replacing the edited one
        const updatedControlSamples = sopData.prepBatchSopControlSamples.map(cs =>
          cs.prepBatchSopControlSampleId === controlSample.prepBatchSopControlSampleId
            ? controlSample
            : cs
        );

        // If it's a new record (negative ID), replace it with a "saved" version
        if (controlSample.prepBatchSopControlSampleId < 0) {
          const savedControlSample = {
            ...controlSample,
            prepBatchSopControlSampleId: Math.floor(Math.random() * 1000) + 100,
          };

          const filteredControlSamples = updatedControlSamples.filter(
            cs => cs.prepBatchSopControlSampleId !== controlSample.prepBatchSopControlSampleId
          );

          onControlSamplesChange([...filteredControlSamples, savedControlSample]);
        } else {
          onControlSamplesChange(updatedControlSamples);
        }

        resolve();
      }, 500);
    });
  };

  // Handle deleting a control sample
  const handleDeleteControlSample = (controlSample: PrepBatchSopControlSampleRs) => {
    const updatedControlSamples = sopData.prepBatchSopControlSamples.filter(
      cs => cs.prepBatchSopControlSampleId !== controlSample.prepBatchSopControlSampleId
    );

    onControlSamplesChange(updatedControlSamples);
    message.success('Control sample deleted successfully');
  };

  // Handle adding a new analyte specification to a control sample
  const handleAddAnalyteSpecification = (controlSampleId: number) => {
    const newSpec: PrepBatchControlSampleAnalyteSopSpecificationRs = {
      controlSampleAnalyteSopSpecificationId: -Date.now(),
      prepBatchSopControlSampleId: controlSampleId,
      analyteId: null,
      expectedRecovery: null,
      qCType: null,
    };

    const updatedControlSamples = sopData.prepBatchSopControlSamples.map(cs => {
      if (cs.prepBatchSopControlSampleId === controlSampleId) {
        return {
          ...cs,
          controlSampleAnalyteSpecificationRss: [
            ...cs.controlSampleAnalyteSpecificationRss,
            newSpec
          ]
        };
      }
      return cs;
    });

    onControlSamplesChange(updatedControlSamples);
  };

  // Handle saving an analyte specification
  const handleSaveAnalyteSpecification = (
    controlSampleId: number,
    specification: PrepBatchControlSampleAnalyteSopSpecificationRs
  ) => {
    return new Promise<void>(resolve => {
      setTimeout(() => {
        const updatedControlSamples = sopData.prepBatchSopControlSamples.map(cs => {
          if (cs.prepBatchSopControlSampleId === controlSampleId) {
            const updatedSpecs = cs.controlSampleAnalyteSpecificationRss.map(spec =>
              spec.controlSampleAnalyteSopSpecificationId === specification.controlSampleAnalyteSopSpecificationId
                ? specification
                : spec
            );
            return { ...cs, controlSampleAnalyteSpecificationRss: updatedSpecs };
          }
          return cs;
        });

        onControlSamplesChange(updatedControlSamples);
        message.success('Analyte specification saved successfully');
        resolve();
      }, 200);
    });
  };

  // Handle deleting an analyte specification
  const handleDeleteAnalyteSpecification = (
    controlSampleId: number,
    specificationId: number
  ) => {
    const updatedControlSamples = sopData.prepBatchSopControlSamples.map(cs => {
      if (cs.prepBatchSopControlSampleId === controlSampleId) {
        const updatedSpecs = cs.controlSampleAnalyteSpecificationRss.filter(
          spec => spec.controlSampleAnalyteSopSpecificationId !== specificationId
        );
        return { ...cs, controlSampleAnalyteSpecificationRss: updatedSpecs };
      }
      return cs;
    });

    onControlSamplesChange(updatedControlSamples);
    message.success('Analyte specification deleted successfully');
  };

  // Define columns for the control samples table
  const columns: EditableColumn[] = [
    {
      title: 'Position Type',
      dataIndex: 'sopBatchPositionType',
      key: 'sopBatchPositionType',
      editable: true,
      inputType: 'select',
      options: selectors?.sopBatchPositionTypes?.map(type => ({
        value: type.id,
        label: type.label,
      })),
      render: (value: string | null) => {
        if (!value) return <Text type="secondary">Not selected</Text>;
        const positionType = selectors?.sopBatchPositionTypes?.find(t => t.id === value);
        return positionType ? positionType.label : value;
      },
      rules: [{ required: true, message: 'Please select a position type' }],
    },
    {
      title: 'Order',
      dataIndex: 'controlSampleOrder',
      key: 'controlSampleOrder',
      editable: true,
      inputType: 'number',
      render: (value: number | null) => value ?? <Text type="secondary">Not set</Text>,
      rules: [{ required: true, message: 'Please enter an order' }],
    },
    {
      title: 'Control Sample Specification',
      dataIndex: 'controlSampleSpecification',
      key: 'controlSampleSpecification',
      editable: true,
      inputType: 'select',
      options: selectors?.controlSampleSpecifications?.map(spec => ({
        value: spec.id,
        label: spec.label,
      })),
      render: (value: number | null) => {
        if (!value) return <Text type="secondary">Not selected</Text>;
        const specification = selectors?.controlSampleSpecifications?.find(s => s.id === value);
        return specification ? specification.label : value.toString();
      },
      rules: [{ required: true, message: 'Please select a control sample specification' }],
    },
    {
      title: 'QC Target Range Low',
      dataIndex: 'qCTargetRangeLow',
      key: 'qCTargetRangeLow',
      editable: true,
      inputType: 'number',
      render: (value: number | null) => value ?? <Text type="secondary">Not set</Text>,
    },
    {
      title: 'QC Target Range High',
      dataIndex: 'qCTargetRangeHigh',
      key: 'qCTargetRangeHigh',
      editable: true,
      inputType: 'number',
      render: (value: number | null) => value ?? <Text type="secondary">Not set</Text>,
    },
    {
      title: 'Historical Days',
      dataIndex: 'historicalDays',
      key: 'historicalDays',
      editable: true,
      inputType: 'number',
      render: (value: number | null) => value ?? <Text type="secondary">Not set</Text>,
    },
    {
      title: 'Specifications',
      dataIndex: 'controlSampleAnalyteSpecificationRss',
      key: 'specifications',
      editable: false,
      render: (specs: PrepBatchControlSampleAnalyteSopSpecificationRs[]) => {
        const count = specs?.length ?? 0;
        return count > 0 ? (
          <Text>{count} specification{count !== 1 ? 's' : ''}</Text>
        ) : (
          <Text type="secondary">No specifications</Text>
        );
      },
    },
  ];

  // Component for expanded row to show analyte specifications
  const expandedRowRender = (record: PrepBatchSopControlSampleRs) => {
    if (!record.controlSampleAnalyteSpecificationRss?.length) {
      return (
        <div style={{ padding: '0 20px' }}>
          <Alert
            message="No Analyte Specifications"
            description={
              editing
                ? "Click 'Add Specification' to define analyte specifications for this control sample."
                : "No analyte specifications defined for this control sample."
            }
            type="info"
            showIcon
            action={
              editing ? (
                <Button
                  size="small"
                  type="primary"
                  icon={<PlusOutlined />}
                  onClick={() => handleAddAnalyteSpecification(record.prepBatchSopControlSampleId)}
                >
                  Add Specification
                </Button>
              ) : undefined
            }
          />
        </div>
      );
    }

    const specColumns: EditableColumn[] = [
      {
        title: 'Analyte',
        dataIndex: 'analyteId',
        key: 'analyteId',
        editable: true,
        inputType: 'select',
        options: selectors?.compounds?.map(compound => ({
          value: compound.id,
          label: compound.label,
        })),
        render: (id: number | null) => {
          if (!id) return <Text type="secondary">Not selected</Text>;
          const compound = selectors?.compounds?.find(c => c.id === id);
          return compound ? compound.label : `ID: ${id}`;
        },
        rules: [{ required: true, message: 'Please select an analyte' }],
      },
      {
        title: 'Expected Recovery',
        dataIndex: 'expectedRecovery',
        key: 'expectedRecovery',
        editable: true,
        inputType: 'number',
        render: (value: number | null) => value ?? <Text type="secondary">Not set</Text>,
      },
      {
        title: 'QC Type',
        dataIndex: 'qCType',
        key: 'qCType',
        editable: true,
        inputType: 'number',
        render: (value: number | null) => value ?? <Text type="secondary">Not set</Text>,
      },
    ];

    return (
      <div style={{ padding: '0 20px' }}>
        {editing && (
          <div style={{ marginBottom: 16 }}>
            <Button
              type="dashed"
              icon={<PlusOutlined />}
              onClick={() => handleAddAnalyteSpecification(record.prepBatchSopControlSampleId)}
              size="small"
            >
              Add Specification
            </Button>
          </div>
        )}
        <EditableTable
          columns={specColumns}
          dataSource={record.controlSampleAnalyteSpecificationRss}
          rowKey="controlSampleAnalyteSopSpecificationId"
          editable={editing}
          size="small"
          pagination={false}
          onSave={(spec) => handleSaveAnalyteSpecification(record.prepBatchSopControlSampleId, spec)}
          onDelete={(spec) => handleDeleteAnalyteSpecification(
            record.prepBatchSopControlSampleId,
            spec.controlSampleAnalyteSopSpecificationId
          )}
        />
      </div>
    );
  };

  return (
    <CardSection title="Control Samples" style={stylePresets.contentCard}>
      {editing && (
        <div style={{ marginBottom: 16 }}>
          <Button type="primary" icon={<PlusOutlined />} onClick={handleAddControlSample}>
            Add Control Sample
          </Button>
        </div>
      )}

      {sopData.prepBatchSopControlSamples.length === 0 ? (
        <Alert
          message="No Control Samples"
          description={
            editing
              ? "Click 'Add Control Sample' to define control samples for this SOP."
              : "This SOP doesn't have any control samples defined."
          }
          type="info"
          showIcon
        />
      ) : (
        <EditableTable
          columns={columns}
          dataSource={sopData.prepBatchSopControlSamples}
          rowKey="prepBatchSopControlSampleId"
          expandable={{
            expandedRowRender,
            expandRowByClick: true,
          }}
          pagination={{ pageSize: 10 }}
          size="small"
          onSave={handleSaveControlSample}
          onDelete={handleDeleteControlSample}
          editable={editing}
          scroll={{ x: 1200 }}
        />
      )}
    </CardSection>
  );
};

export default PrepBatchControlSamplesTab;