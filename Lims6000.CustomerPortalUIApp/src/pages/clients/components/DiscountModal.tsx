import { useState } from 'react';
import { X } from 'lucide-react';
import { NCButton, NCSecondaryButton, NCInput } from '../../../components/base';

interface DiscountModalProps {
  isOpen: boolean;
  onOpenChange: (open: boolean) => void;
  onSave: (discountData: DiscountData) => void;
}

interface DiscountData {
  flatPercent: number;
}

export const DiscountModal: React.FC<DiscountModalProps> = ({
  isOpen,
  onOpenChange,
  onSave
}) => {
  const [flatPercent, setFlatPercent] = useState<string>('');

  const handleSave = () => {
    const discountValue = parseFloat(flatPercent) || 0;
    onSave({ flatPercent: discountValue });
    onOpenChange(false);
    setFlatPercent('');
  };

  const handleCancel = () => {
    onOpenChange(false);
    setFlatPercent('');
  };

  const handlePercentChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    // Allow numbers with up to 4 decimal places
    if (value === '' || /^\d*\.?\d{0,4}$/.test(value)) {
      setFlatPercent(value);
    }
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black bg-opacity-40 flex items-center justify-center z-50">
      <div className="bg-content1 w-full max-w-sm rounded-xl shadow-lg p-6 relative mx-4">
        {/* Header */}
        <div className="flex justify-between items-start mb-4">
          <div>
            <h2 className="text-lg font-semibold text-foreground">Discount</h2>
            <p className="text-sm text-default-500">Deduction from total order amount</p>
          </div>
          <button 
            onClick={handleCancel}
            className="text-default-400 hover:text-foreground text-xl leading-none"
          >
            <X className="w-5 h-5" />
          </button>
        </div>
        
        {/* Input Field */}
        <div className="mb-6">
          <label className="block text-sm text-foreground mb-1">Flat %</label>
          <div className="relative">
            <NCInput
              type="number"
              placeholder="0.0000"
              step="0.0001"
              value={flatPercent}
              onChange={handlePercentChange}
              className="pr-10"
            />
            <span className="absolute right-3 top-2.5 text-default-400 text-sm">%</span>
          </div>
        </div>
        
        {/* Buttons */}
        <div className="flex justify-end gap-2">
          <NCSecondaryButton onPress={handleCancel}>
            Cancel
          </NCSecondaryButton>
          <NCButton 
            color="success" 
            variant="flat"
            onPress={handleSave}
          >
            Save Discount
          </NCButton>
        </div>
      </div>
    </div>
  );
};