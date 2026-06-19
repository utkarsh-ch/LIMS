import { Dropdown, DropdownTrigger, DropdownMenu, DropdownItem, DropdownSection } from '@heroui/react';
import type { DropdownProps, DropdownTriggerProps, DropdownMenuProps, DropdownItemProps, DropdownSectionProps } from '@heroui/react';

// Re-export the props interfaces directly since they work fine
export type NCDropdownProps = DropdownProps;
export type NCDropdownTriggerProps = DropdownTriggerProps;
export type NCDropdownMenuProps = DropdownMenuProps;
export type NCDropdownItemProps = DropdownItemProps;
export type NCDropdownSectionProps = DropdownSectionProps;

// Simply re-export the HeroUI components directly
// HeroUI's collection system doesn't support wrapped components
export const NCDropdown = Dropdown;
export const NCDropdownTrigger = DropdownTrigger;
export const NCDropdownMenu = DropdownMenu;
export const NCDropdownItem = DropdownItem;
export const NCDropdownSection = DropdownSection;