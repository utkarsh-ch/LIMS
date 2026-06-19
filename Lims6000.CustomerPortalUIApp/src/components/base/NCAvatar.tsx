import React from 'react';
import { Avatar, AvatarProps, AvatarGroup, AvatarGroupProps, AvatarIcon } from '@heroui/react';

export interface NCAvatarProps extends AvatarProps {
  // Add any custom props here
}

export interface NCAvatarGroupProps extends AvatarGroupProps {
  // Add any custom props here
}

export const NCAvatar = React.forwardRef<HTMLSpanElement, NCAvatarProps>(
  ({ size = "md", ...props }, ref) => {
    return (
      <Avatar
        ref={ref}
        size={size}
        {...props}
      />
    );
  }
);

NCAvatar.displayName = 'NCAvatar';

export const NCAvatarGroup = React.forwardRef<HTMLDivElement, NCAvatarGroupProps>(
  (props, ref) => {
    return (
      <AvatarGroup
        ref={ref}
        {...props}
      />
    );
  }
);

NCAvatarGroup.displayName = 'NCAvatarGroup';

export { AvatarIcon };