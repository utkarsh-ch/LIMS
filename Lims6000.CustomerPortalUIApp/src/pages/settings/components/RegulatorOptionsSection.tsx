import React from 'react';
import { FileText } from 'lucide-react';
import { NCCheckbox, NCButton } from '../../../components/base';

interface RegulatorOptionsSectionProps {
  submitByDefault: boolean;
  onChange: (value: boolean) => void;
  onUpdate: () => void;
}

export const RegulatorOptionsSection: React.FC<RegulatorOptionsSectionProps> = ({
  submitByDefault,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <FileText className="w-4 h-4 text-default-600" />
        Regulator Options
      </h2>
      <NCCheckbox
        isSelected={submitByDefault}
        onValueChange={onChange}
        className="mb-2"
      >
        <span className="text-foreground text-sm">Submit to regulator by default when completing order</span>
      </NCCheckbox>
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Regulator Options
      </NCButton>
    </div>
  );
};