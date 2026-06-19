import React from 'react';
import { DollarSign } from 'lucide-react';
import { NCInput, NCButton } from '../../../components/base';

interface SalesTaxSectionProps {
  value: number;
  onChange: (value: number) => void;
  onUpdate: () => void;
}

export const SalesTaxSection: React.FC<SalesTaxSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <DollarSign className="w-4 h-4 text-default-600" />
        Sales Tax
      </h2>
      <p className="text-xs mb-2 text-default-500">
        Your new sales tax will be applied to all new orders.
      </p>
      <NCInput
        type="number"
        value={value.toString()}
        onChange={(e) => onChange(parseFloat(e.target.value) || 0)}
        placeholder="7.5"
        className="mb-2 max-w-20"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Sales Tax
      </NCButton>
    </div>
  );
};