import React, { useState, useEffect } from 'react';
import {
  Modal,
  Form,
  Input,
  DatePicker,
  Checkbox,
  Space,
  App,
} from 'antd';
import dayjs from 'dayjs';
import { InstrumentRs } from './types';

interface InstrumentEditModalProps {
  /** Whether the modal is visible */
  visible: boolean;
  /** Callback when modal should close */
  onClose: () => void;
  /** Instrument being edited (null for new) */
  instrument: InstrumentRs | null;
  /** Instrument type name for display */
  instrumentTypeName: string;
  /** Callback when instrument is saved */
  onSave: (instrument: InstrumentRs) => void;
}

const InstrumentEditModal: React.FC<InstrumentEditModalProps> = ({
  visible,
  onClose,
  instrument,
  instrumentTypeName,
  onSave,
}) => {
  const { message } = App.useApp();
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  const isNew = !instrument || instrument.instrumentId <= 0;

  // Initialize form when modal opens or instrument changes
  useEffect(() => {
    if (visible && instrument) {
      form.resetFields();
      form.setFieldsValue({
        name: instrument.name || '',
        lastPM: instrument.lastPM ? dayjs(instrument.lastPM) : undefined,
        nextPm: instrument.nextPm ? dayjs(instrument.nextPm) : undefined,
        softwareVersion: instrument.softwareVersion || '',
        firmwareVersion: instrument.firmwareVersion || '',
        outOfService: instrument.outOfService === true,
        active: instrument.active !== false,
      });
    }
  }, [visible, instrument, form]);

  // Reset form when modal closes
  useEffect(() => {
    if (!visible) {
      form.resetFields();
    }
  }, [visible, form]);

  const handleSave = async () => {
    try {
      setLoading(true);
      const values = await form.validateFields();
      
      const updatedInstrument: InstrumentRs = {
        ...instrument!,
        name: values.name,
        lastPM: values.lastPM ? values.lastPM.toISOString() : null,
        nextPm: values.nextPm ? values.nextPm.toISOString() : null,
        softwareVersion: values.softwareVersion || null,
        firmwareVersion: values.firmwareVersion || null,
        outOfService: values.outOfService === true,
        active: values.active !== false,
      };

      onSave(updatedInstrument);
      onClose();
      message.success(`Instrument ${isNew ? 'created' : 'updated'} successfully`);
    } catch (error) {
      console.error('Form validation failed:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = () => {
    form.resetFields();
    onClose();
  };

  return (
    <Modal
      title={`${isNew ? 'Add' : 'Edit'} Instrument - ${instrumentTypeName}`}
      open={visible}
      onOk={handleSave}
      onCancel={handleCancel}
      width={600}
      confirmLoading={loading}
      destroyOnClose
    >
      <Form form={form} layout="vertical">
        <Form.Item
          label="Name"
          name="name"
          rules={[{ required: true, message: 'Please enter instrument name' }]}
        >
          <Input placeholder="Enter instrument name" autoComplete="off" />
        </Form.Item>
        
        <Form.Item
          label="Last PM Date"
          name="lastPM"
        >
          <DatePicker 
            style={{ width: '100%' }} 
            placeholder="Select last PM date"
            format="MM/DD/YYYY"
          />
        </Form.Item>
        
        <Form.Item
          label="Next PM Date"
          name="nextPm"
        >
          <DatePicker
            style={{ width: '100%' }}
            placeholder="Select next PM date"
            format="MM/DD/YYYY"
          />
        </Form.Item>

        <Form.Item
          label="Software Version"
          name="softwareVersion"
        >
          <Input
            placeholder="Enter software version"
            maxLength={100}
            autoComplete="off"
          />
        </Form.Item>

        <Form.Item
          label="Firmware Version"
          name="firmwareVersion"
        >
          <Input
            placeholder="Enter firmware version"
            maxLength={100}
            autoComplete="off"
          />
        </Form.Item>

        <Space direction="vertical" style={{ width: '100%' }}>
          <Form.Item
            name="outOfService"
            valuePropName="checked"
            style={{ marginBottom: 8 }}
          >
            <Checkbox>Out of Service</Checkbox>
          </Form.Item>
          
          <Form.Item
            name="active"
            valuePropName="checked"
            style={{ marginBottom: 0 }}
          >
            <Checkbox>Active</Checkbox>
          </Form.Item>
        </Space>
      </Form>
    </Modal>
  );
};

export default InstrumentEditModal;