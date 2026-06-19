import React from 'react';
import { Phone } from 'lucide-react';
import { NCInput, NCButton } from '../../../components/base';

interface PhoneSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const PhoneSection: React.FC<PhoneSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <Phone className="w-4 h-4 text-default-600" />
        Phone Number
      </h2>
      <NCInput
        type="tel"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Phone Number
      </NCButton>
    </div>
  );
};