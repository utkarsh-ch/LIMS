import React from 'react';
import { Modal, ModalContent, ModalHeader, ModalBody, ModalFooter, ModalProps } from '@heroui/react';

export interface NCModalProps extends Omit<ModalProps, 'children'> {
  isOpen: boolean;
  onOpenChange: (isOpen: boolean) => void;
  title?: string;
  footer?: React.ReactNode | ((onClose: () => void) => React.ReactNode);
  children: React.ReactNode;
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl' | '2xl' | '3xl' | '4xl' | '5xl' | 'full';
  hideCloseButton?: boolean;
}

export const NCModal: React.FC<NCModalProps> = ({
  isOpen,
  onOpenChange,
  title,
  footer,
  children,
  size = 'md',
  hideCloseButton = false,
  ...props
}) => {
  // Check if children already contains ModalContent
  const hasModalContent = React.Children.toArray(children).some(
    child => React.isValidElement(child) && child.type === ModalContent
  );

  return (
    <Modal 
      isOpen={isOpen} 
      onOpenChange={onOpenChange}
      size={size}
      hideCloseButton={hideCloseButton}
      isDismissable={true}
      {...props}
    >
      {hasModalContent ? (
        children
      ) : (
        <ModalContent>
          {(onClose) => (
            <>
              {title && (
                <ModalHeader className="flex flex-col gap-1">
                  {title}
                </ModalHeader>
              )}
              <ModalBody>
                {children}
              </ModalBody>
              {footer && (
                <ModalFooter>
                  {typeof footer === 'function' ? footer(onClose) : footer}
                </ModalFooter>
              )}
            </>
          )}
        </ModalContent>
      )}
    </Modal>
  );
};

export { ModalHeader, ModalBody, ModalFooter, ModalContent };