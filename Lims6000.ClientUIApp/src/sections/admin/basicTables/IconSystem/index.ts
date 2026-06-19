// index.ts - Icon system exports
// Provides clean imports for the icon rendering system

// Main components
export { default as IconRenderer } from './IconRenderer';
export type { IconRendererProps } from './IconRenderer';
export { FluentUIIcon, EmojiIcon, AntIcon, CustomIcon } from './IconRenderer';

// Expression parsing
export { parseIconExpression, IconExpressionType } from './IconExpressionParser';
export type { ParsedIconExpression } from './IconExpressionParser';
export {
  isFluentUIExpression,
  isEmojiExpression,
  isAntDesignExpression,
  getSupportedModules,
  getSupportedVariants
} from './IconExpressionParser';

// FluentUI icons
export {
  findFluentUIIcon,
  getAllFluentUIIconNames,
  getFluentUIIconVariants,
  getFluentUIIconSizes,
  hasFluentUIIcon
} from './FluentUIIconRegistry';
export type { FluentUIIconDefinition } from './FluentUIIconRegistry';

// Emojis
export {
  findEmoji,
  searchEmojis,
  getEmojiGroups,
  getEmojiStyles,
  getEmojiSkintones,
  getEmojiNames,
  hasEmoji,
  getRandomEmoji
} from './EmojiRegistry';
export type { EmojiDefinition } from './EmojiRegistry';

// Ant Design icons
export {
  findAntDesignIcon,
  searchAntDesignIcons,
  getAntDesignIconNames,
  getAntDesignVariants,
  hasAntDesignIcon,
  getAllAntDesignIcons
} from './AntDesignIconRegistry';
export type { AntDesignIconDefinition } from './AntDesignIconRegistry';

// Custom SVG icons
export {
  findCustomSVG,
  searchCustomSVGs,
  getCustomSVGCategories,
  getCustomSVGNames,
  hasCustomSVG,
  getAllCustomSVGs,
  registerCustomSVG
} from './CustomSVGRegistry';
export type { CustomSVGDefinition } from './CustomSVGRegistry';

// Convenience functions for icon discovery

/**
 * Search all icon types by keyword
 */
export function searchAllIcons(keyword: string, limit = 20): Array<{
  type: string;
  expression: string;
  name: string;
  description?: string;
  keywords: string[];
}> {
  const results: Array<{
    type: string;
    expression: string;
    name: string;
    description?: string;
    keywords: string[];
  }> = [];

  // Import search functions
  const { searchEmojis } = require('./EmojiRegistry');
  const { searchAntDesignIcons } = require('./AntDesignIconRegistry');
  const { searchCustomSVGs } = require('./CustomSVGRegistry');

  // Search emojis
  const emojis = searchEmojis(keyword, Math.ceil(limit / 4));
  emojis.forEach(emoji => {
    results.push({
      type: 'Emoji',
      expression: `Emojis.${emoji.group}.${emoji.style}.${emoji.skintone}.${emoji.name}`,
      name: emoji.name,
      keywords: emoji.keywords
    });
  });

  // Search Ant Design icons
  const antIcons = searchAntDesignIcons(keyword, Math.ceil(limit / 4));
  antIcons.forEach(icon => {
    results.push({
      type: 'AntDesign',
      expression: `AntIcons.${icon.variant}.${icon.name}`,
      name: icon.name,
      keywords: icon.keywords
    });
  });

  // Search custom SVGs
  const customSvgs = searchCustomSVGs(keyword, Math.ceil(limit / 4));
  customSvgs.forEach(svg => {
    results.push({
      type: 'Custom',
      expression: `Custom.${svg.category}.${svg.name}`,
      name: svg.name,
      description: svg.description,
      keywords: svg.keywords
    });
  });

  return results.slice(0, limit);
}

/**
 * Get icon suggestions based on context
 */
export function getIconSuggestions(context: 'lab' | 'admin' | 'quality' | 'navigation' | 'general' = 'general'): string[] {
  const suggestions: Record<string, string[]> = {
    lab: [
      'Icons.Regular.Size16.Beaker',
      'Icons.Regular.Size16.TestTube', 
      'Emojis.Objects.Default.Default.Microscope',
      'Emojis.Objects.Default.Default.TestTube',
      'Custom.Lab.Microscope',
      'Custom.Lab.Beaker',
      'Custom.Lab.Petri',
      'AntIcons.Outlined.ExperimentOutlined'
    ],
    admin: [
      'Icons.Regular.Size16.Settings',
      'AntIcons.Outlined.SettingOutlined',
      'AntIcons.Outlined.UserOutlined',
      'AntIcons.Outlined.TeamOutlined',
      'AntIcons.Outlined.DatabaseOutlined',
      'Icons.Regular.Size16.Database'
    ],
    quality: [
      'Custom.Quality.Certificate',
      'Custom.Quality.QualityCheck',
      'AntIcons.Outlined.CheckCircleOutlined',
      'AntIcons.Outlined.SafetyCertificateOutlined',
      'AntIcons.Outlined.ShieldOutlined',
      'Emojis.Symbols.Default.Default.CheckMark'
    ],
    navigation: [
      'Icons.Regular.Size16.Home',
      'AntIcons.Outlined.HomeOutlined',
      'AntIcons.Outlined.MenuOutlined',
      'AntIcons.Outlined.BarsOutlined',
      'AntIcons.Outlined.AppstoreOutlined'
    ],
    general: [
      'AntIcons.Outlined.HomeOutlined',
      'AntIcons.Outlined.SettingOutlined',
      'AntIcons.Outlined.UserOutlined',
      'AntIcons.Outlined.FileTextOutlined',
      'Emojis.Symbols.Default.Default.Star'
    ]
  };

  return suggestions[context] || suggestions.general;
}

/**
 * Validate an icon expression without rendering
 */
export function validateIconExpression(expression: string): {
  isValid: boolean;
  type?: string;
  error?: string;
} {
  try {
    const parsed = parseIconExpression(expression);
    return {
      isValid: parsed.isValid,
      type: parsed.type,
      error: parsed.isValid ? undefined : 'Invalid expression format'
    };
  } catch (error) {
    return {
      isValid: false,
      error: error instanceof Error ? error.message : 'Unknown validation error'
    };
  }
}