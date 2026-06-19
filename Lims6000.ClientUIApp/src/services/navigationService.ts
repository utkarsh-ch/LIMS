// src/services/navigationService.ts - React Navigation Controller
import { apiClient } from '../api/client';
import { ServiceResponse } from '../sections/admin/basicTables/types';
import { NavMenuItemVm, NavBatchSopVm } from '../hooks/useNavMenuItems';

export interface ProcessedNavItem {
  originalItem: NavMenuItemVm;
  finalUrl: string;
  requiresArbitration: boolean;
  availableSops: NavBatchSopVm[];
}

export class NavigationService {
  
  /**
   * Process a navigation item to handle UrlArgs and construct final URLs
   */
  async processNavigationItem(navItem: NavMenuItemVm): Promise<ProcessedNavItem> {
    console.log('Processing nav item:', {
      name: navItem.name,
      appUrl: navItem.appUrl,
      urlArgs: navItem.urlArgs,
      navigationUrl: navItem.navigationUrl,
      arbitratorVisible: navItem.arbitratorVisible,
      sops: navItem.sops
    });
    
    // Check if server already provided SOPs and arbitration info
    if (navItem.arbitratorVisible && navItem.sops && navItem.sops.length > 0) {
      console.log('Using server-provided SOPs:', navItem.sops);
      return {
        originalItem: navItem,
        finalUrl: navItem.navigationUrl || navItem.appUrl || '',
        requiresArbitration: true,
        availableSops: navItem.sops
      };
    }
    
    // Check if server already constructed the URL with SOP ID
    if (navItem.navigationUrl && navItem.navigationUrl !== navItem.appUrl) {
      console.log('Using server-constructed URL:', navItem.navigationUrl);
      return {
        originalItem: navItem,
        finalUrl: navItem.navigationUrl,
        requiresArbitration: false,
        availableSops: navItem.sops || []
      };
    }
    
    if (!navItem.appUrl || !navItem.urlArgs) {
      // No processing needed - use URL as-is
      console.log('No URL processing needed');
      return {
        originalItem: navItem,
        finalUrl: navItem.navigationUrl || navItem.appUrl || '',
        requiresArbitration: false,
        availableSops: []
      };
    }

    const sops = await this.getSopsForNavItem(navItem);
    
    switch (sops.length) {
      case 0:
        // No SOPs found - use base URL
        return {
          originalItem: navItem,
          finalUrl: navItem.appUrl,
          requiresArbitration: false,
          availableSops: []
        };
        
      case 1:
        // Single SOP - append ID to URL
        const finalUrl = `${navItem.appUrl}/${sops[0].id}`;
        // Also update the SOP's URL to include the ID
        sops[0].url = finalUrl;
        return {
          originalItem: navItem,
          finalUrl,
          requiresArbitration: false,
          availableSops: sops
        };
        
      default:
        // Multiple SOPs - requires user selection
        // Update each SOP's URL to include its ID
        const sopsWithUrls = sops.map(sop => ({
          ...sop,
          url: `${navItem.appUrl}/${sop.id}`
        }));
        return {
          originalItem: navItem,
          finalUrl: navItem.appUrl,
          requiresArbitration: true,
          availableSops: sopsWithUrls
        };
    }
  }

  /**
   * Get SOPs based on navigation item URL and UrlArgs
   */
  private async getSopsForNavItem(navItem: NavMenuItemVm): Promise<NavBatchSopVm[]> {
    if (!navItem.appUrl || !navItem.urlArgs) {
      return [];
    }

    const url = navItem.appUrl.toLowerCase();
    
    if (url.includes('prep-batch')) {
      return this.getPrepSops(navItem.urlArgs, navItem.appUrl);
    } else if (url.includes('analytical-batch') || url.includes('analytical-review')) {
      return this.getAnalyticalSops(navItem.urlArgs, navItem.appUrl);
    }
    
    return [];
  }

  /**
   * Get preparation SOPs for the given SOP group
   */
  private async getPrepSops(sopGroup: string, appUrl: string): Promise<NavBatchSopVm[]> {
    try {
      const response = await apiClient.get<ServiceResponse<NavBatchSopVm[]>>(
        `/admin/GetPrepSops?sopGroup=${encodeURIComponent(sopGroup)}&appUrl=${encodeURIComponent(appUrl)}`
      );
      
      if (response.data.success && response.data.data) {
        return response.data.data;
      }
      
      console.warn('Failed to get prep SOPs:', response.data.validationErrors);
      return [];
    } catch (error) {
      console.error('Error fetching prep SOPs:', error);
      return [];
    }
  }

  /**
   * Get analytical SOPs for the given SOP group
   */
  private async getAnalyticalSops(sopGroup: string, appUrl: string): Promise<NavBatchSopVm[]> {
    try {
      const response = await apiClient.get<ServiceResponse<NavBatchSopVm[]>>(
        `/admin/GetAnalyticalSops?sopGroup=${encodeURIComponent(sopGroup)}&appUrl=${encodeURIComponent(appUrl)}`
      );
      
      if (response.data.success && response.data.data) {
        return response.data.data;
      }
      
      console.warn('Failed to get analytical SOPs:', response.data.validationErrors);
      return [];
    } catch (error) {
      console.error('Error fetching analytical SOPs:', error);
      return [];
    }
  }

  /**
   * Navigate to a processed navigation item
   */
  navigateToItem(processedItem: ProcessedNavItem, selectedSopId?: number): void {
    let targetUrl = processedItem.finalUrl;
    
    if (selectedSopId && processedItem.requiresArbitration) {
      const selectedSop = processedItem.availableSops.find(sop => sop.id === selectedSopId);
      if (selectedSop) {
        targetUrl = selectedSop.url;
      }
    }
    
    console.log('Final navigation URL:', targetUrl);
    console.log('Original item:', processedItem.originalItem);
    
    // ALL navigation goes through the React client router to preserve layout
    const clientUrl = `/client${targetUrl}`;
    console.log('Navigating to client URL:', clientUrl);
    
    // Use React router navigation instead of full page navigation
    // Check if we're in a React context
    if (window.history && window.history.pushState) {
      window.history.pushState(null, '', clientUrl);
      // Trigger a popstate event to let React router handle the route change
      window.dispatchEvent(new PopStateEvent('popstate'));
    } else {
      // Fallback to full page navigation
      window.location.href = clientUrl;
    }
  }

  /**
   * Check if a URL should be handled by React or Blazor
   */
  isReactRoute(url: string): boolean {
    const reactRoutes = [
      '/admin/',
      '/client/',
      '/dashboard',
      // Add more React-specific routes as needed
    ];
    
    return reactRoutes.some(route => url.toLowerCase().startsWith(route));
  }
}

export const navigationService = new NavigationService();