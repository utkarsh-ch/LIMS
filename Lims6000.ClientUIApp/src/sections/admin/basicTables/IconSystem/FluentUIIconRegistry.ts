// FluentUIIconRegistry.ts - FluentUI icon SVG paths and metadata
// Maps FluentUI icon expressions to SVG content, emulating the Blazor FluentUI.Icons system

export interface FluentUIIconDefinition {
  name: string;
  variant: 'Regular' | 'Filled';
  size: 'Size16' | 'Size20' | 'Size24' | 'Size32';
  viewBox: string;
  svgContent: string;
}

// FluentUI icon registry organized by name -> variant -> size
export const FLUENTUI_ICON_REGISTRY: {
  [iconName: string]: {
    [variant: string]: {
      [size: string]: FluentUIIconDefinition;
    };
  };
} = {
  // Common navigation and admin icons
  Settings: {
    Regular: {
      Size16: {
        name: 'Settings',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M8.5 1C8.22386 1 8 1.22386 8 1.5V2.5C8 2.77614 8.22386 3 8.5 3H9.5C9.77614 3 10 2.77614 10 2.5V1.5C10 1.22386 9.77614 1 9.5 1H8.5ZM11.5 2.5C11.2239 2.5 11 2.72386 11 3V4C11 4.27614 11.2239 4.5 11.5 4.5H12.5C12.7761 4.5 13 4.27614 13 4V3C13 2.72386 12.7761 2.5 12.5 2.5H11.5Z"/>'
      },
      Size20: {
        name: 'Settings',
        variant: 'Regular',
        size: 'Size20',
        viewBox: '0 0 20 20',
        svgContent: '<path d="M10.5 1.25C10.0858 1.25 9.75 1.58579 9.75 2V3.25C9.75 3.66421 10.0858 4 10.5 4H11.5C11.9142 4 12.25 3.66421 12.25 3.25V2C12.25 1.58579 11.9142 1.25 11.5 1.25H10.5Z"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'Settings',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M8.5 1C8.22386 1 8 1.22386 8 1.5V2.5C8 2.77614 8.22386 3 8.5 3H9.5C9.77614 3 10 2.77614 10 2.5V1.5C10 1.22386 9.77614 1 9.5 1H8.5Z" fill="currentColor"/>'
      }
    }
  },

  Home: {
    Regular: {
      Size16: {
        name: 'Home',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M8.70711 1.29289C8.31658 0.902369 7.68342 0.902369 7.29289 1.29289L2.29289 6.29289C2.10536 6.48043 2 6.73478 2 7V14C2 14.5523 2.44772 15 3 15H6V11C6 10.4477 6.44772 10 7 10H9C9.55228 10 10 10.4477 10 11V15H13C13.5523 15 14 14.5523 14 14V7C14 6.73478 13.8946 6.48043 13.7071 6.29289L8.70711 1.29289Z"/>'
      },
      Size20: {
        name: 'Home',
        variant: 'Regular', 
        size: 'Size20',
        viewBox: '0 0 20 20',
        svgContent: '<path d="M10.8536 2.14645C10.4588 1.75118 9.54124 1.75118 9.14645 2.14645L3.64645 7.64645C3.45118 7.84171 3.25 8.13261 3.25 8.5V17C3.25 17.6904 3.80964 18.25 4.5 18.25H7.5V13C7.5 12.3096 8.05964 11.75 8.75 11.75H11.25C11.9404 11.75 12.5 12.3096 12.5 13V18.25H15.5C16.1904 18.25 16.75 17.6904 16.75 17V8.5C16.75 8.13261 16.5488 7.84171 16.3536 7.64645L10.8536 2.14645Z"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'Home',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M8.70711 1.29289C8.31658 0.902369 7.68342 0.902369 7.29289 1.29289L2.29289 6.29289C2.10536 6.48043 2 6.73478 2 7V14C2 14.5523 2.44772 15 3 15H6V11C6 10.4477 6.44772 10 7 10H9C9.55228 10 10 10.4477 10 11V15H13C13.5523 15 14 14.5523 14 14V7C14 6.73478 13.8946 6.48043 13.7071 6.29289L8.70711 1.29289Z" fill="currentColor"/>'
      }
    }
  },

  Database: {
    Regular: {
      Size16: {
        name: 'Database',
        variant: 'Regular',
        size: 'Size16', 
        viewBox: '0 0 16 16',
        svgContent: '<ellipse cx="8" cy="3.5" rx="6" ry="1.5" stroke="currentColor" fill="none"/><path d="M2 3.5V7.5C2 8.88071 4.68629 10 8 10C11.3137 10 14 8.88071 14 7.5V3.5"/><path d="M2 7.5V11.5C2 12.8807 4.68629 14 8 14C11.3137 14 14 12.8807 14 11.5V7.5"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'Database',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<ellipse cx="8" cy="3.5" rx="6" ry="1.5" fill="currentColor"/><path d="M2 3.5V7.5C2 8.88071 4.68629 10 8 10C11.3137 10 14 8.88071 14 7.5V3.5V7.5C14 8.88071 11.3137 10 8 10C4.68629 10 2 8.88071 2 7.5Z" fill="currentColor"/>'
      }
    }
  },

  Beaker: {
    Regular: {
      Size16: {
        name: 'Beaker',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16', 
        svgContent: '<path d="M6 2V6.5L2.5 11.5C2.16667 12 2.5 12.5 3 12.5H13C13.5 12.5 13.8333 12 13.5 11.5L10 6.5V2H11C11.2761 2 11.5 1.77614 11.5 1.5C11.5 1.22386 11.2761 1 11 1H5C4.72386 1 4.5 1.22386 4.5 1.5C4.5 1.77614 4.72386 2 5 2H6Z"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'Beaker',
        variant: 'Filled', 
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M6 2V6.5L2.5 11.5C2.16667 12 2.5 12.5 3 12.5H13C13.5 12.5 13.8333 12 13.5 11.5L10 6.5V2H11C11.2761 2 11.5 1.77614 11.5 1.5C11.5 1.22386 11.2761 1 11 1H5C4.72386 1 4.5 1.22386 4.5 1.5C4.5 1.77614 4.72386 2 5 2H6Z" fill="currentColor"/>'
      }
    }
  },

  TestTube: {
    Regular: {
      Size16: {
        name: 'TestTube',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M5.5 1C5.22386 1 5 1.22386 5 1.5C5 1.77614 5.22386 2 5.5 2H6V8.5L10 12.5C10.3905 12.8905 11.0237 12.8905 11.4142 12.5C11.8047 12.1095 11.8047 11.4763 11.4142 11.0858L7.5 7.08578V2H8C8.27614 2 8.5 1.77614 8.5 1.5C8.5 1.22386 8.27614 1 8 1H5.5Z"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'TestTube',
        variant: 'Filled',
        size: 'Size16', 
        viewBox: '0 0 16 16',
        svgContent: '<path d="M5.5 1C5.22386 1 5 1.22386 5 1.5C5 1.77614 5.22386 2 5.5 2H6V8.5L10 12.5C10.3905 12.8905 11.0237 12.8905 11.4142 12.5C11.8047 12.1095 11.8047 11.4763 11.4142 11.0858L7.5 7.08578V2H8C8.27614 2 8.5 1.77614 8.5 1.5C8.5 1.22386 8.27614 1 8 1H5.5Z" fill="currentColor"/>'
      }
    }
  },

  // Document and data icons
  DocumentSearch: {
    Regular: {
      Size16: {
        name: 'DocumentSearch',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M4 2C3.44772 2 3 2.44772 3 3V13C3 13.5523 3.44772 14 4 14H12C12.5523 14 13 13.5523 13 13V6H10C9.44772 6 9 5.55228 9 5V2H4ZM10 2.41421V5H12.5858L10 2.41421Z"/><circle cx="7.5" cy="9.5" r="1.5"/><path d="M8.65685 10.6569L10 12"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'DocumentSearch',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M4 2C3.44772 2 3 2.44772 3 3V13C3 13.5523 3.44772 14 4 14H12C12.5523 14 13 13.5523 13 13V6H10C9.44772 6 9 5.55228 9 5V2H4Z" fill="currentColor"/><circle cx="7.5" cy="9.5" r="1.5" fill="white"/>'
      }
    }
  },

  ClipboardTaskList: {
    Regular: {
      Size16: {
        name: 'ClipboardTaskList',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<rect x="4" y="2" width="8" height="12" rx="1" stroke="currentColor" fill="none"/><path d="M6 1H10V3H6V1Z" fill="currentColor"/><path d="M6 6H10"/><path d="M6 8H10"/><path d="M6 10H10"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'ClipboardTaskList',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<rect x="4" y="2" width="8" height="12" rx="1" fill="currentColor"/><path d="M6 1H10V3H6V1Z" fill="white"/><path d="M6 6H10" stroke="white" stroke-width="0.5"/>'
      }
    }
  },

  // Quality and audit icons
  CheckmarkCircle: {
    Regular: {
      Size16: {
        name: 'CheckmarkCircle',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<circle cx="8" cy="8" r="6" stroke="currentColor" fill="none"/><path d="M6 8L7.5 9.5L10.5 6.5" stroke="currentColor" fill="none"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'CheckmarkCircle',
        variant: 'Filled',
        size: 'Size16', 
        viewBox: '0 0 16 16',
        svgContent: '<circle cx="8" cy="8" r="6" fill="currentColor"/><path d="M6 8L7.5 9.5L10.5 6.5" stroke="white" stroke-width="1.5" fill="none"/>'
      }
    }
  },

  // Package and inventory icons
  Box: {
    Regular: {
      Size16: {
        name: 'Box',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M2 5V13C2 13.5523 2.44772 14 3 14H13C13.5523 14 14 13.5523 14 13V5L8 2L2 5Z" stroke="currentColor" fill="none"/><path d="M8 2V8"/><path d="M2 5L14 5"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'Box',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<path d="M2 5V13C2 13.5523 2.44772 14 3 14H13C13.5523 14 14 13.5523 14 13V5L8 2L2 5Z" fill="currentColor"/><path d="M8 2V8" stroke="white"/>'
      }
    }
  },

  // Communication icons
  Mail: {
    Regular: {
      Size16: {
        name: 'Mail',
        variant: 'Regular',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<rect x="2" y="4" width="12" height="8" rx="1" stroke="currentColor" fill="none"/><path d="M2 5L8 9L14 5" stroke="currentColor" fill="none"/>'
      }
    },
    Filled: {
      Size16: {
        name: 'Mail',
        variant: 'Filled',
        size: 'Size16',
        viewBox: '0 0 16 16',
        svgContent: '<rect x="2" y="4" width="12" height="8" rx="1" fill="currentColor"/><path d="M2 5L8 9L14 5" stroke="white" fill="none"/>'
      }
    }
  }
};

/**
 * Look up a FluentUI icon by name, variant, and size
 */
export function findFluentUIIcon(
  iconName: string, 
  variant: string, 
  size: string
): FluentUIIconDefinition | null {
  const iconGroup = FLUENTUI_ICON_REGISTRY[iconName];
  if (!iconGroup) {
    return null;
  }

  const variantGroup = iconGroup[variant];
  if (!variantGroup) {
    return null;
  }

  const iconDefinition = variantGroup[size];
  return iconDefinition || null;
}

/**
 * Get all available FluentUI icon names
 */
export function getAllFluentUIIconNames(): string[] {
  return Object.keys(FLUENTUI_ICON_REGISTRY).sort();
}

/**
 * Get all available variants for a FluentUI icon
 */
export function getFluentUIIconVariants(iconName: string): string[] {
  const iconGroup = FLUENTUI_ICON_REGISTRY[iconName];
  if (!iconGroup) {
    return [];
  }
  return Object.keys(iconGroup);
}

/**
 * Get all available sizes for a FluentUI icon variant
 */
export function getFluentUIIconSizes(iconName: string, variant: string): string[] {
  const iconGroup = FLUENTUI_ICON_REGISTRY[iconName];
  if (!iconGroup) {
    return [];
  }
  
  const variantGroup = iconGroup[variant];
  if (!variantGroup) {
    return [];
  }
  
  return Object.keys(variantGroup);
}

/**
 * Check if a FluentUI icon exists
 */
export function hasFluentUIIcon(iconName: string, variant: string, size: string): boolean {
  return findFluentUIIcon(iconName, variant, size) !== null;
}