import React from 'react';
import { Button as HeroButton, ButtonProps as HeroButtonProps } from '@heroui/react';

// Extend HeroUI's ButtonProps
export interface NCButtonProps extends Omit<HeroButtonProps, 'ref'> {
  // Add any custom props here
  loading?: boolean; // Custom loading state
}

// ForwardRef version
export const NCButton = React.forwardRef<HTMLButtonElement, NCButtonProps>(
  ({ loading, isLoading, children, isDisabled, ...props }, ref) => {
    // Combine loading states
    const showLoading = loading || isLoading;
    
    return (
      <HeroButton
        ref={ref}
        size="md"
        variant="solid"
        isLoading={showLoading}
        isDisabled={isDisabled || showLoading}
        className={`border border-default-300 hover:border-default-400 ${props.className || ''}`}
        {...props}
      >
        {children}
      </HeroButton>
    );
  }
);

NCButton.displayName = 'NCButton';

// Preset button variants for common use cases
export const NCPrimaryButton = React.forwardRef<HTMLButtonElement, NCButtonProps>(
  (props, ref) => (
    <NCButton
      ref={ref}
      color="primary"
      {...props}
    />
  )
);
NCPrimaryButton.displayName = 'NCPrimaryButton';

export const NCSecondaryButton = React.forwardRef<HTMLButtonElement, NCButtonProps>(
  (props, ref) => (
    <NCButton
      ref={ref}
      color="secondary"
      variant="bordered"
      {...props}
    />
  )
);
NCSecondaryButton.displayName = 'NCSecondaryButton';

export const NCDangerButton = React.forwardRef<HTMLButtonElement, NCButtonProps>(
  (props, ref) => (
    <NCButton
      ref={ref}
      color="danger"
      {...props}
    />
  )
);
NCDangerButton.displayName = 'NCDangerButton';

export const NCGhostButton = React.forwardRef<HTMLButtonElement, NCButtonProps>(
  (props, ref) => (
    <NCButton
      ref={ref}
      variant="ghost"
      {...props}
    />
  )
);
NCGhostButton.displayName = 'NCGhostButton';

export const NCIconButton = React.forwardRef<HTMLButtonElement, NCButtonProps>(
  (props, ref) => (
    <NCButton
      ref={ref}
      isIconOnly
      {...props}
    />
  )
);
NCIconButton.displayName = 'NCIconButton';