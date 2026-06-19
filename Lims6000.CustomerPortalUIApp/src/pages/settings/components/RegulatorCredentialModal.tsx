import React, { useState, useEffect } from 'react';
import { NCModal, ModalContent, ModalHeader, ModalBody, ModalFooter, NCInput, NCSelect, SelectItem, NCButton } from '../../../components/base';

interface RegulatorFormData {
  displayName: string;
  licenseNumber: string;
  apiKey: string;
  userType: string;
}

interface RegulatorCredentialModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSave: (data: RegulatorFormData) => void;
  credentialData?: RegulatorFormData | null;
  mode: 'add' | 'edit';
}

export const RegulatorCredentialModal: React.FC<RegulatorCredentialModalProps> = ({
  isOpen,
  onClose,
  onSave,
  credentialData,
  mode
}) => {
  const [formData, setFormData] = useState<RegulatorFormData>({
    displayName: '',
    licenseNumber: '',
    apiKey: '',
    userType: 'Standard'
  });

  useEffect(() => {
    if (credentialData && mode === 'edit') {
      setFormData(credentialData);
    } else {
      setFormData({
        displayName: '',
        licenseNumber: '',
        apiKey: '',
        userType: 'Standard'
      });
    }
  }, [credentialData, mode, isOpen]);

  const handleSave = () => {
    if (!formData.displayName.trim() || !formData.licenseNumber.trim() || !formData.apiKey.trim()) {
      return;
    }
    onSave(formData);
    onClose();
  };

  const handleCancel = () => {
    setFormData({
      displayName: '',
      licenseNumber: '',
      apiKey: '',
      userType: 'Standard'
    });
    onClose();
  };

  const updateFormData = (field: keyof RegulatorFormData, value: string) => {
    setFormData(prev => ({ ...prev, [field]: value }));
  };

  return (
    <NCModal 
      isOpen={isOpen} 
      onOpenChange={onClose} 
      size="md"
      classNames={{
        body: "py-6",
        backdrop: "bg-black/50 backdrop-blur-sm",
        base: "border border-divider bg-content1 dark:bg-content1",
        header: "border-b border-divider",
        footer: "border-t border-divider",
        closeButton: "hover:bg-default/5 active:bg-default/10"
      }}
    >
      <ModalContent className="bg-content1 text-foreground">
        <ModalHeader className="flex flex-col gap-1">
          <h2 className="text-lg font-semibold text-foreground">
            {mode === 'add' ? 'Add New Regulator Credential' : 'Edit Regulator Credential'}
          </h2>
          <p className="text-sm text-default-500">
            {mode === 'add' 
              ? 'Enter the regulator API credentials for state compliance reporting.'
              : 'Update the regulator credential information below.'}
          </p>
        </ModalHeader>
        
        <ModalBody className="space-y-4">
          <NCInput
            label="Display Name"
            value={formData.displayName}
            onChange={(e) => updateFormData('displayName', e.target.value)}
            placeholder="e.g., Dan Morrison"
            isRequired
            classNames={{
              label: "text-foreground",
              input: "text-foreground",
              inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
            }}
          />
          
          <NCInput
            label="License Number"
            value={formData.licenseNumber}
            onChange={(e) => updateFormData('licenseNumber', e.target.value)}
            placeholder="e.g., MMCPL00010"
            isRequired
            classNames={{
              label: "text-foreground",
              input: "text-foreground",
              inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
            }}
          />
          
          <NCSelect
            label="User Type"
            selectedKeys={new Set([formData.userType])}
            onSelectionChange={(keys) => {
              const selectedType = Array.from(keys as Set<string>)[0];
              if (selectedType) updateFormData('userType', selectedType);
            }}
            classNames={{
              label: "text-foreground",
              value: "text-foreground",
              trigger: "bg-content2 data-[hover=true]:bg-content3",
            }}
          >
            <SelectItem key="Standard" className="text-foreground">Standard</SelectItem>
            <SelectItem key="Dual Use" className="text-foreground">Dual Use</SelectItem>
            <SelectItem key="Admin" className="text-foreground">Admin</SelectItem>
          </NCSelect>
          
          <NCInput
            label="API Key"
            value={formData.apiKey}
            onChange={(e) => updateFormData('apiKey', e.target.value)}
            placeholder="Enter API key"
            type="password"
            isRequired
            classNames={{
              label: "text-foreground",
              input: "text-foreground",
              inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
            }}
          />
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
            isDisabled={!formData.displayName.trim() || !formData.licenseNumber.trim() || !formData.apiKey.trim()}
          >
            {mode === 'add' ? 'Add Credential' : 'Save Changes'}
          </NCButton>
        </ModalFooter>
      </ModalContent>
    </NCModal>
  );
};