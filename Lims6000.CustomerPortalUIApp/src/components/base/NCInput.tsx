import React from 'react';
import { Input } from '@heroui/react';
import type { InputProps } from '@heroui/react';

// Extend HeroUI's InputProps with proper typing
export type NCInputProps = Omit<InputProps, 'ref'>

// Simple wrapper with default styling
export const NCInput = React.forwardRef<HTMLInputElement, NCInputProps>((props, ref) => {
  return (
    <Input
      ref={ref}
      variant="bordered"
      size="md"
      fullWidth
      classNames={{
        input: [
          "autofill:!text-foreground",
          "autofill:!bg-transparent",
          "[&:-webkit-autofill]:!text-foreground",
          "[&:-webkit-autofill]:!bg-transparent",
          "[&:-webkit-autofill]:!shadow-[inset_0_0_0px_1000px_rgb(255_255_255_/_5%)]",
          "dark:[&:-webkit-autofill]:!shadow-[inset_0_0_0px_1000px_rgb(0_0_0_/_5%)]"
        ].join(" "),
        inputWrapper: [
          "!border-default-200", // Ensure border is visible
          "hover:!border-default-400", // Hover border
          "data-[focus=true]:!border-default-foreground", // Focus border
        ].join(" ")
      }}
      {...props}
    />
  );
});

NCInput.displayName = 'NCInput';