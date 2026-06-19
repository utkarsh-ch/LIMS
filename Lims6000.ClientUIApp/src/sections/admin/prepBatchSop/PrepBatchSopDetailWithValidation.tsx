import React, { useState, useEffect } from 'react';

import {
  ArrowLeftOutlined,
  SaveOutlined,
  ExperimentOutlined,
  EditOutlined,
  FileTextOutlined,
  CloseOutlined,
  SettingOutlined,
  AppstoreOutlined,
} from '@ant-design/icons';
import { Spin, Button, Tag, message, Form, Alert, Space } from 'antd';
import { useParams, useNavigate } from 'react-router-dom';

import PageHeader from '../../shared/components/PageHeader';
import ValidatedTabs from '../../shared/components/ValidatedTabs';
import ValidationSummary from '../../shared/components/ValidationSummary';
import { ValidationProvider } from '../../shared/contexts/ValidationContext';
import { useFormValidation } from '../../shared/hooks/useFormValidation';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import SopFieldsTab from '../../shared/tabs/SopFieldsTab';
import SopProceduresTab from '../../shared/tabs/SopProceduresTab';
import { SopFieldRs, SopProcedureRs } from '../../shared/types/batchSops';

import BasicInfoTab from './BasicInfoTab';
import { fetchPrepBatchSopDetail, savePrepBatchSop } from './prepBatchSopService';
import SampleConfigurationsTab from './SampleConfigurationsTab';
import PrepBatchControlSamplesTab from './PrepBatchControlSamplesTab';
import { ManifestSamplePrepBatchSopRs, PrepBatchSopControlSampleRs } from './types';

const PrepBatchSopDetailContent: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { currentLab } = useLabContext();
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState(false);
  const [saving, setSaving] = useState(false);
  const [sopData, setSopData] = useState<any>(null);
  const [error, setError] = useState<string | null>(null);
  const [selectors, setSelectors] = useState<any>({
    manifestSampleTypeItems: [],
    panelGroupItems: [],
    decimalFormatTypes: [],
  });
  const [activeTab, setActiveTab] = useState('basic');
  const [showValidationSummary, setShowValidationSummary] = useState(true);

  const { validateAndSubmit } = useFormValidation({
    form,
    tab: 'basic',
  });

  useEffect(() => {
    const fetchSopData = async () => {
      try {
        setLoading(true);

        const [sopData, selectorsData] = await Promise.all([
          fetchPrepBatchSopDetail(Number(id)),
          fetchSelectors(currentLab?.labId),
        ]);

        setSopData(sopData);
        setSelectors({
          manifestSampleTypeItems: [],
          panelGroupItems: [],
          decimalFormatTypes: [],
          ...selectorsData,
        });
        setError(null);

        form.setFieldsValue({
          ...sopData,
        });
      } catch (err: any) {
        setError(err.message || 'An error occurred while fetching data');
        message.error('Failed to load SOP details');
      } finally {
        setLoading(false);
      }
    };

    if (id) {
      fetchSopData();
    }
  }, [id, form, currentLab?.labId]);

  const handleSave = async () => {
    setSaving(true);
    
    const success = await validateAndSubmit(async () => {
      const values = form.getFieldsValue();
      
      const dataToSave = {
        ...sopData,
        ...values,
      };

      await savePrepBatchSop(dataToSave);
      setSopData(dataToSave);
      setEditing(false);
    }, {
      showSuccessMessage: 'SOP details saved successfully',
      showErrorMessage: 'Please review and fix validation errors',
    });

    setSaving(false);
  };

  const handleCancelEdit = () => {
    form.setFieldsValue(sopData);
    setEditing(false);
  };

  const handleSampleConfigChange = (samples: ManifestSamplePrepBatchSopRs[]) => {
    setSopData({
      ...sopData,
      manifestSamplePrepBatchSopRss: samples,
    });
  };

  const handleControlSamplesChange = (controlSamples: PrepBatchSopControlSampleRs[]) => {
    setSopData({
      ...sopData,
      prepBatchSopControlSamples: controlSamples,
    });
  };

  const handleProceduresChange = (procedures: SopProcedureRs[]) => {
    setSopData({
      ...sopData,
      sopProcedures: procedures,
    });
  };

  const handleFieldsChange = (fields: SopFieldRs[]) => {
    setSopData({
      ...sopData,
      sopFields: fields,
    });
  };

  const handleNavigateToError = () => {
    setShowValidationSummary(true);
  };

  if (loading) {
    return (
      <div
        style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          height: '70vh',
          flexDirection: 'column',
        }}
      >
        <Spin size="large" />
        <div style={{ marginTop: 16 }}>Loading SOP details...</div>
      </div>
    );
  }

  if (error) {
    return (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        action={
          <Button type="primary" onClick={() => navigate('/admin/prep-batch-sop')}>
            Back to SOP List
          </Button>
        }
      />
    );
  }

  if (!sopData) {
    return (
      <Alert
        message="SOP Not Found"
        description="The requested SOP could not be found."
        type="warning"
        showIcon
        action={
          <Button type="primary" onClick={() => navigate('/admin/prep-batch-sop')}>
            Back to SOP List
          </Button>
        }
      />
    );
  }

  const tabItems = [
    {
      key: 'basic',
      tab: 'Basic Information',
      icon: <SettingOutlined />,
      children: (
        <BasicInfoTab
          sopData={sopData}
          editing={editing}
          selectors={selectors}
          form={form}
          onDataChange={(field, value) => {
            setSopData((prev: typeof sopData) => ({
              ...prev,
              [field]: value,
            }));
          }}
        />
      ),
    },
    {
      key: 'samples',
      tab: 'Sample Configurations',
      icon: <ExperimentOutlined />,
      children: (
        <SampleConfigurationsTab
          sopData={sopData}
          selectors={selectors}
          editing={editing}
          onSampleConfigChange={handleSampleConfigChange}
        />
      ),
    },
    {
      key: 'controlSamples',
      tab: 'Control Samples',
      icon: <AppstoreOutlined />,
      children: (
        <PrepBatchControlSamplesTab
          sopData={sopData}
          selectors={selectors}
          editing={editing}
          onControlSamplesChange={handleControlSamplesChange}
        />
      ),
    },
    {
      key: 'procedures',
      tab: 'SOP Procedures',
      icon: <FileTextOutlined />,
      children: (
        <SopProceduresTab
          sopData={sopData}
          editing={editing}
          onProceduresChange={handleProceduresChange}
        />
      ),
    },
    {
      key: 'fields',
      tab: 'SOP Fields',
      icon: <FileTextOutlined />,
      children: (
        <SopFieldsTab 
          sopData={sopData} 
          editing={editing} 
          onFieldsChange={handleFieldsChange} 
          selectors={selectors} 
        />
      ),
    },
  ];

  return (
    <>
      <PageHeader
        title={
          <Space>
            <Button icon={<ArrowLeftOutlined />} onClick={() => navigate('/admin/prep-batch-sop')}>
              Back to SOP List
            </Button>
            <span>
              {sopData.name} <Tag color="blue">{sopData.sop}</Tag>{' '}
              <Tag color="green">v{sopData.version}</Tag>
            </span>
          </Space>
        }
        subtitle="Prep Batch SOP Details"
        extra={
          editing ? (
            <Space>
              <Button onClick={handleCancelEdit} icon={<CloseOutlined />} disabled={saving}>
                Cancel
              </Button>
              <Button type="primary" onClick={handleSave} icon={<SaveOutlined />} loading={saving}>
                Save Changes
              </Button>
            </Space>
          ) : (
            <Button type="primary" onClick={() => setEditing(true)} icon={<EditOutlined />}>
              Edit Details
            </Button>
          )
        }
      />

      {showValidationSummary && (
        <ValidationSummary
          onNavigateToError={handleNavigateToError}
          onClose={() => setShowValidationSummary(false)}
          defaultExpanded={false}
        />
      )}

      <Form form={form} layout="vertical" initialValues={sopData} disabled={!editing}>
        <ValidatedTabs
          activeKey={activeTab}
          onChange={setActiveTab}
          items={tabItems}
        />
      </Form>

      <ValidationSummary
        floating
        defaultExpanded={false}
        onNavigateToError={(error) => {
          if (error.tab) {
            setActiveTab(error.tab);
          }
        }}
      />
    </>
  );
};

const PrepBatchSopDetailWithValidation: React.FC = () => {
  return (
    <ValidationProvider>
      <PrepBatchSopDetailContent />
    </ValidationProvider>
  );
};

export default PrepBatchSopDetailWithValidation;