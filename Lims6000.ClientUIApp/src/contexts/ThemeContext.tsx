import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { limsLightTheme, limsDarkTheme, materialLightTheme, materialDarkTheme } from '../config/theme';

export type ThemeMode = 'ant-light' | 'ant-dark' | 'material-light' | 'material-dark';

interface ThemeContextType {
  themeMode: ThemeMode;
  currentTheme: typeof limsLightTheme;
  toggleTheme: () => void;
  setThemeMode: (mode: ThemeMode) => void;
  getThemeDisplayName: (mode: ThemeMode) => string;
  getNextTheme: () => ThemeMode;
}

const ThemeContext = createContext<ThemeContextType | undefined>(undefined);

interface ThemeProviderProps {
  children: ReactNode;
}

const THEME_STORAGE_KEY = 'lims-theme-mode';

const getStoredTheme = (): ThemeMode => {
  try {
    const stored = localStorage.getItem(THEME_STORAGE_KEY) as ThemeMode;
    if (['ant-light', 'ant-dark', 'material-light', 'material-dark'].includes(stored)) {
      return stored;
    }
    // Migrate old theme values
    if (stored === 'light') return 'ant-light';
    if (stored === 'dark') return 'ant-dark';
    return 'ant-light';
  } catch {
    return 'ant-light';
  }
};

const getSystemTheme = (): ThemeMode => {
  if (typeof window !== 'undefined' && window.matchMedia) {
    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'ant-dark' : 'ant-light';
  }
  return 'ant-light';
};

const getThemeConfig = (mode: ThemeMode) => {
  switch (mode) {
    case 'ant-light':
      return limsLightTheme;
    case 'ant-dark':
      return limsDarkTheme;
    case 'material-light':
      return materialLightTheme;
    case 'material-dark':
      return materialDarkTheme;
    default:
      return limsLightTheme;
  }
};

export const ThemeProvider: React.FC<ThemeProviderProps> = ({ children }) => {
  const [themeMode, setThemeModeState] = useState<ThemeMode>(() => {
    const stored = getStoredTheme();
    return stored || getSystemTheme();
  });

  const currentTheme = getThemeConfig(themeMode);

  const setThemeMode = (mode: ThemeMode) => {
    setThemeModeState(mode);
    try {
      localStorage.setItem(THEME_STORAGE_KEY, mode);
    } catch (error) {
      console.warn('Failed to save theme preference:', error);
    }
  };

  const getThemeDisplayName = (mode: ThemeMode): string => {
    switch (mode) {
      case 'ant-light':
        return 'Ant Design Light';
      case 'ant-dark':
        return 'Ant Design Dark';
      case 'material-light':
        return 'Material Light';
      case 'material-dark':
        return 'Material Dark';
      default:
        return 'Ant Design Light';
    }
  };

  const getNextTheme = (): ThemeMode => {
    switch (themeMode) {
      case 'ant-light':
        return 'ant-dark';
      case 'ant-dark':
        return 'material-light';
      case 'material-light':
        return 'material-dark';
      case 'material-dark':
        return 'ant-light';
      default:
        return 'ant-dark';
    }
  };

  const toggleTheme = () => {
    setThemeMode(getNextTheme());
  };

  // Listen for system theme changes
  useEffect(() => {
    if (typeof window !== 'undefined' && window.matchMedia) {
      const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
      
      const handleChange = (e: MediaQueryListEvent) => {
        // Only update if no preference is stored
        const stored = localStorage.getItem(THEME_STORAGE_KEY);
        if (!stored) {
          setThemeModeState(e.matches ? 'ant-dark' : 'ant-light');
        }
      };

      mediaQuery.addEventListener('change', handleChange);
      return () => mediaQuery.removeEventListener('change', handleChange);
    }
  }, []);

  const value: ThemeContextType = {
    themeMode,
    currentTheme,
    toggleTheme,
    setThemeMode,
    getThemeDisplayName,
    getNextTheme,
  };

  return <ThemeContext.Provider value={value}>{children}</ThemeContext.Provider>;
};

export const useTheme = (): ThemeContextType => {
  const context = useContext(ThemeContext);
  if (!context) {
    throw new Error('useTheme must be used within a ThemeProvider');
  }
  return context;
};