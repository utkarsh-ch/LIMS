import React from 'react';
import { useForm, FormProvider, Controller } from 'react-hook-form';
import { Divider } from '@heroui/react';
import { NCCard, NCCardBody } from '../../components/base';
import { NCInput } from '../../components/base/NCInput';
import { NCSelect, SelectItem } from '../../components/base/NCSelect';
import { NCDatePicker } from '../../components/base/NCDatePicker';
import type { DateValue } from '../../components/base/NCDatePicker';
import { NCSwitch } from '../../components/base/NCSwitch';
import { NCButton, NCPrimaryButton, NCSecondaryButton, NCDangerButton, NCGhostButton, NCIconButton } from '../../components/base/NCButton';
import { Trash2, RefreshCw, Download, Save } from 'lucide-react';

interface FormData {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  licenseType: string;
  state: string;
  startDate: DateValue | null;
  endDate: DateValue | null;
  acceptTerms: boolean;
  receiveNotifications: boolean;
  isActive: boolean;
  comments: string;
  password: string;
  confirmPassword: string;
  website: string;
  age: string;
}

const TestAppControls: React.FC = () => {
  const methods = useForm<FormData>({
    defaultValues: {
      firstName: '',
      lastName: '',
      email: '',
      phone: '',
      licenseType: '',
      state: '',
      startDate: null,
      endDate: null,
      acceptTerms: false,
      receiveNotifications: true,
      isActive: true,
      comments: '',
      password: '',
      confirmPassword: '',
      website: '',
      age: ''
    }
  });

  const onSubmit = (data: FormData) => {
    console.log('Form submitted:', data);
    alert('Form submitted! Check console for details.');
  };

  const licenseTypes = [
    { value: 'grower', label: 'Cannabis Grower' },
    { value: 'processor', label: 'Cannabis Processor' },
    { value: 'dispensary', label: 'Dispensary' },
    { value: 'testing', label: 'Testing Facility' },
  ];

  const states = [
    { value: 'OH', label: 'Ohio' },
    { value: 'MI', label: 'Michigan' },
    { value: 'PA', label: 'Pennsylvania' },
    { value: 'IL', label: 'Illinois' },
  ];

  return (
    <div className="w-full">
      <div className="max-w-4xl mx-auto py-8">
        <h1 className="text-3xl font-bold text-center mb-8 text-foreground">NCCP Base Components Test Page</h1>
        
        <NCCard>
          <NCCardBody className="p-6">
            <h2 className="text-xl font-semibold mb-4 text-foreground">Complete Base Components Test</h2>
            <p className="text-default-600 mb-6">
              This form demonstrates all base components: NCInput (with various types), NCSelect, NCDatePicker, NCSwitch, NCCard, and all NCButton variants.
            </p>

          <FormProvider {...methods}>
            <form onSubmit={methods.handleSubmit(onSubmit)} className="space-y-6">
              {/* Name Section */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <Controller
                  name="firstName"
                  control={methods.control}
                  rules={{ required: 'First name is required' }}
                  render={({ field, fieldState: { error } }) => (
                    <NCInput
                      {...field}
                      label="First Name"
                      placeholder="Enter your first name"
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    />
                  )}
                />
                
                <Controller
                  name="lastName"
                  control={methods.control}
                  rules={{ required: 'Last name is required' }}
                  render={({ field, fieldState: { error } }) => (
                    <NCInput
                      {...field}
                      label="Last Name"
                      placeholder="Enter your last name"
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    />
                  )}
                />
              </div>

              <Divider />

              {/* Contact Section */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <Controller
                  name="email"
                  control={methods.control}
                  rules={{
                    required: 'Email is required',
                    pattern: {
                      value: /\S+@\S+\.\S+/,
                      message: 'Please enter a valid email'
                    }
                  }}
                  render={({ field, fieldState: { error } }) => (
                    <NCInput
                      {...field}
                      label="Email"
                      type="email"
                      placeholder="your.email@example.com"
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    />
                  )}
                />
                
                <Controller
                  name="phone"
                  control={methods.control}
                  rules={{
                    pattern: {
                      value: /^[\d\s\-()]+$/,
                      message: 'Please enter a valid phone number'
                    }
                  }}
                  render={({ field, fieldState: { error } }) => (
                    <NCInput
                      {...field}
                      label="Phone Number"
                      placeholder="(555) 123-4567"
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    />
                  )}
                />
              </div>

              <Divider />

              {/* License Section */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <Controller
                  name="licenseType"
                  control={methods.control}
                  rules={{ required: 'License type is required' }}
                  render={({ field, fieldState: { error } }) => (
                    <NCSelect
                      {...field}
                      label="License Type"
                      placeholder="Select a license type"
                      selectedKeys={field.value ? new Set([field.value]) : new Set<string>()}
                      onSelectionChange={(keys) => {
                        const selectedKey = Array.from(keys as Set<string>)[0];
                        field.onChange(selectedKey);
                      }}
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    >
                      {licenseTypes.map((option) => (
                        <SelectItem key={option.value}>
                          {option.label}
                        </SelectItem>
                      ))}
                    </NCSelect>
                  )}
                />
                
                <Controller
                  name="state"
                  control={methods.control}
                  rules={{ required: 'State is required' }}
                  render={({ field, fieldState: { error } }) => (
                    <NCSelect
                      {...field}
                      label="State"
                      placeholder="Select your state"
                      selectedKeys={field.value ? new Set([field.value]) : new Set<string>()}
                      onSelectionChange={(keys) => {
                        const selectedKey = Array.from(keys as Set<string>)[0];
                        field.onChange(selectedKey);
                      }}
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    >
                      {states.map((option) => (
                        <SelectItem key={option.value}>
                          {option.label}
                        </SelectItem>
                      ))}
                    </NCSelect>
                  )}
                />
              </div>

              <Divider />

              {/* Date Section */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <Controller
                  name="startDate"
                  control={methods.control}
                  rules={{ required: 'Start date is required' }}
                  render={({ field, fieldState: { error } }) => (
                    <NCDatePicker
                      {...field}
                      label="Start Date"
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    />
                  )}
                />
                
                <Controller
                  name="endDate"
                  control={methods.control}
                  rules={{ required: 'End date is required' }}
                  render={({ field, fieldState: { error } }) => (
                    <NCDatePicker
                      {...field}
                      label="End Date"
                      isInvalid={!!error}
                      errorMessage={error?.message}
                    />
                  )}
                />
              </div>

              <Divider />

              {/* Switch Section */}
              <div className="space-y-4">
                <Controller
                  name="isActive"
                  control={methods.control}
                  render={({ field: { value, onChange, ...field } }) => (
                    <NCSwitch
                      {...field}
                      isSelected={value}
                      onValueChange={onChange}
                      color="success"
                    >
                      Account Active
                    </NCSwitch>
                  )}
                />
                
                <Controller
                  name="receiveNotifications"
                  control={methods.control}
                  render={({ field: { value, onChange, ...field } }) => (
                    <NCSwitch
                      {...field}
                      isSelected={value}
                      onValueChange={onChange}
                      color="primary"
                    >
                      Receive Email Notifications
                    </NCSwitch>
                  )}
                />
                
                <Controller
                  name="acceptTerms"
                  control={methods.control}
                  rules={{ 
                    validate: (value) => value === true || 'You must accept the terms'
                  }}
                  render={({ field: { value, onChange, ...field }, fieldState: { error } }) => (
                    <div className="flex flex-col gap-1">
                      <NCSwitch
                        {...field}
                        isSelected={value}
                        onValueChange={onChange}
                      >
                        I accept the terms and conditions
                      </NCSwitch>
                      {error && (
                        <span className="text-xs text-danger">{error.message}</span>
                      )}
                    </div>
                  )}
                />
              </div>

              <Divider />

              {/* Additional Input Types Section */}
              <div className="space-y-4">
                <h3 className="text-md font-semibold text-foreground">Additional Input Types</h3>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <Controller
                    name="password"
                    control={methods.control}
                    rules={{ 
                      required: 'Password is required',
                      minLength: {
                        value: 8,
                        message: 'Password must be at least 8 characters'
                      }
                    }}
                    render={({ field, fieldState: { error } }) => (
                      <NCInput
                        {...field}
                        label="Password"
                        type="password"
                        placeholder="Enter password"
                        isInvalid={!!error}
                        errorMessage={error?.message}
                      />
                    )}
                  />
                  
                  <Controller
                    name="confirmPassword"
                    control={methods.control}
                    rules={{ 
                      validate: (value) => 
                        value === methods.getValues('password') || 'Passwords do not match'
                    }}
                    render={({ field, fieldState: { error } }) => (
                      <NCInput
                        {...field}
                        label="Confirm Password"
                        type="password"
                        placeholder="Confirm password"
                        isInvalid={!!error}
                        errorMessage={error?.message}
                      />
                    )}
                  />
                  
                  <Controller
                    name="website"
                    control={methods.control}
                    rules={{
                      pattern: {
                        value: /^(https?:\/\/)?(www\.)?[a-z0-9]+([\-\.]{1}[a-z0-9]+)*\.[a-z]{2,5}(:[0-9]{1,5})?(\/.*)?$/i,
                        message: 'Please enter a valid URL'
                      }
                    }}
                    render={({ field, fieldState: { error } }) => (
                      <NCInput
                        {...field}
                        label="Website"
                        type="url"
                        placeholder="https://example.com"
                        isInvalid={!!error}
                        errorMessage={error?.message}
                      />
                    )}
                  />
                  
                  <Controller
                    name="age"
                    control={methods.control}
                    rules={{
                      min: {
                        value: 18,
                        message: 'Must be at least 18'
                      },
                      max: {
                        value: 120,
                        message: 'Must be less than 120'
                      }
                    }}
                    render={({ field, fieldState: { error } }) => (
                      <NCInput
                        {...field}
                        label="Age"
                        type="number"
                        placeholder="Enter age"
                        isInvalid={!!error}
                        errorMessage={error?.message}
                      />
                    )}
                  />
                </div>
              </div>

              <Divider />

              {/* Comments Section */}
              <Controller
                name="comments"
                control={methods.control}
                render={({ field, fieldState: { error } }) => (
                  <NCInput
                    {...field}
                    label="Comments"
                    placeholder="Any additional comments..."
                    description="Optional: Add any additional information"
                    isInvalid={!!error}
                    errorMessage={error?.message}
                  />
                )}
              />

              {/* Form Actions - Testing all button variants */}
              <div className="space-y-4">
                <h3 className="text-md font-semibold text-foreground">Button Variants</h3>
                
                {/* Primary Actions */}
                <div className="flex gap-4 flex-wrap">
                  <NCPrimaryButton
                    type="submit"
                  >
                    Submit Form
                  </NCPrimaryButton>
                  
                  <NCPrimaryButton
                    type="button"
                    loading={false}
                    startContent={<Save className="w-4 h-4" />}
                  >
                    Save Draft
                  </NCPrimaryButton>
                  
                  <NCSecondaryButton
                    type="button"
                    onPress={() => methods.reset()}
                    startContent={<RefreshCw className="w-4 h-4" />}
                  >
                    Reset Form
                  </NCSecondaryButton>
                </div>
                
                {/* Other Variants */}
                <div className="flex gap-4 flex-wrap">
                  <NCDangerButton
                    type="button"
                    onPress={() => alert('Delete action!')}
                    startContent={<Trash2 className="w-4 h-4" />}
                  >
                    Delete
                  </NCDangerButton>
                  
                  <NCGhostButton
                    type="button"
                    onPress={() => console.log('Current values:', methods.getValues())}
                  >
                    Log Values
                  </NCGhostButton>
                  
                  <NCButton
                    type="button"
                    color="success"
                    onPress={() => alert('Success!')}
                  >
                    Success Action
                  </NCButton>
                  
                  <NCButton
                    type="button"
                    color="warning"
                    variant="flat"
                    onPress={() => alert('Warning!')}
                  >
                    Warning Flat
                  </NCButton>
                </div>
                
                {/* Icon Buttons */}
                <div className="flex gap-4 items-center">
                  <span className="text-sm text-default-600">Icon Buttons:</span>
                  <NCIconButton
                    onPress={() => alert('Refresh!')}
                    color="primary"
                  >
                    <RefreshCw className="w-4 h-4" />
                  </NCIconButton>
                  
                  <NCIconButton
                    onPress={() => alert('Download!')}
                    color="success"
                  >
                    <Download className="w-4 h-4" />
                  </NCIconButton>
                  
                  <NCIconButton
                    onPress={() => alert('Delete!')}
                    color="danger"
                  >
                    <Trash2 className="w-4 h-4" />
                  </NCIconButton>
                </div>
                
                {/* Loading States */}
                <div className="flex gap-4 items-center">
                  <span className="text-sm text-default-600">Loading States:</span>
                  <NCButton
                    loading={true}
                  >
                    Loading...
                  </NCButton>
                  
                  <NCPrimaryButton
                    isLoading={true}
                  >
                    Processing
                  </NCPrimaryButton>
                </div>
                
                {/* Disabled States */}
                <div className="flex gap-4 items-center">
                  <span className="text-sm text-default-600">Disabled States:</span>
                  <NCButton
                    isDisabled={true}
                  >
                    Disabled
                  </NCButton>
                  
                  <NCPrimaryButton
                    isDisabled={true}
                  >
                    Disabled Primary
                  </NCPrimaryButton>
                </div>
              </div>
            </form>
          </FormProvider>
          </NCCardBody>
        </NCCard>

        {/* Display form values for testing */}
        <NCCard className="mt-6">
          <NCCardBody className="p-6">
            <h3 className="text-lg font-semibold mb-3 text-foreground">Form Values (Debug)</h3>
            <pre className="bg-default-100 dark:bg-default-200 p-3 rounded text-sm overflow-auto">
              {JSON.stringify(methods.watch(), null, 2)}
            </pre>
          </NCCardBody>
        </NCCard>
        
        {/* Card Variant Examples */}
        <div className="mt-6 space-y-4">
          <h2 className="text-2xl font-bold text-foreground">NCCard Variants</h2>
          
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <NCCard>
              <NCCardBody>
                <h4 className="font-semibold mb-2">Default Variant (White)</h4>
                <p className="text-default-600">This is a default card with white background. Use this on gray or colored container backgrounds.</p>
              </NCCardBody>
            </NCCard>
            
            <NCCard variant="elevated">
              <NCCardBody>
                <h4 className="font-semibold mb-2">Elevated Variant (Gray)</h4>
                <p className="text-default-600">This is an elevated card with light gray background. Use this on white container backgrounds.</p>
              </NCCardBody>
            </NCCard>
          </div>
        </div>
      </div>
    </div>
  );
};

export default TestAppControls;