import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Form,
  Input,
  InputNumber,
  DatePicker,
  Button,
  Card,
  Space,
  Typography,
  Spin,
  Alert,
  Row,
  Col,
  Tabs,
  message,
  Switch,
} from 'antd';
import {
  SaveOutlined,
  ArrowLeftOutlined,
  ExperimentOutlined,
  CalendarOutlined,
  ClockCircleOutlined,
  FileTextOutlined,
  AppstoreOutlined,
  EditOutlined,
  CloseOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';

import PageHeader from '../../shared/components/PageHeader';
import CardSection from '../../shared/components/CardSection';
import SopFieldsTab from '../../shared/tabs/SopFieldsTab';
import SopProceduresTab from '../../shared/tabs/SopProceduresTab';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import { SopFieldRs, SopProcedureRs } from '../../shared/types/batchSops';

import { ReagentPrepLogBatchSopService } from './reagentPrepLogBatchSopService';
import { ReagentPrepLogBatchSopRs } from './types';

const { Title, Text } = Typography;
const { TabPane } = Tabs;

const ReagentPrepLogBatchSopDetail: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { currentLab } = useLabContext();
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [editing, setEditing] = useState(false);
  const [sop, setSop] = useState<ReagentPrepLogBatchSopRs | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState('basic');
  const [selectors, setSelectors] = useState<any>({
    decimalFormatTypes: [],
    labAssetTypes: [],
  });

  // Load SOP data and selectors
  useEffect(() => {
    const loadSop = async () => {
      if (!id) return;
      
      try {
        setLoading(true);

        // Fetch SOP data and selectors in parallel
        const [sopsData, selectorsData] = await Promise.allSettled([
          ReagentPrepLogBatchSopService.fetchReagentPrepLogBatchSopRss(),
          fetchSelectors(currentLab?.labId),
        ]);
        
        // Handle SOP data
        const sopDataResult = sopsData.status === 'fulfilled' ? sopsData.value : [];
        const selectorResult = selectorsData.status === 'fulfilled' ? selectorsData.value : null;

        const sopId = parseInt(id, 10);
        const foundSop = sopDataResult.find(s => s.reagentPrepLogBatchSopId === sopId);
        
        if (foundSop) {
          setSop(foundSop);
          form.setFieldsValue({
            ...foundSop,
            effectiveOn: foundSop.effectiveOn ? dayjs(foundSop.effectiveOn) : null,
          });
        } else {
          setError('SOP not found');
        }

        // Set selectors with proper null checking - labAssetTypes is included in selectorResult
        setSelectors({
          decimalFormatTypes: selectorResult?.decimalFormatTypes || [],
          ...(selectorResult || {}),
        });
      } catch (err: any) {
        setError(err.message || 'Failed to load SOP');
        message.error('Failed to load SOP details');
      } finally {
        setLoading(false);
      }
    };

    loadSop();
  }, [id, form]);

  // Handle form submission
  const handleSubmit = async () => {
    try {
      setSaving(true);

      if (!sop) {
        throw new Error('No SOP loaded');
      }

      const values = await form.validateFields();

      // Prepare the SOP for saving
      const updatedSop: ReagentPrepLogBatchSopRs = {
        ...sop,
        ...values,
        effectiveOn: values.effectiveOn ? values.effectiveOn.toDate() : null,
        $type: 'ReagentPrepLogBatchSopRs',
      };

      // Call the upsert API
      const result = await ReagentPrepLogBatchSopService.upsertReagentPrepLogBatchSopRss([updatedSop]);

      if (result && result.length > 0) {
        setSop(result[0]);
        message.success('SOP saved successfully');
        setEditing(false);
      }
    } catch (err: any) {
      message.error(err.message || 'Failed to save SOP');
    } finally {
      setSaving(false);
    }
  };

  // Handle navigation back
  const handleBack = () => {
    navigate('/client/admin/reagent-prep-log-batch-sop');
  };

  // Handle procedures change
  const handleProceduresChange = (procedures: SopProcedureRs[]) => {
    if (sop) {
      setSop({ ...sop, sopProcedures: procedures });
    }
  };

  // Handle fields change
  const handleFieldsChange = (fields: SopFieldRs[]) => {
    if (sop) {
      setSop({ ...sop, sopFields: fields });
    }
  };

  // Toggle edit mode
  const toggleEdit = () => {
    if (editing) {
      // Cancel editing - reset form values
      if (sop) {
        form.setFieldsValue({
          ...sop,
          effectiveOn: sop.effectiveOn ? dayjs(sop.effectiveOn) : null,
        });
      }
    }
    setEditing(!editing);
  };

  if (loading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '400px' }}>
        <Spin size="large" />
      </div>
    );
  }

  if (error) {
    return (
      <>
        <PageHeader
          title="Reagent Prep Log Batch SOP Detail"
          subtitle="View and edit SOP details"
        />
        <Alert
          message="Error"
          description={error}
          type="error"
          showIcon
          action={
            <Button size="small" onClick={handleBack}>
              Back to List
            </Button>
          }
        />
      </>
    );
  }

  return (
    <>
      <PageHeader
        title="Reagent Prep Log Batch SOP Detail"
        subtitle={`${editing ? 'Editing' : 'Viewing'}: ${sop?.name || 'New SOP'}`}
        extra={
          <Space>
            {!editing ? (
              <Button icon={<EditOutlined />} onClick={toggleEdit}>
                Edit
              </Button>
            ) : (
              <>
                <Button icon={<CloseOutlined />} onClick={toggleEdit}>
                  Cancel
                </Button>
                <Button
                  type="primary"
                  icon={<SaveOutlined />}
                  onClick={handleSubmit}
                  loading={saving}
                >
                  Save Changes
                </Button>
              </>
            )}
            <Button icon={<ArrowLeftOutlined />} onClick={handleBack}>
              Back to List
            </Button>
          </Space>
        }
      />

      <Form
        form={form}
        layout="vertical"
        initialValues={sop || {}}
        disabled={!editing}
      >
        <Tabs activeKey={activeTab} onChange={setActiveTab}>
          {/* Basic Information Tab */}
          <TabPane
            tab={
              <span>
                <ExperimentOutlined />
                Basic Information
              </span>
            }
            key="basic"
          >
            <CardSection title="Basic Information">
              <Row gutter={16}>
                <Col span={12}>
                  <Form.Item
                    label="Name"
                    name="name"
                    tooltip="Name is not editable after creation"
                  >
                    <Input disabled placeholder="SOP Name" />
                  </Form.Item>
                </Col>
                <Col span={12}>
                  <Form.Item
                    label="SOP Identifier"
                    name="sop"
                    rules={[
                      { required: true, message: 'Please enter the SOP identifier' },
                      { max: 50, message: 'SOP cannot exceed 50 characters' },
                    ]}
                  >
                    <Input placeholder="e.g., SOP-REAGENT-001" />
                  </Form.Item>
                </Col>
              </Row>

              <Row gutter={16}>
                <Col span={8}>
                  <Form.Item
                    label="Version"
                    name="version"
                    rules={[
                      { required: true, message: 'Please enter the version' },
                      { max: 10, message: 'Version cannot exceed 10 characters' },
                    ]}
                  >
                    <Input placeholder="e.g., 1.0" />
                  </Form.Item>
                </Col>
                <Col span={8}>
                  <Form.Item
                    label="SOP Group"
                    name="sopGroup"
                    rules={[
                      { required: true, message: 'Please enter the SOP group' },
                      { max: 50, message: 'SOP Group cannot exceed 50 characters' },
                    ]}
                  >
                    <Input placeholder="e.g., Reagent Preparation" />
                  </Form.Item>
                </Col>
                <Col span={8}>
                  <Form.Item
                    label="Effective Date"
                    name="effectiveOn"
                    rules={[
                      { required: true, message: 'Please select an effective date' },
                    ]}
                  >
                    <DatePicker style={{ width: '100%' }} />
                  </Form.Item>
                </Col>
              </Row>

              <Row gutter={16}>
                <Col span={8}>
                  <Form.Item
                    label="Lab Asset Type ID"
                    name="labAssetTypeId"
                    tooltip="The type of lab asset that will be produced"
                    rules={[
                      { type: 'number', min: 1, message: 'Please enter a valid asset type ID' },
                    ]}
                  >
                    <InputNumber
                      style={{ width: '100%' }}
                      placeholder="Enter asset type ID"
                      min={1}
                    />
                  </Form.Item>
                </Col>
                <Col span={8}>
                  <Form.Item
                    label="Expiry Days"
                    name="expiryDays"
                    tooltip="Number of days until the prepared reagent expires"
                    rules={[
                      { type: 'number', min: 1, message: 'Expiry days must be greater than 0' },
                    ]}
                  >
                    <InputNumber
                      style={{ width: '100%' }}
                      placeholder="Enter expiry days"
                      min={1}
                      suffix="days"
                    />
                  </Form.Item>
                </Col>
                <Col span={8}>
                  <Form.Item
                    label="Significant Digits"
                    name="significantDigits"
                    rules={[
                      { required: true, message: 'Please enter significant digits' },
                      { type: 'number', min: 1, max: 10, message: 'Must be between 1 and 10' },
                    ]}
                  >
                    <InputNumber
                      style={{ width: '100%' }}
                      placeholder="Enter significant digits"
                      min={1}
                      max={10}
                    />
                  </Form.Item>
                </Col>
              </Row>

              <Row gutter={16}>
                <Col span={12}>
                  <Form.Item
                    label="Decimal Format Type"
                    name="decimalFormatType"
                    rules={[
                      { required: true, message: 'Please enter decimal format type' },
                    ]}
                  >
                    <Input placeholder="e.g., Standard, Scientific" />
                  </Form.Item>
                </Col>
                <Col span={12}>
                  <Form.Item
                    label="Status"
                    name="active"
                    valuePropName="checked"
                  >
                    <Switch
                      checkedChildren="Active"
                      unCheckedChildren="Inactive"
                    />
                  </Form.Item>
                </Col>
              </Row>
            </CardSection>
          </TabPane>

          {/* Procedures Tab */}
          <TabPane
            tab={
              <span>
                <FileTextOutlined />
                Procedures ({sop?.sopProcedures?.length || 0})
              </span>
            }
            key="procedures"
          >
            <SopProceduresTab
              sopData={sop}
              editing={editing}
              onProceduresChange={handleProceduresChange}
            />
          </TabPane>

          {/* Fields Tab */}
          <TabPane
            tab={
              <span>
                <AppstoreOutlined />
                Fields ({sop?.sopFields?.length || 0})
              </span>
            }
            key="fields"
          >
            <SopFieldsTab 
              sopData={sop} 
              editing={editing} 
              onFieldsChange={handleFieldsChange}
              selectors={selectors}
            />
          </TabPane>
        </Tabs>
      </Form>

      {/* System Information */}
      {activeTab === 'basic' && (
        <Card size="small" style={{ marginTop: 16 }}>
          <Row gutter={16}>
            <Col span={8}>
              <Text type="secondary">SOP ID:</Text> <Text strong>{sop?.batchSopId}</Text>
            </Col>
            <Col span={8}>
              <Text type="secondary">Reagent Prep SOP ID:</Text> <Text strong>{sop?.reagentPrepLogBatchSopId}</Text>
            </Col>
            <Col span={8}>
              <Text type="secondary">Lab ID:</Text> <Text strong>{sop?.labId}</Text>
            </Col>
          </Row>
        </Card>
      )}
    </>
  );
};

export default ReagentPrepLogBatchSopDetail;