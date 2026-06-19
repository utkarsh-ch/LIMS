import { createElement } from 'react';
import { useNavigate } from 'react-router-dom';
import { FileText, Users, FolderOpen, Settings } from 'lucide-react';
import type { HomeQuickAction, HomeStatusSection } from '../../types/home.types';
import { useAuthStore } from '../../stores/useAuthStore';
import { useOrderStats } from '../orders/queries/useOrderStats';

export const useHome = () => {
  const navigate = useNavigate();
  const { user } = useAuthStore();
  const { data: orderStatsData, isLoading, error } = useOrderStats();
  
  // Get actual user name from auth store
  const userName = user?.firstName || 'Guest';

  // Helper function to format numbers with commas
  const formatNumber = (num: number): string => {
    return num.toLocaleString();
  };
  
  const quickActions: HomeQuickAction[] = [
    {
      id: 'samples',
      title: 'Samples',
      description: 'View all your test results in one place',
      icon: createElement(FileText, { className: "w-12 h-12" }),
      path: '/samples',
      colorClass: 'text-success'
    },
    {
      id: 'clients',
      title: 'Clients',
      description: 'View all your clients in one place',
      icon: createElement(Users, { className: "w-12 h-12" }),
      path: '/clients',
      colorClass: 'text-primary'
    },
    {
      id: 'orders',
      title: 'Orders',
      description: 'View all your orders in one place',
      icon: createElement(FolderOpen, { className: "w-12 h-12" }),
      path: '/orders',
      colorClass: 'text-primary'
    },
    {
      id: 'settings',
      title: 'Settings',
      description: 'Manage your account',
      icon: createElement(Settings, { className: "w-12 h-12" }),
      path: '/settings',
      colorClass: 'text-secondary'
    }
  ];
  
  // Calculate analytics data
  const analyticsData = orderStatsData ? {
    placed: orderStatsData.placed.orders,
    processing: orderStatsData.processing.orders,
    completed: orderStatsData.completed.orders
  } : { placed: 0, processing: 0, completed: 0 };

  // Use real data from API or fallback to loading/error states
  const statusSections: HomeStatusSection[] = orderStatsData ? [
    {
      title: 'Placed',
      status: 'placed',
      stats: [
        { value: formatNumber(orderStatsData.placed.orders), label: 'Orders' },
        { value: formatNumber(orderStatsData.placed.samples), label: 'Samples' }
      ]
    },
    {
      title: 'In Progress',
      status: 'in-progress',
      stats: [
        { value: formatNumber(orderStatsData.processing.orders), label: 'Orders' },
        { value: formatNumber(orderStatsData.processing.samples), label: 'Samples' }
      ]
    },
    {
      title: 'Completed',
      status: 'completed',
      stats: [
        { value: formatNumber(orderStatsData.completed.orders), label: 'Orders' },
        { value: formatNumber(orderStatsData.completed.samples), label: 'Samples' }
      ]
    },
    {
      title: 'Discover Key Analytics',
      status: 'analytics',
      stats: [
        { value: formatNumber(orderStatsData.placed.orders + orderStatsData.processing.orders + orderStatsData.completed.orders), label: 'Total Orders' },
        { value: formatNumber(orderStatsData.placed.samples + orderStatsData.processing.samples + orderStatsData.completed.samples), label: 'Total Samples' }
      ],
      analyticsData
    }
  ] : [
    {
      title: 'Placed',
      status: 'placed',
      stats: [
        { value: isLoading ? '...' : '0', label: 'Orders' },
        { value: isLoading ? '...' : '0', label: 'Samples' }
      ]
    },
    {
      title: 'In Progress',
      status: 'in-progress',
      stats: [
        { value: isLoading ? '...' : '0', label: 'Orders' },
        { value: isLoading ? '...' : '0', label: 'Samples' }
      ]
    },
    {
      title: 'Completed',
      status: 'completed',
      stats: [
        { value: isLoading ? '...' : '0', label: 'Orders' },
        { value: isLoading ? '...' : '0', label: 'Samples' }
      ]
    },
    {
      title: 'Discover Key Analytics',
      status: 'analytics',
      stats: [
        { value: isLoading ? '...' : '0', label: 'Total Orders' },
        { value: isLoading ? '...' : '0', label: 'Total Samples' }
      ],
      analyticsData
    }
  ];
  
  const handleNavigate = (path: string) => {
    navigate(path);
  };
  
  return {
    userName,
    quickActions,
    statusSections,
    handleNavigate,
    isLoading,
    error
  };
};