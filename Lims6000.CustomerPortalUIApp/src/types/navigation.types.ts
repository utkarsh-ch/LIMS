import type { ReactNode } from 'react';

export interface TopNavProps {
  onMenuClick?: () => void;
  userName?: string;
  userEmail?: string;
  userAvatar?: string;
}

export interface Notification {
  id: string;
  title: string;
  message: string;
  time: string;
  read: boolean;
  type: 'info' | 'warning' | 'success' | 'error';
}

export interface NavigationItem {
  id: string;
  title: string;
  description: string;
  icon: ReactNode;
  path: string;
}