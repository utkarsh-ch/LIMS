import React from 'react';
import { Building } from 'lucide-react';
import { NCInput, NCButton } from '../../../components/base';

interface OrganizationNameSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const OrganizationNameSection: React.FC<OrganizationNameSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <Building className="w-4 h-4 text-default-600" />
        Organization Name
      </h2>
      <NCInput
        type="text"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Name
      </NCButton>
    </div>
  );
};