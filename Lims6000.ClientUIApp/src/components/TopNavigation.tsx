// src/components/TopNavigation.tsx - Phase 6: Horizontal Top Navigation
import React, { useState } from 'react';
import { Menu, Spin, Alert, message, theme } from 'antd';
import type { MenuProps } from 'antd';
import { useNavigate } from 'react-router-dom';
import { useNavMenuItems, NavMenuItemVm } from '../hooks/useNavMenuItems';
import NavigationArbitrator from './NavigationArbitrator';
import { navigationService, ProcessedNavItem } from '../services/navigationService';
import { useReactNavigation } from '../hooks/useReactNavigation';
import { IconRenderer } from '../sections/admin/basicTables/IconSystem';

const TopNavigation: React.FC = () => {
  const { token } = theme.useToken();
  const navigate = useNavigate();
  const { navMenuItems, loading, error, refetch } = useNavMenuItems();
  const { navigateToBlazorPage } = useReactNavigation();
  const [arbitratorVisible, setArbitratorVisible] = useState(false);
  const [currentProcessedItem, setCurrentProcessedItem] = useState<ProcessedNavItem | null>(null);

  // Handle database navigation item click
  const handleDatabaseNavigation = async (item: NavMenuItemVm) => {
    try {
      const processedItem = await navigationService.processNavigationItem(item);
      
      if (processedItem.requiresArbitration) {
        setCurrentProcessedItem(processedItem);
        setArbitratorVisible(true);
      } else {
        // Navigate to the processed URL
        navigateToBlazorPage(processedItem.finalUrl, item.pageTitle || item.name);
      }
    } catch (error: any) {
      // Extract specific API error details
      let errorMessage = 'Failed to process navigation item';
      let errorDetails = '';

      if (error?.response?.data) {
        // Handle structured API error response
        if (typeof error.response.data === 'string') {
          errorMessage = error.response.data;
        } else if (error.response.data.message) {
          errorMessage = error.response.data.message;
          errorDetails = error.response.data.details || '';
        } else if (error.response.data.error) {
          errorMessage = error.response.data.error;
        }
      } else if (error?.message) {
        errorMessage = error.message;
      }

      // Include status code if available
      const statusCode = error?.response?.status;
      const fullErrorMessage = statusCode 
        ? `${errorMessage} (Status: ${statusCode})`
        : errorMessage;

      message.error({
        content: `Navigation Processing Error: ${fullErrorMessage}${errorDetails ? ` - ${errorDetails}` : ''}`,
        duration: 6,
        key: 'nav-process-error'
      });
    }
  };

  // Handle arbitrator selection
  const handleArbitratorSelect = (sopId: number) => {
    if (currentProcessedItem) {
      const selectedSop = currentProcessedItem.availableSops.find(sop => sop.id === sopId);
      if (selectedSop) {
        const pageTitle = currentProcessedItem.originalItem.pageTitle || currentProcessedItem.originalItem.name;
        navigateToBlazorPage(selectedSop.url, pageTitle);
      }
    }
    setArbitratorVisible(false);
    setCurrentProcessedItem(null);
  };

  // Check if an item should be rendered as a divider
  const isDividerItem = (itemName: string): boolean => {
    return itemName?.toLowerCase().trim() === 'divider';
  };

  // Convert navigation items to Menu items format
  const convertToMenuItems = (items: NavMenuItemVm[]): MenuProps['items'] => {
    return items.map(item => {
      // Check if this should be rendered as a divider
      if (isDividerItem(item.name)) {
        return {
          type: 'divider',
          key: `divider-${item.id}`,
        };
      }

      if (item.hasChildren && item.childItems.length > 0) {
        return {
          key: `top-${item.id}`,
          label: item.name,
          icon: <IconRenderer iconExpression={item.icon} size={16} />,
          children: convertToMenuItems(item.childItems),
        };
      }

      return {
        key: `top-${item.id}`,
        label: (
          <span>
            {item.name}
            {item.value && (
              <span style={{
                marginLeft: 8,
                fontSize: '12px',
                color: token.colorPrimary,
                fontWeight: 'bold'
              }}>
                {item.value}
              </span>
            )}
          </span>
        ),
        icon: <IconRenderer iconExpression={item.icon} size={16} />,
        onClick: () => handleDatabaseNavigation(item),
      };
    });
  };

  // Loading state
  if (loading) {
    return (
      <div style={{ display: 'flex', alignItems: 'center', padding: '0 16px' }}>
        <Spin size="small" />
        <span style={{ marginLeft: 8 }}>Loading navigation...</span>
      </div>
    );
  }

  // Error state
  if (error) {
    return (
      <Alert
        message="Navigation Error"
        description={error}
        type="error"
        showIcon
        closable
        onClose={refetch}
        style={{ margin: '0 16px' }}
      />
    );
  }

  // Empty state - don't show anything
  if (navMenuItems.length === 0) {
    return null;
  }

  return (
    <>
      <Menu
        mode="horizontal"
        items={convertToMenuItems(navMenuItems)}
        style={{
          border: 'none',
          backgroundColor: 'transparent',
          flex: 1
        }}
      />

      {/* Arbitrator Modal */}
      <NavigationArbitrator
        visible={arbitratorVisible}
        processedItem={currentProcessedItem}
        onSelect={handleArbitratorSelect}
        onClose={() => {
          setArbitratorVisible(false);
          setCurrentProcessedItem(null);
        }}
      />
    </>
  );
};

export default TopNavigation;