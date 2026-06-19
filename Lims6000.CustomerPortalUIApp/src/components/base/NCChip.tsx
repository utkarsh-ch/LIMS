import React from 'react';
import { Chip } from '@heroui/react';
import type { ChipProps } from '@heroui/react';

// Extend HeroUI's ChipProps with proper typing
export type NCChipProps = Omit<ChipProps, 'ref'>

// Simple wrapper with default styling
export const NCChip = React.forwardRef<HTMLDivElement, NCChipProps>((props, ref) => {
  return (
    <Chip
      ref={ref}
      size="md"
      variant="flat"
      {...props}
    />
  );
});

NCChip.displayName = 'NCChip';

// Preset chip variants for common status displays
type StatusType = 'success' | 'warning' | 'danger' | 'primary' | 'secondary' | 'default';

interface NCStatusChipProps extends Omit<NCChipProps, 'color'> {
  status: StatusType;
}

export const NCStatusChip = React.forwardRef<HTMLDivElement, NCStatusChipProps>(
  ({ status, ...props }, ref) => {
    const colorMap: Record<StatusType, ChipProps['color']> = {
      success: 'success',
      warning: 'warning',
      danger: 'danger',
      primary: 'primary',
      secondary: 'secondary',
      default: 'default'
    };

    return (
      <NCChip
        ref={ref}
        color={colorMap[status]}
        {...props}
      />
    );
  }
);

NCStatusChip.displayName = 'NCStatusChip';