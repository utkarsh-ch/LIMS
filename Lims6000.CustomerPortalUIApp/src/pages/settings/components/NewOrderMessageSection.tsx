import React from 'react';
import { FileEdit } from 'lucide-react';
import { NCTextarea, NCButton } from '../../../components/base';

interface NewOrderMessageSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const NewOrderMessageSection: React.FC<NewOrderMessageSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <FileEdit className="w-4 h-4 text-default-600" />
        New Order Message
      </h2>
      <NCTextarea
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder="This message will be shown to all clients..."
        minRows={3}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update New Order Message
      </NCButton>
    </div>
  );
};