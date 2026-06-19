import React from 'react';
import { Drawer, DrawerContent, DrawerHeader, DrawerBody, DrawerFooter, type DrawerProps } from '@heroui/react';

export interface NCDrawerProps extends DrawerProps {}

export const NCDrawer: React.FC<NCDrawerProps> = ({ children, ...props }) => {
  return (
    <Drawer backdrop="blur" placement={props.placement ?? 'right'} {...props}>
      {children}
    </Drawer>
  );
};

export { DrawerContent as NCDrawerContent, DrawerHeader as NCDrawerHeader, DrawerBody as NCDrawerBody, DrawerFooter as NCDrawerFooter };

