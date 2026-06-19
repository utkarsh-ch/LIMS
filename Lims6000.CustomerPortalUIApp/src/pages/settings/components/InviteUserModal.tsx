import React, { useState } from 'react';
import { NCModal, ModalContent, ModalHeader, ModalBody, ModalFooter, NCInput, NCSelect, SelectItem, NCButton } from '../../../components/base';

interface InviteUserFormData {
  email: string;
  role: string;
}

interface InviteUserModalProps {
  isOpen: boolean;
  onClose: () => void;
  onInvite: (data: InviteUserFormData) => void;
}

export const InviteUserModal: React.FC<InviteUserModalProps> = ({
  isOpen,
  onClose,
  onInvite
}) => {
  const [formData, setFormData] = useState<InviteUserFormData>({
    email: '',
    role: 'viewer'
  });

  const resetForm = () => {
    setFormData({
      email: '',
      role: 'viewer'
    });
  };

  const handleInvite = () => {
    if (!formData.email.trim()) {
      return; // Basic validation - could be enhanced
    }
    
    onInvite(formData);
    resetForm();
    onClose();
  };

  const handleCancel = () => {
    resetForm();
    onClose();
  };

  const updateFormData = (field: keyof InviteUserFormData, value: string) => {
    setFormData(prev => ({ ...prev, [field]: value }));
  };

  return (
    <NCModal isOpen={isOpen} onOpenChange={onClose} size="md">
      <ModalContent>
        <ModalHeader className="flex justify-between items-center">
          <div>
            <h2 className="text-lg font-semibold text-foreground">Invite New User</h2>
            <p className="text-sm text-default-500 mt-1">
              Use this form to invite users to your organization. Invited users will receive an 
              email with an invitation link they must follow in order to join your organization.
            </p>
          </div>
        </ModalHeader>
        
        <ModalBody className="space-y-4">
          <NCInput
            label="User Email"
            type="email"
            value={formData.email}
            onChange={(e) => updateFormData('email', e.target.value)}
            placeholder="Enter email address"
            isRequired
          />
          
          <NCSelect
            label="Role"
            selectedKeys={new Set([formData.role])}
            onSelectionChange={(keys) => {
              const selectedRole = Array.from(keys as Set<string>)[0];
              if (selectedRole) updateFormData('role', selectedRole);
            }}
          >
            <SelectItem key="viewer">Viewer</SelectItem>
            <SelectItem key="user">User</SelectItem>
            <SelectItem key="admin">Admin</SelectItem>
            <SelectItem key="owner">Owner</SelectItem>
          </NCSelect>
        </ModalBody>
        
        <ModalFooter className="flex justify-end gap-2">
          <NCButton
            variant="flat"
            onPress={handleCancel}
          >
            Close
          </NCButton>
          <NCButton
            color="primary"
            onPress={handleInvite}
            isDisabled={!formData.email.trim()}
          >
            Invite User
          </NCButton>
        </ModalFooter>
      </ModalContent>
    </NCModal>
  );
};