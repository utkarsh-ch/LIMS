import React from 'react';
import { Card, CardHeader, CardBody, CardFooter, CardProps } from '@heroui/react';

// Re-export Card sub-components for convenience
export { CardHeader as NCCardHeader, CardBody as NCCardBody, CardFooter as NCCardFooter };

export interface NCCardProps extends Omit<CardProps, 'ref'> {
  /**
   * Background variant for the card
   * - 'default': White background (for use on gray/colored containers)
   * - 'elevated': Light gray background (for use on white containers)
   */
  variant?: 'default' | 'elevated';
  children: React.ReactNode;
}

export const NCCard = React.forwardRef<HTMLDivElement, NCCardProps>(
  ({ variant = 'default', className = '', shadow = 'sm', ...props }, ref) => {
    // Determine background and border styles based on variant
    // These now work with both light and dark themes
    const variantStyles = {
      default: 'bg-content1 border-divider', // Theme-aware background (white in light, dark gray in dark)
      elevated: 'bg-content2 border-default-200' // Elevated background (light gray in light, darker in dark)
    };

    // Combine variant styles with any custom className
    const combinedClassName = `${variantStyles[variant]} ${className}`;

    return (
      <Card
        ref={ref}
        className={combinedClassName}
        shadow={shadow}
        {...props}
      />
    );
  }
);

NCCard.displayName = 'NCCard';

// Additional styled card variants for common use cases
export const NCCardCompact = React.forwardRef<HTMLDivElement, NCCardProps>(
  (props, ref) => {
    return (
      <NCCard
        ref={ref}
        className="p-4"
        {...props}
      />
    );
  }
);

NCCardCompact.displayName = 'NCCardCompact';

export const NCCardPadded = React.forwardRef<HTMLDivElement, NCCardProps>(
  (props, ref) => {
    return (
      <NCCard
        ref={ref}
        className="p-6"
        {...props}
      />
    );
  }
);

NCCardPadded.displayName = 'NCCardPadded';