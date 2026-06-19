import React from 'react';
import { NCDropdown, NCDropdownTrigger, NCDropdownMenu, NCDropdownItem, NCDropdownSection } from '../base';
import { Button, Badge, Avatar, Chip } from '@heroui/react';
import { 
  Bell, 
  CheckCircle, 
  AlertCircle, 
  Info, 
  XCircle, 
  Package, 
  FlaskConical,
  Users,
  FileText,
  Clock,
  CheckCheck,
  Archive,
  Settings
} from 'lucide-react';

interface Notification {
  id: string;
  type: 'success' | 'error' | 'warning' | 'info';
  title: string;
  description: string;
  timestamp: string;
  isRead: boolean;
  avatar?: string;
  actionLabel?: string;
  category?: 'sample' | 'order' | 'client' | 'system';
}

interface NotificationsDropdownProps {
  notifications?: Notification[];
  unreadCount?: number;
  onMarkAsRead?: (id: string) => void;
  onMarkAllAsRead?: () => void;
  onArchive?: (id: string) => void;
  onDelete?: (id: string) => void;
  onViewAll?: () => void;
  onSettings?: () => void;
}

const defaultNotifications: Notification[] = [
  {
    id: '1',
    type: 'success',
    title: 'Sample Test Completed',
    description: 'THC potency test for sample #NC-2024-001 has been completed with results: 24.3%',
    timestamp: '2 min ago',
    isRead: false,
    category: 'sample'
  },
  {
    id: '2',
    type: 'info',
    title: 'New Order Received',
    description: 'Green Leaf Dispensary placed an order for 5 sample tests',
    timestamp: '15 min ago',
    isRead: false,
    category: 'order'
  },
  {
    id: '3',
    type: 'warning',
    title: 'Client License Expiring',
    description: 'Ohio Growers Co. license expires in 7 days. Remind them to renew.',
    timestamp: '1 hour ago',
    isRead: true,
    actionLabel: 'Send Reminder',
    category: 'client'
  },
  {
    id: '4',
    type: 'error',
    title: 'Test Failed QC',
    description: 'Sample #NC-2024-002 failed quality control. Retest required.',
    timestamp: 'Yesterday',
    isRead: true,
    category: 'sample'
  },
  {
    id: '5',
    type: 'info',
    title: 'Monthly Report Available',
    description: 'Your October 2024 testing summary report is ready to download',
    timestamp: 'Yesterday',
    isRead: true,
    category: 'system'
  }
];

const NotificationsDropdown: React.FC<NotificationsDropdownProps> = ({
  notifications = defaultNotifications,
  unreadCount = 5,
  onMarkAsRead,
  onMarkAllAsRead,
  onViewAll,
  onSettings
}) => {
  const getNotificationIcon = (type: Notification['type']) => {
    switch (type) {
      case 'success':
        return <CheckCircle className="w-5 h-5 text-success" />;
      case 'error':
        return <XCircle className="w-5 h-5 text-danger" />;
      case 'warning':
        return <AlertCircle className="w-5 h-5 text-warning" />;
      case 'info':
      default:
        return <Info className="w-5 h-5 text-primary" />;
    }
  };

  const getCategoryIcon = (category?: Notification['category']) => {
    switch (category) {
      case 'sample':
        return <FlaskConical className="w-4 h-4 text-default-600" />;
      case 'order':
        return <Package className="w-4 h-4 text-default-600" />;
      case 'client':
        return <Users className="w-4 h-4 text-default-600" />;
      case 'system':
        return <Settings className="w-4 h-4 text-default-600" />;
      default:
        return <FileText className="w-4 h-4 text-default-600" />;
    }
  };

  const getCategoryColor = (category?: Notification['category']) => {
    switch (category) {
      case 'sample':
        return 'primary';
      case 'order':
        return 'success';
      case 'client':
        return 'secondary';
      case 'system':
        return 'warning';
      default:
        return 'default';
    }
  };

  // Group notifications by date
  const todayNotifications = notifications.slice(0, 3);
  const yesterdayNotifications = notifications.slice(3);

  return (
    <NCDropdown placement="bottom-end">
      <NCDropdownTrigger>
        <Button
          variant="light"
          isIconOnly
          className="relative"
        >
          <Bell className="w-5 h-5 text-default-600" />
          {unreadCount > 0 && (
            <Badge 
              color="danger" 
              size="sm"
              className="absolute -top-1 -right-1"
            >
              {unreadCount}
            </Badge>
          )}
        </Button>
      </NCDropdownTrigger>
      <NCDropdownMenu 
        aria-label="Notifications"
        className="w-96 max-h-[500px] overflow-y-auto hide-scrollbar"
      >
        <NCDropdownItem
          key="header"
          className="h-auto"
          textValue="Header"
          isReadOnly
        >
          <div className="flex items-center justify-between py-1">
            <div className="flex items-center gap-2">
              <span className="text-base font-semibold text-foreground">Notifications</span>
              {unreadCount > 0 && (
                <Chip size="sm" color="danger" variant="flat">
                  {unreadCount} new
                </Chip>
              )}
            </div>
            <div className="flex items-center gap-1">
              {unreadCount > 0 && (
                <Button
                  size="sm"
                  variant="light"
                  startContent={<CheckCheck className="w-4 h-4 text-default-600" />}
                  onPress={onMarkAllAsRead}
                  className="text-xs"
                >
                  Mark all read
                </Button>
              )}
              <Button
                size="sm"
                variant="light"
                isIconOnly
                onPress={onSettings}
              >
                <Settings className="w-4 h-4 text-default-600" />
              </Button>
            </div>
          </div>
        </NCDropdownItem>

        <NCDropdownSection title="Today" showDivider>
          {todayNotifications.map(notification => (
            <NCDropdownItem
              key={notification.id}
              className={`py-2 px-4 mb-2 ${!notification.isRead ? 'bg-primary-50 dark:bg-primary-900/20' : ''}`}
              textValue={notification.title}
              onPress={() => onMarkAsRead?.(notification.id)}
            >
              <div className="flex gap-3 w-full">
                <div className="flex-shrink-0">
                  <div className="relative">
                    <Avatar
                      size="sm"
                      fallback={getNotificationIcon(notification.type)}
                    />
                    <div className="absolute -bottom-1 -right-1">
                      {getCategoryIcon(notification.category)}
                    </div>
                  </div>
                </div>
                <div className="flex-1 min-w-0">
                  <div className="flex items-start justify-between gap-2">
                    <div className="flex-1">
                      <p className="text-sm font-medium text-foreground">
                        {notification.title}
                      </p>
                      <p className="text-xs text-default-500 mt-0.5">
                        {notification.description}
                      </p>
                      <div className="flex items-center gap-2 mt-1.5">
                        <Chip 
                          size="sm" 
                          color={getCategoryColor(notification.category)}
                          variant="flat"
                          startContent={getCategoryIcon(notification.category)}
                        >
                          {notification.category || 'General'}
                        </Chip>
                        <span className="text-xs text-default-400 flex items-center gap-1">
                          <Clock className="w-3 h-3 text-default-400" />
                          {notification.timestamp}
                        </span>
                        {notification.actionLabel && (
                          <Button
                            size="sm"
                            variant="flat"
                            color="warning"
                            className="text-xs h-6 px-2"
                          >
                            {notification.actionLabel}
                          </Button>
                        )}
                      </div>
                    </div>
                    {!notification.isRead && (
                      <div className="w-2 h-2 rounded-full bg-primary flex-shrink-0 mt-1.5" />
                    )}
                  </div>
                </div>
              </div>
            </NCDropdownItem>
          ))}
        </NCDropdownSection>

        {yesterdayNotifications.length > 0 ? (
          <NCDropdownSection title="Yesterday" showDivider={false}>
            {yesterdayNotifications.map(notification => (
              <NCDropdownItem
                key={notification.id}
                className="py-2 px-4 mb-2"
                textValue={notification.title}
                onPress={() => onMarkAsRead?.(notification.id)}
              >
                <div className="flex gap-3 w-full">
                  <div className="flex-shrink-0">
                    <div className="relative">
                      <Avatar
                        size="sm"
                        fallback={getNotificationIcon(notification.type)}
                      />
                      <div className="absolute -bottom-1 -right-1">
                        {getCategoryIcon(notification.category)}
                      </div>
                    </div>
                  </div>
                  <div className="flex-1 min-w-0">
                    <div className="flex items-start justify-between gap-2">
                      <div className="flex-1">
                        <p className="text-sm font-medium text-foreground">
                          {notification.title}
                        </p>
                        <p className="text-xs text-default-500 mt-0.5">
                          {notification.description}
                        </p>
                        <div className="flex items-center gap-2 mt-1.5">
                          <Chip 
                            size="sm" 
                            color={getCategoryColor(notification.category)}
                            variant="flat"
                            startContent={getCategoryIcon(notification.category)}
                          >
                            {notification.category || 'General'}
                          </Chip>
                          <span className="text-xs text-default-400 flex items-center gap-1">
                            <Clock className="w-3 h-3 text-default-400" />
                            {notification.timestamp}
                          </span>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </NCDropdownItem>
            ))}
          </NCDropdownSection>
        ) : null}

        <NCDropdownSection className="relative">
          <NCDropdownItem
            key="view-all"
            className="text-center py-2 px-4 text-foreground"
            startContent={<Archive className="w-4 h-4 text-default-600" />}
            onPress={onViewAll}
          >
            <span className="text-foreground">View All Notifications</span>
          </NCDropdownItem>
        </NCDropdownSection>
      </NCDropdownMenu>
    </NCDropdown>
  );
};

export default NotificationsDropdown;