import { useState, useEffect } from 'react';
import { useTheme } from '../../contexts/ThemeContext';
import { useAuthStore } from '../../stores/useAuthStore';
import { useNavigate } from 'react-router-dom';

export const useTopNav = () => {
  const { theme, toggleTheme } = useTheme();
  const { logout } = useAuthStore();
  const navigate = useNavigate();
  const isDarkMode = theme === 'dark';
  const [isSearchModalOpen, setIsSearchModalOpen] = useState(false);
  const [isMac, setIsMac] = useState(false);
  
  // Detect OS for keyboard shortcut display
  useEffect(() => {
    // Use userAgent as navigator.platform is deprecated
    const platform = navigator.userAgent.toLowerCase();
    setIsMac(platform.includes('mac') && !platform.includes('windows'));
  }, []);

  // Keyboard shortcut for search (Cmd/Ctrl + K)
  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if ((e.metaKey || e.ctrlKey) && e.key === 'k') {
        e.preventDefault();
        setIsSearchModalOpen(true);
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => document.removeEventListener('keydown', handleKeyDown);
  }, []);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return {
    theme,
    toggleTheme,
    isDarkMode,
    isSearchModalOpen,
    setIsSearchModalOpen,
    isMac,
    handleLogout
  };
};