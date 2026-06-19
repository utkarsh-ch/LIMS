import React from 'react';
import { Mail } from 'lucide-react';
import { NCInput, NCButton } from '../../../components/base';

interface EmailSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const EmailSection: React.FC<EmailSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <Mail className="w-4 h-4 text-default-600" />
        Email
      </h2>
      <NCInput
        type="email"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Email
      </NCButton>
    </div>
  );
};