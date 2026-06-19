// Updated: Fixed useEffect issues and applied base components properly
import React, { useState } from 'react';
import { NCModal, ModalContent, ModalHeader, ModalBody, ModalFooter, NCInput, NCSelect, SelectItem, NCTextarea, NCRadioGroup, NCRadio, NCButton } from '../../../components/base';

interface AddressFormData {
  name: string;
  address1: string;
  address2: string;
  city: string;
  state: string;
  zip: string;
  phone: string;
  instructions: string;
  status: string;
}

interface AddAddressModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSave: (data: AddressFormData) => void;
}

export const AddAddressModal: React.FC<AddAddressModalProps> = ({
  isOpen,
  onClose,
  onSave
}) => {
  // Form state
  const [formData, setFormData] = useState<AddressFormData>({
    name: '',
    address1: '',
    address2: '',
    city: '',
    state: 'OH',
    zip: '',
    phone: '',
    instructions: '',
    status: 'published'
  });

  const resetForm = () => {
    setFormData({
      name: '',
      address1: '',
      address2: '',
      city: '',
      state: 'OH',
      zip: '',
      phone: '',
      instructions: '',
      status: 'published'
    });
  };

  const handleSave = () => {
    onSave(formData);
    resetForm();
    onClose();
  };

  const handleCancel = () => {
    resetForm();
    onClose();
  };

  const updateFormData = (field: keyof AddressFormData, value: string) => {
    setFormData(prev => ({ ...prev, [field]: value }));
  };

  return (
    <NCModal isOpen={isOpen} onOpenChange={onClose} size="lg">
      <ModalContent>
        <ModalHeader className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold text-foreground">Add Address</h2>
            <p className="text-sm text-default-500">Please enter the address details</p>
          </div>
        </ModalHeader>
        
        <ModalBody className="space-y-4">
          <NCInput
            label="Name"
            value={formData.name}
            onChange={(e) => updateFormData('name', e.target.value)}
            isRequired
          />
          
          <NCInput
            label="Address Line 1"
            value={formData.address1}
            onChange={(e) => updateFormData('address1', e.target.value)}
            isRequired
          />
          
          <NCInput
            label="Address Line 2"
            value={formData.address2}
            onChange={(e) => updateFormData('address2', e.target.value)}
            placeholder="Optional"
          />
          
          <div className="grid grid-cols-3 gap-2">
            <NCInput
              label="City"
              value={formData.city}
              onChange={(e) => updateFormData('city', e.target.value)}
              isRequired
            />
            <NCSelect
              label="State"
              selectedKeys={new Set([formData.state])}
              onSelectionChange={(keys) => {
                const selectedState = Array.from(keys as Set<string>)[0];
                if (selectedState) updateFormData('state', selectedState);
              }}
            >
              <SelectItem key="OH">OH</SelectItem>
              <SelectItem key="PA">PA</SelectItem>
              <SelectItem key="MI">MI</SelectItem>
            </NCSelect>
            <NCInput
              label="Zip/Postal Code"
              value={formData.zip}
              onChange={(e) => updateFormData('zip', e.target.value)}
              isRequired
            />
          </div>
          
          <div>
            <label className="block text-sm font-medium text-foreground mb-2">Phone Number</label>
            <div className="flex gap-2">
              <div className="flex items-center px-3 py-2 bg-content2 border border-divider rounded-md text-sm text-default-600">
                🇺🇸 +1
              </div>
              <NCInput
                value={formData.phone}
                onChange={(e) => updateFormData('phone', e.target.value)}
                className="flex-1"
                placeholder="Phone number"
              />
            </div>
          </div>
          
          <NCTextarea
            label="Instructions"
            value={formData.instructions}
            onChange={(e) => updateFormData('instructions', e.target.value)}
            placeholder="Additional Instructions (optional)"
            minRows={3}
          />
          
          <div>
            <label className="block text-sm font-medium text-foreground mb-2">Status</label>
            <p className="text-sm text-default-500 mb-3">
              Determines if this address is visible when creating an order.
            </p>
            <NCRadioGroup
              value={formData.status}
              onValueChange={(value) => updateFormData('status', value)}
            >
              <NCRadio value="published">Published</NCRadio>
              <NCRadio value="unpublished">Unpublished</NCRadio>
            </NCRadioGroup>
          </div>
        </ModalBody>
        
        <ModalFooter>
          <NCButton
            variant="flat"
            onPress={handleCancel}
          >
            Cancel
          </NCButton>
          <NCButton
            color="primary"
            onPress={handleSave}
          >
            Save
          </NCButton>
        </ModalFooter>
      </ModalContent>
    </NCModal>
  );
};