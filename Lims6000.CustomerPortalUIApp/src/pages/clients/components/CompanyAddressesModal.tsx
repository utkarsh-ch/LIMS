import { useState } from 'react';
import { X } from 'lucide-react';
import { NCButton, NCSecondaryButton, NCInput, NCSelect, NCTextarea } from '../../../components/base';
import { SelectItem } from '@heroui/react';

interface CompanyAddressesModalProps {
  isOpen: boolean;
  onOpenChange: (open: boolean) => void;
  clientData?: {
    name: string;
    contactAddress: string;
    pickupAddress: string;
    phone: string;
    email: string;
  };
  onSave: (data: AddressFormData) => void;
}

interface AddressFormData {
  name: string;
  status: string;
  addressLine1: string;
  addressLine2: string;
  city: string;
  phoneNumber: string;
  zipCode: string;
  state: string;
  additionalInstructions: string;
}

const US_STATES = [
  { value: 'AL', label: 'Alabama' },
  { value: 'AK', label: 'Alaska' },
  { value: 'AZ', label: 'Arizona' },
  { value: 'AR', label: 'Arkansas' },
  { value: 'CA', label: 'California' },
  { value: 'CO', label: 'Colorado' },
  { value: 'CT', label: 'Connecticut' },
  { value: 'DE', label: 'Delaware' },
  { value: 'FL', label: 'Florida' },
  { value: 'GA', label: 'Georgia' },
  { value: 'HI', label: 'Hawaii' },
  { value: 'ID', label: 'Idaho' },
  { value: 'IL', label: 'Illinois' },
  { value: 'IN', label: 'Indiana' },
  { value: 'IA', label: 'Iowa' },
  { value: 'KS', label: 'Kansas' },
  { value: 'KY', label: 'Kentucky' },
  { value: 'LA', label: 'Louisiana' },
  { value: 'ME', label: 'Maine' },
  { value: 'MD', label: 'Maryland' },
  { value: 'MA', label: 'Massachusetts' },
  { value: 'MI', label: 'Michigan' },
  { value: 'MN', label: 'Minnesota' },
  { value: 'MS', label: 'Mississippi' },
  { value: 'MO', label: 'Missouri' },
  { value: 'MT', label: 'Montana' },
  { value: 'NE', label: 'Nebraska' },
  { value: 'NV', label: 'Nevada' },
  { value: 'NH', label: 'New Hampshire' },
  { value: 'NJ', label: 'New Jersey' },
  { value: 'NM', label: 'New Mexico' },
  { value: 'NY', label: 'New York' },
  { value: 'NC', label: 'North Carolina' },
  { value: 'ND', label: 'North Dakota' },
  { value: 'OH', label: 'Ohio' },
  { value: 'OK', label: 'Oklahoma' },
  { value: 'OR', label: 'Oregon' },
  { value: 'PA', label: 'Pennsylvania' },
  { value: 'RI', label: 'Rhode Island' },
  { value: 'SC', label: 'South Carolina' },
  { value: 'SD', label: 'South Dakota' },
  { value: 'TN', label: 'Tennessee' },
  { value: 'TX', label: 'Texas' },
  { value: 'UT', label: 'Utah' },
  { value: 'VT', label: 'Vermont' },
  { value: 'VA', label: 'Virginia' },
  { value: 'WA', label: 'Washington' },
  { value: 'WV', label: 'West Virginia' },
  { value: 'WI', label: 'Wisconsin' },
  { value: 'WY', label: 'Wyoming' }
];

const STATUS_OPTIONS = [
  { value: 'active', label: 'Active' },
  { value: 'inactive', label: 'Inactive' },
  { value: 'pending', label: 'Pending' }
];

export const CompanyAddressesModal: React.FC<CompanyAddressesModalProps> = ({
  isOpen,
  onOpenChange,
  clientData,
  onSave
}) => {
  const [activeTab, setActiveTab] = useState<'contact' | 'pickup'>('contact');
  const [formData, setFormData] = useState<AddressFormData>({
    name: clientData?.name || '',
    status: 'active',
    addressLine1: '',
    addressLine2: '',
    city: '',
    phoneNumber: clientData?.phone || '',
    zipCode: '',
    state: '',
    additionalInstructions: ''
  });

  const handleInputChange = (field: keyof AddressFormData, value: string) => {
    setFormData(prev => ({
      ...prev,
      [field]: value
    }));
  };

  const handleSave = () => {
    onSave(formData);
    onOpenChange(false);
  };

  const handleCancel = () => {
    onOpenChange(false);
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black bg-opacity-40 flex items-center justify-center z-50">
      <div className="bg-content1 w-full max-w-2xl rounded-xl shadow-lg p-6 relative mx-4">
        {/* Header */}
        <div className="flex justify-between items-start mb-4">
          <div>
            <h2 className="text-lg font-semibold text-foreground">Company Addresses</h2>
            <p className="text-sm text-default-500">Official company address and pickup location</p>
          </div>
          <button 
            onClick={handleCancel}
            className="text-default-400 hover:text-foreground text-xl leading-none"
          >
            <X className="w-5 h-5" />
          </button>
        </div>

        {/* Tabs */}
        <div className="flex border border-divider rounded-lg overflow-hidden mb-6">
          <button 
            onClick={() => setActiveTab('contact')}
            className={`w-1/2 py-2 text-sm font-medium border-r border-divider ${
              activeTab === 'contact' 
                ? 'bg-default-100 text-foreground' 
                : 'text-default-500 hover:text-foreground'
            }`}
          >
            Contact Address
          </button>
          <button 
            onClick={() => setActiveTab('pickup')}
            className={`w-1/2 py-2 text-sm font-medium ${
              activeTab === 'pickup' 
                ? 'bg-default-100 text-foreground' 
                : 'text-default-500 hover:text-foreground'
            }`}
          >
            Pickup Address
          </button>
        </div>

        {/* Form */}
        <div className="grid grid-cols-2 gap-4 text-sm">
          <div>
            <label className="block text-default-600 mb-1">Name</label>
            <NCInput
              placeholder="Enter name"
              value={formData.name}
              onChange={(e) => handleInputChange('name', e.target.value)}
            />
          </div>
          <div>
            <label className="block text-default-600 mb-1">Status</label>
            <NCSelect
              placeholder="Select..."
              selectedKeys={formData.status ? new Set([formData.status]) : new Set()}
              onSelectionChange={(keys) => {
                const selectedKey = Array.from(keys as Set<string>)[0];
                if (selectedKey) handleInputChange('status', selectedKey);
              }}
            >
              {STATUS_OPTIONS.map((option) => (
                <SelectItem key={option.value}>
                  {option.label}
                </SelectItem>
              ))}
            </NCSelect>
          </div>
          <div>
            <label className="block text-default-600 mb-1">Address Line 1</label>
            <NCInput
              placeholder="Enter address"
              value={formData.addressLine1}
              onChange={(e) => handleInputChange('addressLine1', e.target.value)}
            />
          </div>
          <div>
            <label className="block text-default-600 mb-1">Address Line 2</label>
            <NCInput
              placeholder="Enter address"
              value={formData.addressLine2}
              onChange={(e) => handleInputChange('addressLine2', e.target.value)}
            />
          </div>
          <div>
            <label className="block text-default-600 mb-1">City</label>
            <NCInput
              placeholder="Enter city"
              value={formData.city}
              onChange={(e) => handleInputChange('city', e.target.value)}
            />
          </div>
          <div>
            <label className="block text-default-600 mb-1">Phone Number</label>
            <NCInput
              placeholder="Enter phone number"
              value={formData.phoneNumber}
              onChange={(e) => handleInputChange('phoneNumber', e.target.value)}
            />
          </div>
          <div>
            <label className="block text-default-600 mb-1">Zip Code</label>
            <NCInput
              placeholder="Enter zip code"
              value={formData.zipCode}
              onChange={(e) => handleInputChange('zipCode', e.target.value)}
            />
          </div>
          <div>
            <label className="block text-default-600 mb-1">State</label>
            <NCSelect
              placeholder="Select..."
              selectedKeys={formData.state ? new Set([formData.state]) : new Set()}
              onSelectionChange={(keys) => {
                const selectedKey = Array.from(keys as Set<string>)[0];
                if (selectedKey) handleInputChange('state', selectedKey);
              }}
            >
              {US_STATES.map((state) => (
                <SelectItem key={state.value}>
                  {state.label}
                </SelectItem>
              ))}
            </NCSelect>
          </div>
          <div className="col-span-2">
            <label className="block text-default-600 mb-1">Additional Instructions</label>
            <NCTextarea
              placeholder="Start typing..."
              minRows={2}
              value={formData.additionalInstructions}
              onChange={(e) => handleInputChange('additionalInstructions', e.target.value)}
            />
          </div>
        </div>

        {/* Footer Buttons */}
        <div className="flex justify-end gap-2 mt-6">
          <NCSecondaryButton onPress={handleCancel}>
            Cancel
          </NCSecondaryButton>
          <NCButton 
            color="success" 
            variant="flat"
            onPress={handleSave}
          >
            Save Details
          </NCButton>
        </div>
      </div>
    </div>
  );
};