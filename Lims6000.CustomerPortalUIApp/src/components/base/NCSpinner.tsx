import React from 'react';
import { Spinner } from '@heroui/react';
import type { SpinnerProps } from '@heroui/react';

// Extend HeroUI's SpinnerProps with proper typing
export interface NCSpinnerProps extends Omit<SpinnerProps, 'ref'> {
  // Add any custom props here
  fullScreen?: boolean;
}

// Simple wrapper with default styling
export const NCSpinner = React.forwardRef<HTMLDivElement, NCSpinnerProps>(
  ({ fullScreen, ...props }, ref) => {
    if (fullScreen) {
      return (
        <div className="fixed inset-0 flex items-center justify-center bg-background/80 backdrop-blur-sm z-50">
          <Spinner
            ref={ref}
            size="lg"
            color="primary"
            {...props}
          />
        </div>
      );
    }

    return (
      <Spinner
        ref={ref}
        size="md"
        color="primary"
        {...props}
      />
    );
  }
);

NCSpinner.displayName = 'NCSpinner';

// Loading overlay component for sections
interface NCLoadingOverlayProps extends Omit<NCSpinnerProps, 'fullScreen'> {
  isLoading: boolean;
  children: React.ReactNode;
}

export const NCLoadingOverlay: React.FC<NCLoadingOverlayProps> = ({ 
  isLoading, 
  children, 
  ...spinnerProps 
}) => {
  return (
    <div className="relative">
      {children}
      {isLoading && (
        <div className="absolute inset-0 flex items-center justify-center bg-background/80 backdrop-blur-sm rounded-lg z-10">
          <NCSpinner {...spinnerProps} />
        </div>
      )}
    </div>
  );
};

NCLoadingOverlay.displayName = 'NCLoadingOverlay';