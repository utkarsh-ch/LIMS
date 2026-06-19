import React from 'react';
import { Select, SelectItem } from '@heroui/react';
import type { SelectProps, Selection } from '@heroui/react';

// Re-export SelectItem and Selection type for convenience
export { SelectItem };
export type { Selection };

// Extend HeroUI's SelectProps with proper typing
export type NCSelectProps = Omit<SelectProps, 'ref'>

// Simple wrapper with default styling
export const NCSelect = React.forwardRef<HTMLSelectElement, NCSelectProps>((props, ref) => {
  return (
    <Select
      ref={ref}
      variant="bordered"
      size="md"
      fullWidth
      {...props}
    />
  );
});

NCSelect.displayName = 'NCSelect';