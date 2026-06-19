// src/config/theme.ts
import { theme } from 'antd';

// Ant Design base theme tokens
const antBaseTokens = {
  colorPrimary: '#1677ff',
  colorSuccess: '#52c41a',
  colorWarning: '#faad14',
  colorError: '#ff4d4f',
  colorInfo: '#1677ff',
  borderRadius: 4,
  wireframe: false,
  fontSize: 14,
};

// Material Design base theme tokens
const materialBaseTokens = {
  colorPrimary: '#1976d2', // Material Blue 700
  colorSuccess: '#4caf50', // Material Green 500
  colorWarning: '#ff9800', // Material Orange 500
  colorError: '#f44336', // Material Red 500
  colorInfo: '#2196f3', // Material Blue 500
  borderRadius: 8,
  wireframe: false,
  fontSize: 14,
  fontFamily: "'Roboto', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
};

// Ant Design Light Theme
export const limsLightTheme = {
  token: {
    ...antBaseTokens,
  },
  components: {
    Table: {
      headerBg: '#f5f5f5',
      headerColor: '#262626',
      rowHoverBg: '#e6f7ff',
      borderColor: '#f0f0f0',
    },
    Card: {
      headerBg: '#f5f5f5',
      headerFontSize: 16,
    },
    Form: {
      labelFontSize: 14,
      itemMarginBottom: 16,
    },
    Input: {
      activeShadow: 'none',
      errorActiveShadow: 'none',
      warningActiveShadow: 'none',
    },
  },
  algorithm: theme.defaultAlgorithm,
};

// Ant Design Dark Theme
export const limsDarkTheme = {
  token: {
    ...antBaseTokens,
    colorBgContainer: '#141414',
    colorBgElevated: '#1f1f1f',
  },
  components: {
    Table: {
      headerBg: '#1f1f1f',
      headerColor: '#ffffff',
      rowHoverBg: '#262626',
      borderColor: '#303030',
    },
    Card: {
      headerBg: '#1f1f1f',
      headerFontSize: 16,
    },
    Form: {
      labelFontSize: 14,
      itemMarginBottom: 16,
    },
    Input: {
      activeShadow: 'none',
      errorActiveShadow: 'none',
      warningActiveShadow: 'none',
    },
  },
  algorithm: theme.darkAlgorithm,
};

// Material Design Light Theme
export const materialLightTheme = {
  token: {
    ...materialBaseTokens,
    colorBgContainer: '#ffffff',
    colorBgElevated: '#ffffff',
    colorBorder: '#e0e0e0',
    colorSplit: '#e0e0e0',
    boxShadow: '0 2px 4px rgba(0,0,0,0.1), 0 1px 6px rgba(0,0,0,0.06)',
    boxShadowSecondary: '0 4px 8px rgba(0,0,0,0.12), 0 2px 12px rgba(0,0,0,0.08)',
  },
  components: {
    Table: {
      headerBg: '#f5f5f5',
      headerColor: '#424242',
      rowHoverBg: '#e3f2fd',
      borderColor: '#e0e0e0',
      borderRadius: 8,
      boxShadow: '0 2px 4px rgba(0,0,0,0.1)',
    },
    Card: {
      headerBg: '#ffffff',
      headerFontSize: 16,
      borderRadius: 8,
      boxShadow: '0 2px 4px rgba(0,0,0,0.1), 0 1px 6px rgba(0,0,0,0.06)',
    },
    Button: {
      borderRadius: 8,
      fontWeight: 500,
      boxShadow: '0 2px 4px rgba(0,0,0,0.1)',
    },
    Form: {
      labelFontSize: 14,
      itemMarginBottom: 24,
    },
    Input: {
      activeShadow: 'none',
      errorActiveShadow: 'none',
      warningActiveShadow: 'none',
    },
    Layout: {
      headerBg: '#ffffff',
      siderBg: '#ffffff',
      bodyBg: '#fafafa',
    },
  },
  algorithm: theme.defaultAlgorithm,
};

// Material Design Dark Theme
export const materialDarkTheme = {
  token: {
    ...materialBaseTokens,
    colorPrimary: '#2196f3', // Brighter blue for dark mode
    colorBgContainer: '#424242',
    colorBgElevated: '#515151',
    colorBorder: '#616161',
    colorSplit: '#616161',
    colorText: '#ffffff',
    colorTextSecondary: '#b0b0b0',
    boxShadow: '0 4px 8px rgba(0,0,0,0.25), 0 2px 12px rgba(0,0,0,0.15)',
    boxShadowSecondary: '0 8px 16px rgba(0,0,0,0.3), 0 4px 24px rgba(0,0,0,0.2)',
  },
  components: {
    Table: {
      headerBg: '#515151',
      headerColor: '#ffffff',
      rowHoverBg: '#616161',
      borderColor: '#616161',
      borderRadius: 8,
      boxShadow: '0 2px 4px rgba(0,0,0,0.25)',
    },
    Card: {
      headerBg: '#424242',
      headerFontSize: 16,
      borderRadius: 8,
      boxShadow: '0 4px 8px rgba(0,0,0,0.25), 0 2px 12px rgba(0,0,0,0.15)',
    },
    Button: {
      borderRadius: 8,
      fontWeight: 500,
      boxShadow: '0 2px 4px rgba(0,0,0,0.25)',
    },
    Form: {
      labelFontSize: 14,
      itemMarginBottom: 24,
    },
    Input: {
      activeShadow: 'none',
      errorActiveShadow: 'none',
      warningActiveShadow: 'none',
    },
    Layout: {
      headerBg: '#424242',
      siderBg: '#424242',
      bodyBg: '#303030',
    },
  },
  algorithm: theme.darkAlgorithm,
};

// Default theme (for backward compatibility)
export const limsTheme = limsLightTheme;

// Define consistent layout spacing
export const layoutSpacing = {
  padding: {
    small: 8,
    medium: 16,
    large: 24,
  },
  margin: {
    small: 8,
    medium: 16,
    large: 24,
  },
  gutter: {
    small: [8, 8],
    medium: [16, 16],
    large: [24, 24],
  },
};

// Common style presets for components
export const stylePresets = {
  // Card styles
  contentCard: {
    marginBottom: layoutSpacing.margin.medium,
    boxShadow: '0 1px 2px rgba(0, 0, 0, 0.03)',
    borderRadius: '4px',
  },

  // Page section styles
  pageSection: {
    marginBottom: layoutSpacing.margin.large,
  },

  // Table styles
  tableStyles: {
    bordered: true,
    size: 'middle' as const,
    scroll: { x: 'max-content' },
  },

  // Typography styles
  titleText: {
    fontSize: 18,
    fontWeight: 500,
    marginBottom: layoutSpacing.margin.medium,
  },
  subtitleText: {
    fontSize: 16,
    fontWeight: 500,
    marginBottom: layoutSpacing.margin.small,
  },

  // Form styles
  formStyles: {
    labelCol: { span: 8 },
    wrapperCol: { span: 16 },
  },
};
