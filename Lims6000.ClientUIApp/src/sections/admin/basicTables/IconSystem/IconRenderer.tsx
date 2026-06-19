// IconRenderer.tsx - Main icon rendering component
// Emulates the Blazor dual-component approach with multiple processor support

import React, { useMemo } from 'react';
import { parseIconExpression, IconExpressionType } from './IconExpressionParser';
import { findFluentUIIcon } from './FluentUIIconRegistry';
import { findEmoji } from './EmojiRegistry';
import { findAntDesignIcon } from './AntDesignIconRegistry';
import { findCustomSVG } from './CustomSVGRegistry';

export interface IconRendererProps {
  /** Icon expression string (e.g., "Icons.Regular.Size16.Settings") */
  iconExpression?: string | null;
  /** Icon color (CSS color value) */
  color?: string;
  /** Icon size in pixels */
  size?: number;
  /** Additional CSS class name */
  className?: string;
  /** Additional CSS styles */
  style?: React.CSSProperties;
  /** Tooltip title (optional) */
  title?: string;
}

/**
 * Main icon renderer component that processes icon expressions and renders appropriate icons
 * Follows the Blazor pattern of trying multiple processors until one succeeds
 */
const IconRenderer: React.FC<IconRendererProps> = ({
  iconExpression,
  color = 'currentColor',
  size = 16,
  className,
  style,
  title
}) => {
  // Parse the expression and determine rendering approach
  const parsed = useMemo(() => {
    if (!iconExpression) return null;
    return parseIconExpression(iconExpression);
  }, [iconExpression]);

  // Early return for invalid or missing expressions
  if (!parsed || !parsed.isValid) {
    return null;
  }

  // Build base styles
  const baseStyles: React.CSSProperties = {
    display: 'inline-block',
    width: size,
    height: size,
    fontSize: size,
    color,
    ...style
  };

  // Try processors in order based on expression type (like Blazor's dual component approach)
  const renderedIcon = useMemo(() => {
    switch (parsed.type) {
      case IconExpressionType.FluentUI:
        return renderFluentUIIcon(parsed, baseStyles);
      
      case IconExpressionType.Emoji:
        return renderEmoji(parsed, baseStyles);
      
      case IconExpressionType.AntDesign:
        return renderAntDesignIcon(parsed, baseStyles);
      
      case IconExpressionType.Custom:
        return renderCustomSVG(parsed, baseStyles);
      
      case IconExpressionType.RawSVG:
        return renderRawSVG(parsed, baseStyles);
      
      default:
        return null;
    }
  }, [parsed, baseStyles]);

  if (!renderedIcon) {
    return null;
  }

  return (
    <span 
      className={className}
      title={title || parsed.original}
      role="img"
      aria-label={parsed.name}
    >
      {renderedIcon}
    </span>
  );
};

/**
 * Render FluentUI icon as SVG (emulating Blazor's FluentUI rendering)
 */
function renderFluentUIIcon(
  parsed: any, 
  styles: React.CSSProperties
): React.ReactNode | null {
  if (!parsed.variant || !parsed.size || !parsed.name) {
    return null;
  }

  const iconDef = findFluentUIIcon(parsed.name, parsed.variant, parsed.size);
  if (!iconDef) {
    return null;
  }

  return (
    <svg
      style={styles}
      focusable="false"
      viewBox={iconDef.viewBox}
      aria-hidden="true"
      dangerouslySetInnerHTML={{ __html: iconDef.svgContent }}
    />
  );
}

/**
 * Render emoji as Unicode character or SVG
 */
function renderEmoji(
  parsed: any,
  styles: React.CSSProperties
): React.ReactNode | null {
  if (!parsed.variant || !parsed.category || !parsed.skintone || !parsed.name) {
    return null;
  }

  const emoji = findEmoji(parsed.variant, parsed.category, parsed.skintone, parsed.name);
  if (!emoji) {
    return null;
  }

  // If SVG content is available, use it (emulating Blazor's SVG approach)
  if (emoji.svgContent) {
    return (
      <svg
        style={styles}
        focusable="false"
        viewBox="0 0 32 32"
        aria-hidden="true"
        dangerouslySetInnerHTML={{ __html: emoji.svgContent }}
      />
    );
  }

  // Otherwise use Unicode character
  return (
    <span style={styles}>
      {emoji.unicode}
    </span>
  );
}

/**
 * Render Ant Design icon component
 */
function renderAntDesignIcon(
  parsed: any,
  styles: React.CSSProperties
): React.ReactNode | null {
  if (!parsed.variant || !parsed.name) {
    return null;
  }

  const iconDef = findAntDesignIcon(parsed.variant, parsed.name);
  if (!iconDef || !iconDef.component) {
    return null;
  }

  const IconComponent = iconDef.component;
  return (
    <IconComponent 
      style={styles}
      aria-hidden="true"
    />
  );
}

/**
 * Render custom SVG icon
 */
function renderCustomSVG(
  parsed: any,
  styles: React.CSSProperties
): React.ReactNode | null {
  if (!parsed.category || !parsed.name) {
    return null;
  }

  const svgDef = findCustomSVG(parsed.category, parsed.name);
  if (!svgDef) {
    return null;
  }

  return (
    <svg
      style={styles}
      focusable="false"
      viewBox={svgDef.viewBox}
      aria-hidden="true"
      dangerouslySetInnerHTML={{ __html: svgDef.svgContent }}
    />
  );
}

/**
 * Render raw SVG from base64 content
 */
function renderRawSVG(
  parsed: any,
  styles: React.CSSProperties
): React.ReactNode | null {
  if (!parsed.name) {
    return null;
  }

  try {
    // Decode base64 SVG content
    const decodedSVG = atob(parsed.name);
    
    // Basic validation - should start with <svg
    if (!decodedSVG.toLowerCase().startsWith('<svg')) {
      return null;
    }

    return (
      <span
        style={styles}
        dangerouslySetInnerHTML={{ __html: decodedSVG }}
      />
    );
  } catch (error) {
    console.warn('Failed to decode raw SVG:', error);
    return null;
  }
}

export default IconRenderer;

// Export convenience components for specific icon types

/**
 * FluentUI icon component
 */
export const FluentUIIcon: React.FC<{
  name: string;
  variant?: 'Regular' | 'Filled';
  size?: 'Size16' | 'Size20' | 'Size24' | 'Size32';
  color?: string;
  className?: string;
}> = ({ name, variant = 'Regular', size = 'Size16', color, className }) => {
  const expression = `Icons.${variant}.${size}.${name}`;
  return (
    <IconRenderer 
      iconExpression={expression}
      color={color}
      className={className}
    />
  );
};

/**
 * Emoji component
 */
export const EmojiIcon: React.FC<{
  name: string;
  group?: string;
  style?: string;
  skintone?: string;
  size?: number;
  className?: string;
}> = ({ name, group = 'Objects', style = 'Default', skintone = 'Default', size, className }) => {
  const expression = `Emojis.${group}.${style}.${skintone}.${name}`;
  return (
    <IconRenderer 
      iconExpression={expression}
      size={size}
      className={className}
    />
  );
};

/**
 * Ant Design icon component
 */
export const AntIcon: React.FC<{
  name: string;
  variant?: 'Outlined' | 'Filled' | 'TwoTone';
  color?: string;
  size?: number;
  className?: string;
}> = ({ name, variant = 'Outlined', color, size, className }) => {
  const expression = `AntIcons.${variant}.${name}`;
  return (
    <IconRenderer 
      iconExpression={expression}
      color={color}
      size={size}
      className={className}
    />
  );
};

/**
 * Custom SVG icon component
 */
export const CustomIcon: React.FC<{
  name: string;
  category: string;
  color?: string;
  size?: number;
  className?: string;
}> = ({ name, category, color, size, className }) => {
  const expression = `Custom.${category}.${name}`;
  return (
    <IconRenderer 
      iconExpression={expression}
      color={color}
      size={size}
      className={className}
    />
  );
};