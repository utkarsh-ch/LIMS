import React from 'react';
import { NCDropdown, NCDropdownTrigger, NCDropdownMenu, NCDropdownItem, NCDropdownSection } from '../base';
import { Button, Avatar, Chip } from '@heroui/react';
import { useNavigate } from 'react-router-dom';
import { 
  User,
  Settings,
  HelpCircle,
  LogOut,
  Building,
  Award,
  Activity,
  ChevronDown
} from 'lucide-react';

interface UserProfileMenuProps {
  userName?: string;
  userEmail?: string;
  userAvatar?: string;
  userRole?: string;
  userStatus?: 'active' | 'away' | 'busy' | 'offline';
  organization?: string;
  plan?: 'free' | 'pro' | 'enterprise';
  onLogout?: () => void;
  onProfileClick?: () => void;
  onSettingsClick?: () => void;
  onHelpClick?: () => void;
}

const UserProfileMenu: React.FC<UserProfileMenuProps> = ({
  userName = 'Guest User',
  userEmail = '',
  userAvatar,
  userRole = 'Client User',
  userStatus = 'active',
  organization = 'Customer Portal',
  plan = 'enterprise',
  onLogout,
  onProfileClick,
  onSettingsClick,
  onHelpClick
}) => {
  const navigate = useNavigate();

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'active':
        return 'success';
      case 'away':
        return 'warning';
      case 'busy':
        return 'danger';
      case 'offline':
      default:
        return 'default';
    }
  };

  const getStatusText = (status: string) => {
    switch (status) {
      case 'active':
        return 'Active';
      case 'away':
        return 'Away';
      case 'busy':
        return 'Busy';
      case 'offline':
      default:
        return 'Offline';
    }
  };

  const getPlanBadge = (plan: string) => {
    switch (plan) {
      case 'enterprise':
        return { color: 'secondary' as const, text: 'Enterprise' };
      case 'pro':
        return { color: 'primary' as const, text: 'Pro' };
      case 'free':
      default:
        return { color: 'default' as const, text: 'Free' };
    }
  };

  const handleLogout = () => {
    if (onLogout) {
      onLogout();
    } else {
      console.log('Logout clicked');
      // Default logout logic
    }
  };

  const handleProfileClick = () => {
    if (onProfileClick) {
      onProfileClick();
    } else {
      navigate('/profile');
    }
  };

  const handleSettingsClick = () => {
    if (onSettingsClick) {
      onSettingsClick();
    } else {
      navigate('/settings');
    }
  };

  const handleHelpClick = () => {
    if (onHelpClick) {
      onHelpClick();
    } else {
      navigate('/help');
    }
  };

  return (
    <NCDropdown placement="bottom-end">
      <NCDropdownTrigger>
        <Button
          variant="light"
          className="gap-2 h-10 px-2"
        >
          <div className="flex items-center gap-3">
            <Avatar
              name={userName}
              src={userAvatar}
              size="sm"
              className="flex-shrink-0"
              classNames={{
                base: "ring-2 ring-offset-2 ring-offset-background ring-default-200 dark:ring-default-100"
              }}
              showFallback
              fallback={
                <User className="w-4 h-4 text-default-500" />
              }
            />
            <div className="hidden md:flex flex-col items-start">
              <span className="text-sm font-medium text-foreground">{userName}</span>
              <span className="text-xs text-default-500">{userRole}</span>
            </div>
            <ChevronDown className="w-4 h-4 text-default-400" />
          </div>
        </Button>
      </NCDropdownTrigger>
      <NCDropdownMenu 
        aria-label="User profile menu"
        className="w-80"
      >
        {/* User Profile Section */}
        <NCDropdownSection showDivider>
          <NCDropdownItem
            key="profile-header"
            className="h-auto gap-2 py-3 px-4"
            textValue="User Profile"
            isReadOnly
          >
            <div className="flex gap-3">
              <Avatar
                name={userName}
                src={userAvatar}
                size="lg"
                className="flex-shrink-0"
                showFallback
                fallback={
                  <User className="w-6 h-6 text-default-500" />
                }
              />
              <div className="flex flex-col flex-1">
                <div className="flex items-start justify-between">
                  <div>
                    <p className="text-base font-semibold text-foreground">{userName}</p>
                    <p className="text-sm text-default-500">{userEmail}</p>
                  </div>
                  <Chip 
                    size="sm" 
                    color={getStatusColor(userStatus)}
                    variant="dot"
                    classNames={{
                      dot: "w-2 h-2"
                    }}
                  >
                    {getStatusText(userStatus)}
                  </Chip>
                </div>
                <div className="flex items-center gap-2 mt-2">
                  <div className="flex items-center gap-1">
                    <Building className="w-3 h-3 text-default-400" />
                    <span className="text-xs text-default-600">{organization}</span>
                  </div>
                  <Chip 
                    size="sm" 
                    color={getPlanBadge(plan).color}
                    variant="flat"
                    startContent={<Award className="w-3 h-3" />}
                  >
                    {getPlanBadge(plan).text}
                  </Chip>
                </div>
              </div>
            </div>
          </NCDropdownItem>
        </NCDropdownSection>


        {/* Main Menu Items */}
        <NCDropdownSection showDivider>
          <NCDropdownItem
            key="view-profile"
            startContent={<User className="w-4 h-4 text-default-600" />}
            onPress={handleProfileClick}
            className="text-foreground"
          >
            <div className="flex flex-col">
              <span className="text-foreground">My Profile</span>
              <span className="text-xs text-default-500">View and edit your profile</span>
            </div>
          </NCDropdownItem>
          <NCDropdownItem
            key="account-settings"
            startContent={<Settings className="w-4 h-4 text-default-600" />}
            onPress={handleSettingsClick}
            className="text-foreground"
          >
            <div className="flex flex-col">
              <span className="text-foreground">Settings</span>
              <span className="text-xs text-default-500">Manage preferences</span>
            </div>
          </NCDropdownItem>
          <NCDropdownItem
            key="activity"
            startContent={<Activity className="w-4 h-4 text-default-600" />}
            onPress={() => navigate('/activity')}
            className="text-foreground"
          >
            <div className="flex flex-col">
              <span className="text-foreground">Activity</span>
              <span className="text-xs text-default-500">View your activity log</span>
            </div>
          </NCDropdownItem>
        </NCDropdownSection>

        {/* Support */}
        <NCDropdownSection showDivider>
          <NCDropdownItem
            key="help"
            startContent={<HelpCircle className="w-4 h-4 text-default-600" />}
            onPress={handleHelpClick}
            className="text-foreground"
          >
            <div className="flex flex-col">
              <span className="text-foreground">Help & Support</span>
              <span className="text-xs text-default-500">Get help and support</span>
            </div>
          </NCDropdownItem>
        </NCDropdownSection>

        {/* Logout */}
        <NCDropdownSection>
          <NCDropdownItem
            key="logout"
            color="danger"
            startContent={<LogOut className="w-4 h-4 text-danger group-hover:text-danger-foreground" />}
            onPress={handleLogout}
            className="text-danger group"
          >
            <div className="flex flex-col">
              <span className="font-semibold text-danger group-hover:text-danger-foreground">Log Out</span>
              <span className="text-xs text-danger/80 group-hover:text-danger-foreground/80">Sign out of your account</span>
            </div>
          </NCDropdownItem>
        </NCDropdownSection>
      </NCDropdownMenu>
    </NCDropdown>
  );
};

export default UserProfileMenu;