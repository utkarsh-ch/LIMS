import React from 'react';
import { Calculator } from 'lucide-react';
import { NCCheckbox, NCButton } from '../../../components/base';

interface InvoiceOptionsSectionProps {
  showInvoices: boolean;
  onChange: (value: boolean) => void;
  onUpdate: () => void;
}

export const InvoiceOptionsSection: React.FC<InvoiceOptionsSectionProps> = ({
  showInvoices,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <Calculator className="w-4 h-4 text-default-600" />
        Invoice Options
      </h2>
      <NCCheckbox
        isSelected={showInvoices}
        onValueChange={onChange}
        className="mb-2"
      >
        <span className="text-foreground text-sm">Show invoices on orders and emails</span>
      </NCCheckbox>
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Invoice Options
      </NCButton>
    </div>
  );
};