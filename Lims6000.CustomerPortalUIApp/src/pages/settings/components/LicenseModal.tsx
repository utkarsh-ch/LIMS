import React, { useState, useEffect } from 'react';
import { NCModal, ModalContent, ModalHeader, ModalBody, ModalFooter, NCInput, NCSelect, SelectItem, NCButton } from '../../../components/base';

interface LicenseFormData {
  designation: string;
  type: string;
  licenseNumber: string;
  nickname: string;
}

interface LicenseModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSave: (data: LicenseFormData) => void;
  licenseData?: LicenseFormData | null;
  mode: 'add' | 'edit';
}

export const LicenseModal: React.FC<LicenseModalProps> = ({
  isOpen,
  onClose,
  onSave,
  licenseData,
  mode
}) => {
  const [formData, setFormData] = useState<LicenseFormData>({
    designation: 'Medical',
    type: 'Testing',
    licenseNumber: '',
    nickname: ''
  });

  useEffect(() => {
    if (licenseData && mode === 'edit') {
      setFormData(licenseData);
    } else {
      setFormData({
        designation: 'Medical',
        type: 'Testing',
        licenseNumber: '',
        nickname: ''
      });
    }
  }, [licenseData, mode, isOpen]);

  const handleSave = () => {
    if (!formData.licenseNumber.trim() || !formData.nickname.trim()) {
      return;
    }
    onSave(formData);
    onClose();
  };

  const handleCancel = () => {
    setFormData({
      designation: 'Medical',
      type: 'Testing',
      licenseNumber: '',
      nickname: ''
    });
    onClose();
  };

  const updateFormData = (field: keyof LicenseFormData, value: string) => {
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
            {mode === 'add' ? 'Add New License' : 'Edit License'}
          </h2>
          <p className="text-sm text-default-500">
            {mode === 'add' 
              ? 'Fill in the details below to add a new license to your organization.'
              : 'Update the license information below.'}
          </p>
        </ModalHeader>
        
        <ModalBody className="space-y-4">
          <NCSelect
            label="Designation"
            selectedKeys={new Set([formData.designation])}
            onSelectionChange={(keys) => {
              const selectedDesignation = Array.from(keys as Set<string>)[0];
              if (selectedDesignation) updateFormData('designation', selectedDesignation);
            }}
            classNames={{
              label: "text-foreground",
              value: "text-foreground",
              trigger: "bg-content2 data-[hover=true]:bg-content3",
            }}
          >
            <SelectItem key="Medical" className="text-foreground">Medical</SelectItem>
            <SelectItem key="Adult Use" className="text-foreground">Adult Use</SelectItem>
            <SelectItem key="Hemp" className="text-foreground">Hemp</SelectItem>
            <SelectItem key="Others" className="text-foreground">Others</SelectItem>
          </NCSelect>
          
          <NCSelect
            label="License Type"
            selectedKeys={new Set([formData.type])}
            onSelectionChange={(keys) => {
              const selectedType = Array.from(keys as Set<string>)[0];
              if (selectedType) updateFormData('type', selectedType);
            }}
            classNames={{
              label: "text-foreground",
              value: "text-foreground",
              trigger: "bg-content2 data-[hover=true]:bg-content3",
            }}
          >
            <SelectItem key="Cultivation" className="text-foreground">Cultivation</SelectItem>
            <SelectItem key="Processing" className="text-foreground">Processing</SelectItem>
            <SelectItem key="Testing" className="text-foreground">Testing</SelectItem>
            <SelectItem key="Dispensaries" className="text-foreground">Dispensaries</SelectItem>
            <SelectItem key="Other" className="text-foreground">Other</SelectItem>
          </NCSelect>
          
          <NCInput
            label="License Number"
            value={formData.licenseNumber}
            onChange={(e) => updateFormData('licenseNumber', e.target.value)}
            placeholder="e.g., MMCP-L00010"
            isRequired
            classNames={{
              label: "text-foreground",
              input: "text-foreground",
              inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
            }}
          />
          
          <NCInput
            label="Nickname"
            value={formData.nickname}
            onChange={(e) => updateFormData('nickname', e.target.value)}
            placeholder="e.g., Testing Lab"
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
            isDisabled={!formData.licenseNumber.trim() || !formData.nickname.trim()}
          >
            {mode === 'add' ? 'Add License' : 'Save Changes'}
          </NCButton>
        </ModalFooter>
      </ModalContent>
    </NCModal>
  );
};