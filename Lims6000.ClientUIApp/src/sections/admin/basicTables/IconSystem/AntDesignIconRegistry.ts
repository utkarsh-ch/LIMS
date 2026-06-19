// AntDesignIconRegistry.ts - Ant Design icon mapping and registration
// Maps Ant Design icon names to React components

import React from 'react';
import * as AntIcons from '@ant-design/icons';

export interface AntDesignIconDefinition {
  name: string;
  variant: 'Outlined' | 'Filled' | 'TwoTone';
  component: React.ComponentType<any>;
  keywords: string[];
}

// Ant Design icon registry organized by variant -> name
export const ANT_DESIGN_ICON_REGISTRY: {
  [variant: string]: {
    [name: string]: AntDesignIconDefinition;
  };
} = {
  Outlined: {
    // Navigation and layout icons
    HomeOutlined: {
      name: 'HomeOutlined',
      variant: 'Outlined',
      component: AntIcons.HomeOutlined,
      keywords: ['home', 'house', 'main', 'dashboard']
    },
    MenuOutlined: {
      name: 'MenuOutlined', 
      variant: 'Outlined',
      component: AntIcons.MenuOutlined,
      keywords: ['menu', 'navigation', 'hamburger', 'list']
    },
    SettingOutlined: {
      name: 'SettingOutlined',
      variant: 'Outlined',
      component: AntIcons.SettingOutlined,
      keywords: ['setting', 'configuration', 'gear', 'options', 'preferences']
    },
    BarsOutlined: {
      name: 'BarsOutlined',
      variant: 'Outlined',
      component: AntIcons.BarsOutlined,
      keywords: ['bars', 'menu', 'list', 'navigation']
    },
    AppstoreOutlined: {
      name: 'AppstoreOutlined',
      variant: 'Outlined',
      component: AntIcons.AppstoreOutlined,
      keywords: ['apps', 'applications', 'grid', 'modules']
    },
    DashboardOutlined: {
      name: 'DashboardOutlined',
      variant: 'Outlined',
      component: AntIcons.DashboardOutlined,
      keywords: ['dashboard', 'overview', 'summary', 'main']
    },

    // Data and document icons
    DatabaseOutlined: {
      name: 'DatabaseOutlined',
      variant: 'Outlined',
      component: AntIcons.DatabaseOutlined,
      keywords: ['database', 'data', 'storage', 'records']
    },
    FileTextOutlined: {
      name: 'FileTextOutlined',
      variant: 'Outlined',
      component: AntIcons.FileTextOutlined,
      keywords: ['file', 'document', 'text', 'report']
    },
    FolderOutlined: {
      name: 'FolderOutlined',
      variant: 'Outlined',
      component: AntIcons.FolderOutlined,
      keywords: ['folder', 'directory', 'organize', 'files']
    },
    TableOutlined: {
      name: 'TableOutlined',
      variant: 'Outlined',
      component: AntIcons.TableOutlined,
      keywords: ['table', 'grid', 'data', 'spreadsheet']
    },
    ProfileOutlined: {
      name: 'ProfileOutlined',
      variant: 'Outlined',
      component: AntIcons.ProfileOutlined,
      keywords: ['profile', 'user', 'account', 'person']
    },
    ContainerOutlined: {
      name: 'ContainerOutlined',
      variant: 'Outlined',
      component: AntIcons.ContainerOutlined,
      keywords: ['container', 'box', 'package', 'storage']
    },

    // Lab and science icons
    ExperimentOutlined: {
      name: 'ExperimentOutlined',
      variant: 'Outlined',
      component: AntIcons.ExperimentOutlined,
      keywords: ['experiment', 'test', 'lab', 'science', 'research']
    },
    BugOutlined: {
      name: 'BugOutlined',
      variant: 'Outlined',
      component: AntIcons.BugOutlined,
      keywords: ['bug', 'error', 'issue', 'problem', 'debug']
    },
    ScanOutlined: {
      name: 'ScanOutlined',
      variant: 'Outlined',
      component: AntIcons.ScanOutlined,
      keywords: ['scan', 'barcode', 'qr', 'read', 'analyze']
    },
    EyeOutlined: {
      name: 'EyeOutlined',
      variant: 'Outlined',
      component: AntIcons.EyeOutlined,
      keywords: ['eye', 'view', 'see', 'look', 'watch']
    },

    // Quality and validation icons
    CheckCircleOutlined: {
      name: 'CheckCircleOutlined',
      variant: 'Outlined',
      component: AntIcons.CheckCircleOutlined,
      keywords: ['check', 'circle', 'approve', 'success', 'valid']
    },
    SafetyCertificateOutlined: {
      name: 'SafetyCertificateOutlined',
      variant: 'Outlined',
      component: AntIcons.SafetyCertificateOutlined,
      keywords: ['safety', 'certificate', 'security', 'compliance']
    },
    ShieldOutlined: {
      name: 'ShieldOutlined',
      variant: 'Outlined',
      component: AntIcons.SafetyCertificateOutlined,
      keywords: ['shield', 'protection', 'security', 'safe']
    },
    AuditOutlined: {
      name: 'AuditOutlined',
      variant: 'Outlined',
      component: AntIcons.AuditOutlined,
      keywords: ['audit', 'review', 'check', 'inspect', 'examine']
    },

    // Analytics and reporting icons
    BarChartOutlined: {
      name: 'BarChartOutlined',
      variant: 'Outlined',
      component: AntIcons.BarChartOutlined,
      keywords: ['bar', 'chart', 'graph', 'analytics', 'data']
    },
    LineChartOutlined: {
      name: 'LineChartOutlined',
      variant: 'Outlined',
      component: AntIcons.LineChartOutlined,
      keywords: ['line', 'chart', 'graph', 'trend', 'analytics']
    },
    PieChartOutlined: {
      name: 'PieChartOutlined',
      variant: 'Outlined',
      component: AntIcons.PieChartOutlined,
      keywords: ['pie', 'chart', 'circular', 'distribution', 'analytics']
    },
    FundOutlined: {
      name: 'FundOutlined',
      variant: 'Outlined',
      component: AntIcons.FundOutlined,
      keywords: ['fund', 'growth', 'trend', 'finance', 'analytics']
    },

    // User and team icons
    UserOutlined: {
      name: 'UserOutlined',
      variant: 'Outlined',
      component: AntIcons.UserOutlined,
      keywords: ['user', 'person', 'account', 'profile']
    },
    TeamOutlined: {
      name: 'TeamOutlined',
      variant: 'Outlined',
      component: AntIcons.TeamOutlined,
      keywords: ['team', 'group', 'people', 'users']
    },

    // Tools and configuration icons
    ToolOutlined: {
      name: 'ToolOutlined',
      variant: 'Outlined',
      component: AntIcons.ToolOutlined,
      keywords: ['tool', 'configure', 'setup', 'maintenance']
    },
    WrenchOutlined: {
      name: 'WrenchOutlined',
      variant: 'Outlined',
      component: AntIcons.ToolOutlined,
      keywords: ['wrench', 'fix', 'repair', 'tool', 'maintenance']
    },
    BuildOutlined: {
      name: 'BuildOutlined',
      variant: 'Outlined',
      component: AntIcons.BuildOutlined,
      keywords: ['build', 'construct', 'create', 'develop']
    },

    // Process and workflow icons
    ProcessOutlined: {
      name: 'ProcessOutlined',
      variant: 'Outlined',
      component: AntIcons.BranchesOutlined,
      keywords: ['process', 'workflow', 'steps', 'procedure']
    },
    ApartmentOutlined: {
      name: 'ApartmentOutlined',
      variant: 'Outlined',
      component: AntIcons.ApartmentOutlined,
      keywords: ['process', 'workflow', 'steps', 'procedure', 'flowchart']
    },
    NodeIndexOutlined: {
      name: 'NodeIndexOutlined',
      variant: 'Outlined',
      component: AntIcons.NodeIndexOutlined,
      keywords: ['node', 'index', 'tree', 'structure']
    },
    ProjectOutlined: {
      name: 'ProjectOutlined',
      variant: 'Outlined',
      component: AntIcons.ProjectOutlined,
      keywords: ['project', 'work', 'task', 'management']
    },
    BranchesOutlined: {
      name: 'BranchesOutlined',
      variant: 'Outlined',
      component: AntIcons.BranchesOutlined,
      keywords: ['branches', 'tree', 'hierarchy', 'structure']
    },

    // Lists and organization icons
    OrderedListOutlined: {
      name: 'OrderedListOutlined',
      variant: 'Outlined',
      component: AntIcons.OrderedListOutlined,
      keywords: ['ordered', 'list', 'numbered', 'sequence']
    },
    UnorderedListOutlined: {
      name: 'UnorderedListOutlined',
      variant: 'Outlined',
      component: AntIcons.UnorderedListOutlined,
      keywords: ['unordered', 'list', 'bullet', 'items']
    },

    // Communication and notifications
    MailOutlined: {
      name: 'MailOutlined',
      variant: 'Outlined',
      component: AntIcons.MailOutlined,
      keywords: ['mail', 'email', 'message', 'communication']
    },
    BellOutlined: {
      name: 'BellOutlined',
      variant: 'Outlined',
      component: AntIcons.BellOutlined,
      keywords: ['bell', 'notification', 'alert', 'reminder']
    }
  },

  Filled: {
    // Navigation and layout icons (filled versions)
    HomeFilled: {
      name: 'HomeFilled',
      variant: 'Filled',
      component: AntIcons.HomeFilled,
      keywords: ['home', 'house', 'main', 'dashboard']
    },
    SettingFilled: {
      name: 'SettingFilled',
      variant: 'Filled',
      component: AntIcons.SettingFilled,
      keywords: ['setting', 'configuration', 'gear', 'options', 'preferences']
    },
    AppstoreFilled: {
      name: 'AppstoreFilled',
      variant: 'Filled',
      component: AntIcons.AppstoreFilled,
      keywords: ['apps', 'applications', 'grid', 'modules']
    },

    // Quality and validation icons (filled versions)
    CheckCircleFilled: {
      name: 'CheckCircleFilled',
      variant: 'Filled',
      component: AntIcons.CheckCircleFilled,
      keywords: ['check', 'circle', 'approve', 'success', 'valid']
    },

    // User and team icons (filled versions)
    UserFilled: {
      name: 'UserFilled',
      variant: 'Filled',
      component: AntIcons.UserAddOutlined, // Note: Using available alternative
      keywords: ['user', 'person', 'account', 'profile']
    },

    // Communication icons (filled versions)
    BellFilled: {
      name: 'BellFilled',
      variant: 'Filled',
      component: AntIcons.BellFilled,
      keywords: ['bell', 'notification', 'alert', 'reminder']
    }
  },

  TwoTone: {
    // Navigation icons (two-tone versions)
    HomeTwoTone: {
      name: 'HomeTwoTone',
      variant: 'TwoTone',
      component: AntIcons.HomeTwoTone,
      keywords: ['home', 'house', 'main', 'dashboard']
    },
    SettingTwoTone: {
      name: 'SettingTwoTone',
      variant: 'TwoTone',
      component: AntIcons.SettingTwoTone,
      keywords: ['setting', 'configuration', 'gear', 'options', 'preferences']
    },
    DatabaseTwoTone: {
      name: 'DatabaseTwoTone',
      variant: 'TwoTone',
      component: AntIcons.DatabaseTwoTone,
      keywords: ['database', 'data', 'storage', 'records']
    },

    // User icons (two-tone versions)
    UserTwoTone: {
      name: 'UserTwoTone',
      variant: 'TwoTone',
      component: AntIcons.UserAddOutlined, // Note: Using available alternative
      keywords: ['user', 'person', 'account', 'profile']
    },

    // Quality icons (two-tone versions)
    CheckCircleTwoTone: {
      name: 'CheckCircleTwoTone',
      variant: 'TwoTone',
      component: AntIcons.CheckCircleTwoTone,
      keywords: ['check', 'circle', 'approve', 'success', 'valid']
    }
  }
};

/**
 * Look up an Ant Design icon by variant and name
 */
export function findAntDesignIcon(
  variant: string,
  iconName: string
): AntDesignIconDefinition | null {
  const variantGroup = ANT_DESIGN_ICON_REGISTRY[variant];
  if (!variantGroup) {
    return null;
  }

  const iconDefinition = variantGroup[iconName];
  return iconDefinition || null;
}

/**
 * Search Ant Design icons by keyword
 */
export function searchAntDesignIcons(keyword: string, limit = 10): AntDesignIconDefinition[] {
  const results: AntDesignIconDefinition[] = [];
  const searchTerm = keyword.toLowerCase();

  for (const variant of Object.values(ANT_DESIGN_ICON_REGISTRY)) {
    for (const icon of Object.values(variant)) {
      if (results.length >= limit) {
        return results;
      }

      // Check if keyword matches icon name or keywords
      if (
        icon.name.toLowerCase().includes(searchTerm) ||
        icon.keywords.some(kw => kw.toLowerCase().includes(searchTerm))
      ) {
        results.push(icon);
      }
    }
  }

  return results;
}

/**
 * Get all available Ant Design icon names for a variant
 */
export function getAntDesignIconNames(variant: string): string[] {
  const variantGroup = ANT_DESIGN_ICON_REGISTRY[variant];
  if (!variantGroup) {
    return [];
  }
  return Object.keys(variantGroup).sort();
}

/**
 * Get all available Ant Design variants
 */
export function getAntDesignVariants(): string[] {
  return Object.keys(ANT_DESIGN_ICON_REGISTRY);
}

/**
 * Check if an Ant Design icon exists
 */
export function hasAntDesignIcon(variant: string, iconName: string): boolean {
  return findAntDesignIcon(variant, iconName) !== null;
}

/**
 * Get all Ant Design icons (flattened)
 */
export function getAllAntDesignIcons(): AntDesignIconDefinition[] {
  const allIcons: AntDesignIconDefinition[] = [];
  
  for (const variant of Object.values(ANT_DESIGN_ICON_REGISTRY)) {
    allIcons.push(...Object.values(variant));
  }
  
  return allIcons;
}