import React from 'react';
import { Navbar, NavbarBrand, NavbarContent, NavbarItem } from '@heroui/react';
import { Menu, Search, Sun, Moon, Package } from 'lucide-react';
import { NCIconButton } from '../base';
import SearchModal from './SearchModal';
import { NotificationsDropdown } from '../notifications';
import { UserProfileMenu } from '../profile';
import { useTopNav } from './useTopNav';

interface TopNavProps {
  onMenuClick?: () => void;
  userName?: string;
  userEmail?: string;
  userAvatar?: string;
  userRole?: string;
  userStatus?: 'active' | 'away' | 'busy' | 'offline';
  organization?: string;
}

const TopNav: React.FC<TopNavProps> = ({
  onMenuClick,
  userName = 'Guest User',
  userEmail = '',
  userAvatar,
  userRole = 'Client User',
  userStatus = 'active',
  organization = 'Customer Portal'
}) => {
  const {
    isDarkMode,
    toggleTheme,
    isSearchModalOpen,
    setIsSearchModalOpen,
    isMac,
    handleLogout
  } = useTopNav();

  return (
    <Navbar 
      isBordered 
      maxWidth="full"
    >
      {/* Left Section */}
      <NavbarContent justify="start">
        {/* Hamburger Menu */}
        <NavbarItem>
          <NCIconButton
            onPress={onMenuClick}
            variant="light"
            aria-label="Toggle sidebar"
          >
            <Menu className="w-5 h-5" />
          </NCIconButton>
        </NavbarItem>

        {/* Logo */}
        <NavbarBrand>
          <Package className="w-8 h-8 text-primary" />
          <p className="font-bold text-foreground hidden sm:block ml-2">NCCP Portal</p>
        </NavbarBrand>
      </NavbarContent>

      {/* Center Section - Search */}
      <NavbarContent className="flex-1 max-w-xl" justify="center">
        <NavbarItem className="w-full">
          <button
            onClick={() => setIsSearchModalOpen(true)}
            className="w-full group"
          >
            <div className="relative w-full flex items-center gap-3 px-4 py-2.5 rounded-xl bg-default-200/60 hover:bg-default-200 dark:bg-default-100/50 dark:hover:bg-default-100 transition-all duration-200 border border-default-200/50 hover:border-default-300 hover:shadow-sm">
              <Search className="w-4 h-4 text-default-400 flex-shrink-0" />
              <span className="flex-1 text-left text-sm text-default-500">
                Search pages, commands, and more...
              </span>
              <div className="flex items-center gap-1 flex-shrink-0">
                <kbd className="min-w-[20px] px-1.5 py-0.5 text-xs font-semibold text-default-500 bg-default-50 dark:bg-default-200 border border-default-200 dark:border-default-300 rounded shadow-sm">
                  {isMac ? '⌘' : 'Ctrl'}
                </kbd>
                <kbd className="min-w-[20px] px-1.5 py-0.5 text-xs font-semibold text-default-500 bg-default-50 dark:bg-default-200 border border-default-200 dark:border-default-300 rounded shadow-sm">
                  K
                </kbd>
              </div>
            </div>
          </button>
        </NavbarItem>
      </NavbarContent>

      {/* Right Section */}
      <NavbarContent justify="end">
        {/* Notifications */}
        <NavbarItem>
          <NotificationsDropdown 
            onViewAll={() => console.log('View all notifications')}
            onMarkAllAsRead={() => console.log('Mark all as read')}
            onSettings={() => console.log('Notification settings')}
          />
        </NavbarItem>

        {/* Theme Toggle */}
        <NavbarItem>
          <NCIconButton
            onPress={toggleTheme}
            variant="light"
            aria-label={isDarkMode ? 'Switch to light mode' : 'Switch to dark mode'}
          >
            {isDarkMode ? (
              <Sun className="w-5 h-5 text-default-600" />
            ) : (
              <Moon className="w-5 h-5 text-default-600" />
            )}
          </NCIconButton>
        </NavbarItem>

        {/* User Profile Menu */}
        <NavbarItem>
          <UserProfileMenu
            userName={userName}
            userEmail={userEmail}
            userAvatar={userAvatar}
            userRole={userRole}
            userStatus={userStatus}
            organization={organization}
            onLogout={handleLogout}
          />
        </NavbarItem>
      </NavbarContent>
      
      {/* Search Modal */}
      <SearchModal 
        isOpen={isSearchModalOpen} 
        onOpenChange={setIsSearchModalOpen} 
      />
    </Navbar>
  );
};

export default TopNav;