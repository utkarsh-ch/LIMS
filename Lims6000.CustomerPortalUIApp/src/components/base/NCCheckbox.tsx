import React from 'react';
import { Checkbox, CheckboxGroup } from '@heroui/react';
import type { CheckboxProps, CheckboxGroupProps } from '@heroui/react';

// Extend HeroUI's CheckboxProps with proper typing
export type NCCheckboxProps = Omit<CheckboxProps, 'ref'>

// Simple wrapper with default styling
export const NCCheckbox = React.forwardRef<HTMLInputElement, NCCheckboxProps>((props, ref) => {
  return (
    <Checkbox
      ref={ref}
      size="md"
      {...props}
    />
  );
});

NCCheckbox.displayName = 'NCCheckbox';

// Extend HeroUI's CheckboxGroupProps with proper typing
export type NCCheckboxGroupProps = Omit<CheckboxGroupProps, 'ref'>

// Checkbox group wrapper for multiple selections
export const NCCheckboxGroup = React.forwardRef<HTMLDivElement, NCCheckboxGroupProps>((props, ref) => {
  return (
    <CheckboxGroup
      ref={ref}
      size="md"
      {...props}
    />
  );
});

NCCheckboxGroup.displayName = 'NCCheckboxGroup';