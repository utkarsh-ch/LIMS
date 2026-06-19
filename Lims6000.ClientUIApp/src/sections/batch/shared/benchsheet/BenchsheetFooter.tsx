import React, { useState } from 'react';
import { Card, Input, Button, Space } from 'antd';
import { SaveOutlined } from '@ant-design/icons';

const { TextArea } = Input;

interface BenchsheetFooterProps {
  notes: string;
  onSave: () => Promise<void>;
  onNotesChange?: (notes: string) => void;
}

/**
 * Footer component for benchsheets with analyst notes and save functionality
 * Following the Preliminary Plan architecture
 */
export const BenchsheetFooter: React.FC<BenchsheetFooterProps> = ({ 
  notes, 
  onSave, 
  onNotesChange 
}) => {
  const [isSaving, setIsSaving] = useState(false);
  const [localNotes, setLocalNotes] = useState(notes);

  const handleSave = async () => {
    setIsSaving(true);
    try {
      await onSave();
    } finally {
      setIsSaving(false);
    }
  };

  const handleNotesChange = (value: string) => {
    setLocalNotes(value);
    onNotesChange?.(value);
  };

  return (
    <Card 
      className="benchsheet-footer" 
      style={{ marginTop: '24px' }}
      title="Analyst Notes"
    >
      <Space direction="vertical" style={{ width: '100%' }}>
        <TextArea
          value={localNotes}
          onChange={(e) => handleNotesChange(e.target.value)}
          placeholder="Enter any additional notes or observations..."
          rows={4}
          style={{
            fontSize: '14px',
            fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif'
          }}
        />
        
        <div style={{ textAlign: 'right' }}>
          <Button 
            type="primary" 
            icon={<SaveOutlined />}
            onClick={handleSave}
            loading={isSaving}
            size="large"
          >
            Save Benchsheet
          </Button>
        </div>
      </Space>
    </Card>
  );
};