// IconExpressionParser.ts - Parses icon expressions into structured data
// Emulates the Blazor system's string parsing approach

export interface ParsedIconExpression {
  /** Original expression string */
  original: string;
  /** Module identifier (Icons, Emojis, AntIcons, Custom, SVG) */
  module: string;
  /** Variant/Style (Regular, Filled, Outlined, etc.) */
  variant?: string;
  /** Size specification (Size16, Size20, etc.) */
  size?: string;
  /** Category/Group for organization */
  category?: string;
  /** Skintone for emojis */
  skintone?: string;
  /** Icon/emoji name */
  name: string;
  /** Whether the expression is valid and parseable */
  isValid: boolean;
  /** Expression type for processor routing */
  type: IconExpressionType;
}

export enum IconExpressionType {
  FluentUI = 'FluentUI',
  Emoji = 'Emoji', 
  AntDesign = 'AntDesign',
  Custom = 'Custom',
  RawSVG = 'RawSVG',
  Invalid = 'Invalid'
}

/**
 * Parses icon expressions following the Blazor pattern:
 * 
 * FluentUI: Icons.{Variant}.{Size}.{IconName}
 * Example: "Icons.Regular.Size16.Settings"
 * 
 * Emojis: Emojis.{Group}.{Style}.{Skintone}.{EmojiName}
 * Example: "Emojis.People.Default.Default.SmilingFace"
 * 
 * Ant Design: AntIcons.{Variant}.{IconName}
 * Example: "AntIcons.Outlined.SettingOutlined"
 * 
 * Custom: Custom.{Category}.{IconName}
 * Example: "Custom.Lab.Microscope"
 * 
 * Raw SVG: SVG.{base64-encoded-content}
 * Example: "SVG.PHN2ZyB3aWR0aD0iMTYi..."
 */
export function parseIconExpression(expression: string): ParsedIconExpression {
  // Handle null, undefined, or empty strings
  if (!expression || typeof expression !== 'string') {
    return createInvalidExpression(expression || '');
  }

  // Clean the expression
  const cleanExpression = expression.trim();
  if (!cleanExpression) {
    return createInvalidExpression(expression);
  }

  // Split by dots (following Blazor approach)
  const parts = cleanExpression.split('.');

  // Determine expression type based on module and part count
  if (parts.length === 0) {
    return createInvalidExpression(expression);
  }

  const module = parts[0].toLowerCase();

  switch (module) {
    case 'icons':
      return parseFluentUIExpression(expression, parts);
    
    case 'emojis':
      return parseEmojiExpression(expression, parts);
    
    case 'anticons':
      return parseAntDesignExpression(expression, parts);
    
    case 'custom':
      return parseCustomExpression(expression, parts);
    
    case 'svg':
      return parseRawSVGExpression(expression, parts);
    
    default:
      // Try to handle simple icon names as fallback to Ant Design
      if (parts.length === 1 && isValidIconName(parts[0])) {
        return parseSimpleIconFallback(expression, parts[0]);
      }
      return createInvalidExpression(expression);
  }
}

/**
 * Parse FluentUI icon expressions: Icons.{Variant}.{Size}.{IconName}
 */
function parseFluentUIExpression(original: string, parts: string[]): ParsedIconExpression {
  if (parts.length !== 4) {
    return createInvalidExpression(original, 'FluentUI icons require format: Icons.{Variant}.{Size}.{IconName}');
  }

  const [module, variant, size, iconName] = parts;

  // Validate variant
  if (!isValidFluentUIVariant(variant)) {
    return createInvalidExpression(original, `Invalid FluentUI variant: ${variant}. Expected: Regular, Filled`);
  }

  // Validate size format
  if (!isValidFluentUISize(size)) {
    return createInvalidExpression(original, `Invalid FluentUI size: ${size}. Expected: Size16, Size20, Size24, Size32`);
  }

  return {
    original,
    module,
    variant,
    size,
    name: iconName,
    isValid: true,
    type: IconExpressionType.FluentUI
  };
}

/**
 * Parse emoji expressions: Emojis.{Group}.{Style}.{Skintone}.{EmojiName}
 */
function parseEmojiExpression(original: string, parts: string[]): ParsedIconExpression {
  if (parts.length !== 5) {
    return createInvalidExpression(original, 'Emoji expressions require format: Emojis.{Group}.{Style}.{Skintone}.{EmojiName}');
  }

  const [module, group, style, skintone, emojiName] = parts;

  return {
    original,
    module,
    variant: group,
    category: style,
    skintone,
    name: emojiName,
    isValid: true,
    type: IconExpressionType.Emoji
  };
}

/**
 * Parse Ant Design expressions: AntIcons.{Variant}.{IconName}
 */
function parseAntDesignExpression(original: string, parts: string[]): ParsedIconExpression {
  if (parts.length !== 3) {
    return createInvalidExpression(original, 'Ant Design icons require format: AntIcons.{Variant}.{IconName}');
  }

  const [module, variant, iconName] = parts;

  // Validate variant
  if (!isValidAntDesignVariant(variant)) {
    return createInvalidExpression(original, `Invalid Ant Design variant: ${variant}. Expected: Outlined, Filled, TwoTone`);
  }

  return {
    original,
    module,
    variant,
    name: iconName,
    isValid: true,
    type: IconExpressionType.AntDesign
  };
}

/**
 * Parse custom SVG expressions: Custom.{Category}.{IconName}
 */
function parseCustomExpression(original: string, parts: string[]): ParsedIconExpression {
  if (parts.length !== 3) {
    return createInvalidExpression(original, 'Custom icons require format: Custom.{Category}.{IconName}');
  }

  const [module, category, iconName] = parts;

  return {
    original,
    module,
    category,
    name: iconName,
    isValid: true,
    type: IconExpressionType.Custom
  };
}

/**
 * Parse raw SVG expressions: SVG.{base64-content}
 */
function parseRawSVGExpression(original: string, parts: string[]): ParsedIconExpression {
  if (parts.length !== 2) {
    return createInvalidExpression(original, 'Raw SVG requires format: SVG.{base64-encoded-svg}');
  }

  const [module, svgContent] = parts;

  // Basic validation of base64 content
  if (!isValidBase64(svgContent)) {
    return createInvalidExpression(original, 'Invalid base64 SVG content');
  }

  return {
    original,
    module,
    name: svgContent,
    isValid: true,
    type: IconExpressionType.RawSVG
  };
}

/**
 * Handle simple icon names as fallback to Ant Design
 */
function parseSimpleIconFallback(original: string, iconName: string): ParsedIconExpression {
  // Convert simple names to Ant Design format
  const antIconName = iconName.endsWith('Outlined') ? iconName : `${iconName}Outlined`;
  
  return {
    original,
    module: 'AntIcons',
    variant: 'Outlined',
    name: antIconName,
    isValid: true,
    type: IconExpressionType.AntDesign
  };
}

/**
 * Create invalid expression result
 */
function createInvalidExpression(original: string, reason?: string): ParsedIconExpression {
  return {
    original,
    module: '',
    name: '',
    isValid: false,
    type: IconExpressionType.Invalid
  };
}

// Validation helpers

function isValidFluentUIVariant(variant: string): boolean {
  const validVariants = ['Regular', 'Filled'];
  return validVariants.includes(variant);
}

function isValidFluentUISize(size: string): boolean {
  const validSizes = ['Size16', 'Size20', 'Size24', 'Size32'];
  return validSizes.includes(size);
}

function isValidAntDesignVariant(variant: string): boolean {
  const validVariants = ['Outlined', 'Filled', 'TwoTone'];
  return validVariants.includes(variant);
}

function isValidIconName(name: string): boolean {
  // Basic validation for icon names (alphanumeric, underscores, hyphens)
  return /^[a-zA-Z][a-zA-Z0-9_-]*$/.test(name);
}

function isValidBase64(str: string): boolean {
  try {
    return btoa(atob(str)) === str;
  } catch (err) {
    return false;
  }
}

// Utility functions for external use

/**
 * Check if an expression is a FluentUI icon
 */
export function isFluentUIExpression(expression: string): boolean {
  const parsed = parseIconExpression(expression);
  return parsed.isValid && parsed.type === IconExpressionType.FluentUI;
}

/**
 * Check if an expression is an emoji
 */
export function isEmojiExpression(expression: string): boolean {
  const parsed = parseIconExpression(expression);
  return parsed.isValid && parsed.type === IconExpressionType.Emoji;
}

/**
 * Check if an expression is an Ant Design icon
 */
export function isAntDesignExpression(expression: string): boolean {
  const parsed = parseIconExpression(expression);
  return parsed.isValid && parsed.type === IconExpressionType.AntDesign;
}

/**
 * Get all supported icon modules
 */
export function getSupportedModules(): string[] {
  return ['Icons', 'Emojis', 'AntIcons', 'Custom', 'SVG'];
}

/**
 * Get supported variants for a module
 */
export function getSupportedVariants(module: string): string[] {
  switch (module.toLowerCase()) {
    case 'icons':
      return ['Regular', 'Filled'];
    case 'anticons':
      return ['Outlined', 'Filled', 'TwoTone'];
    case 'emojis':
      return ['People', 'Objects', 'Nature', 'Food', 'Travel', 'Activities', 'Symbols', 'Flags'];
    default:
      return [];
  }
}