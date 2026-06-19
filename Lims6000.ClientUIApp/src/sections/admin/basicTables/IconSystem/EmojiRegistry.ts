// EmojiRegistry.ts - Emoji definitions and lookup system
// Maps emoji expressions to Unicode characters or SVG content

export interface EmojiDefinition {
  name: string;
  group: string;
  style: string;
  skintone: string;
  unicode: string;
  svgContent?: string;
  keywords: string[];
}

// Emoji registry organized by group -> style -> skintone -> name
export const EMOJI_REGISTRY: {
  [group: string]: {
    [style: string]: {
      [skintone: string]: {
        [name: string]: EmojiDefinition;
      };
    };
  };
} = {
  People: {
    Default: {
      Default: {
        SmilingFace: {
          name: 'SmilingFace',
          group: 'People',
          style: 'Default',
          skintone: 'Default',
          unicode: '😊',
          keywords: ['smile', 'happy', 'face', 'joy']
        },
        ThumbsUp: {
          name: 'ThumbsUp',
          group: 'People',
          style: 'Default', 
          skintone: 'Default',
          unicode: '👍',
          keywords: ['thumbs', 'up', 'approve', 'good', 'yes']
        },
        WavingHand: {
          name: 'WavingHand',
          group: 'People',
          style: 'Default',
          skintone: 'Default',
          unicode: '👋',
          keywords: ['wave', 'hand', 'hello', 'goodbye']
        },
        FaceWithPartyHorn: {
          name: 'FaceWithPartyHorn',
          group: 'People',
          style: 'Default',
          skintone: 'Default',
          unicode: '🥳',
          keywords: ['party', 'celebrate', 'happy', 'celebration']
        }
      },
      Light: {
        ThumbsUp: {
          name: 'ThumbsUp',
          group: 'People',
          style: 'Default',
          skintone: 'Light',
          unicode: '👍🏻',
          keywords: ['thumbs', 'up', 'approve', 'good', 'yes', 'light']
        },
        WavingHand: {
          name: 'WavingHand',
          group: 'People',
          style: 'Default',
          skintone: 'Light', 
          unicode: '👋🏻',
          keywords: ['wave', 'hand', 'hello', 'goodbye', 'light']
        }
      },
      Medium: {
        ThumbsUp: {
          name: 'ThumbsUp',
          group: 'People',
          style: 'Default',
          skintone: 'Medium',
          unicode: '👍🏽',
          keywords: ['thumbs', 'up', 'approve', 'good', 'yes', 'medium']
        }
      },
      Dark: {
        ThumbsUp: {
          name: 'ThumbsUp',
          group: 'People',
          style: 'Default',
          skintone: 'Dark',
          unicode: '👍🏿',
          keywords: ['thumbs', 'up', 'approve', 'good', 'yes', 'dark']
        }
      }
    }
  },

  Objects: {
    Default: {
      Default: {
        Microscope: {
          name: 'Microscope',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default',
          unicode: '🔬',
          keywords: ['microscope', 'science', 'lab', 'research', 'study']
        },
        TestTube: {
          name: 'TestTube',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default', 
          unicode: '🧪',
          keywords: ['test', 'tube', 'science', 'lab', 'experiment', 'chemistry']
        },
        Computer: {
          name: 'Computer',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default',
          unicode: '💻',
          keywords: ['computer', 'laptop', 'technology', 'work']
        },
        Chart: {
          name: 'Chart',
          group: 'Objects', 
          style: 'Default',
          skintone: 'Default',
          unicode: '📊',
          keywords: ['chart', 'graph', 'data', 'statistics', 'analytics']
        },
        Clipboard: {
          name: 'Clipboard',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default',
          unicode: '📋',
          keywords: ['clipboard', 'list', 'tasks', 'notes', 'document']
        },
        Package: {
          name: 'Package',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default',
          unicode: '📦',
          keywords: ['package', 'box', 'delivery', 'shipping']
        },
        Gear: {
          name: 'Gear',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default', 
          unicode: '⚙️',
          keywords: ['gear', 'settings', 'configure', 'tools', 'mechanical']
        },
        Lock: {
          name: 'Lock',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default',
          unicode: '🔒',
          keywords: ['lock', 'secure', 'privacy', 'protected', 'safety']
        },
        Key: {
          name: 'Key',
          group: 'Objects',
          style: 'Default',
          skintone: 'Default',
          unicode: '🔑',
          keywords: ['key', 'unlock', 'access', 'password', 'security']
        }
      }
    }
  },

  Nature: {
    Default: {
      Default: {
        Plant: {
          name: 'Plant',
          group: 'Nature',
          style: 'Default',
          skintone: 'Default',
          unicode: '🌱',
          keywords: ['plant', 'seedling', 'growth', 'green', 'nature']
        },
        Herb: {
          name: 'Herb',
          group: 'Nature',
          style: 'Default',
          skintone: 'Default',
          unicode: '🌿',
          keywords: ['herb', 'leaf', 'plant', 'green', 'cannabis']
        },
        Tree: {
          name: 'Tree',
          group: 'Nature',
          style: 'Default',
          skintone: 'Default',
          unicode: '🌳',
          keywords: ['tree', 'nature', 'environment', 'forest']
        },
        FlowerBlossom: {
          name: 'FlowerBlossom',
          group: 'Nature',
          style: 'Default',
          skintone: 'Default',
          unicode: '🌸',
          keywords: ['flower', 'blossom', 'pink', 'beauty', 'spring']
        }
      }
    }
  },

  Symbols: {
    Default: {
      Default: {
        CheckMark: {
          name: 'CheckMark',
          group: 'Symbols',
          style: 'Default',
          skintone: 'Default',
          unicode: '✅',
          keywords: ['check', 'mark', 'correct', 'done', 'approve', 'success']
        },
        CrossMark: {
          name: 'CrossMark',
          group: 'Symbols',
          style: 'Default',
          skintone: 'Default',
          unicode: '❌',
          keywords: ['cross', 'mark', 'wrong', 'error', 'no', 'reject']
        },
        Warning: {
          name: 'Warning',
          group: 'Symbols',
          style: 'Default',
          skintone: 'Default',
          unicode: '⚠️',
          keywords: ['warning', 'caution', 'alert', 'attention', 'danger']
        },
        Information: {
          name: 'Information',
          group: 'Symbols',
          style: 'Default',
          skintone: 'Default',
          unicode: 'ℹ️',
          keywords: ['information', 'info', 'help', 'details']
        },
        Star: {
          name: 'Star',
          group: 'Symbols',
          style: 'Default',
          skintone: 'Default',
          unicode: '⭐',
          keywords: ['star', 'favorite', 'rating', 'quality', 'excellence']
        },
        QuestionMark: {
          name: 'QuestionMark',
          group: 'Symbols',
          style: 'Default',
          skintone: 'Default',
          unicode: '❓',
          keywords: ['question', 'help', 'unknown', 'ask', 'query']
        }
      }
    }
  },

  Activities: {
    Default: {
      Default: {
        Target: {
          name: 'Target',
          group: 'Activities',
          style: 'Default', 
          skintone: 'Default',
          unicode: '🎯',
          keywords: ['target', 'goal', 'aim', 'focus', 'objective']
        },
        Trophy: {
          name: 'Trophy',
          group: 'Activities',
          style: 'Default',
          skintone: 'Default',
          unicode: '🏆',
          keywords: ['trophy', 'award', 'winner', 'achievement', 'success']
        }
      }
    }
  }
};

/**
 * Look up an emoji by group, style, skintone, and name
 */
export function findEmoji(
  group: string,
  style: string, 
  skintone: string,
  name: string
): EmojiDefinition | null {
  const groupData = EMOJI_REGISTRY[group];
  if (!groupData) {
    return null;
  }

  const styleData = groupData[style];
  if (!styleData) {
    return null;
  }

  const skintoneData = styleData[skintone];
  if (!skintoneData) {
    return null;
  }

  const emoji = skintoneData[name];
  return emoji || null;
}

/**
 * Search emojis by keyword
 */
export function searchEmojis(keyword: string, limit = 10): EmojiDefinition[] {
  const results: EmojiDefinition[] = [];
  const searchTerm = keyword.toLowerCase();

  for (const group of Object.values(EMOJI_REGISTRY)) {
    for (const style of Object.values(group)) {
      for (const skintone of Object.values(style)) {
        for (const emoji of Object.values(skintone)) {
          if (results.length >= limit) {
            return results;
          }

          // Check if keyword matches emoji name or keywords
          if (
            emoji.name.toLowerCase().includes(searchTerm) ||
            emoji.keywords.some(kw => kw.toLowerCase().includes(searchTerm))
          ) {
            results.push(emoji);
          }
        }
      }
    }
  }

  return results;
}

/**
 * Get all available emoji groups
 */
export function getEmojiGroups(): string[] {
  return Object.keys(EMOJI_REGISTRY);
}

/**
 * Get all available styles for a group
 */
export function getEmojiStyles(group: string): string[] {
  const groupData = EMOJI_REGISTRY[group];
  if (!groupData) {
    return [];
  }
  return Object.keys(groupData);
}

/**
 * Get all available skintones for a group and style
 */
export function getEmojiSkintones(group: string, style: string): string[] {
  const groupData = EMOJI_REGISTRY[group];
  if (!groupData) {
    return [];
  }

  const styleData = groupData[style];
  if (!styleData) {
    return [];
  }

  return Object.keys(styleData);
}

/**
 * Get all emoji names for a group, style, and skintone
 */
export function getEmojiNames(group: string, style: string, skintone: string): string[] {
  const groupData = EMOJI_REGISTRY[group];
  if (!groupData) {
    return [];
  }

  const styleData = groupData[style];
  if (!styleData) {
    return [];
  }

  const skintoneData = styleData[skintone];
  if (!skintoneData) {
    return [];
  }

  return Object.keys(skintoneData);
}

/**
 * Check if an emoji exists
 */
export function hasEmoji(group: string, style: string, skintone: string, name: string): boolean {
  return findEmoji(group, style, skintone, name) !== null;
}

/**
 * Get a random emoji from any group
 */
export function getRandomEmoji(): EmojiDefinition | null {
  const allEmojis: EmojiDefinition[] = [];

  for (const group of Object.values(EMOJI_REGISTRY)) {
    for (const style of Object.values(group)) {
      for (const skintone of Object.values(style)) {
        allEmojis.push(...Object.values(skintone));
      }
    }
  }

  if (allEmojis.length === 0) {
    return null;
  }

  const randomIndex = Math.floor(Math.random() * allEmojis.length);
  return allEmojis[randomIndex];
}