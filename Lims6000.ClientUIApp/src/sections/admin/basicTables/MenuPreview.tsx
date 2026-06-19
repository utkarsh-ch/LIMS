import React, { useMemo, useState, useEffect } from 'react';
import { Card, Typography, Space, Tag, Tooltip, Empty, Menu, Tabs, Divider, Badge } from 'antd';
import type { MenuProps } from 'antd';
import {
  MenuOutlined,
  PlusCircleOutlined,
  EditOutlined,
  EyeInvisibleOutlined,
  BranchesOutlined,
  EyeOutlined,
  UnorderedListOutlined,
  ClockCircleOutlined
} from '@ant-design/icons';
import './MenuPreview.css';
import { NavMenuItemRs } from './types';
import { IconRenderer } from './IconSystem';

const { Text } = Typography;

interface MenuPreviewProps {
  /** Array of navigation menu items to preview */
  menuItems: NavMenuItemRs[];
  /** Currently selected menu key */
  selectedMenuKey: string;
  /** Set of modified row IDs for visual annotation */
  modifiedRowIds: Set<number>;
  /** Loading state */
  isLoading?: boolean;
  /** Additional CSS class */
  className?: string;
}

interface PreviewMenuItemProps {
  /** Menu item to render */
  item: NavMenuItemRs;
  /** Set of modified row IDs */
  modifiedRowIds: Set<number>;
  /** Current nesting level for indentation */
  level: number;
  /** Whether this item is the last child at its level */
  isLast?: boolean;
}

/**
 * Horizontal menu preview component that matches TopNavigation appearance
 */
const HorizontalMenuPreview: React.FC<{
  menuItems: NavMenuItemRs[];
  modifiedRowIds: Set<number>;
}> = ({ menuItems, modifiedRowIds }) => {
  
  // Check if an item should be rendered as a divider
  const isDividerItem = (itemName: string): boolean => {
    return itemName?.toLowerCase().trim() === 'divider';
  };

  // Convert NavMenuItemRs to Menu items format
  const convertToMenuItems = (items: NavMenuItemRs[]): MenuProps['items'] => {
    return items.map(item => {
      // Check if this should be rendered as a divider
      if (isDividerItem(item.name)) {
        return {
          type: 'divider',
          key: `divider-${item.navMenuItemId}`,
        };
      }
      const isNew = item.navMenuItemId < 0;
      const isModified = modifiedRowIds.has(item.navMenuItemId) && !isNew;
      const isInactive = item.active === false;
      
      // Get status annotation
      const statusAnnotation = isNew ? ' ✨' : isModified ? ' ✏️' : '';
      const itemTitle = `${item.name}${statusAnnotation}`;
      
      // Determine text style based on status
      const textStyle: React.CSSProperties = {
        color: isInactive ? '#bfbfbf' : isNew ? '#52c41a' : isModified ? '#faad14' : undefined,
        fontWeight: isNew ? 600 : isModified ? 500 : 400,
        textDecoration: isInactive ? 'line-through' : 'none'
      };

      // Create icon with consistent spacing
      const iconElement = item.icon ? (
        <IconRenderer iconExpression={item.icon} size={16} />
      ) : (
        // Empty space placeholder to maintain consistent spacing
        <span style={{ width: 16, height: 16, display: 'inline-block' }} />
      );

      // Handle item value display - show in icon area when clicked/hovered
      const itemContent = (
        <Tooltip 
          title={
            <div>
              <div><strong>Name:</strong> {item.name}</div>
              <div><strong>URL:</strong> {item.url || 'Not set'}</div>
              <div><strong>URLArgs:</strong> {item.urlArgs || 'Not set'}</div>
              {item.icon && <div><strong>Icon:</strong> {item.icon}</div>}
              <div><strong>sp_method:</strong> {item.specialProcessingMethod || 'Not set'}</div>
              <div><strong>sp_args:</strong> {item.specialProcessingArgs || 'Not set'}</div>
              {item.value && <div><strong>Value:</strong> <Tag color="blue">{item.value}</Tag></div>}
            </div>
          }
          placement="rightTop"
        >
          <span style={textStyle}>
            {itemTitle}
            {item.value && (
              <Tag 
                size="small" 
                color="blue" 
                style={{ 
                  marginLeft: 6,
                  fontSize: 10,
                  lineHeight: 1.2
                }}
              >
                {item.value}
              </Tag>
            )}
          </span>
        </Tooltip>
      );

      if (item.childItems && item.childItems.length > 0) {
        return {
          key: `preview-${item.navMenuItemId}`,
          label: itemContent,
          icon: iconElement,
          children: convertToMenuItems(item.childItems),
        };
      }

      return {
        key: `preview-${item.navMenuItemId}`,
        label: itemContent,
        icon: iconElement,
      };
    });
  };

  return (
    <div className="menu-preview-horizontal">
      <div className="menu-preview-header-simulation">
        <div className="menu-preview-logo">
          <img 
            src="https://static1.squarespace.com/static/5b4e0bc770e802facf27e787/t/5cd049007208440001ea86fc/1557154051187/White+Letters.png?format=1000w" 
            alt="NC Lab Logo" 
            className="menu-preview-logo-img"
          />
        </div>
        <Menu
          mode="horizontal"
          theme="light"
          items={convertToMenuItems(menuItems)}
          style={{
            border: 'none',
            backgroundColor: 'transparent',
            flex: 1
          }}
          selectable={false}
        />
        <div className="menu-preview-user-section">User Menu</div>
      </div>
      <div className="menu-preview-legend-horizontal">
        <Space size="small">
          <Text type="secondary" style={{ fontSize: 12 }}>
            <Space size="small">
              <span style={{ color: '#52c41a' }}>✨ New</span>
              <span style={{ color: '#faad14' }}>✏️ Modified</span>
              <span style={{ color: '#bfbfbf' }}>─ Inactive</span>
            </Space>
          </Text>
        </Space>
      </div>
    </div>
  );
};

/**
 * Individual menu item component for the tree preview
 */
const PreviewMenuItem: React.FC<PreviewMenuItemProps> = ({
  item,
  modifiedRowIds,
  level,
  isLast = false
}) => {
  // Check if this should be rendered as a divider
  const isDividerItem = (itemName: string): boolean => {
    return itemName?.toLowerCase().trim() === 'divider';
  };

  // If this is a divider item, render it differently
  if (isDividerItem(item.name)) {
    const isNew = item.navMenuItemId < 0;
    const isModified = modifiedRowIds.has(item.navMenuItemId) && !isNew;
    
    return (
      <div className={`menu-preview-level-${Math.min(level, 3)}`}>
        <div className="menu-preview-item menu-preview-item--divider">
          {/* Connection lines for hierarchy visualization */}
          {level > 0 && (
            <div className="menu-preview-connector">
              <div className={`menu-preview-line ${isLast ? 'menu-preview-line--last' : ''}`} />
            </div>
          )}
          
          {/* Divider content */}
          <div className="menu-preview-content">
            <Space size="small">
              {isNew ? (
                <PlusCircleOutlined className="menu-preview-status-icon menu-preview-status-icon--new" />
              ) : isModified ? (
                <EditOutlined className="menu-preview-status-icon menu-preview-status-icon--modified" />
              ) : null}
              <Divider style={{ margin: '0 8px', flex: 1 }} />
              <Tag size="small" color="blue">Menu Divider</Tag>
            </Space>
          </div>
        </div>
      </div>
    );
  }
  // Determine the status of this item
  const isNew = item.navMenuItemId < 0;
  const isModified = modifiedRowIds.has(item.navMenuItemId) && !isNew;
  const isInactive = item.active === false;
  const hasModifiedChildren = item.childItems?.some(child => 
    modifiedRowIds.has(child.navMenuItemId) || hasDeepModifications(child, modifiedRowIds)
  );

  // Build CSS classes for styling
  const itemClasses = [
    'menu-preview-item',
    isNew && 'menu-preview-item--new',
    isModified && 'menu-preview-item--modified', 
    isInactive && 'menu-preview-item--inactive',
    hasModifiedChildren && 'menu-preview-item--has-changes'
  ].filter(Boolean).join(' ');

  // Create status indicators
  const statusIcon = isNew ? (
    <PlusCircleOutlined className="menu-preview-status-icon menu-preview-status-icon--new" />
  ) : isModified ? (
    <EditOutlined className="menu-preview-status-icon menu-preview-status-icon--modified" />
  ) : hasModifiedChildren ? (
    <BranchesOutlined className="menu-preview-status-icon menu-preview-status-icon--child-changes" />
  ) : null;

  // Build tooltip content
  const tooltipContent = (
    <div>
      <div><strong>Name:</strong> {item.name}</div>
      <div><strong>Slug:</strong> {item.slug}</div>
      {item.url && <div><strong>URL:</strong> {item.url}</div>}
      <div><strong>Order:</strong> {item.order || 0}</div>
      {item.pageTitle && <div><strong>Page Title:</strong> {item.pageTitle}</div>}
      {isNew && <div className="menu-preview-tooltip-status">✨ New Item</div>}
      {isModified && <div className="menu-preview-tooltip-status">✏️ Modified</div>}
      {hasModifiedChildren && <div className="menu-preview-tooltip-status">👥 Has Changes</div>}
      {isInactive && <div className="menu-preview-tooltip-status">🚫 Inactive</div>}
    </div>
  );

  return (
    <div className={`menu-preview-level-${Math.min(level, 3)}`}>
      <Tooltip title={tooltipContent} placement="right">
        <div className={itemClasses}>
          {/* Connection lines for hierarchy visualization */}
          {level > 0 && (
            <div className="menu-preview-connector">
              <div className={`menu-preview-line ${isLast ? 'menu-preview-line--last' : ''}`} />
            </div>
          )}
          
          {/* Item content */}
          <div className="menu-preview-content">
            <Space size="small">
              {statusIcon}
              <span className="menu-preview-name">
                {item.name || 'Unnamed Item'}
              </span>
              {item.icon && (
                <Tag size="small" color="blue" className="menu-preview-icon-tag" 
                     icon={<IconRenderer iconExpression={item.icon} size={12} />}>
                  {item.icon}
                </Tag>
              )}
              {isInactive && <EyeInvisibleOutlined className="menu-preview-inactive-icon" />}
            </Space>
          </div>
        </div>
      </Tooltip>
      
      {/* Render child items recursively */}
      {item.childItems && item.childItems.length > 0 && (
        <div className="menu-preview-children">
          {item.childItems.map((child, index) => (
            <PreviewMenuItem
              key={child.navMenuItemId}
              item={child}
              modifiedRowIds={modifiedRowIds}
              level={level + 1}
              isLast={index === item.childItems!.length - 1}
            />
          ))}
        </div>
      )}
    </div>
  );
};

/**
 * Helper function to check if an item has deep modifications in its children
 */
const hasDeepModifications = (item: NavMenuItemRs, modifiedRowIds: Set<number>): boolean => {
  if (!item.childItems || item.childItems.length === 0) return false;
  
  return item.childItems.some(child => 
    modifiedRowIds.has(child.navMenuItemId) || hasDeepModifications(child, modifiedRowIds)
  );
};

/**
 * Main MenuPreview component with dual views
 */
const MenuPreview: React.FC<MenuPreviewProps> = ({
  menuItems,
  selectedMenuKey,
  modifiedRowIds,
  isLoading = false,
  className
}) => {
  const [activeTab, setActiveTab] = useState<string>('horizontal');
  const [lastUpdateTime, setLastUpdateTime] = useState<number>(Date.now());
  const [changeCount, setChangeCount] = useState<number>(0);

  // Track changes to update timestamps and counters
  useEffect(() => {
    setLastUpdateTime(Date.now());
    setChangeCount(prev => prev + 1);
  }, [modifiedRowIds.size, menuItems.length]);


  // Memoize the rendered menu tree for performance
  const renderedMenuTree = useMemo(() => {
    if (!menuItems || menuItems.length === 0) {
      return (
        <Empty 
          image={Empty.PRESENTED_IMAGE_SIMPLE}
          description={`No menu items found for "${selectedMenuKey}"`}
          className="menu-preview-empty"
        />
      );
    }

    return menuItems.map((item, index) => (
      <PreviewMenuItem
        key={item.navMenuItemId}
        item={item}
        modifiedRowIds={modifiedRowIds}
        level={0}
        isLast={index === menuItems.length - 1}
      />
    ));
  }, [menuItems, modifiedRowIds]);

  // Count modified items for header display
  const modifiedCount = modifiedRowIds.size;

  // Define tab items
  const tabItems = [
    {
      key: 'horizontal',
      label: (
        <Space>
          <EyeOutlined />
          <span>Navigation Preview</span>
        </Space>
      ),
      children: menuItems.length > 0 ? (
        <HorizontalMenuPreview 
          menuItems={menuItems}
          modifiedRowIds={modifiedRowIds}
        />
      ) : (
        <Empty 
          image={Empty.PRESENTED_IMAGE_SIMPLE}
          description={`No menu items found for "${selectedMenuKey}"`}
        />
      )
    },
    {
      key: 'tree',
      label: (
        <Space>
          <UnorderedListOutlined />
          <span>Structure View</span>
        </Space>
      ),
      children: (
        <div className="menu-preview-tree">
          {renderedMenuTree}
        </div>
      )
    }
  ];

  // Create live update indicator
  const formatTimestamp = (timestamp: number) => {
    const now = Date.now();
    const diff = now - timestamp;

    if (diff < 1000) return 'Just now';
    if (diff < 60000) return `${Math.floor(diff / 1000)}s ago`;
    if (diff < 3600000) return `${Math.floor(diff / 60000)}m ago`;
    return new Date(timestamp).toLocaleTimeString();
  };

  const liveIndicator = modifiedRowIds.size > 0 ? (
    <Tooltip title={`Last updated: ${formatTimestamp(lastUpdateTime)} | Changes: ${modifiedRowIds.size}`}>
      <Badge
        count={modifiedRowIds.size}
        size="small"
        style={{ backgroundColor: '#52c41a' }}
      >
        <ClockCircleOutlined style={{ color: '#52c41a' }} />
      </Badge>
    </Tooltip>
  ) : null;

  return (
    <Card
      className={`menu-preview ${className || ''}`}
      size="small"
      loading={isLoading}
      title={
        <Space>
          <MenuOutlined />
          <Text strong>Menu Preview: {selectedMenuKey}</Text>
          {liveIndicator}
          {modifiedCount > 0 && (
            <Tag color="orange" className="menu-preview-changes-tag">
              {modifiedCount} change{modifiedCount !== 1 ? 's' : ''}
            </Tag>
          )}
        </Space>
      }
    >
      <Tabs 
        activeKey={activeTab}
        onChange={setActiveTab}
        items={tabItems}
        size="small"
      />
    </Card>
  );
};

export default MenuPreview;