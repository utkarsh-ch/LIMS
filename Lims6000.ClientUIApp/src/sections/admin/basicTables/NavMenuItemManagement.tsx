import React, { useState, useEffect, useMemo, useRef, useCallback } from 'react';
import { flushSync } from 'react-dom';
import './NavMenuItemManagement.css';

import { SearchOutlined, PlusOutlined, MenuOutlined, SaveOutlined, LineOutlined, ArrowUpOutlined, ArrowDownOutlined, UndoOutlined, HolderOutlined } from '@ant-design/icons';
import { Typography, Spin, Alert, Button, Input, Space, message, Tabs, Tag, Select, Tooltip, Modal, Divider } from 'antd';

import { stylePresets } from '../../../config/theme';
import CardSection from '../../shared/components/CardSection';
import EditableTable, { EditableColumn } from '../../shared/components/EditableTable';
import { ExpansionStateManager, EditStateManager } from '../../shared/components/EditableTableUtils';
import PageHeader from '../../shared/components/PageHeader';
import { fetchSelectors } from '../../shared/sharedService';
import { AdminSelectors } from '../../shared/types/common';
import { useAuth } from '../auth/AuthContext';
import { 
  DndContext, 
  closestCenter, 
  KeyboardSensor, 
  PointerSensor, 
  useSensor, 
  useSensors,
  DragEndEvent,
  DragOverEvent,
  DragStartEvent,
  DragOverlay
} from '@dnd-kit/core';
import { 
  arrayMove, 
  SortableContext, 
  sortableKeyboardCoordinates, 
  verticalListSortingStrategy 
} from '@dnd-kit/sortable';
import DraggableTableRow from '../../shared/components/DraggableTableRow';

import { fetchNavMenuItems, upsertNavMenuItems } from './basicTableService';
import { NavMenuItemRs } from './types';
import MenuPreview from './MenuPreview';

// Import event management system
import { MenuUpdateEventManager, EVENT_TYPES, FieldChangeEvent } from '../../../utils/MenuUpdateEventManager';

const { Text } = Typography;
const { Option } = Select;

// Uses negative values to distinguish from real database IDs
const generateTempId = (() => {
  let counter = 1;
  return () => {
    // Start from -1 and decrement to avoid collision with real IDs
    // This gives us over 2 billion unique temporary IDs before overflow
    return -(counter++);
  };
})();

const isDividerItem = (itemName: string): boolean => {
  return itemName?.toLowerCase().trim() === 'divider';
};

// Render name with divider indicator
const renderNameColumn = (text: string): React.ReactNode => {
  if (isDividerItem(text)) {
    return (
      <Space align="center">
        <LineOutlined style={{ color: '#1890ff' }} />
        <Text strong style={{ color: '#1890ff' }}>
          {text} (Menu Divider)
        </Text>
        <Divider type="vertical" />
        <Text type="secondary" style={{ fontSize: '12px' }}>
          Will render as separator
        </Text>
      </Space>
    );
  }
  return <Text strong>{text || 'New Menu Item'}</Text>;
};

const NavMenuItemManagement: React.FC = () => {
  const { currentLab, getEffectiveLabId } = useAuth();
  const [navMenuItems, setNavMenuItems] = useState<NavMenuItemRs[]>([]);
  const [flatNavMenuItems, setFlatNavMenuItems] = useState<NavMenuItemRs[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [hasChanges, setHasChanges] = useState<boolean>(false);
  const [highlightedRowId, setHighlightedRowId] = useState<number | null>(null);
  const [expandedRowKeys, setExpandedRowKeys] = useState<React.Key[]>([]);
  
  // Wrapper for setExpandedRowKeys
  const setExpandedRowKeysWithLogging = useCallback((newKeys: React.Key[]) => {
    setExpandedRowKeys(newKeys);
  }, []); // Remove expandedRowKeys from deps to avoid infinite loop
  const [modifiedRowIds, setModifiedRowIds] = useState<Set<number>>(new Set());
  const [selectedMenuKey, setSelectedMenuKey] = useState<string>(''); // Will be set to first available menu key
  const [uniqueMenuKeys, setUniqueMenuKeys] = useState<string[]>([]);
  const [showNewMenuModal, setShowNewMenuModal] = useState<boolean>(false);
  const [newMenuKeyName, setNewMenuKeyName] = useState<string>('');
  
  // Drag and drop state
  const [activeId, setActiveId] = useState<string | null>(null);
  const [draggedItem, setDraggedItem] = useState<NavMenuItemRs | null>(null);
  const [isDragEnabled, setIsDragEnabled] = useState<boolean>(true);
  
  // Drag and drop sensors
  const sensors = useSensors(
    useSensor(PointerSensor, {
      activationConstraint: {
        distance: 8, // Require 8px movement to start drag
      },
    }),
    useSensor(KeyboardSensor, {
      coordinateGetter: sortableKeyboardCoordinates,
    })
  );

  // Load nav menu items and selectors
  useEffect(() => {
    if (currentLab) {
      loadData();
    }
  }, [currentLab]);


  // No cleanup needed with simple immediate updates

  const loadData = async () => {
    try {
      setLoading(true);
      
      // Get the effective lab ID from auth context
      const effectiveLabId = getEffectiveLabId();
      
      if (!effectiveLabId) {
        throw new Error('No lab context available');
      }
      
      // Load both nav menu items and selectors in parallel
      const [navMenuItemsData, selectorsData] = await Promise.all([
        fetchNavMenuItems(),
        fetchSelectors(effectiveLabId),
      ]);

      // Sort the navigation items by order before setting state
      const sortedNavMenuItems = sortNavMenuItemsByOrder(navMenuItemsData || []);
      setNavMenuItems(sortedNavMenuItems);
      
      // Extract unique menu keys from the data
      const flatItems = flattenNavMenuItems(navMenuItemsData || []);
      const menuKeys = [...new Set(flatItems.map(item => item.menuKey).filter(key => key))].sort();
      setUniqueMenuKeys(menuKeys);
      
      // Set initial selected menu key to first available if not already set
      if (menuKeys.length > 0 && !selectedMenuKey) {
        setSelectedMenuKey(menuKeys[0]);
      }
      
      setFlatNavMenuItems(flatItems);

      setSelectors(selectorsData);
      setError(null);
      setHasChanges(false);
      
      // Reset expansion state when data is reloaded
      setExpandedRowKeysWithLogging([]);
      // Removed setExpandedChildRowKeys - now using local state in ChildMenuTable components
      
      // Reset modified row indicators
      setModifiedRowIds(new Set());
    } catch (err: any) {
      setError(err.message || 'Failed to load navigation menu items');
      message.error('Failed to load navigation menu items');
    } finally {
      setLoading(false);
    }
  };

  // Recursively flatten the hierarchical nav menu items into a flat array
  const flattenNavMenuItems = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
    let result: NavMenuItemRs[] = [];
    items.forEach(item => {
      result.push(item);
      if (item.childItems && item.childItems.length > 0) {
        result = [...result, ...flattenNavMenuItems(item.childItems)];
      }
    });
    return result;
  };

  // Sort nav menu items by order field, maintaining hierarchy
  const sortNavMenuItemsByOrder = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
    return items
      .map(item => ({
        ...item,
        childItems: item.childItems ? sortNavMenuItemsByOrder(item.childItems) : []
      }))
      .sort((a, b) => (a.order || 0) - (b.order || 0));
  };

  // Memoize filtered items to prevent unnecessary re-renders
  const filteredNavMenuItems = useMemo(() => {
    if (!navMenuItems.length || !selectedMenuKey) {
      return [];
    }

    // ALWAYS filter by menu key - only show items for selected menu
    const filterByMenuKey = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
      return items.filter(item => {
        // Only show items that exactly match the selected menu key
        const itemMatches = item.menuKey === selectedMenuKey;
        
        // For child items, recursively filter but only include if they match the menu key
        if (item.childItems && item.childItems.length > 0) {
          const matchingChildren = filterByMenuKey(item.childItems);
          if (itemMatches && matchingChildren.length > 0) {
            item = { ...item, childItems: matchingChildren };
          } else if (itemMatches) {
            item = { ...item, childItems: [] };
          }
        }

        return itemMatches;
      });
    };

    let filtered = filterByMenuKey(navMenuItems);

    // Then filter by search text if provided (within the selected menu)
    if (searchText) {
      const searchInItems = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
        return items.filter(item => {
          const nameMatch = item.name?.toLowerCase().includes(searchText.toLowerCase());
          const slugMatch = item.slug?.toLowerCase().includes(searchText.toLowerCase());
          const urlMatch = item.url?.toLowerCase().includes(searchText.toLowerCase());

          // Check if any child items match the search
          let childMatches = false;
          if (item.childItems && item.childItems.length > 0) {
            const matchingChildren = searchInItems(item.childItems);
            childMatches = matchingChildren.length > 0;
            // Replace the child items with the matching ones
            if (childMatches) {
              item = { ...item, childItems: matchingChildren };
            }
          }

          return nameMatch || slugMatch || urlMatch || childMatches;
        });
      };

      filtered = searchInItems(filtered);
    }

    return filtered;
  }, [searchText, selectedMenuKey, navMenuItems]);

  // Force column widths after table renders - using ref to prevent render loops
  const forceColumnWidthsRef = useRef<() => void>();
  
  useEffect(() => {
    const forceColumnWidths = () => {
      // Target only the main table container to avoid affecting child tables
      const mainTableContainer = document.querySelector('.nav-menu-management-container .ant-table');
      if (!mainTableContainer) return;

      // Force colgroup columns - only for main table
      const cols = mainTableContainer.querySelectorAll('colgroup col');
      if (cols.length >= 2) {
        (cols[0] as HTMLElement).style.width = '15px';
        (cols[1] as HTMLElement).style.width = '33px';
      }
      
      // Force header cells - only for main table
      const headerCells = mainTableContainer.querySelectorAll('thead tr th');
      if (headerCells.length >= 2) {
        (headerCells[0] as HTMLElement).style.width = '15px';
        (headerCells[0] as HTMLElement).style.minWidth = '15px';
        (headerCells[0] as HTMLElement).style.maxWidth = '15px';
        (headerCells[1] as HTMLElement).style.width = '33px';
        (headerCells[1] as HTMLElement).style.minWidth = '33px';
        (headerCells[1] as HTMLElement).style.maxWidth = '33px';
      }
      
      // Force body cells in first and second column - only for main table
      const bodyRows = mainTableContainer.querySelectorAll('tbody tr');
      bodyRows.forEach(row => {
        const cells = row.querySelectorAll('td');
        if (cells.length >= 2) {
          // First column
          (cells[0] as HTMLElement).style.width = '15px';
          (cells[0] as HTMLElement).style.minWidth = '15px';
          (cells[0] as HTMLElement).style.maxWidth = '15px';
          // Second column  
          (cells[1] as HTMLElement).style.width = '33px';
          (cells[1] as HTMLElement).style.minWidth = '33px';
          (cells[1] as HTMLElement).style.maxWidth = '33px';
        }
      });
    };

    forceColumnWidthsRef.current = forceColumnWidths;

    // Debounce the execution to prevent rapid fire calls
    const debouncedForceWidths = debounce(forceColumnWidths, 250);
    
    // Force on initial render and after data changes
    const timer = setTimeout(debouncedForceWidths, 300);
    
    // Also force on window resize
    const handleResize = debounce(() => {
      if (forceColumnWidthsRef.current) {
        forceColumnWidthsRef.current();
      }
    }, 150);
    
    window.addEventListener('resize', handleResize);
    
    return () => {
      clearTimeout(timer);
      window.removeEventListener('resize', handleResize);
      debouncedForceWidths.cancel?.();
      handleResize.cancel?.();
    };
  }, [navMenuItems.length]); // Only depend on length, not the full object

  // Simple debounce utility function
  const debounce = (func: Function, wait: number) => {
    let timeout: NodeJS.Timeout;
    const debounced = (...args: any[]) => {
      clearTimeout(timeout);
      timeout = setTimeout(() => func.apply(null, args), wait);
    };
    debounced.cancel = () => clearTimeout(timeout);
    return debounced;
  };

  // Handle saving a nav menu item - memoized to prevent child component remounts
  const handleSaveNavMenuItem = useCallback(async (record: NavMenuItemRs) => {
    try {
      // Validate required fields
      if (!record.name?.trim()) {
        message.error('Menu item name cannot be empty');
        throw new Error('Name is required');
      }

      if (!record.slug?.trim()) {
        message.error('Menu item slug cannot be empty');
        throw new Error('Slug is required');
      }

      if (!record.pageTitle?.trim()) {
        message.error('Page title cannot be empty');
        throw new Error('Page title is required');
      }

      // Handle parent menu item selection
      if (record.parentNavMenuItemId && record.parentNavMenuItemId !== 0) {
        // Make sure we're not creating a circular reference
        let parentId: number | null | undefined = record.parentNavMenuItemId;
        const itemId = record.navMenuItemId;

        // Check the ancestry chain
        while (parentId) {
          if (parentId === itemId) {
            message.error('Cannot set parent to create a circular reference');
            throw new Error('Circular reference detected');
          }

          // Find the parent item to check its parent
          const parentItem = flatNavMenuItems.find(item => item.navMenuItemId === parentId);
          // Convert to number or undefined (which will exit the while loop)
          parentId = parentItem?.parentNavMenuItemId ?? undefined;
        }
      }

        // Make sure order is a number
        if (record.order === null || record.order === undefined) {
          record.order = 0;
        }

        // Convert empty strings to null for nullable fields
        record.url = record.url?.trim() || null;
        record.urlArgs = record.urlArgs?.trim() || null;
        record.icon = record.icon?.trim() || null;
        record.specialProcessingMethod = record.specialProcessingMethod?.trim() || null;
        record.specialProcessingArgs = record.specialProcessingArgs?.trim() || null;

        // Ensure labId is set
        const effectiveLabId = getEffectiveLabId();
        record.labId = effectiveLabId || 1001;

        // Update the nav menu items array by updating the entire structure
        // This is more complex because of the hierarchical nature
        const updateNavMenuItem = (items: NavMenuItemRs[]): [NavMenuItemRs[], boolean] => {
          let updated = false;
          const newItems = items.map(item => {
            if (item.navMenuItemId === record.navMenuItemId) {
              updated = true;
              return record;
            }

            if (item.childItems && item.childItems.length > 0) {
              const [newChildren, childUpdated] = updateNavMenuItem(item.childItems);
              if (childUpdated) {
                updated = true;
                return { ...item, childItems: newChildren };
              }
            }

            return item;
          });

          return [newItems, updated];
        };

        // Try to update existing item
        const [updatedItems, wasUpdated] = updateNavMenuItem(navMenuItems);
        let finalUpdatedItems: NavMenuItemRs[];

        if (wasUpdated) {
          // Item was found and updated - sort after update
          finalUpdatedItems = sortNavMenuItemsByOrder(updatedItems);
          setNavMenuItems(finalUpdatedItems);
        } else {
          // This is a new item - determine if it's top-level or a child
          if (record.parentNavMenuItemId) {
            // Add as a child to the specified parent
            const addChildToParent = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
              return items.map(item => {
                if (item.navMenuItemId === record.parentNavMenuItemId) {
                  const updatedItem = {
                    ...item,
                    childItems: [...(item.childItems || []), record],
                  };
                  return updatedItem;
                }

                if (item.childItems && item.childItems.length > 0) {
                  return {
                    ...item,
                    childItems: addChildToParent(item.childItems),
                  };
                }

                return item;
              });
            };

            const childUpdatedItems = addChildToParent(navMenuItems);
            finalUpdatedItems = sortNavMenuItemsByOrder(childUpdatedItems);
            setNavMenuItems(finalUpdatedItems);
          } else {
            // Add as a new top-level item - sort after adding
            const topLevelUpdatedItems = [...navMenuItems, record];
            finalUpdatedItems = sortNavMenuItemsByOrder(topLevelUpdatedItems);
            setNavMenuItems(finalUpdatedItems);
          }
        }

        // Update the flat list of all items for parent dropdowns
        setFlatNavMenuItems(flattenNavMenuItems(finalUpdatedItems));

        // Mark this row and its parents as modified
        markRowAsModified(record.navMenuItemId, record.parentNavMenuItemId);
        
        // Mark that we have unsaved changes
        setHasChanges(true);

      // Show success message  
      message.success(`Updated menu item: ${record.name}`);
    } catch (error) {
      throw error; // Re-throw so EditableTable knows the save failed
    }
  }, [navMenuItems, selectedMenuKey, flatNavMenuItems]);

  // Mark a row as modified and bubble up to all parent rows
  const markRowAsModified = (rowId: number, parentId?: number | null) => {
    setModifiedRowIds(prev => {
      const newSet = new Set(prev);
      newSet.add(rowId);
      
      // Bubble up to parent rows
      if (parentId) {
        const findParentChain = (id: number | null): void => {
          if (!id) return;
          newSet.add(id);
          
          // Find this item's parent to continue bubbling
          const parentItem = flatNavMenuItems.find(item => item.navMenuItemId === id);
          if (parentItem?.parentNavMenuItemId) {
            findParentChain(parentItem.parentNavMenuItemId);
          }
        };
        
        findParentChain(parentId);
      }
      
      return newSet;
    });
  };

  // Simple utility to update nested records
  const updateNestedRecord = (items: NavMenuItemRs[], recordId: number, field: string, newValue: any): NavMenuItemRs[] => {
    return items.map(item => {
      if (item.navMenuItemId === recordId) {
        return { ...item, [field]: newValue };
      }

      if (item.childItems && item.childItems.length > 0) {
        return {
          ...item,
          childItems: updateNestedRecord(item.childItems, recordId, field, newValue)
        };
      }

      return item;
    });
  };

  // Update record in hierarchical structure - enhanced for event system
  const updateRecordInHierarchy = useCallback((items: NavMenuItemRs[], recordId: number, field: string, newValue: any): NavMenuItemRs[] => {
    let updated = false;
    const newItems = items.map(item => {
      if (item.navMenuItemId === recordId) {
        updated = true;
        return { ...item, [field]: newValue };
      }

      if (item.childItems && item.childItems.length > 0) {
        const [newChildren, childUpdated] = updateMenuItemInArray(item.childItems, recordId, field, newValue);
        if (childUpdated) {
          updated = true;
          return { ...item, childItems: newChildren };
        }
      }

      return item;
    });

    return updated ? newItems : items;
  }, []);

  // Helper function for recursive update
  const updateMenuItemInArray = (items: NavMenuItemRs[], recordId: number, field: string, newValue: any): [NavMenuItemRs[], boolean] => {
    let updated = false;
    const newItems = items.map(item => {
      if (item.navMenuItemId === recordId) {
        updated = true;
        return { ...item, [field]: newValue };
      }

      if (item.childItems && item.childItems.length > 0) {
        const [newChildren, childUpdated] = updateMenuItemInArray(item.childItems, recordId, field, newValue);
        if (childUpdated) {
          updated = true;
          return { ...item, childItems: newChildren };
        }
      }

      return item;
    });

    return [newItems, updated];
  };

  // Event-driven menu update handler
  const updateMenuHandler = useCallback((eventData: FieldChangeEvent) => {

    const { recordId, field, newValue } = eventData;

    try {
      // Update the menu data structure using functional state update to avoid stale closure
      setNavMenuItems(currentItems => {
        const updatedItems = updateRecordInHierarchy(currentItems, recordId, field, newValue);

        if (updatedItems !== currentItems) {
          // Also update the flat list when items change
          const sortedItems = sortNavMenuItemsByOrder(updatedItems);
          setFlatNavMenuItems(flattenNavMenuItems(sortedItems));
          setHasChanges(true);
          markRowAsModified(recordId);
          return sortedItems;
        } else {
          return currentItems;
        }
      });
    } catch (error) {
    }
  }, [updateRecordInHierarchy, sortNavMenuItemsByOrder, flattenNavMenuItems, markRowAsModified]);

  // Set up event subscription for field changes
  useEffect(() => {
    const eventManager = MenuUpdateEventManager.getInstance();
    const unsubscribe = eventManager.subscribe(EVENT_TYPES.FIELD_CHANGED, updateMenuHandler);


    return unsubscribe;
  }, [updateMenuHandler]);

  // Handle field-level changes (for click-to-edit)
  // Simple immediate updates without complex debouncing
  const handleFieldChange = useCallback((record: NavMenuItemRs, field: string, newValue: any, oldValue: any) => {
    // Do nothing - purely visual editing, only save on explicit save action
    // This prevents any React re-renders from interfering with tab navigation
  }, []);

  // Cancel all changes and reload data
  const handleCancelAllChanges = async () => {
    try {
      setModifiedRowIds(new Set());
      setHasChanges(false);
      await loadData(); // Reload original data
      message.success('All changes have been cancelled');
    } catch (error: any) {
      message.error(`Failed to cancel changes: ${error.message || error}`);
    }
  };

  // Check if a row or any of its descendants have been modified - memoized to prevent render loops
  const isRowOrDescendantsModified = useCallback((rowId: number): boolean => {
    if (modifiedRowIds.has(rowId)) return true;
    
    // Check all child items recursively
    const checkChildren = (items: NavMenuItemRs[]): boolean => {
      return items.some(item => {
        if (modifiedRowIds.has(item.navMenuItemId)) return true;
        return item.childItems ? checkChildren(item.childItems) : false;
      });
    };
    
    const currentItem = flatNavMenuItems.find(item => item.navMenuItemId === rowId);
    return currentItem?.childItems ? checkChildren(currentItem.childItems) : false;
  }, [modifiedRowIds, flatNavMenuItems]);

  // Memoized row class name generators to prevent function recreation
  const getRowClassName = useCallback((record: NavMenuItemRs): string => {
    let className = '';
    if (record.navMenuItemId === highlightedRowId) {
      className += 'highlighted-row ';
    }
    if (isRowOrDescendantsModified(record.navMenuItemId)) {
      className += 'modified-row ';
    }
    if (expandedRowKeys.includes(record.navMenuItemId)) {
      className += 'expanded-row ';
    }
    return className.trim();
  }, [highlightedRowId, isRowOrDescendantsModified, expandedRowKeys]);

  const getChildRowClassName = useCallback((childRecord: NavMenuItemRs): string => {
    let className = '';
    if (childRecord.navMenuItemId === highlightedRowId) {
      className += 'highlighted-row ';
    }
    if (isRowOrDescendantsModified(childRecord.navMenuItemId)) {
      className += 'modified-row ';
    }
    return className.trim();
  }, [highlightedRowId, isRowOrDescendantsModified]);

  // Helper function to save current state to server
  const saveToServer = async () => {
    await saveToServerWithData(navMenuItems);
  };

  // Helper function to save specific data to server
  const saveToServerWithData = async (dataToSave: NavMenuItemRs[]) => {
    try {
      if (!dataToSave) {
        throw new Error('Cannot save: dataToSave is null or undefined');
      }
      
      if (!Array.isArray(dataToSave)) {
        throw new Error('Cannot save: dataToSave is not an array');
      }
      
      setSaving(true);
      const savedNavMenuItems = await upsertNavMenuItems(dataToSave);
      const sortedSavedItems = sortNavMenuItemsByOrder(savedNavMenuItems);
      setNavMenuItems(sortedSavedItems);
      
      // Update the flat list as well
      setFlatNavMenuItems(flattenNavMenuItems(sortedSavedItems));
      
      // Clear all modified row indicators since everything is now saved
      setModifiedRowIds(new Set());
      
      setHasChanges(false);
    } catch (error: any) {
      message.error(`Failed to save to server: ${error.message || error}`);
    } finally {
      setSaving(false);
    }
  };

  // Handle saving a child menu item
  const handleSaveChildMenuItem = useCallback((parentId: number, record: NavMenuItemRs) => {
    // Set the parent ID on the record
    const updatedRecord = { ...record, parentNavMenuItemId: parentId };
    return handleSaveNavMenuItem(updatedRecord);
  }, [handleSaveNavMenuItem]);

  // Handle parent ID selection in form (convert 0 to null)
  const handleFormSubmit = (record: NavMenuItemRs) => {
    // If parent ID is 0, set it to null to indicate top-level
    if (record.parentNavMenuItemId === 0) {
      record.parentNavMenuItemId = null;
    }

    return handleSaveNavMenuItem(record);
  };

  // Handle deleting a nav menu item
  const handleDeleteNavMenuItem = (record: NavMenuItemRs) => {
    // We allow deleting any menu item because the architecture document mentions
    // that NavMenuItems are HARD DELETABLE (unlike most other entities)

    // Recursive function to remove an item from the hierarchy
    const removeItem = (items: NavMenuItemRs[], idToRemove: number): NavMenuItemRs[] => {
      return items.filter(item => {
        // Keep this item if it's not the one to remove
        if (item.navMenuItemId !== idToRemove) {
          // If it has children, filter them too
          if (item.childItems && item.childItems.length > 0) {
            return {
              ...item,
              childItems: removeItem(item.childItems, idToRemove),
            };
          }
          return true;
        }
        return false;
      });
    };

    // Update the nav menu items array and maintain sorting
    setNavMenuItems(prevItems => {
      const updatedItems = removeItem(prevItems, record.navMenuItemId);
      return sortNavMenuItemsByOrder(updatedItems);
    });

    // Update the flat list as well
    setFlatNavMenuItems(prevItems =>
      prevItems.filter(item => item.navMenuItemId !== record.navMenuItemId)
    );

    // Mark that we have changes
    setHasChanges(true);

    message.success(`Deleted menu item: ${record.name}`);
  };

  // Handle deleting a child menu item
  const handleDeleteChildMenuItem = useCallback((_parentId: number, record: NavMenuItemRs) => {
    // The parent ID is not actually needed for deletion since we're removing by ID
    return handleDeleteNavMenuItem(record);
  }, []);

  // Always allow delete for all items - NavMenuItems are hard-deletable
  const showDeleteButton = () => true;

  // Handle moving an item up in the order
  const handleMoveUp = (record: NavMenuItemRs, buttonElement?: HTMLElement) => {
    // Highlight the row being moved
    setHighlightedRowId(record.navMenuItemId);
    
    setNavMenuItems(prevItems => {
      const updatedItems = moveItemInOrder(prevItems, record, 'up');
      return sortNavMenuItemsByOrder(updatedItems);
    });
    setHasChanges(true);

    // Position cursor and maintain highlighting
    setTimeout(() => {
      positionCursorAfterMove(record.navMenuItemId, 'up', buttonElement);
    }, 100);
  };

  // Handle moving an item down in the order
  const handleMoveDown = (record: NavMenuItemRs, buttonElement?: HTMLElement) => {
    // Highlight the row being moved
    setHighlightedRowId(record.navMenuItemId);
    
    setNavMenuItems(prevItems => {
      const updatedItems = moveItemInOrder(prevItems, record, 'down');
      return sortNavMenuItemsByOrder(updatedItems);
    });
    setHasChanges(true);

    // Position cursor and maintain highlighting
    setTimeout(() => {
      positionCursorAfterMove(record.navMenuItemId, 'down', buttonElement);
    }, 100);
  };

  // Simple order swapping - just swap order values of two adjacent items
  const moveItemInOrder = (items: NavMenuItemRs[], targetItem: NavMenuItemRs, direction: 'up' | 'down'): NavMenuItemRs[] => {
    let swapWithItemId: number | null = null;
    let targetOrder: number | null = null;
    let swapOrder: number | null = null;

    // First pass: find what items to swap and their order values
    const findSwapItems = (itemList: NavMenuItemRs[]): void => {
      // Process children first
      itemList.forEach(item => {
        if (item.childItems && item.childItems.length > 0) {
          findSwapItems(item.childItems);
        }
      });

      // Check if target item is at this level
      const targetAtThisLevel = itemList.find(item => item.navMenuItemId === targetItem.navMenuItemId);
      if (targetAtThisLevel) {
        // Get siblings sorted by order
        const siblings = itemList.filter(item => 
          item.parentNavMenuItemId === targetAtThisLevel.parentNavMenuItemId
        ).sort((a, b) => (a.order || 0) - (b.order || 0));

        if (siblings.length <= 1) return;

        const currentIndex = siblings.findIndex(s => s.navMenuItemId === targetItem.navMenuItemId);
        
        let swapIndex: number;
        if (direction === 'up') {
          swapIndex = currentIndex - 1;
          if (swapIndex < 0) return; // Already at top
        } else {
          swapIndex = currentIndex + 1;
          if (swapIndex >= siblings.length) return; // Already at bottom
        }

        // Store the swap information
        swapWithItemId = siblings[swapIndex].navMenuItemId;
        targetOrder = targetAtThisLevel.order;
        swapOrder = siblings[swapIndex].order;
      }
    };

    // Second pass: apply the swap
    const applySwap = (itemList: NavMenuItemRs[]): NavMenuItemRs[] => {
      return itemList.map(item => {
        // Process children recursively
        if (item.childItems && item.childItems.length > 0) {
          item = { ...item, childItems: applySwap(item.childItems) };
        }

        // Apply the order swap
        if (item.navMenuItemId === targetItem.navMenuItemId) {
          return { ...item, order: swapOrder };
        } else if (item.navMenuItemId === swapWithItemId) {
          return { ...item, order: targetOrder };
        }

        return item;
      });
    };

    // Execute the two passes
    findSwapItems(items);
    
    if (swapWithItemId === null) {
      return items; // No swap needed
    }

    return applySwap(items);
  };

  // Focus target button after move and maintain highlighting briefly
  const positionCursorAfterMove = (itemId: number, direction: 'up' | 'down', sourceButton?: HTMLElement) => {
    // Find the row that contains this item ID
    const targetRow = document.querySelector(`[data-row-key="${itemId}"]`) as HTMLElement;
    
    if (targetRow) {
      // Find the appropriate button (up or down) in the new position using aria-label
      const buttonSelector = direction === 'up' ? 
        'button[aria-label="Move Up"]' : 'button[aria-label="Move Down"]';
      const targetButton = targetRow.querySelector(buttonSelector) as HTMLElement;
      
      if (targetButton) {
        // Scroll the button into view if needed
        targetButton.scrollIntoView({ 
          behavior: 'smooth', 
          block: 'nearest',
          inline: 'nearest'
        });
        
        // Focus the button and add visual emphasis
        setTimeout(() => {
          targetButton.focus();
          
          // Add a temporary visual indicator to help user locate the button
          targetButton.style.outline = '2px solid #1890ff';
          targetButton.style.outlineOffset = '2px';
          targetButton.style.backgroundColor = '#e6f7ff';
          
          // Remove visual emphasis after a brief moment
          setTimeout(() => {
            targetButton.style.outline = '';
            targetButton.style.outlineOffset = '';
            targetButton.style.backgroundColor = '';
          }, 800);
          
        }, 100); // Delay to ensure DOM has updated
        
        // Clear highlighting after a brief moment
        setTimeout(() => {
          setHighlightedRowId(null);
        }, 1500);
      }
    } else {
      // If we can't find the row, just clear highlighting after a moment
      setTimeout(() => {
        setHighlightedRowId(null);
      }, 1500);
    }
  };

  // Drag and drop handlers
  const handleDragStart = (event: DragStartEvent) => {
    const { active } = event;
    const itemId = parseInt(active.id.toString());
    
    // Look for the item in the flat list (includes both parent and child items)
    const item = flatNavMenuItems.find(item => item.navMenuItemId === itemId);
    
    if (item) {
      setActiveId(active.id.toString());
      setDraggedItem(item);
      setHighlightedRowId(itemId);
      // Add global dragging state to body for enhanced styling
      document.body.setAttribute('data-dragging', 'true');
    }
  };

  const handleDragOver = (event: DragOverEvent) => {
    const { active, over } = event;
    
    if (over && active.id !== over.id) {
      // Add visual feedback for the row being hovered over
      const overElement = document.querySelector(`[data-row-key="${over.id}"]`);
      if (overElement) {
        overElement.classList.add('drag-over');
      }
      
      // Remove drag-over class from all other rows
      document.querySelectorAll('.drag-over').forEach(element => {
        if (element.getAttribute('data-row-key') !== over.id.toString()) {
          element.classList.remove('drag-over');
        }
      });
    } else {
      // Remove all drag-over classes when not over a valid target
      document.querySelectorAll('.drag-over').forEach(element => {
        element.classList.remove('drag-over');
      });
    }
  };

  const handleDragEnd = (event: DragEndEvent) => {
    const { active, over } = event;
    
    setActiveId(null);
    setDraggedItem(null);
    
    // Remove global dragging state from body
    document.body.removeAttribute('data-dragging');
    
    // Clean up any drag-over visual feedback
    document.querySelectorAll('.drag-over').forEach(element => {
      element.classList.remove('drag-over');
    });
    
    if (!over || active.id === over.id) {
      // Clear highlighting if no drop or dropped on same position
      setTimeout(() => setHighlightedRowId(null), 1500);
      return;
    }

    const activeItemId = parseInt(active.id.toString());
    const overItemId = parseInt(over.id.toString());
    
    // Find the items in the flat list (includes both parent and child items)
    const activeItem = flatNavMenuItems.find(item => item.navMenuItemId === activeItemId);
    const overItem = flatNavMenuItems.find(item => item.navMenuItemId === overItemId);
    
    if (!activeItem || !overItem) {
      setTimeout(() => setHighlightedRowId(null), 1500);
      return;
    }
    
    // Only allow reordering within the same parent level
    if (activeItem.parentNavMenuItemId !== overItem.parentNavMenuItemId) {
      message.info('Items can only be reordered within the same parent level');
      setTimeout(() => setHighlightedRowId(null), 1500);
      return;
    }
    
    // Proper drag-and-drop reordering logic
    const reorderItems = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
      // Helper function to reorder siblings at a specific level
      const reorderSiblings = (siblings: NavMenuItemRs[], activeId: number, overId: number): NavMenuItemRs[] => {
        // Sort siblings by current order
        const sortedSiblings = [...siblings].sort((a, b) => (a.order || 0) - (b.order || 0));
        
        // Find indices
        const activeIndex = sortedSiblings.findIndex(s => s.navMenuItemId === activeId);
        const overIndex = sortedSiblings.findIndex(s => s.navMenuItemId === overId);
        
        if (activeIndex === -1 || overIndex === -1 || activeIndex === overIndex) {
          return sortedSiblings; // No change needed
        }
        
        // Move the active item to the new position
        const reordered = [...sortedSiblings];
        const [movedItem] = reordered.splice(activeIndex, 1);
        reordered.splice(overIndex, 0, movedItem);
        
        // Reassign sequential order values
        return reordered.map((item, index) => ({
          ...item,
          order: index + 1
        }));
      };
      
      // Recursive function to process the hierarchical structure
      const processLevel = (levelItems: NavMenuItemRs[]): NavMenuItemRs[] => {
        return levelItems.map(item => {
          // Process child items first
          if (item.childItems && item.childItems.length > 0) {
            const processedChildren = processLevel(item.childItems);
            
            // If this level contains our drag operation, reorder it
            const containsActive = processedChildren.some(child => child.navMenuItemId === activeItemId);
            const containsOver = processedChildren.some(child => child.navMenuItemId === overItemId);
            
            if (containsActive && containsOver) {
              return {
                ...item,
                childItems: reorderSiblings(processedChildren, activeItemId, overItemId)
              };
            } else {
              return {
                ...item,
                childItems: processedChildren
              };
            }
          }
          
          return item;
        });
      };
      
      // Check if the drag operation is at the top level
      const topLevelActive = items.some(item => item.navMenuItemId === activeItemId);
      const topLevelOver = items.some(item => item.navMenuItemId === overItemId);
      
      if (topLevelActive && topLevelOver) {
        // Reorder at top level
        return reorderSiblings(items, activeItemId, overItemId).map(item => {
          // Still process children in case there are nested operations
          if (item.childItems && item.childItems.length > 0) {
            return {
              ...item,
              childItems: processLevel(item.childItems)
            };
          }
          return item;
        });
      } else {
        // Process nested levels
        return processLevel(items);
      }
    };
    
    const updatedItems = sortNavMenuItemsByOrder(reorderItems(navMenuItems));
    const updatedFlatItems = flattenNavMenuItems(updatedItems);
    
    // Force synchronous batching to prevent multiple renders
    flushSync(() => {
      setNavMenuItems(updatedItems);
      setFlatNavMenuItems(updatedFlatItems);
      setHasChanges(true);
      setHighlightedRowId(activeItemId);
    });
  };

  // Get the next order number for a new item within its sibling group
  const getNextOrderForParent = (items: NavMenuItemRs[], parentId: number | null): number => {
    // Find all siblings (items with the same parent)
    const siblings = parentId 
      ? getAllItemsFlat(items).filter(item => item.parentNavMenuItemId === parentId)
      : items.filter(item => !item.parentNavMenuItemId);

    if (siblings.length === 0) return 1;

    // Return the max order + 1, ensuring minimum of 1
    const maxOrder = Math.max(0, ...siblings.map(item => item.order || 0));
    return maxOrder + 1;
  };

  // Helper function to get all items in a flat structure (including nested children)
  const getAllItemsFlat = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
    let result: NavMenuItemRs[] = [];
    items.forEach(item => {
      result.push(item);
      if (item.childItems && item.childItems.length > 0) {
        result = [...result, ...getAllItemsFlat(item.childItems)];
      }
    });
    return result;
  };

  // Helper function to check if an item is the first in its sibling group
  // Used to determine if the "Up" arrow should be shown
  const isFirstInSiblingGroup = (item: NavMenuItemRs, allItems: NavMenuItemRs[]): boolean => {
    // Get siblings (items with the same parent)
    const siblings = allItems.filter(sibling => 
      sibling.parentNavMenuItemId === item.parentNavMenuItemId
    ).sort((a, b) => (a.order || 0) - (b.order || 0));

    return siblings.length > 0 && siblings[0].navMenuItemId === item.navMenuItemId;
  };

  // Helper function to check if an item is the last in its sibling group
  // Used to determine if the "Down" arrow should be shown
  const isLastInSiblingGroup = (item: NavMenuItemRs, allItems: NavMenuItemRs[]): boolean => {
    // Get siblings (items with the same parent)
    const siblings = allItems.filter(sibling => 
      sibling.parentNavMenuItemId === item.parentNavMenuItemId
    ).sort((a, b) => (a.order || 0) - (b.order || 0));

    return siblings.length > 0 && siblings[siblings.length - 1].navMenuItemId === item.navMenuItemId;
  };

  // Ensure order integrity across the entire hierarchy before saving
  const ensureOrderIntegrity = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
    const processItems = (itemsToProcess: NavMenuItemRs[], parentId: number | null = null): NavMenuItemRs[] => {
      // Get all items at this level
      const itemsAtLevel = itemsToProcess.filter(item => 
        (parentId === null && !item.parentNavMenuItemId) || 
        (item.parentNavMenuItemId === parentId)
      );
      
      // CRITICAL FIX: Don't sort by existing order - that destroys the user's reordering!
      // The order values already represent the user's intended sequence from the reorder buttons
      // Just ensure all items have valid order values
      const processedItems = itemsAtLevel.map(item => ({
        ...item,
        order: item.order || 1, // Ensure no null/undefined orders
        childItems: item.childItems && item.childItems.length > 0 
          ? processItems(getAllItemsFlat([item]), item.navMenuItemId)
          : item.childItems || []
      }));
      
      return processedItems;
    };
    
    return processItems(getAllItemsFlat(items));
  };

  // Handle creating a new menu key
  const handleCreateNewMenu = async () => {
    if (!newMenuKeyName.trim()) {
      message.error('Menu name cannot be empty');
      return;
    }

    // Check if menu key already exists
    if (uniqueMenuKeys.includes(newMenuKeyName.trim())) {
      message.error('A menu with this name already exists');
      return;
    }

    try {
      // Add to unique menu keys
      const updatedMenuKeys = [...uniqueMenuKeys, newMenuKeyName.trim()].sort();
      setUniqueMenuKeys(updatedMenuKeys);

      // Set as selected menu key
      setSelectedMenuKey(newMenuKeyName.trim());

      // Close modal and reset form
      setShowNewMenuModal(false);
      setNewMenuKeyName('');

      message.success(`Created new menu: ${newMenuKeyName.trim()}`);
    } catch (error) {
      message.error('Failed to create new menu');
    }
  };


  // Handle adding a new nav menu item
  const handleAddNavMenuItem = () => {
    // Get the next order for top-level items
    const nextOrder = getNextOrderForParent(navMenuItems, null);
    
    // Always use the currently selected menu key (required field)
    if (!selectedMenuKey) {
      message.error('Please select a menu first');
      return;
    }
    const menuKeyToUse = selectedMenuKey;
    
    // Create a new nav menu item with default values and temporary negative ID
    const newNavMenuItem: NavMenuItemRs = {
      navMenuItemId: generateTempId(), // Temporary negative ID within Int32 range
      parentNavMenuItemId: null, // Top level by default
      menuKey: menuKeyToUse,
      name: 'New Menu Item',
      slug: 'new-item',
      url: null,
      urlArgs: null,
      icon: null,
      order: nextOrder,
      specialProcessingMethod: null,
      specialProcessingArgs: null,
      pageTitle: 'New Page',
      labId: getEffectiveLabId() || 1001,
      childItems: [],
    };

    // Add to the nav menu items array and sort
    setNavMenuItems(prevNavMenuItems => {
      const updatedItems = [...prevNavMenuItems, newNavMenuItem];
      return sortNavMenuItemsByOrder(updatedItems);
    });

    // Update the flat list as well
    setFlatNavMenuItems(prevItems => [...prevItems, newNavMenuItem]);

    // Mark that we have changes
    setHasChanges(true);
  };

  // Handle adding a new child menu item to a parent
  const handleAddChildMenuItem = useCallback((parentId: number) => {
    // Get the next order for children of this parent
    const nextOrder = getNextOrderForParent(navMenuItems, parentId);
    
    // Child items must inherit parent's menu key (which should match selected menu key)
    const parentItem = flatNavMenuItems.find(item => item.navMenuItemId === parentId);
    const menuKeyToUse = parentItem?.menuKey || selectedMenuKey;
    
    // Create a new child menu item with default values and temporary negative ID
    const newChildMenuItem: NavMenuItemRs = {
      navMenuItemId: generateTempId(), // Temporary negative ID within Int32 range
      parentNavMenuItemId: parentId,
      menuKey: menuKeyToUse, // Use parent's menu key
      name: 'New Child Item',
      slug: 'new-child',
      url: null,
      urlArgs: null,
      icon: null,
      order: nextOrder,
      specialProcessingMethod: null,
      specialProcessingArgs: null,
      pageTitle: 'New Child Page',
      labId: getEffectiveLabId() || 1001,
      childItems: [],
    };

    // Add the child menu item to the parent
    setNavMenuItems(prevNavMenuItems => {
      // Recursive function to add a child to a specific parent
      const addChildToParent = (items: NavMenuItemRs[]): NavMenuItemRs[] => {
        return items.map(item => {
          if (item.navMenuItemId === parentId) {
            return {
              ...item,
              childItems: [...(item.childItems || []), newChildMenuItem],
            };
          }

          if (item.childItems && item.childItems.length > 0) {
            return {
              ...item,
              childItems: addChildToParent(item.childItems),
            };
          }

          return item;
        });
      };

      const updatedItems = addChildToParent(prevNavMenuItems);
      return sortNavMenuItemsByOrder(updatedItems);
    });

    // Update the flat list as well
    setFlatNavMenuItems(prevItems => [...prevItems, newChildMenuItem]);

    // Mark that we have changes
    setHasChanges(true);
  }, [navMenuItems, flatNavMenuItems, selectedMenuKey]);

  // Save all changes to the server
  const handleSaveAllChanges = async () => {
    try {
      await saveToServer();
      message.success('All navigation menu items saved successfully');
      
      // Refresh the page by reloading data from database
      await loadData();
    } catch (error: any) {
      message.error(`Failed to save changes: ${error.message || error}`);
    }
  };

  // Table columns for the nav menu items list
  const navMenuItemColumns: EditableColumn[] = useMemo(() => [
    {
      title: 'Reorder',
      key: 'reorder',
      width: 33,
      minWidth: 33,
      maxWidth: 33,
      editable: false,
      render: (_: any, record: NavMenuItemRs) => {
        const allItems = getAllItemsFlat(navMenuItems);
        const isFirst = isFirstInSiblingGroup(record, allItems);
        const isLast = isLastInSiblingGroup(record, allItems);

        return (
          <div className="move-buttons-container">
            {isDragEnabled && (
              <div
                className="drag-handle"
                title="Drag to reorder"
                style={{ cursor: 'grab' }}
              >
                <HolderOutlined />
              </div>
            )}
            {/* Arrow buttons temporarily hidden - using drag-and-drop instead */}
            {/* <Space size="small">
            {!isFirst ? (
              <Button
                type="text"
                size="small"
                icon={<ArrowUpOutlined />}
                onClick={(e) => {
                  e.stopPropagation(); // Prevent row expansion
                  handleMoveUp(record, e.currentTarget as HTMLElement);
                }}
                disabled={saving}
                aria-label="Move Up"
              />
            ) : (
              <div style={{ width: '24px', height: '24px' }} /> // Placeholder to maintain alignment
            )}
            {!isLast ? (
              <Button
                type="text"
                size="small"
                icon={<ArrowDownOutlined />}
                onClick={(e) => {
                  e.stopPropagation(); // Prevent row expansion
                  handleMoveDown(record, e.currentTarget as HTMLElement);
                }}
                disabled={saving}
                aria-label="Move Down"
              />
            ) : (
              <div style={{ width: '24px', height: '24px' }} /> // Placeholder to maintain alignment
            )}
            </Space> */}
          </div>
        );
      },
    },
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      width: 200,
      editable: true,
      inputType: 'text',
      render: (text: string) => <Text strong>{text || 'New Menu Item'}</Text>,
      rules: [
        { required: true, message: 'Please enter the menu item name' },
        { max: 50, message: 'Name cannot exceed 50 characters' },
      ],
    },
    {
      title: 'Slug',
      dataIndex: 'slug',
      key: 'slug',
      width: 150,
      editable: true,
      inputType: 'text',
      render: (text: string) => <Tag color="blue">{text || ''}</Tag>,
      rules: [
        { required: true, message: 'Please enter the slug' },
        { max: 50, message: 'Slug cannot exceed 50 characters' },
      ],
    },
    {
      title: 'URL',
      dataIndex: 'url',
      key: 'url',
      width: 250,
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [{ max: 250, message: 'URL cannot exceed 250 characters' }],
    },
    {
      title: 'URL Args',
      dataIndex: 'urlArgs',
      key: 'urlArgs',
      width: 150,
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [{ max: 250, message: 'URL Args cannot exceed 250 characters' }],
    },
    {
      title: 'Icon',
      dataIndex: 'icon',
      key: 'icon',
      width: 120,
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [{ max: 500, message: 'Icon cannot exceed 500 characters' }],
    },
  ], []); // Empty dependencies since columns are now static

  // Define edit-only fields that appear as a second row during editing
  const editOnlyFields: EditableColumn[] = useMemo(() => [
    {
      title: 'Special Processing Method',
      dataIndex: 'specialProcessingMethod',
      key: 'specialProcessingMethod',
      editable: true,
      inputType: 'text',
      rules: [{ max: 250, message: 'Special Processing Method cannot exceed 250 characters' }],
    },
    {
      title: 'Special Processing Args',
      dataIndex: 'specialProcessingArgs',
      key: 'specialProcessingArgs',
      editable: true,
      inputType: 'text',
      rules: [{ max: 500, message: 'Special Processing Args cannot exceed 500 characters' }],
    },
    {
      title: 'Page Title',
      dataIndex: 'pageTitle',
      key: 'pageTitle',
      editable: true,
      inputType: 'text',
      rules: [
        { required: true, message: 'Page Title is required' },
        { max: 250, message: 'Page Title cannot exceed 250 characters' },
      ],
    },
  ], []);

  // Columns for child items - same as main table
  const getChildItemColumns = useCallback((parentId: number): EditableColumn[] => {
    return [
    {
      title: 'Reorder',
      key: 'reorder',
      width: 33,
      minWidth: 33,
      maxWidth: 33,
      editable: false,
      render: (_: any, record: NavMenuItemRs) => {
        const allItems = getAllItemsFlat(navMenuItems);
        const isFirst = isFirstInSiblingGroup(record, allItems);
        const isLast = isLastInSiblingGroup(record, allItems);

        return (
          <div className="move-buttons-container">
            {isDragEnabled && (
              <div
                className="drag-handle"
                title="Drag to reorder"
                style={{ cursor: 'grab' }}
              >
                <HolderOutlined />
              </div>
            )}
            {/* Arrow buttons temporarily hidden - using drag-and-drop instead */}
            {/* <Space size="small">
            {!isFirst ? (
              <Button
                type="text"
                size="small"
                icon={<ArrowUpOutlined />}
                onClick={(e) => {
                  e.stopPropagation(); // Prevent row expansion
                  handleMoveUp(record, e.currentTarget as HTMLElement);
                }}
                disabled={saving}
                aria-label="Move Up"
              />
            ) : (
              <div style={{ width: '24px', height: '24px' }} /> // Placeholder to maintain alignment
            )}
            {!isLast ? (
              <Button
                type="text"
                size="small"
                icon={<ArrowDownOutlined />}
                onClick={(e) => {
                  e.stopPropagation(); // Prevent row expansion
                  handleMoveDown(record, e.currentTarget as HTMLElement);
                }}
                disabled={saving}
                aria-label="Move Down"
              />
            ) : (
              <div style={{ width: '24px', height: '24px' }} /> // Placeholder to maintain alignment
            )}
            </Space> */}
          </div>
        );
      },
    },
    {
      title: 'Name',
      dataIndex: 'name',
      key: 'name',
      width: 200,
      editable: true,
      inputType: 'text',
      render: renderNameColumn,
      rules: [
        { required: true, message: 'Please enter the menu item name' },
        { max: 50, message: 'Name cannot exceed 50 characters' },
      ],
    },
    {
      title: 'Slug',
      dataIndex: 'slug',
      key: 'slug',
      width: 150,
      editable: true,
      inputType: 'text',
      render: (text: string) => <Tag color="blue">{text || ''}</Tag>,
      rules: [
        { required: true, message: 'Please enter the slug' },
        { max: 50, message: 'Slug cannot exceed 50 characters' },
      ],
    },
    {
      title: 'URL',
      dataIndex: 'url',
      key: 'url',
      width: 250,
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [{ max: 250, message: 'URL cannot exceed 250 characters' }],
    },
    {
      title: 'URL Args',
      dataIndex: 'urlArgs',
      key: 'urlArgs',
      width: 150,
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [{ max: 250, message: 'URL Args cannot exceed 250 characters' }],
    },
    {
      title: 'Icon',
      dataIndex: 'icon',
      key: 'icon',
      width: 120,
      editable: true,
      inputType: 'text',
      render: (text: string) => text || '-',
      rules: [{ max: 500, message: 'Icon cannot exceed 500 characters' }],
    },
  ];
  }, []);

  // Recursively collapse all descendants of expanded rows
  const collapseAllDescendants = useCallback((excludeTopLevel: boolean = false) => {
    // Clear all child table expansion states
    if (excludeTopLevel) {
      // Keep only the main level expansions, clear all child expansions
      const mainKeys = Array.from(childTableStatesRef.current.keys()).filter(key => {
        const parts = key.split('-');
        return parts.length === 2; // Format: "parentId-1" for depth 1
      });
      
      childTableStatesRef.current.clear();
      
      // Restore only main level keys (but set them to empty to collapse)
      mainKeys.forEach(key => {
        childTableStatesRef.current.set(key, []);
      });
    } else {
      // Clear everything
      childTableStatesRef.current.clear();
    }
  }, []);

  // Check if a record can be edited (prevent editing expanded parent rows)
  const canEditRecord = useCallback((record: NavMenuItemRs): boolean => {
    // Don't allow editing if this row is currently expanded
    return !expandedRowKeys.includes(record.navMenuItemId);
  }, [expandedRowKeys]);

  // Handle expanding/collapsing main rows with accordion behavior
  const handleExpand = useCallback(async (expanded: boolean, record: NavMenuItemRs) => {
    // Parent orchestration: Handle edit-to-expansion coordination
    const editManager = EditStateManager.getInstance();
    const hasActiveEditing = editManager.hasActiveEditing();
    
    if (hasActiveEditing) {
      
      // Validate all active editing tables
      const validationResult = await editManager.validateAllEditingTables();
      
      if (!validationResult.success) {
        // Validation failed - prevent expansion
        message.warning('Please fix validation errors before navigating away.');
        return;
      }
      
      // Validation passed - exit edit mode for all tables
      editManager.exitAllEditingTables();
    }
    
    // Signal that expansion is happening to prevent height calculations
    const expansionManager = ExpansionStateManager.getInstance();
    expansionManager.setExpanding();
    
    if (expanded) {
      // When expanding, collapse all others and expand only this one
      setExpandedRowKeysWithLogging([record.navMenuItemId]);
      // Also collapse all child table expansions
      collapseAllDescendants();
    } else {
      // When collapsing, close all expanded rows and their descendants
      setExpandedRowKeysWithLogging([]);
      collapseAllDescendants();
    }
  }, [collapseAllDescendants]); // Add collapseAllDescendants dependency

  // Removed shared child expansion handlers - now using local state in ChildMenuTable components

  // Track which rows are currently being edited for showing additional fields
  const [editingRowIds, setEditingRowIds] = useState<Set<number>>(new Set());

  // Clear editing state when data changes from external sources only
  // (With immediate updates, we don't need auto-save preservation logic)
  // This useEffect is removed as it's no longer needed with simple immediate updates

  // External storage for ChildMenuTable expansion states to survive remounts
  const childTableStatesRef = useRef<Map<string, React.Key[]>>(new Map());

  // Handle cell click to trigger editing state
  const handleCellClickWithExpansion = (record: NavMenuItemRs, dataIndex: string) => {
    // Parent orchestration: Handle expansion-to-edit coordination
    // If any rows are expanded, collapse them before entering edit mode
    if (expandedRowKeys.length > 0) {
      
      // Collapse all expanded rows (main table)
      setExpandedRowKeysWithLogging([]);
      
      // Also collapse all child table expansions
      collapseAllDescendants();
      
      // Signal that we're collapsing to prevent layout calculations
      const expansionManager = ExpansionStateManager.getInstance();
      expansionManager.setExpanding();
    }
    
    // Track that this row is being edited
    setEditingRowIds(prev => {
      const newSet = new Set(prev).add(record.navMenuItemId);
      return newSet;
    });
  };

  // Enhanced field change handler that tracks editing state
  const handleFieldChangeWithExpansion = (record: NavMenuItemRs, field: string, newValue: any, oldValue: any) => {
    // Call the original field change handler
    handleFieldChange(record, field, newValue, oldValue);
  };

  // No complex auto-save preservation needed with simple immediate updates

  // Component that manages its own expansion state to prevent parent re-renders
  const ChildMenuTable = React.memo<{
    parentRecord: NavMenuItemRs;
    depth?: number;
    getChildItemColumns: (parentId: number) => EditableColumn[];
    handleSaveChildMenuItem: (parentId: number, childItem: NavMenuItemRs) => void;
    handleDeleteChildMenuItem: (parentId: number, childItem: NavMenuItemRs) => void;
    handleAddChildMenuItem: (parentId: number) => void;
    saving: boolean;
    handleFieldChange: (record: NavMenuItemRs, field: string, newValue: any, oldValue: any) => void;
    editOnlyFields: EditableColumn[];
    showDeleteButton: boolean;
    modifiedRowIds: Set<number>;
    getChildRowClassName: (record: NavMenuItemRs) => string;
  }>(({ 
    parentRecord, 
    depth = 1, 
    getChildItemColumns,
    handleSaveChildMenuItem,
    handleDeleteChildMenuItem,
    handleAddChildMenuItem,
    saving,
    handleFieldChange,
    editOnlyFields,
    showDeleteButton,
    modifiedRowIds,
    getChildRowClassName
  }) => {
    // Create a unique key for this table's state
    const stateKey = `${parentRecord.navMenuItemId}-${depth}`;
    
    // Get initial state from external storage or default to empty
    const getInitialState = useCallback(() => {
      return childTableStatesRef.current.get(stateKey) || [];
    }, [stateKey]);
    
    // Local expansion state for this specific table - restored from external storage
    const [localExpandedKeys, setLocalExpandedKeys] = useState<React.Key[]>(getInitialState);
    
    // Restore state from external storage on mount
    useEffect(() => {
      const savedState = childTableStatesRef.current.get(stateKey);
      if (savedState && savedState.length > 0) {
        setLocalExpandedKeys(savedState);
      }
    }, [stateKey]);
    
    // Local expansion handler - only affects this table and saves to external storage
    const handleLocalExpand = useCallback(async (expanded: boolean, record: NavMenuItemRs) => {
      // Parent orchestration: Handle edit-to-expansion coordination (same as main table)
      const editManager = EditStateManager.getInstance();
      const hasActiveEditing = editManager.hasActiveEditing();
      
      if (hasActiveEditing) {
        
        // Validate all active editing tables
        const validationResult = await editManager.validateAllEditingTables();
        
        if (!validationResult.success) {
          // Validation failed - prevent expansion
          message.warning('Please fix validation errors before navigating away.');
          return;
        }
        
        // Validation passed - exit edit mode for all tables
        editManager.exitAllEditingTables();
      }
      
      // Signal that expansion is happening to prevent height calculations
      const expansionManager = ExpansionStateManager.getInstance();
      expansionManager.setExpanding();
      
      let newKeys: React.Key[];
      if (expanded) {
        // Accordion behavior - collapse others at this level, expand this one
        newKeys = [record.navMenuItemId];
        
        // Clear all expansion states for deeper levels (grandchildren, great-grandchildren, etc.)
        const currentKeys = Array.from(childTableStatesRef.current.keys());
        const nextDepth = depth + 1;
        
        currentKeys.forEach(key => {
          const keyDepth = parseInt(key.split('-')[1] || '0');
          if (keyDepth > nextDepth) {
            // Clear any expansion states deeper than the immediate next level
            childTableStatesRef.current.delete(key);
          }
        });
      } else {
        // Collapse this item
        newKeys = [];
      }
      
      // Update local state
      setLocalExpandedKeys(newKeys);
      
      // Save to external storage to survive remounts
      childTableStatesRef.current.set(stateKey, newKeys);
    }, [depth, stateKey]);

    // Check if a child record can be edited (prevent editing expanded child rows)
    const canEditChildRecord = useCallback((record: NavMenuItemRs): boolean => {
      // Don't allow editing if this child row is currently expanded
      return !localExpandedKeys.includes(record.navMenuItemId);
    }, [localExpandedKeys]);

    // Handle child table cell click - allow editing without collapsing current child table
    const handleChildCellClick = useCallback((record: NavMenuItemRs, dataIndex: string) => {

      // When editing a child row, we should NOT collapse the child table containing it
      // Only collapse deeper nested child tables to prevent conflicts

      // 1. Collapse any expanded rows WITHIN this child table
      if (localExpandedKeys.length > 0) {
        setLocalExpandedKeys([]);
        childTableStatesRef.current.set(stateKey, []);
      }

      // 2. Collapse any deeper child table expansions (grandchildren, etc.)
      const currentKeys = Array.from(childTableStatesRef.current.keys());
      const nextDepth = depth + 1;

      currentKeys.forEach(key => {
        const keyDepth = parseInt(key.split('-')[1] || '0');
        if (keyDepth > nextDepth) {
          // Clear any expansion states deeper than the immediate next level
          childTableStatesRef.current.delete(key);
        }
      });

      // Signal that we're making changes to prevent layout calculations
      const expansionManager = ExpansionStateManager.getInstance();
      expansionManager.setExpanding();
    }, [localExpandedKeys, stateKey, depth]);

    // Local expanded row renderer for this level
    const localExpandedRowRender = useCallback((record: NavMenuItemRs) => {
      // Limit recursion to prevent infinite nesting
      if (depth > 3) {
        return (
          <div style={{ margin: '0 16px', padding: '8px' }}>
            <Alert
              message="Maximum nesting level reached"
              description="Cannot expand further nested items."
              type="info"
              showIcon
            />
          </div>
        );
      }

      return (
        <div style={{ margin: '0 16px' }}>
          <div style={{ marginBottom: 16 }}>
            <Button
              type="primary"
              size="small"
              icon={<PlusOutlined />}
              onClick={() => handleAddChildMenuItem(record.navMenuItemId)}
            >
              Add Child Menu Item
            </Button>
          </div>

          {record.childItems && record.childItems.length > 0 ? (
            <ChildMenuTable 
              key={`child-table-${record.navMenuItemId}-depth-${depth}`}
              parentRecord={record} 
              depth={depth + 1}
              getChildItemColumns={getChildItemColumns}
              handleSaveChildMenuItem={handleSaveChildMenuItem}
              handleDeleteChildMenuItem={handleDeleteChildMenuItem}
              handleAddChildMenuItem={handleAddChildMenuItem}
              saving={saving}
              handleFieldChange={handleFieldChange}
              editOnlyFields={editOnlyFields}
              showDeleteButton={showDeleteButton}
              modifiedRowIds={modifiedRowIds}
              getChildRowClassName={getChildRowClassName}
            />
          ) : (
            <Alert
              message="No Child Items"
              description="This menu item doesn't have any children yet."
              type="info"
              showIcon
            />
          )}
        </div>
      );
    }, [depth]);

    // Local row class name function that includes expansion state
    const getLocalRowClassName = useCallback((record: NavMenuItemRs): string => {
      let className = getChildRowClassName(record);
      if (localExpandedKeys.includes(record.navMenuItemId)) {
        className += ' expanded-row';
      }
      return className.trim();
    }, [getChildRowClassName, localExpandedKeys, depth, parentRecord.name]);

    // Memoize the expandable configuration to prevent re-creation
    const expandableConfig = useMemo(() => ({
      expandedRowRender: localExpandedRowRender,
      expandRowByClick: false,
      expandedRowKeys: localExpandedKeys,
      onExpand: handleLocalExpand,
      columnWidth: 15,
    }), [localExpandedRowRender, localExpandedKeys, handleLocalExpand]);

    return (
      <EditableTable
        columns={getChildItemColumns(parentRecord.navMenuItemId)}
        dataSource={parentRecord.childItems}
        rowKey="navMenuItemId"
        onSave={childItem => {
          // Don't call save - just keep function for testing
        }}
        onDelete={childItem =>
          handleDeleteChildMenuItem(parentRecord.navMenuItemId, childItem as NavMenuItemRs)
        }
        editable={!saving}
        editOnFocus={true}
        showEditButton={false}
        dragEnabled={true}
        showSaveButton={false}
        onCellClick={handleChildCellClick}
        editOnlyFields={editOnlyFields}
        canEdit={canEditChildRecord}
        size="small"
        pagination={false}
        tableLayout="fixed"
        scroll={{ x: 'max-content' }}
        showDeleteButton={showDeleteButton}
        showChangeIndicator={(childRecord: NavMenuItemRs) => modifiedRowIds.has(childRecord.navMenuItemId)}
        expandable={expandableConfig}
        rowClassName={getLocalRowClassName}
      />
    );
  }, (prevProps, nextProps) => {
    // Custom comparator to prevent unnecessary remounts
    // Compare modified IDs efficiently
    const prevModifiedIds = Array.from(prevProps.modifiedRowIds).sort();
    const nextModifiedIds = Array.from(nextProps.modifiedRowIds).sort();

    const modifiedIdsEqual = prevModifiedIds.length === nextModifiedIds.length &&
      prevModifiedIds.every((id, index) => id === nextModifiedIds[index]);

    // Compare child items length (structure changes)
    const childItemsEqual = (prevProps.parentRecord.childItems?.length || 0) ===
                           (nextProps.parentRecord.childItems?.length || 0);

    const propsEqual =
      prevProps.parentRecord.navMenuItemId === nextProps.parentRecord.navMenuItemId &&
      prevProps.depth === nextProps.depth &&
      prevProps.saving === nextProps.saving &&
      prevProps.showDeleteButton === nextProps.showDeleteButton &&
      modifiedIdsEqual &&
      childItemsEqual;


    return propsEqual;
  });

  // Create refs to stable function references to prevent closure stale issues
  const stableHandlersRef = useRef({
    handleAddChildMenuItem,
    getChildItemColumns,
    handleSaveChildMenuItem,
    handleDeleteChildMenuItem,
    handleFieldChange,
    getChildRowClassName,
  });

  // Update refs when handlers change (but this shouldn't happen now that they're memoized)
  stableHandlersRef.current = {
    handleAddChildMenuItem,
    getChildItemColumns,
    handleSaveChildMenuItem,
    handleDeleteChildMenuItem,
    handleFieldChange,
    getChildRowClassName,
  };

  // Memoize record objects to prevent child table remounting
  // Keep stable references for unchanged records
  const previousRecordsRef = useRef<Map<number, NavMenuItemRs>>(new Map());
  const memoizedRecords = useMemo(() => {
    const recordMap = new Map<number, NavMenuItemRs>();
    const flattenItems = (items: NavMenuItemRs[]) => {
      items.forEach(item => {
        // Use previous reference if the record content hasn't changed
        const previousRecord = previousRecordsRef.current.get(item.navMenuItemId);
        if (previousRecord && JSON.stringify(previousRecord) === JSON.stringify(item)) {
          recordMap.set(item.navMenuItemId, previousRecord);
        } else {
          recordMap.set(item.navMenuItemId, item);
        }

        if (item.childItems) {
          flattenItems(item.childItems);
        }
      });
    };

    flattenItems(navMenuItems);
    previousRecordsRef.current = recordMap;
    return recordMap;
  }, [navMenuItems]);

  // Main expandable row renderer - completely stable to prevent remounting
  const expandedRowRender = useCallback((record: NavMenuItemRs) => {
    const handlers = stableHandlersRef.current;

    // Use memoized record to prevent unnecessary remounting, but always use fresh record for child tables
    // to ensure childItems updates are reflected
    const memoizedRecord = record; // Always use fresh record to ensure childItems are up-to-date

    return (
      <>
      <div style={{ margin: '0 16px' }}>
        <div style={{ marginBottom: 16 }}>
          <Button
            type="primary"
            size="small"
            icon={<PlusOutlined />}
            onClick={() => handlers.handleAddChildMenuItem(memoizedRecord.navMenuItemId)}
          >
            Add Child Menu Item
          </Button>
        </div>

        {memoizedRecord.childItems && memoizedRecord.childItems.length > 0 ? (
          <ChildMenuTable
            key={`child-table-${memoizedRecord.navMenuItemId}`}
            parentRecord={memoizedRecord}
            getChildItemColumns={handlers.getChildItemColumns}
            handleSaveChildMenuItem={handlers.handleSaveChildMenuItem}
            handleDeleteChildMenuItem={handlers.handleDeleteChildMenuItem}
            handleAddChildMenuItem={handlers.handleAddChildMenuItem}
            saving={saving}
            handleFieldChange={handlers.handleFieldChange}
            editOnlyFields={editOnlyFields}
            showDeleteButton={showDeleteButton}
            modifiedRowIds={modifiedRowIds}
            getChildRowClassName={handlers.getChildRowClassName}
          />
        ) : (
          <Alert
            message="No Child Items"
            description="This menu item doesn't have any children yet."
            type="info"
            showIcon
          />
        )}
      </div>
      </>
    );
  }, [memoizedRecords]); // Include memoizedRecords to ensure record object stability

  return (
    <>
      <PageHeader
        title="Navigation Menu Management"
        subtitle="Manage application navigation menu structure"
        extra={
          hasChanges && (
            <Space>
              <Button
                icon={<UndoOutlined />}
                onClick={handleCancelAllChanges}
                disabled={loading || saving}
              >
                Cancel All Changes
              </Button>
              <Button
                type="primary"
                icon={<SaveOutlined />}
                onClick={handleSaveAllChanges}
                loading={saving}
                disabled={loading}
              >
                Save All Changes
              </Button>
            </Space>
          )
        }
      />

      {error && (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        style={{ marginBottom: 16 }}
        action={
          <Button type="primary" onClick={loadData}>
            Retry
          </Button>
        }
      />
    )}

    {/* Menu Preview Section */}
    <MenuPreview
      menuItems={filteredNavMenuItems}
      selectedMenuKey={selectedMenuKey}
      modifiedRowIds={modifiedRowIds}
      isLoading={loading || saving}
    />

    <CardSection
      icon={<MenuOutlined />}
      title={`Navigation Menu Items ${editingRowIds.size > 0 ? `(${editingRowIds.size} editing)` : ''}`}
      extra={
        <Space>
          <Select
            placeholder="Select Menu"
            value={selectedMenuKey}
            onChange={setSelectedMenuKey}
            style={{ width: 150 }}
          >
            {uniqueMenuKeys.map(menuKey => (
              <Option key={menuKey} value={menuKey}>
                {menuKey}
              </Option>
            ))}
          </Select>
          <Button
            type="default"
            icon={<PlusOutlined />}
            onClick={() => setShowNewMenuModal(true)}
            disabled={loading || saving}
            title="Create New Menu"
          >
            New Menu
          </Button>
          <Input
            placeholder="Search menu items"
            prefix={<SearchOutlined />}
            value={searchText}
            onChange={e => setSearchText(e.target.value)}
            style={{ width: 250 }}
            allowClear
          />
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={handleAddNavMenuItem}
            disabled={loading || saving}
          >
            Add Menu Item
          </Button>
        </Space>
      }
      style={stylePresets.contentCard}
    >
      <Spin spinning={loading || saving}>
        <DndContext
          sensors={sensors}
          collisionDetection={closestCenter}
          onDragStart={handleDragStart}
          onDragOver={handleDragOver}
          onDragEnd={handleDragEnd}
        >
          <SortableContext
            items={flatNavMenuItems.filter(item => 
              item.menuKey === selectedMenuKey
            ).map(item => item.navMenuItemId.toString())}
            strategy={verticalListSortingStrategy}
          >
            <div className="nav-menu-management-container">
              <EditableTable
            columns={navMenuItemColumns}
            dataSource={filteredNavMenuItems}
            rowKey="navMenuItemId"
            onSave={record => {
              // Don't call save - just keep function for testing
            }}
            onDelete={handleDeleteNavMenuItem}
            editable={!saving}
            editOnFocus={true}
            showEditButton={false}
            dragEnabled={true}
            showSaveButton={false}
            onCellClick={handleCellClickWithExpansion}
            editOnlyFields={editOnlyFields}
            canEdit={canEditRecord}
            size="small"
            pagination={false}
            tableLayout="fixed"
            scroll={{ x: 'max-content' }}
            expandable={useMemo(() => {
              const config = {
                expandedRowRender,
                expandRowByClick: false,
                expandedRowKeys,
                onExpand: handleExpand,
                columnWidth: 15,
              };
              return config;
            }, [expandedRowKeys])}
            showDeleteButton={showDeleteButton}
            showChangeIndicator={(record: NavMenuItemRs) => modifiedRowIds.has(record.navMenuItemId)}
            rowClassName={getRowClassName}
              />
            </div>
          </SortableContext>
          {draggedItem && (
            <DragOverlay>
              <div className="drag-overlay" style={{ padding: '8px 16px', background: '#fff', border: '1px solid #d9d9d9', borderRadius: '4px' }}>
                {draggedItem.name}
              </div>
            </DragOverlay>
          )}
        </DndContext>
      </Spin>

      {hasChanges && (
        <div style={{ marginTop: 16, textAlign: 'right' }}>
          <Space>
            <Button
              icon={<UndoOutlined />}
              onClick={handleCancelAllChanges}
              disabled={loading || saving}
            >
              Cancel All Changes
            </Button>
            <Button
              type="primary"
              icon={<SaveOutlined />}
              onClick={handleSaveAllChanges}
              loading={saving}
              disabled={loading}
            >
              Save All Changes
            </Button>
          </Space>
        </div>
      )}
    </CardSection>

    {/* New Menu Creation Modal */}
    <Modal
      title="Create New Menu"
      open={showNewMenuModal}
      onOk={handleCreateNewMenu}
      onCancel={() => {
        setShowNewMenuModal(false);
        setNewMenuKeyName('');
      }}
      okText="Create Menu"
      cancelText="Cancel"
      width={400}
    >
      <div style={{ marginBottom: 16 }}>
        <label style={{ display: 'block', marginBottom: 8, fontWeight: 'bold' }}>
          Menu Key Name:
        </label>
        <Input
          placeholder="Enter menu key name (e.g., AdminMenu, UserMenu)"
          value={newMenuKeyName}
          onChange={e => setNewMenuKeyName(e.target.value)}
          onPressEnter={handleCreateNewMenu}
          autoFocus
        />
      </div>
      <div style={{ fontSize: '14px', color: '#666' }}>
        <p>This will create a new menu category. You can then add menu items to this menu.</p>
      </div>
    </Modal>
    </>
  );
};

export default NavMenuItemManagement;
