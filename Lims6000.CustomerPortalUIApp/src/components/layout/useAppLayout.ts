import { useState } from 'react';
import { useAuthStore } from '../../stores/useAuthStore';

export const useAppLayout = () => {
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);
  const { user } = useAuthStore();

  const toggleSidebar = () => {
    setIsSidebarOpen(!isSidebarOpen);
  };

  const closeSidebar = () => {
    setIsSidebarOpen(false);
  };

  // Format role display name
  const formatRoleName = (role: string): string => {
    const roleMap: Record<string, string> = {
      'ClientAdmin': 'Administrator',
      'ClientUser': 'User',
      'ClientViewer': 'Viewer',
      'Admin': 'Administrator',
      'User': 'User',
      'Viewer': 'Viewer'
    };
    return roleMap[role] || role;
  };

  // Get user data from auth store
  const userData = {
    userName: user ? `${user.firstName} ${user.lastName}` : 'Guest',
    userEmail: user?.email || '',
    userAvatar: undefined,
    userRole: user?.roles?.length ? formatRoleName(user.roles[0]) : 'User',
    organization: user?.clientName || 'Customer Portal',
    userStatus: user?.isActive ? 'active' : 'offline' as 'active' | 'offline'
  };

  return {
    isSidebarOpen,
    toggleSidebar,
    closeSidebar,
    userData
  };
};