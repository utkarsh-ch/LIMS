// src/components/NavigationArbitrator.tsx - SOP Selection Dialog
import React, { useState } from 'react';
import { Modal, Select, Button, Typography, Alert } from 'antd';
import { NavBatchSopVm, ProcessedNavItem } from '../services/navigationService';

const { Title, Text } = Typography;
const { Option } = Select;

interface NavigationArbitratorProps {
  visible: boolean;
  processedItem: ProcessedNavItem | null;
  onClose: () => void;
  onSelect: (sopId: number) => void;
}

const NavigationArbitrator: React.FC<NavigationArbitratorProps> = ({
  visible,
  processedItem,
  onClose,
  onSelect
}) => {
  const [selectedSopId, setSelectedSopId] = useState<number | undefined>(undefined);

  const handleSelect = () => {
    if (selectedSopId) {
      onSelect(selectedSopId);
      setSelectedSopId(undefined);
    }
  };

  const handleCancel = () => {
    setSelectedSopId(undefined);
    onClose();
  };

  const handleSopChange = (value: number) => {
    setSelectedSopId(value);
  };

  if (!processedItem || !processedItem.requiresArbitration) {
    return null;
  }

  return (
    <Modal
      title="Select SOP"
      open={visible}
      onCancel={handleCancel}
      footer={[
        <Button key="cancel" onClick={handleCancel}>
          Cancel
        </Button>,
        <Button
          key="select"
          type="primary"
          disabled={!selectedSopId}
          onClick={handleSelect}
        >
          Select SOP
        </Button>
      ]}
      width={500}
    >
      <div style={{ marginBottom: 16 }}>
        <Title level={5}>Navigation: {processedItem.originalItem.name}</Title>
        <Text type="secondary">
          Multiple SOPs are available for this operation. Please select one to continue.
        </Text>
      </div>

      {processedItem.availableSops.length === 0 ? (
        <Alert
          message="No SOPs Available"
          description="No SOPs were found for this navigation item."
          type="warning"
          showIcon
        />
      ) : (
        <div>
          <Text strong>Available SOPs:</Text>
          <Select
            style={{ width: '100%', marginTop: 8 }}
            placeholder="Select a SOP"
            value={selectedSopId}
            onChange={handleSopChange}
            size="large"
            dropdownStyle={{ maxWidth: '600px' }}
            optionLabelProp="label"
          >
            {processedItem.availableSops.map(sop => (
              <Option 
                key={sop.id} 
                value={sop.id}
                label={sop.displayName}
              >
                <div style={{ 
                  whiteSpace: 'normal',
                  wordBreak: 'break-word'
                }}>
                  <div style={{ fontWeight: 'bold' }}>{sop.displayName}</div>
                  <div style={{ 
                    fontSize: '12px', 
                    color: '#666',
                    overflow: 'hidden',
                    textOverflow: 'ellipsis'
                  }}>
                    ID: {sop.id} | URL: {sop.url}
                  </div>
                </div>
              </Option>
            ))}
          </Select>
        </div>
      )}
    </Modal>
  );
};

export default NavigationArbitrator;