import { useState, useEffect, useMemo } from 'react';
import { SingleValueBatchObjectVm } from '../../../prepBatch/types';

interface SelectorItem {
  key: string;
  value: number;
  text?: string;
  displayName?: string;
  name?: string;
  id?: number;
}

interface SelectorVm {
  selectors: SelectorItem[];
}

interface SelectorCache {
  [batchObjectId: number]: SelectorVm;
}

/**
 * Hook for managing BatchObject selectors and dropdown data
 * Handles caching, loading, and filtering of selector options
 * Following the Preliminary Plan architecture for selector management
 */
export const useSelectors = (batchObjects: SingleValueBatchObjectVm[]) => {
  const [selectorCache, setSelectorCache] = useState<SelectorCache>({});
  const [isLoading, setIsLoading] = useState(false);
  const [errors, setErrors] = useState<Record<number, string>>({});

  // Get all BatchObjects that need selectors
  const selectorBatchObjects = useMemo(() => {
    return batchObjects.filter(bo => 
      ['LabAssetBatchObjectVm', 'UserBatchObjectVm', 'SopEnumSelectionBatchObjectVm', 'InstrumentBatchObjectVm', 'InstrumentPeripheralBatchObjectVm'].includes(bo.$type)
    );
  }, [batchObjects]);

  // Load selectors for specific BatchObjects
  const loadSelectors = async (batchObjectIds: number[]) => {
    if (batchObjectIds.length === 0) return;

    setIsLoading(true);
    const newErrors: Record<number, string> = {};
    
    try {
      // TODO: Replace with actual API calls based on BatchObject type
      // For now, use the selectors already embedded in the BatchObjects
      
      const newCache: SelectorCache = { ...selectorCache };
      
      batchObjectIds.forEach(id => {
        const batchObject = batchObjects.find(bo => bo.batchObjectId === id);
        if (batchObject) {
          const typedBo = batchObject as any;
          if (typedBo.selector && typedBo.selector.selectors) {
            newCache[id] = typedBo.selector;
          } else {
            // If no selector embedded, create empty one
            newCache[id] = { selectors: [] };
            newErrors[id] = `No selector data available for ${batchObject.displayName}`;
          }
        }
      });
      
      setSelectorCache(newCache);
      setErrors(prev => ({ ...prev, ...newErrors }));
      
    } catch (error) {
      console.error('Failed to load selectors:', error);
      batchObjectIds.forEach(id => {
        newErrors[id] = 'Failed to load selector options';
      });
      setErrors(prev => ({ ...prev, ...newErrors }));
    } finally {
      setIsLoading(false);
    }
  };

  // Load all selectors for current BatchObjects
  const loadAllSelectors = async () => {
    const idsToLoad = selectorBatchObjects
      .filter(bo => bo.batchObjectId && !selectorCache[bo.batchObjectId])
      .map(bo => bo.batchObjectId!)
      .filter(id => id !== undefined);
    
    if (idsToLoad.length > 0) {
      await loadSelectors(idsToLoad);
    }
  };

  // Get selector for specific BatchObject
  const getSelector = (batchObjectId: number): SelectorVm | undefined => {
    return selectorCache[batchObjectId];
  };

  // Get filtered selector options
  const getFilteredSelector = (batchObjectId: number, searchText?: string): SelectorItem[] => {
    const selector = getSelector(batchObjectId);
    if (!selector) return [];
    
    if (!searchText) return selector.selectors;
    
    const search = searchText.toLowerCase();
    return selector.selectors.filter(item => 
      (item.key || '').toLowerCase().includes(search) ||
      (item.text || '').toLowerCase().includes(search) ||
      (item.displayName || '').toLowerCase().includes(search) ||
      (item.name || '').toLowerCase().includes(search)
    );
  };

  // Find selector item by value
  const findSelectorItem = (batchObjectId: number, value: number): SelectorItem | undefined => {
    const selector = getSelector(batchObjectId);
    if (!selector) return undefined;
    
    return selector.selectors.find(item => 
      (item.value || item.id) === value
    );
  };

  // Get display text for selected value
  const getDisplayText = (batchObjectId: number, value: number): string => {
    const item = findSelectorItem(batchObjectId, value);
    if (!item) return '';
    
    return item.key || item.text || item.displayName || item.name || '';
  };

  // Refresh selectors for specific BatchObjects
  const refreshSelectors = async (batchObjectIds: number[]) => {
    // Remove from cache to force reload
    setSelectorCache(prev => {
      const newCache = { ...prev };
      batchObjectIds.forEach(id => {
        delete newCache[id];
      });
      return newCache;
    });
    
    // Clear errors
    setErrors(prev => {
      const newErrors = { ...prev };
      batchObjectIds.forEach(id => {
        delete newErrors[id];
      });
      return newErrors;
    });
    
    // Reload
    await loadSelectors(batchObjectIds);
  };

  // Get selector statistics
  const getSelectorStats = () => {
    const stats = {
      totalBatchObjects: selectorBatchObjects.length,
      loadedSelectors: Object.keys(selectorCache).length,
      errorCount: Object.keys(errors).length,
      typeBreakdown: {} as Record<string, number>
    };
    
    selectorBatchObjects.forEach(bo => {
      stats.typeBreakdown[bo.$type] = (stats.typeBreakdown[bo.$type] || 0) + 1;
    });
    
    return stats;
  };

  // Auto-load selectors when BatchObjects change
  useEffect(() => {
    loadAllSelectors();
  }, [selectorBatchObjects]);

  return {
    // State
    selectorCache,
    isLoading,
    errors,
    
    // Data access
    getSelector,
    getFilteredSelector,
    findSelectorItem,
    getDisplayText,
    
    // Loading functions
    loadSelectors,
    loadAllSelectors,
    refreshSelectors,
    
    // Utilities
    getSelectorStats,
    selectorBatchObjects
  };
};