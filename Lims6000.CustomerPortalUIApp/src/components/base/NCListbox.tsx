import { Listbox, ListboxProps, ListboxItem, ListboxItemProps, ListboxSection, ListboxSectionProps } from '@heroui/react';

// Re-export the props interfaces directly since they work fine
export type NCListboxProps = ListboxProps;
export type NCListboxItemProps = ListboxItemProps;
export type NCListboxSectionProps = ListboxSectionProps;

// Simply re-export the HeroUI components directly
// HeroUI's collection system doesn't support wrapped components
export const NCListbox = Listbox;
export const NCListboxItem = ListboxItem;
export const NCListboxSection = ListboxSection;