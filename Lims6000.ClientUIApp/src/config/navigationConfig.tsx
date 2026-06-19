// src/config/navigationConfig.tsx - Phase 3: New Navigation Structure (changed to .tsx for JSX)
import React from 'react';
import {
  InboxOutlined,
  BarChartOutlined,
  ExperimentOutlined,
  BugOutlined,
  FileTextOutlined,
  SettingOutlined
} from '@ant-design/icons';

interface NavigationItem {
  key: string;
  name: string;
  icon: React.ReactNode;
  path?: string;
  children?: NavigationItem[];
  defaultExpanded?: boolean;
}

// Note: All menu items are now loaded from the database via the NavMenuItem table
// This static configuration is kept as a fallback or for development purposes only
export const MAIN_NAVIGATION: NavigationItem[] = [
  // Empty array - all navigation items are database-driven
  // To add new menu items, insert them into the xNavMenuItems table in the XImport database
  // and they will be synchronized to the NavMenuItem table
];