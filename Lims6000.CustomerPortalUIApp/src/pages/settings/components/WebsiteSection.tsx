import React from 'react';
import { Globe } from 'lucide-react';
import { NCInput, NCButton } from '../../../components/base';

interface WebsiteSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const WebsiteSection: React.FC<WebsiteSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <Globe className="w-4 h-4 text-default-600" />
        Website Address
      </h2>
      <NCInput
        type="url"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Website
      </NCButton>
    </div>
  );
};