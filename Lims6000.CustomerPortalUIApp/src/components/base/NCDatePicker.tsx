import React from 'react';
import { DatePicker, DateValue } from '@heroui/react';
import type { DatePickerProps } from '@heroui/react';

// Export DateValue type for use in forms
export type { DateValue };

// Extend HeroUI's DatePickerProps with proper typing
export type NCDatePickerProps = Omit<DatePickerProps, 'ref'>

// Simple wrapper with default styling
export const NCDatePicker = React.forwardRef<HTMLDivElement, NCDatePickerProps>((props, ref) => {
  const { classNames, ...restProps } = props;
  
  return (
    <DatePicker
      ref={ref}
      variant="bordered"
      size="md"
      fullWidth
      classNames={{
        base: "w-full",
        input: "text-sm",
        inputWrapper: "h-10 min-h-10 border-default-200 data-[hover=true]:border-default-400",
        selectorButton: "w-8 h-8 flex items-center justify-center",
        ...classNames
      }}
      {...restProps}
    />
  );
});

NCDatePicker.displayName = 'NCDatePicker';