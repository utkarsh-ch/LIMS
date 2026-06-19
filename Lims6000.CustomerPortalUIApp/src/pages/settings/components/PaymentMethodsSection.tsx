import React from 'react';
import { CreditCard } from 'lucide-react';
import { NCTextarea, NCButton } from '../../../components/base';

interface PaymentMethodsSectionProps {
  value: string;
  onChange: (value: string) => void;
  onUpdate: () => void;
}

export const PaymentMethodsSection: React.FC<PaymentMethodsSectionProps> = ({
  value,
  onChange,
  onUpdate
}) => {
  return (
    <div className="border border-divider rounded-lg p-4 bg-content1">
      <h2 className="text-sm font-semibold mb-2 text-foreground flex items-center gap-2">
        <CreditCard className="w-4 h-4 text-default-600" />
        Payment Methods
      </h2>
      <NCTextarea
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder="PayPal, Check, Cash on Delivery, etc."
        minRows={3}
        className="mb-2"
        size="sm"
      />
      <NCButton
        size="sm"
        onPress={onUpdate}
      >
        Update Payment Methods
      </NCButton>
    </div>
  );
};