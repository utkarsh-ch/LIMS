import React from 'react';
import { Switch } from '@heroui/react';
import type { SwitchProps } from '@heroui/react';

// Extend HeroUI's SwitchProps with proper typing
export type NCSwitchProps = Omit<SwitchProps, 'ref'>

// Simple wrapper with default styling
export const NCSwitch = React.forwardRef<HTMLInputElement, NCSwitchProps>((props, ref) => {
  return (
    <Switch
      ref={ref}
      size="md"
      {...props}
    />
  );
});

NCSwitch.displayName = 'NCSwitch';