import { useState, useEffect } from 'react';
import basicTablesService from '../sections/admin/basicTables/basicTableService';
// Removed NavMenuItemRs import as we're now using NavMenuItemVm directly
import { apiClient } from '../api/config';
import { ServiceResponse } from '../sections/shared/types/common';
import { useAuth } from '../sections/admin/auth/AuthContext';

export interface NavBatchSopVm {
  id: number;
  name: string;
  sop: string;
  displayName: string;
  url: string;
}

export interface NavMenuItemVm {
  id: number;
  menuKey: number;
  name: string;
  pageTitle: string;
  slug: string;
  appUrl?: string;
  urlArgs?: string;
  icon: string;
  order: number;
  value?: string;
  breadcrumb?: string;
  specialProcessingMethod: string;
  specialProcessingArgs: string;
  parentItemId?: number;
  navigationUrl: string;
  arbitratorVisible: boolean;
  sops: NavBatchSopVm[];
  parentNavMenuItem?: NavMenuItemVm;
  childItems: NavMenuItemVm[];
  hasChildren: boolean;
  breadcrumbs: string[];
}

interface UseNavMenuItemsResult {
  navMenuItems: NavMenuItemVm[];
  loading: boolean;
  error: string | null;
  refetch: () => Promise<void>;
}

export const useNavMenuItems = (): UseNavMenuItemsResult => {
  const [navMenuItems, setNavMenuItems] = useState<NavMenuItemVm[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { currentLab, isAuthenticated, hasInitializedAuth } = useAuth();

  const processNavigationItems = (items: NavMenuItemVm[]): NavMenuItemVm[] => {
    // Server returns items already processed with SOPs and hierarchy
    // We only need to filter for root items (no parentItemId)
    const rootItems = items.filter(item => !item.parentItemId);
    
    // Sort by order at each level
    const sortItems = (items: NavMenuItemVm[]): NavMenuItemVm[] => {
      return items
        .sort((a, b) => a.order - b.order)
        .map(item => ({
          ...item,
          childItems: sortItems(item.childItems || [])
        }));
    };

    return sortItems(rootItems);
  };

  const fetchNavMenuItems = async () => {
    try {
      setLoading(true);
      setError(null);
      
      // Use the processed navigation endpoint that returns items with SOPs
      const response = await apiClient.get<ServiceResponse<NavMenuItemVm[]>>('/admin/FetchMainNavMenuProcessed');
      const data = response.data.data;
      
      if (data && Array.isArray(data)) {
        const processedItems = processNavigationItems(data);
        setNavMenuItems(processedItems);
      } else {
        setError('Failed to fetch navigation items');
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'An error occurred');
    } finally {
      setLoading(false);
    }
  };

  const refetch = async () => {
    await fetchNavMenuItems();
  };

  // Fetch navigation items when authentication is ready and lab context is established
  useEffect(() => {
    // Only fetch if authenticated and lab context is available
    if (hasInitializedAuth && isAuthenticated && currentLab?.labId) {
      fetchNavMenuItems();
    } else if (hasInitializedAuth && !isAuthenticated) {
      // Clear navigation if not authenticated
      setNavMenuItems([]);
      setLoading(false);
    }
  }, [hasInitializedAuth, isAuthenticated, currentLab?.labId]);

  return {
    navMenuItems,
    loading,
    error,
    refetch
  };
};