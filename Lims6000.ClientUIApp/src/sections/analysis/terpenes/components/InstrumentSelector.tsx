import React from 'react';
import { Select, Typography } from 'antd';
import { ExperimentOutlined } from '@ant-design/icons';
import type { TerpenesInstrument } from '../types';

const { Text } = Typography;

interface InstrumentSelectorProps {
  instruments: TerpenesInstrument[];
  selectedInstrumentId: number | null;
  onInstrumentChange: (instrumentId: number) => void;
  loading?: boolean;
}

const InstrumentSelector: React.FC<InstrumentSelectorProps> = ({
  instruments,
  selectedInstrumentId,
  onInstrumentChange,
  loading = false,
}) => {
  return (
    <div style={{ marginBottom: 16 }}>
      <div style={{ display: 'flex', alignItems: 'center', marginBottom: 8 }}>
        <ExperimentOutlined style={{ marginRight: 8, fontSize: 16 }} />
        <Text strong>Instrument:</Text>
      </div>
      <Select
        style={{ width: 300 }}
        placeholder="Select an instrument"
        value={selectedInstrumentId}
        onChange={onInstrumentChange}
        loading={loading}
        showSearch
        optionFilterProp="children"
        filterOption={(input, option) =>
          (option?.label ?? '').toLowerCase().includes(input.toLowerCase())
        }
        options={instruments.map((instrument) => ({
          value: instrument.instrumentId,
          label: instrument.name,
          disabled: !instrument.active,
        }))}
      />
      {!selectedInstrumentId && (
        <Text type="secondary" style={{ display: 'block', marginTop: 4, fontSize: 12 }}>
          Please select an instrument to view analysis data
        </Text>
      )}
    </div>
  );
};

export default InstrumentSelector;
