import React, { useState } from 'react';
import { Plus, Edit, Trash2 } from 'lucide-react';
import { NCCard, NCCardBody, NCSwitch, NCButton, NCSecondaryButton } from '../../../components/base';

interface PickupAddress {
  id: number;
  title: string;
  isPrimary: boolean;
  street: string;
  city: string;
  state: string;
  zip: string;
}

interface License {
  id: number;
  licenseId: string;
  type: string;
  description: string;
}

const ClientInfoSettings: React.FC = () => {
  const [emailsEnabled, setEmailsEnabled] = useState(true);
  const [hideContactDetails, setHideContactDetails] = useState(false);
  
  // Mock data - in real app this would come from props or API
  const [pickupAddresses] = useState<PickupAddress[]>([
    {
      id: 1,
      title: 'Cultivation - Northcoast',
      isPrimary: true,
      street: '16064 Beaver Pike',
      city: 'Jackson',
      state: 'OH',
      zip: '45640'
    }
  ]);

  const [licenses] = useState<License[]>([
    {
      id: 1,
      licenseId: 'MMCP C00039',
      type: 'Cultivation',
      description: 'Ohio Cultivation License'
    },
    {
      id: 2,
      licenseId: 'CCC000022-00',
      type: 'Cultivation',
      description: 'Ohio Dual Use Cultivation License'
    }
  ]);

  const handleAddAddress = () => {
    console.log('Add address');
  };

  const handleAddLicense = () => {
    console.log('Add license');
  };

  const handleEditLicense = (licenseId: number) => {
    console.log('Edit license', licenseId);
  };

  const handleDeleteLicense = (licenseId: number) => {
    console.log('Delete license', licenseId);
  };

  return (
    <div className="mt-4 max-w-md mx-auto">
      <NCCard variant="elevated" className="p-5">
        <NCCardBody className="p-0 space-y-5">
          {/* Settings Section */}
          <div className="space-y-4">
            {/* Emails enabled setting */}
            <div className="space-y-2">
              <div className="flex justify-between items-center">
                <span className="text-foreground font-medium">Emails enabled</span>
                <NCSwitch
                  isSelected={emailsEnabled}
                  onValueChange={setEmailsEnabled}
                  color="primary"
                />
              </div>
              <p className="text-sm text-default-500">Client will receive emails</p>
            </div>

            {/* Hide contact details setting */}
            <div className="space-y-2">
              <div className="flex justify-between items-center">
                <span className="text-foreground font-medium">Hide contact details</span>
                <NCSwitch
                  isSelected={hideContactDetails}
                  onValueChange={setHideContactDetails}
                  color="primary"
                />
              </div>
              <p className="text-sm text-default-500">
                Prevents client Street Address, Email and Phone Number from appearing on COAs
              </p>
            </div>
          </div>

          {/* Divider */}
          <hr className="border-divider" />

          {/* Pickup Addresses Section */}
          <div className="space-y-3">
            <div className="flex justify-between items-center">
              <h3 className="text-lg font-semibold text-foreground">Pickup Addresses</h3>
              <NCButton
                size="sm"
                color="primary"
                startContent={<Plus className="w-4 h-4" />}
                onPress={handleAddAddress}
              >
                Add
              </NCButton>
            </div>
            
            {pickupAddresses.map((address) => (
              <NCCard key={address.id} variant="default" className="p-3">
                <div className="space-y-1">
                  <p className="font-semibold text-foreground">{address.title}</p>
                  {address.isPrimary && (
                    <p className="text-sm text-primary font-medium">Primary Address</p>
                  )}
                  <p className="text-sm text-default-600">{address.street}</p>
                  <p className="text-sm text-default-600">
                    {address.city}, {address.state} {address.zip}
                  </p>
                </div>
              </NCCard>
            ))}
          </div>

          {/* Divider */}
          <hr className="border-divider" />

          {/* Licenses Section */}
          <div className="space-y-3">
            <div className="flex justify-between items-center">
              <h3 className="text-lg font-semibold text-foreground">Licenses</h3>
              <NCButton
                size="sm"
                color="primary"
                startContent={<Plus className="w-4 h-4" />}
                onPress={handleAddLicense}
              >
                Add
              </NCButton>
            </div>
            
            {licenses.map((license) => (
              <NCCard key={license.id} variant="default" className="p-3">
                <div className="flex justify-between items-center">
                  <div className="space-y-1">
                    <p className="font-semibold text-foreground">
                      {license.licenseId} ({license.type})
                    </p>
                    <p className="text-sm text-default-500">{license.description}</p>
                  </div>
                  <div className="flex gap-2">
                    <NCSecondaryButton
                      size="sm"
                      startContent={<Edit className="w-3 h-3" />}
                      onPress={() => handleEditLicense(license.id)}
                    >
                      Edit
                    </NCSecondaryButton>
                    <NCButton
                      size="sm"
                      color="danger"
                      variant="flat"
                      startContent={<Trash2 className="w-3 h-3" />}
                      onPress={() => handleDeleteLicense(license.id)}
                    >
                      Delete
                    </NCButton>
                  </div>
                </div>
              </NCCard>
            ))}
          </div>
        </NCCardBody>
      </NCCard>
    </div>
  );
};

export default ClientInfoSettings;