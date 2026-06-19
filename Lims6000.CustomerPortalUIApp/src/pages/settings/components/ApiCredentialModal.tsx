import React, { useState } from 'react';
import { NCModal, ModalContent, ModalHeader, ModalBody, ModalFooter, NCInput, NCButton } from '../../../components/base';

interface ApiCredentialFormData {
  name: string;
}

interface ApiCredentialModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSave: (data: ApiCredentialFormData) => void;
}

export const ApiCredentialModal: React.FC<ApiCredentialModalProps> = ({
  isOpen,
  onClose,
  onSave
}) => {
  const [formData, setFormData] = useState<ApiCredentialFormData>({
    name: ''
  });

  const handleSave = () => {
    if (!formData.name.trim()) {
      return;
    }
    onSave(formData);
    setFormData({ name: '' });
    onClose();
  };

  const handleCancel = () => {
    setFormData({ name: '' });
    onClose();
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
            Generate New API Credentials
          </h2>
          <p className="text-sm text-default-500">
            Enter a name for your new API credentials. The API key and secret will be generated automatically.
          </p>
        </ModalHeader>
        
        <ModalBody>
          <NCInput
            label="Credential Name"
            value={formData.name}
            onChange={(e) => setFormData({ name: e.target.value })}
            placeholder="e.g., Integration with External System"
            isRequired
            description="Choose a descriptive name to identify this credential"
            classNames={{
              label: "text-foreground",
              input: "text-foreground",
              inputWrapper: "bg-content2 data-[hover=true]:bg-content3",
              description: "text-default-400"
            }}
          />
          
          <div className="mt-4 p-3 bg-warning-50 dark:bg-warning-500/10 rounded-medium">
            <p className="text-sm text-warning-600 dark:text-warning">
              <strong>Important:</strong> Once generated, make sure to copy and save the API secret securely. 
              You won't be able to view it again after closing this dialog.
            </p>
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
            color="success"
            onPress={handleSave}
            isDisabled={!formData.name.trim()}
          >
            Generate Credentials
          </NCButton>
        </ModalFooter>
      </ModalContent>
    </NCModal>
  );
};