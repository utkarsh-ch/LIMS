import { useState, useEffect, createElement } from 'react';
import { useNavigate } from 'react-router-dom';
import { FlaskConical, ShoppingCart, Users, Settings } from 'lucide-react';
import type { NavigationItem } from '../../types';

export const useSearchModal = (isOpen: boolean, onOpenChange: (isOpen: boolean) => void) => {
  const [searchQuery, setSearchQuery] = useState('');
  const navigate = useNavigate();

  const navigationItems: NavigationItem[] = [
    {
      id: 'samples',
      title: 'Samples',
      description: 'View and manage laboratory samples',
      icon: createElement(FlaskConical, { className: "w-5 h-5 text-default-600" }),
      path: '/samples'
    },
    {
      id: 'orders',
      title: 'Orders',
      description: 'Track and process customer orders',
      icon: createElement(ShoppingCart, { className: "w-5 h-5 text-default-600" }),
      path: '/orders'
    },
    {
      id: 'clients',
      title: 'Clients',
      description: 'Manage client accounts and licenses',
      icon: createElement(Users, { className: "w-5 h-5 text-default-600" }),
      path: '/clients'
    },
    {
      id: 'settings',
      title: 'Settings',
      description: 'Configure system preferences',
      icon: createElement(Settings, { className: "w-5 h-5 text-default-600" }),
      path: '/settings'
    }
  ];

  const filteredItems = searchQuery
    ? navigationItems.filter(item =>
        item.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
        item.description.toLowerCase().includes(searchQuery.toLowerCase())
      )
    : navigationItems;

  const handleNavigate = (path: string) => {
    navigate(path);
    onOpenChange(false);
    setSearchQuery('');
  };

  useEffect(() => {
    if (!isOpen) {
      setSearchQuery('');
    }
  }, [isOpen]);

  return {
    searchQuery,
    setSearchQuery,
    filteredItems,
    handleNavigate
  };
};