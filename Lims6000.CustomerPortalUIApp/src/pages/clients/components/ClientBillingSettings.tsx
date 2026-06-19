import React, { useState } from 'react';
import { NCCard, NCCardBody, NCInput, NCButton, NCSecondaryButton } from '../../../components/base';

const ClientBillingSettings: React.FC = () => {
  const [discountPercentage, setDiscountPercentage] = useState<string>('0');
  
  const handleDiscountChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    // Only allow numbers and empty string
    if (value === '' || /^\d+$/.test(value)) {
      setDiscountPercentage(value);
    }
  };

  const handleCancel = () => {
    setDiscountPercentage('0');
  };

  const handleSave = () => {
    console.log('Save discount:', discountPercentage);
    // In real app, this would call an API to save the discount
  };

  const handleLinkQuickBooks = () => {
    console.log('Link QuickBooks customer');
    // In real app, this would open QuickBooks integration modal
  };

  return (
    <div className="mt-4 max-w-md mx-auto">
      <NCCard variant="elevated" className="p-5">
        <NCCardBody className="p-0 space-y-6">
          {/* Discount Section */}
          <div className="space-y-4">
            <h3 className="text-lg font-semibold text-foreground">Discount</h3>
            
            <div className="flex justify-between items-center">
              <div className="space-y-1">
                <p className="font-medium text-foreground">Flat (%)</p>
                <span className="text-sm text-default-500">
                  Applies a flat % discount to all orders.
                </span>
              </div>
              
              <div className="flex items-center bg-content2 border border-divider rounded-md px-3 py-2">
                <NCInput
                  type="number"
                  value={discountPercentage}
                  onChange={handleDiscountChange}
                  placeholder="0"
                  variant="flat"
                  size="sm"
                  className="w-16 text-right"
                  classNames={{
                    input: "text-right bg-transparent border-none",
                    inputWrapper: "bg-transparent shadow-none"
                  }}
                  min="0"
                  max="100"
                />
                <span className="text-default-500 ml-1">%</span>
              </div>
            </div>
            
            <div className="flex justify-end gap-2 pt-2">
              <NCSecondaryButton size="sm" onPress={handleCancel}>
                Cancel
              </NCSecondaryButton>
              <NCButton size="sm" color="primary" onPress={handleSave}>
                Save
              </NCButton>
            </div>
          </div>

          {/* Divider */}
          <hr className="border-divider" />

          {/* QuickBooks Section */}
          <div className="space-y-4">
            <div className="space-y-2">
              <h3 className="text-lg font-semibold text-foreground">QuickBooks</h3>
              <p className="text-sm text-default-500">
                Manage QuickBooks settings for this client.
              </p>
            </div>
            
            <div className="flex items-center justify-between">
              <div className="space-y-1">
                <p className="font-medium text-foreground">Customer</p>
                <p className="text-sm text-default-500">
                  View or change the QuickBooks customer linked to this client.
                </p>
              </div>
              
              <NCSecondaryButton 
                size="sm" 
                variant="bordered"
                onPress={handleLinkQuickBooks}
              >
                Link
              </NCSecondaryButton>
            </div>
          </div>
        </NCCardBody>
      </NCCard>
    </div>
  );
};

export default ClientBillingSettings;