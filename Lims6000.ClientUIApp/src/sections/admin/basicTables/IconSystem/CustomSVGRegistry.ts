// CustomSVGRegistry.ts - Custom SVG icon definitions for LIMS-specific icons
// Stores lab-specific and custom SVG icons organized by category

export interface CustomSVGDefinition {
  name: string;
  category: string;
  svgContent: string;
  viewBox: string;
  keywords: string[];
  author?: string;
  description?: string;
}

// Custom SVG registry organized by category -> name
export const CUSTOM_SVG_REGISTRY: {
  [category: string]: {
    [name: string]: CustomSVGDefinition;
  };
} = {
  Lab: {
    Microscope: {
      name: 'Microscope',
      category: 'Lab',
      viewBox: '0 0 24 24',
      svgContent: `
        <path d="M9.5 12C9.5 10.6193 10.6193 9.5 12 9.5C13.3807 9.5 14.5 10.6193 14.5 12C14.5 13.3807 13.3807 14.5 12 14.5C10.6193 14.5 9.5 13.3807 9.5 12Z"/>
        <path d="M7 8V6C7 5.44772 7.44772 5 8 5H16C16.5523 5 17 5.44772 17 6V8"/>
        <path d="M8.5 8V16H15.5V8"/>
        <circle cx="12" cy="18" r="2"/>
        <path d="M12 16V16.5"/>
        <path d="M6 20H18"/>
        <path d="M4 3H20V4H4V3Z"/>
      `,
      keywords: ['microscope', 'lab', 'science', 'magnify', 'examine', 'research'],
      description: 'Laboratory microscope for sample examination'
    },

    TestTube: {
      name: 'TestTube',
      category: 'Lab',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="9" y="2" width="6" height="2" rx="1"/>
        <path d="M10.5 4V16L15 20C15.5523 20 16 19.5523 16 19V16L13.5 4"/>
        <path d="M10.5 4L13.5 4"/>
        <circle cx="11.5" cy="8" r="0.5" fill="currentColor"/>
        <circle cx="12.5" cy="10" r="0.5" fill="currentColor"/>
      `,
      keywords: ['test', 'tube', 'chemistry', 'experiment', 'sample', 'analysis'],
      description: 'Test tube for chemical analysis'
    },

    Beaker: {
      name: 'Beaker',
      category: 'Lab',
      viewBox: '0 0 24 24',
      svgContent: `
        <path d="M8 2H16V8L20 16C20.5523 16 21 16.4477 21 17V18C21 18.5523 20.5523 19 20 19H4C3.44772 19 3 18.5523 3 18V17C3 16.4477 3.44772 16 4 16L8 8V2Z"/>
        <path d="M9 8H15" stroke="currentColor" strokeWidth="0.5"/>
        <path d="M10 10H14" stroke="currentColor" strokeWidth="0.5"/>
      `,
      keywords: ['beaker', 'chemistry', 'lab', 'liquid', 'solution', 'experiment'],
      description: 'Laboratory beaker for mixing solutions'
    },

    Petri: {
      name: 'Petri',
      category: 'Lab',
      viewBox: '0 0 24 24',
      svgContent: `
        <circle cx="12" cy="12" r="8" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <circle cx="12" cy="12" r="6" stroke="currentColor" strokeWidth="0.5" fill="none"/>
        <circle cx="10" cy="10" r="1" fill="currentColor" opacity="0.6"/>
        <circle cx="14" cy="9" r="0.5" fill="currentColor" opacity="0.6"/>
        <circle cx="13" cy="13" r="1.5" fill="currentColor" opacity="0.6"/>
        <circle cx="9" cy="14" r="0.8" fill="currentColor" opacity="0.6"/>
      `,
      keywords: ['petri', 'dish', 'culture', 'bacteria', 'microbiology', 'growth'],
      description: 'Petri dish for bacterial culture'
    },

    Centrifuge: {
      name: 'Centrifuge',
      category: 'Lab',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="6" y="8" width="12" height="10" rx="2" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <circle cx="12" cy="13" r="3" stroke="currentColor" strokeWidth="1" fill="none"/>
        <path d="M10 11L14 15"/>
        <path d="M14 11L10 15"/>
        <rect x="10" y="6" width="4" height="2" fill="currentColor"/>
        <circle cx="9" cy="11" r="1" fill="currentColor"/>
        <circle cx="15" cy="11" r="1" fill="currentColor"/>
        <circle cx="9" cy="15" r="1" fill="currentColor"/>
        <circle cx="15" cy="15" r="1" fill="currentColor"/>
      `,
      keywords: ['centrifuge', 'spin', 'separate', 'lab', 'equipment'],
      description: 'Laboratory centrifuge for sample separation'
    }
  },

  Cannabis: {
    Leaf: {
      name: 'Leaf',
      category: 'Cannabis',
      viewBox: '0 0 24 24',
      svgContent: `
        <path d="M12 2C11 3 10 4.5 10 6.5C8.5 5.5 7 5.8 6 7C7 8.2 8.5 8.5 10 8C9.8 9.5 9.5 11 8.5 12C7 11.2 5.5 11.5 4.5 13C6 14 7.5 13.8 9 13C8.5 14.5 8 16 7.5 17.5C9 17.8 10.5 17.2 11.5 15.5C12.5 17.2 14 17.8 15.5 17.5C15 16 14.5 14.5 14 13C15.5 13.8 17 14 18.5 13C17.5 11.5 16 11.2 14.5 12C13.5 11 13.2 9.5 13 8C14.5 8.5 16 8.2 17 7C16 5.8 14.5 5.5 13 6.5C13 4.5 12 3 12 2Z"/>
      `,
      keywords: ['cannabis', 'marijuana', 'leaf', 'plant', 'hemp'],
      description: 'Cannabis leaf symbol'
    },

    Plant: {
      name: 'Plant',
      category: 'Cannabis',
      viewBox: '0 0 24 24',
      svgContent: `
        <path d="M12 22V12"/>
        <path d="M12 12C10 10 8 8 6 6C8 8 10 10 12 12C14 10 16 8 18 6C16 8 14 10 12 12"/>
        <path d="M12 12C10 14 8 16 6 18C8 16 10 14 12 12C14 14 16 16 18 18C16 16 14 14 12 12"/>
        <path d="M8 20H16"/>
        <ellipse cx="12" cy="20.5" rx="2" ry="0.5" fill="currentColor"/>
      `,
      keywords: ['cannabis', 'plant', 'grow', 'cultivation', 'agriculture'],
      description: 'Cannabis plant growing'
    }
  },

  Quality: {
    Certificate: {
      name: 'Certificate',
      category: 'Quality',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="4" y="3" width="16" height="12" rx="1" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <path d="M8 7H16"/>
        <path d="M8 9H14"/>
        <path d="M8 11H12"/>
        <circle cx="18" cy="18" r="3" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <path d="M16.5 18L17.5 19L19.5 17"/>
        <path d="M16 15L16 21"/>
        <path d="M20 15L20 21"/>
      `,
      keywords: ['certificate', 'quality', 'approval', 'compliance', 'validation'],
      description: 'Quality certificate with approval seal'
    },

    QualityCheck: {
      name: 'QualityCheck',
      category: 'Quality',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="3" y="5" width="18" height="14" rx="2" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <path d="M7 12L10 15L17 8" stroke="currentColor" strokeWidth="2" fill="none"/>
        <circle cx="6" cy="3" r="1" fill="currentColor"/>
        <circle cx="12" cy="3" r="1" fill="currentColor"/>
        <circle cx="18" cy="3" r="1" fill="currentColor"/>
      `,
      keywords: ['quality', 'check', 'approval', 'pass', 'verification'],
      description: 'Quality check approval symbol'
    },

    Scale: {
      name: 'Scale',
      category: 'Quality',
      viewBox: '0 0 24 24',
      svgContent: `
        <path d="M12 2V22"/>
        <circle cx="7" cy="8" r="3" stroke="currentColor" strokeWidth="1" fill="none"/>
        <circle cx="17" cy="8" r="3" stroke="currentColor" strokeWidth="1" fill="none"/>
        <path d="M7 8L17 8"/>
        <rect x="6" y="6.5" width="2" height="3" rx="0.5" fill="currentColor"/>
        <rect x="16" y="6.5" width="2" height="3" rx="0.5" fill="currentColor"/>
        <rect x="10" y="20" width="4" height="2" rx="1" fill="currentColor"/>
      `,
      keywords: ['scale', 'balance', 'measure', 'weight', 'precision'],
      description: 'Precision scale for measurements'
    }
  },

  Storage: {
    Freezer: {
      name: 'Freezer',
      category: 'Storage',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="5" y="4" width="14" height="16" rx="2" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <path d="M8 4V20"/>
        <path d="M5 10H19"/>
        <path d="M10 7H16"/>
        <path d="M10 13H16"/>
        <path d="M10 16H16"/>
        <circle cx="17" cy="7" r="0.5" fill="currentColor"/>
        <path d="M12 2L12 4" stroke="currentColor" strokeWidth="1"/>
        <path d="M10 2L14 2" stroke="currentColor" strokeWidth="1"/>
      `,
      keywords: ['freezer', 'cold', 'storage', 'preserve', 'temperature'],
      description: 'Laboratory freezer for sample storage'
    },

    Cabinet: {
      name: 'Cabinet',
      category: 'Storage',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="4" y="3" width="16" height="18" rx="1" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <path d="M4 12H20"/>
        <circle cx="7" cy="7.5" r="0.5" fill="currentColor"/>
        <circle cx="7" cy="16.5" r="0.5" fill="currentColor"/>
        <rect x="6" y="6" width="12" height="3" rx="0.5" stroke="currentColor" strokeWidth="0.5" fill="none"/>
        <rect x="6" y="15" width="12" height="3" rx="0.5" stroke="currentColor" strokeWidth="0.5" fill="none"/>
      `,
      keywords: ['cabinet', 'storage', 'organize', 'shelves', 'equipment'],
      description: 'Laboratory storage cabinet'
    }
  },

  Instruments: {
    Spectrometer: {
      name: 'Spectrometer',
      category: 'Instruments',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="3" y="8" width="18" height="8" rx="2" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <rect x="5" y="10" width="4" height="4" rx="0.5" stroke="currentColor" strokeWidth="0.8" fill="none"/>
        <circle cx="19" cy="12" r="1" stroke="currentColor" strokeWidth="0.8" fill="none"/>
        <path d="M12 10V14" stroke="currentColor" strokeWidth="0.8"/>
        <path d="M14 10V14" stroke="currentColor" strokeWidth="0.8"/>
        <path d="M16 10V14" stroke="currentColor" strokeWidth="0.8"/>
        <rect x="10" y="6" width="4" height="2" rx="1" fill="currentColor"/>
      `,
      keywords: ['spectrometer', 'analysis', 'spectrum', 'measure', 'instrument'],
      description: 'Spectrometer analysis instrument'
    },

    HPLC: {
      name: 'HPLC',
      category: 'Instruments',
      viewBox: '0 0 24 24',
      svgContent: `
        <rect x="2" y="6" width="20" height="12" rx="2" stroke="currentColor" strokeWidth="1.5" fill="none"/>
        <rect x="4" y="8" width="6" height="8" rx="1" stroke="currentColor" strokeWidth="1" fill="none"/>
        <rect x="12" y="8" width="4" height="8" rx="0.5" stroke="currentColor" strokeWidth="0.8" fill="none"/>
        <rect x="18" y="10" width="2" height="4" rx="0.3" fill="currentColor"/>
        <path d="M6 4V8" stroke="currentColor" strokeWidth="1"/>
        <path d="M8 4V8" stroke="currentColor" strokeWidth="1"/>
        <circle cx="6" cy="3" r="0.5" fill="currentColor"/>
        <circle cx="8" cy="3" r="0.5" fill="currentColor"/>
      `,
      keywords: ['hplc', 'chromatography', 'analysis', 'separation', 'instrument'],
      description: 'HPLC chromatography system'
    }
  }
};

/**
 * Look up a custom SVG icon by category and name
 */
export function findCustomSVG(
  category: string,
  name: string
): CustomSVGDefinition | null {
  const categoryGroup = CUSTOM_SVG_REGISTRY[category];
  if (!categoryGroup) {
    return null;
  }

  const svgDefinition = categoryGroup[name];
  return svgDefinition || null;
}

/**
 * Search custom SVG icons by keyword
 */
export function searchCustomSVGs(keyword: string, limit = 10): CustomSVGDefinition[] {
  const results: CustomSVGDefinition[] = [];
  const searchTerm = keyword.toLowerCase();

  for (const category of Object.values(CUSTOM_SVG_REGISTRY)) {
    for (const svg of Object.values(category)) {
      if (results.length >= limit) {
        return results;
      }

      // Check if keyword matches SVG name, description, or keywords
      if (
        svg.name.toLowerCase().includes(searchTerm) ||
        svg.description?.toLowerCase().includes(searchTerm) ||
        svg.keywords.some(kw => kw.toLowerCase().includes(searchTerm))
      ) {
        results.push(svg);
      }
    }
  }

  return results;
}

/**
 * Get all available custom SVG categories
 */
export function getCustomSVGCategories(): string[] {
  return Object.keys(CUSTOM_SVG_REGISTRY).sort();
}

/**
 * Get all custom SVG names for a category
 */
export function getCustomSVGNames(category: string): string[] {
  const categoryGroup = CUSTOM_SVG_REGISTRY[category];
  if (!categoryGroup) {
    return [];
  }
  return Object.keys(categoryGroup).sort();
}

/**
 * Check if a custom SVG exists
 */
export function hasCustomSVG(category: string, name: string): boolean {
  return findCustomSVG(category, name) !== null;
}

/**
 * Get all custom SVGs (flattened)
 */
export function getAllCustomSVGs(): CustomSVGDefinition[] {
  const allSVGs: CustomSVGDefinition[] = [];
  
  for (const category of Object.values(CUSTOM_SVG_REGISTRY)) {
    allSVGs.push(...Object.values(category));
  }
  
  return allSVGs;
}

/**
 * Add a new custom SVG icon (for runtime registration)
 */
export function registerCustomSVG(svg: CustomSVGDefinition): void {
  if (!CUSTOM_SVG_REGISTRY[svg.category]) {
    CUSTOM_SVG_REGISTRY[svg.category] = {};
  }
  CUSTOM_SVG_REGISTRY[svg.category][svg.name] = svg;
}