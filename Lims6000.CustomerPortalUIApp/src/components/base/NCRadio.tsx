import React from 'react';
import { Radio, RadioGroup } from '@heroui/react';
import type { RadioProps, RadioGroupProps } from '@heroui/react';

// Extend HeroUI's RadioProps with proper typing
export type NCRadioProps = Omit<RadioProps, 'ref'>

// Simple wrapper with default styling
export const NCRadio = React.forwardRef<HTMLInputElement, NCRadioProps>((props, ref) => {
  return (
    <Radio
      ref={ref}
      size="md"
      {...props}
    />
  );
});

NCRadio.displayName = 'NCRadio';

// Extend HeroUI's RadioGroupProps with proper typing
export type NCRadioGroupProps = Omit<RadioGroupProps, 'ref'>

// Radio group wrapper for single selection
export const NCRadioGroup = React.forwardRef<HTMLDivElement, NCRadioGroupProps>((props, ref) => {
  return (
    <RadioGroup
      ref={ref}
      size="md"
      {...props}
    />
  );
});

NCRadioGroup.displayName = 'NCRadioGroup';