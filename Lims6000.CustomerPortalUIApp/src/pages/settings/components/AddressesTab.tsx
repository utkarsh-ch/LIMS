// Updated: Fixed useEffect issues and applied base components
import React, { useState } from 'react';
import { AddAddressModal } from './AddAddressModal';
import { NCInput, NCSelect, SelectItem, NCButton, NCCheckbox, NCCard, NCCardHeader, NCCardBody } from '../../../components/base';

interface AddressesTabProps {}

export const AddressesTab: React.FC<AddressesTabProps> = () => {
  const [addModalOpen, setAddModalOpen] = useState(false);
  
  // Primary address form state
  const [address1, setAddress1] = useState('10100 Wellman Road');
  const [address2, setAddress2] = useState('');
  const [city, setCity] = useState('Streetsboro');
  const [state, setState] = useState('OH');
  const [zip, setZip] = useState('44241');
  const [dropoffAvailable, setDropoffAvailable] = useState(false);

  // DropOff address form state
  const [dropoffName, setDropoffName] = useState('');
  const [dropoffAddress, setDropoffAddress] = useState('');
  const [dropoffCity, setDropoffCity] = useState('');
  const [dropoffState, setDropoffState] = useState('');
  const [dropoffZip, setDropoffZip] = useState('');
  const [dropoffCountry, setDropoffCountry] = useState('US');
  const [dropoffPhone, setDropoffPhone] = useState('');
  const [dropoffStatus, setDropoffStatus] = useState('active');

  const handleSave = () => {
    console.log('Saving primary address:', {
      address1,
      address2,
      city,
      state,
      zip,
      dropoffAvailable
    });
    // TODO: API call to save address
  };

  const handleSaveDropoff = () => {
    console.log('Saving dropoff address:', {
      name: dropoffName,
      address: dropoffAddress,
      city: dropoffCity,
      state: dropoffState,
      zip: dropoffZip,
      country: dropoffCountry,
      phone: dropoffPhone,
      status: dropoffStatus
    });
    // TODO: API call to save dropoff address
  };

  
  const handleSaveNewAddress = (addressData: any) => {
    console.log('Saving new dropoff address:', addressData);
    // TODO: API call to save new address
  };

  return (
    <>
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 h-fit bg-transparent">
        
        {/* Primary Address Section */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">Primary Address</h3>
          </NCCardHeader>
          <NCCardBody>
            
            <div className="space-y-4">
              <NCInput
                label="Address Line 1"
                value={address1}
                onChange={(e) => setAddress1(e.target.value)}
                isRequired
              />
              
              <NCInput
                label="Address Line 2"
                value={address2}
                onChange={(e) => setAddress2(e.target.value)}
                placeholder="Optional"
              />
              
              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div className="md:col-span-1">
                  <NCInput
                    label="City"
                    value={city}
                    onChange={(e) => setCity(e.target.value)}
                    isRequired
                  />
                </div>
                <div>
                  <NCSelect
                    label="State"
                    selectedKeys={new Set([state])}
                    onSelectionChange={(keys) => {
                      const selectedState = Array.from(keys as Set<string>)[0];
                      if (selectedState) setState(selectedState);
                    }}
                  >
                    <SelectItem key="OH">OH</SelectItem>
                    <SelectItem key="PA">PA</SelectItem>
                    <SelectItem key="MI">MI</SelectItem>
                  </NCSelect>
                </div>
                <div>
                  <NCInput
                    label="Zip/Postal Code"
                    value={zip}
                    onChange={(e) => setZip(e.target.value)}
                    isRequired
                  />
                </div>
              </div>
              
              <NCButton
                color="primary"
                onPress={handleSave}
              >
                Update Address
              </NCButton>
            </div>
          </NCCardBody>
        </NCCard>

        {/* DropOff Addresses Section */}
        <NCCard>
          <NCCardHeader>
            <h3 className="text-lg font-semibold text-foreground">DropOff Addresses</h3>
          </NCCardHeader>
          <NCCardBody>
            
            <div className="space-y-4">
              <NCCheckbox
                isSelected={dropoffAvailable}
                onValueChange={setDropoffAvailable}
              >
                <div>
                  <span className="font-semibold text-foreground">Drop-off available</span>
                  <p className="text-sm text-default-500 mt-1">
                    Allow clients to place orders for drop-off.
                  </p>
                </div>
              </NCCheckbox>

              <div className="space-y-4">
                <NCInput
                  label="Location Name"
                  value={dropoffName}
                  onChange={(e) => setDropoffName(e.target.value)}
                  placeholder="Enter location name"
                  isRequired
                />
                
                <NCInput
                  label="Address"
                  value={dropoffAddress}
                  onChange={(e) => setDropoffAddress(e.target.value)}
                  placeholder="Enter street address"
                  isRequired
                />
                
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <NCInput
                    label="City"
                    value={dropoffCity}
                    onChange={(e) => setDropoffCity(e.target.value)}
                    placeholder="Enter city"
                    isRequired
                  />
                  <NCSelect
                    label="State"
                    placeholder="Select state"
                    selectedKeys={dropoffState ? new Set([dropoffState]) : new Set<string>()}
                    onSelectionChange={(keys) => {
                      const selectedState = Array.from(keys as Set<string>)[0];
                      setDropoffState(selectedState || '');
                    }}
                  >
                    <SelectItem key="AL">Alabama</SelectItem>
                    <SelectItem key="AK">Alaska</SelectItem>
                    <SelectItem key="AZ">Arizona</SelectItem>
                    <SelectItem key="AR">Arkansas</SelectItem>
                    <SelectItem key="CA">California</SelectItem>
                    <SelectItem key="CO">Colorado</SelectItem>
                    <SelectItem key="CT">Connecticut</SelectItem>
                    <SelectItem key="DE">Delaware</SelectItem>
                    <SelectItem key="FL">Florida</SelectItem>
                    <SelectItem key="GA">Georgia</SelectItem>
                    <SelectItem key="HI">Hawaii</SelectItem>
                    <SelectItem key="ID">Idaho</SelectItem>
                    <SelectItem key="IL">Illinois</SelectItem>
                    <SelectItem key="IN">Indiana</SelectItem>
                    <SelectItem key="IA">Iowa</SelectItem>
                    <SelectItem key="KS">Kansas</SelectItem>
                    <SelectItem key="KY">Kentucky</SelectItem>
                    <SelectItem key="LA">Louisiana</SelectItem>
                    <SelectItem key="ME">Maine</SelectItem>
                    <SelectItem key="MD">Maryland</SelectItem>
                    <SelectItem key="MA">Massachusetts</SelectItem>
                    <SelectItem key="MI">Michigan</SelectItem>
                    <SelectItem key="MN">Minnesota</SelectItem>
                    <SelectItem key="MS">Mississippi</SelectItem>
                    <SelectItem key="MO">Missouri</SelectItem>
                    <SelectItem key="MT">Montana</SelectItem>
                    <SelectItem key="NE">Nebraska</SelectItem>
                    <SelectItem key="NV">Nevada</SelectItem>
                    <SelectItem key="NH">New Hampshire</SelectItem>
                    <SelectItem key="NJ">New Jersey</SelectItem>
                    <SelectItem key="NM">New Mexico</SelectItem>
                    <SelectItem key="NY">New York</SelectItem>
                    <SelectItem key="NC">North Carolina</SelectItem>
                    <SelectItem key="ND">North Dakota</SelectItem>
                    <SelectItem key="OH">Ohio</SelectItem>
                    <SelectItem key="OK">Oklahoma</SelectItem>
                    <SelectItem key="OR">Oregon</SelectItem>
                    <SelectItem key="PA">Pennsylvania</SelectItem>
                    <SelectItem key="RI">Rhode Island</SelectItem>
                    <SelectItem key="SC">South Carolina</SelectItem>
                    <SelectItem key="SD">South Dakota</SelectItem>
                    <SelectItem key="TN">Tennessee</SelectItem>
                    <SelectItem key="TX">Texas</SelectItem>
                    <SelectItem key="UT">Utah</SelectItem>
                    <SelectItem key="VT">Vermont</SelectItem>
                    <SelectItem key="VA">Virginia</SelectItem>
                    <SelectItem key="WA">Washington</SelectItem>
                    <SelectItem key="WV">West Virginia</SelectItem>
                    <SelectItem key="WI">Wisconsin</SelectItem>
                    <SelectItem key="WY">Wyoming</SelectItem>
                  </NCSelect>
                </div>
                
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <NCInput
                    label="Zip Code"
                    value={dropoffZip}
                    onChange={(e) => setDropoffZip(e.target.value)}
                    placeholder="Enter zip code"
                    isRequired
                  />
                  <NCSelect
                    label="Country"
                    selectedKeys={new Set([dropoffCountry])}
                    onSelectionChange={(keys) => {
                      const selectedCountry = Array.from(keys as Set<string>)[0];
                      if (selectedCountry) setDropoffCountry(selectedCountry);
                    }}
                  >
                    <SelectItem key="US">United States</SelectItem>
                    <SelectItem key="CA">Canada</SelectItem>
                    <SelectItem key="MX">Mexico</SelectItem>
                  </NCSelect>
                </div>
                
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <NCInput
                    label="Phone Number"
                    value={dropoffPhone}
                    onChange={(e) => setDropoffPhone(e.target.value)}
                    placeholder="Enter phone number"
                    type="tel"
                  />
                  <NCSelect
                    label="Status"
                    selectedKeys={new Set([dropoffStatus])}
                    onSelectionChange={(keys) => {
                      const selectedStatus = Array.from(keys as Set<string>)[0];
                      if (selectedStatus) setDropoffStatus(selectedStatus);
                    }}
                  >
                    <SelectItem key="active">Active</SelectItem>
                    <SelectItem key="inactive">Inactive</SelectItem>
                    <SelectItem key="temporarily_closed">Temporarily Closed</SelectItem>
                  </NCSelect>
                </div>

                <NCButton
                  color="primary"
                  onPress={handleSaveDropoff}
                  className="w-full"
                >
                  Save Changes
                </NCButton>
              </div>
            </div>
          </NCCardBody>
        </NCCard>

      </div>
      
      {/* Add Address Modal */}
      <AddAddressModal
        isOpen={addModalOpen}
        onClose={() => setAddModalOpen(false)}
        onSave={handleSaveNewAddress}
      />
    </>
  );
};