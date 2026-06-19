import React from 'react';
import { Textarea } from '@heroui/react';
import type { TextAreaProps } from '@heroui/react';

// Extend HeroUI's TextAreaProps with proper typing
export type NCTextareaProps = Omit<TextAreaProps, 'ref'>

// Simple wrapper with default styling and autofill fixes
export const NCTextarea = React.forwardRef<HTMLTextAreaElement, NCTextareaProps>((props, ref) => {
    return (
        <Textarea
            ref={ref}
            variant="bordered"
            size="md"
            fullWidth
            minRows={3}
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

NCTextarea.displayName = 'NCTextarea';
