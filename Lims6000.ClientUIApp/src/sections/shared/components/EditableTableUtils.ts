// src/sections/shared/components/EditableTableUtils.ts
import dayjs from 'dayjs';
import { EditableColumn } from './EditableTable';

/**
 * Row detection utilities
 */
export class RowDetectionUtils {
  /**
   * Find the table row element for a given DOM element
   * Handles both main rows and edit-inline-rows by mapping edit rows to their main row
   */
  static getLogicalRowElement(element: HTMLElement): HTMLElement | null {
    let current = element;
    while (current && current.tagName !== 'TR') {
      current = current.parentElement as HTMLElement;
      if (!current) break;
    }
    
    // If this is an edit-inline-row, find the associated main row
    if (current && current.classList.contains('edit-inline-row')) {
      console.log('🔍 Found edit-inline-row, looking for main row');
      let mainRow = current.previousElementSibling as HTMLElement;
      while (mainRow && (mainRow.tagName !== 'TR' || mainRow.classList.contains('edit-inline-row'))) {
        mainRow = mainRow.previousElementSibling as HTMLElement;
      }
      console.log('🔍 Mapped edit-inline-row to main row:', mainRow?.dataset?.rowKey);
      return mainRow;
    }
    
    return current;
  }

  /**
   * Check if an element is an editable input field
   */
  static isEditableInput(element: HTMLElement): boolean {
    return !!(element && (
      element.tagName === 'INPUT' || 
      element.tagName === 'TEXTAREA' || 
      element.classList.contains('ant-select') ||
      element.classList.contains('ant-input') ||
      element.classList.contains('ant-picker-input')
    ));
  }

  /**
   * Compare if two elements belong to the same logical row
   */
  static isSameLogicalRow(element1: HTMLElement, element2: HTMLElement): boolean {
    const row1 = this.getLogicalRowElement(element1);
    const row2 = this.getLogicalRowElement(element2);
    return row1 === row2;
  }

  /**
   * Get the row key from a DOM element
   */
  static getRowKeyFromElement(element: HTMLElement): string | null {
    const row = this.getLogicalRowElement(element);
    return row?.dataset?.rowKey || null;
  }
}

/**
 * Form data processing utilities
 */
export class FormDataUtils {
  /**
   * Process form values according to column types before saving
   */
  static processFormValues<T extends Record<string, any>>(
    baseRecord: T,
    formValues: Record<string, any>,
    columns: EditableColumn[]
  ): T {
    const updatedRecord = { ...baseRecord };

    Object.keys(formValues).forEach(key => {
      const column = columns.find(col => col.dataIndex === key);
      const value = formValues[key];

      if (column?.inputType === 'date' && value && dayjs.isDayjs(value)) {
        (updatedRecord as any)[key] = value.toISOString();
      } else if (column?.inputType === 'date' && !value) {
        (updatedRecord as any)[key] = null;
      } else if (column?.inputType === 'select' && (value === 'true' || value === 'false')) {
        (updatedRecord as any)[key] = value === 'true';
      } else {
        (updatedRecord as any)[key] = value;
      }
    });

    return updatedRecord;
  }

  /**
   * Convert record data to form values (opposite of processFormValues)
   */
  static recordToFormValues<T extends Record<string, any>>(
    record: T,
    columns: EditableColumn[]
  ): Record<string, any> {
    const formValues: Record<string, any> = { ...record };

    columns.forEach(col => {
      const dataIndex = col.dataIndex;
      if (col.inputType === 'date' && record[dataIndex]) {
        try {
          const dateValue = record[dataIndex];
          if (typeof dateValue === 'string') {
            formValues[dataIndex] = dayjs(dateValue);
          }
        } catch (e) {
          console.warn(`Failed to convert date field ${col.dataIndex}`, e);
        }
      }

      // Convert boolean fields to strings for select dropdowns
      if (col.inputType === 'select' && typeof record[dataIndex] === 'boolean') {
        formValues[dataIndex] = record[dataIndex].toString();
      }
    });

    return formValues;
  }
}

/**
 * Edit state management utilities
 */
export class EditStateUtils {
  /**
   * Check if a record should be auto-edited (negative ID = new record)
   */
  static shouldAutoEdit<T extends Record<string, any>>(record: T, rowKey: string): boolean {
    const id = record[rowKey];
    return typeof id === 'number' && id < 0;
  }

  /**
   * Check if a record can be hard deleted (has negative ID)
   */
  static canHardDelete<T extends Record<string, any>>(record: T, rowKey: string): boolean {
    const id = record[rowKey];
    return typeof id === 'number' && id < 0;
  }

  /**
   * Generate a unique focus field key for a specific cell
   */
  static generateFocusFieldKey(rowKey: string | number, dataIndex: string): string {
    return `${rowKey}-${dataIndex}`;
  }
}

/**
 * Event handling utilities
 */
export class EventUtils {
  /**
   * Create a debounced function that delays execution
   */
  static debounce<T extends (...args: any[]) => any>(
    func: T,
    wait: number
  ): (...args: Parameters<T>) => void {
    let timeout: NodeJS.Timeout;
    return (...args: Parameters<T>) => {
      clearTimeout(timeout);
      timeout = setTimeout(() => func.apply(null, args), wait);
    };
  }

  /**
   * Log focus transition with detailed information
   */
  static logFocusTransition(
    event: FocusEvent,
    editingKeys: Set<string | number>,
    context: string = ''
  ): void {
    console.log(`🎯 ${context} Focus transition:`, {
      from: event.target,
      to: event.relatedTarget,
      editingKeysCount: editingKeys.size,
      editingKeys: Array.from(editingKeys),
      timestamp: new Date().toISOString()
    });
  }

  /**
   * Log editing state changes
   */
  static logEditingStateChange(
    action: string,
    rowKey: string | number,
    editingKeys: Set<string | number>
  ): void {
    console.log(`✏️ ${action}:`, {
      rowKey,
      editingKeysCount: editingKeys.size,
      editingKeys: Array.from(editingKeys),
      timestamp: new Date().toISOString()
    });
  }
}

/**
 * Global expansion state manager to track when tables are expanding/collapsing
 */
class ExpansionStateManager {
  private static instance: ExpansionStateManager | null = null;
  private isExpanding = false;
  private expansionTimeout: NodeJS.Timeout | null = null;

  static getInstance(): ExpansionStateManager {
    if (!ExpansionStateManager.instance) {
      ExpansionStateManager.instance = new ExpansionStateManager();
    }
    return ExpansionStateManager.instance;
  }

  setExpanding(): void {
    this.isExpanding = true;
    if (this.expansionTimeout) {
      clearTimeout(this.expansionTimeout);
    }
    this.expansionTimeout = setTimeout(() => {
      this.isExpanding = false;
    }, 1000); // Extended timeout to cover all DOM updates
  }

  getExpansionState(): boolean {
    return this.isExpanding;
  }
}

/**
 * Global scroll state manager to prevent duplicate event handlers
 */
class ScrollStateManager {
  private static instance: ScrollStateManager | null = null;
  private isScrolling = false;
  private scrollTimeout: NodeJS.Timeout | null = null;
  private listeners: Set<() => void> = new Set();
  private isSetup = false;

  static getInstance(): ScrollStateManager {
    if (!ScrollStateManager.instance) {
      ScrollStateManager.instance = new ScrollStateManager();
    }
    return ScrollStateManager.instance;
  }

  private setupGlobalScrollListener(): void {
    if (this.isSetup) return;
    
    const handleScroll = () => {
      this.isScrolling = true;
      if (this.scrollTimeout) {
        clearTimeout(this.scrollTimeout);
      }
      this.scrollTimeout = setTimeout(() => {
        this.isScrolling = false;
      }, 500); // Extended timeout to cover expansion actions after scroll
      
      // Notify all listeners
      this.listeners.forEach(callback => callback());
    };

    document.addEventListener('scroll', handleScroll, true);
    this.isSetup = true;
  }

  subscribe(callback: () => void): () => void {
    this.setupGlobalScrollListener();
    this.listeners.add(callback);
    
    return () => {
      this.listeners.delete(callback);
    };
  }

  getScrollState(): boolean {
    return this.isScrolling;
  }
}

/**
 * Global edit state manager to track when tables are entering/exiting edit mode
 * and handle cross-table validation
 */
class EditStateManager {
  private static instance: EditStateManager | null = null;
  private isEditing = false;
  private editTimeout: NodeJS.Timeout | null = null;
  private activeEditingTables = new Map<string, {
    form: any;
    editingKeys?: Set<string | number>;
    editingKey?: string | number;
    onExitEdit: () => void;
  }>();
  public hasGlobalListener = false;

  static getInstance(): EditStateManager {
    if (!EditStateManager.instance) {
      EditStateManager.instance = new EditStateManager();
    }
    return EditStateManager.instance;
  }

  setEditing(): void {
    this.isEditing = true;
    if (this.editTimeout) {
      clearTimeout(this.editTimeout);
    }
    this.editTimeout = setTimeout(() => {
      this.isEditing = false;
    }, 800); // Extended timeout to cover all edit transitions and form updates
  }

  getEditState(): boolean {
    return this.isEditing;
  }

  // Register a table that's currently editing
  registerEditingTable(tableId: string, editInfo: {
    form: any;
    editingKeys?: Set<string | number>;
    editingKey?: string | number;
    onExitEdit: () => void;
  }): void {
    this.activeEditingTables.set(tableId, editInfo);
  }

  // Unregister a table that's no longer editing
  unregisterEditingTable(tableId: string): void {
    this.activeEditingTables.delete(tableId);
  }

  // Check if any table is currently editing
  hasActiveEditing(): boolean {
    for (const [tableId, editInfo] of this.activeEditingTables) {
      const hasEditingState = editInfo.editingKeys 
        ? editInfo.editingKeys.size > 0 
        : editInfo.editingKey !== '' && editInfo.editingKey !== undefined;
      
      if (hasEditingState) {
        return true;
      }
    }
    return false;
  }

  // Validate all active editing tables
  async validateAllEditingTables(): Promise<{ success: boolean; errors?: any[] }> {
    const validationPromises: Promise<any>[] = [];
    const tableIds: string[] = [];

    for (const [tableId, editInfo] of this.activeEditingTables) {
      const hasEditingState = editInfo.editingKeys 
        ? editInfo.editingKeys.size > 0 
        : editInfo.editingKey !== '' && editInfo.editingKey !== undefined;
      
      if (hasEditingState && editInfo.form) {
        tableIds.push(tableId);
        validationPromises.push(editInfo.form.validateFields());
      }
    }

    if (validationPromises.length === 0) {
      return { success: true };
    }

    try {
      await Promise.all(validationPromises);
      return { success: true };
    } catch (errors) {
      return { success: false, errors: Array.isArray(errors) ? errors : [errors] };
    }
  }

  // Exit edit mode for all active editing tables
  exitAllEditingTables(): void {
    for (const [tableId, editInfo] of this.activeEditingTables) {
      const hasEditingState = editInfo.editingKeys 
        ? editInfo.editingKeys.size > 0 
        : editInfo.editingKey !== '' && editInfo.editingKey !== undefined;
      
      if (hasEditingState) {
        editInfo.onExitEdit();
      }
    }
  }
}

export { ExpansionStateManager, EditStateManager };

/**
 * Table height calculation utilities
 */
export class TableHeightUtils {
  /**
   * Calculate optimal table height based on viewport and available space
   */
  static calculateTableHeight(tableRef: React.RefObject<HTMLDivElement>): number {
    if (!tableRef.current) return 400;

    const rect = tableRef.current.getBoundingClientRect();
    const viewportHeight = window.innerHeight;
    const tableTop = rect.top;
    
    // Reserve space for: header (64px), padding (32px), footer/actions (60px)
    const reservedSpace = 156;
    const availableHeight = viewportHeight - tableTop - reservedSpace;
    
    // Minimum height of 200px, maximum of calculated available height
    return Math.max(200, Math.min(availableHeight, viewportHeight * 0.7));
  }

  /**
   * Set up automatic table height calculation with resize observer
   */
  static setupAutoHeight(
    tableRef: React.RefObject<HTMLDivElement>,
    setTableHeight: (height: number) => void
  ): () => void {
    let timeoutId: NodeJS.Timeout | null = null;
    let lastHeight: number | null = null;
    const scrollManager = ScrollStateManager.getInstance();
    
    const calculateHeight = () => {
      const newHeight = this.calculateTableHeight(tableRef);
      const expansionManager = ExpansionStateManager.getInstance();
      const editManager = EditStateManager.getInstance();
      const isScrolling = scrollManager.getScrollState();
      const isExpanding = expansionManager.getExpansionState();
      const isEditing = editManager.getEditState();
      
      // Don't update height during active scrolling, expansion, or edit mode transitions
      if (isScrolling || isExpanding || isEditing) {
        return;
      }
      
      // Only update height if it has actually changed significantly (more than 10px to reduce sensitivity)
      if (lastHeight === null || Math.abs(newHeight - lastHeight) > 10) {
        setTableHeight(newHeight);
        lastHeight = newHeight;
      }
    };

    // Enhanced debouncing that uses global scroll state
    const debouncedCalculateHeight = () => {
      if (timeoutId) {
        clearTimeout(timeoutId);
      }
      
      // Use longer debounce times to reduce sensitivity:
      // - During scrolling: 500ms  
      // - Normal: 200ms
      const debounceTime = scrollManager.getScrollState() ? 500 : 200;
      timeoutId = setTimeout(calculateHeight, debounceTime);
    };

    // Calculate initial height (immediate, no debounce)
    calculateHeight();

    // Set up resize handlers with debouncing
    const handleResize = () => debouncedCalculateHeight();
    window.addEventListener('resize', handleResize);
    
    // Subscribe to global scroll events instead of adding another listener
    const unsubscribeScroll = scrollManager.subscribe(() => {
      // This callback is triggered on scroll events, but we don't need to do anything
      // The scroll state is managed globally and checked in debouncedCalculateHeight
    });
    
    // Use debounced callback for ResizeObserver to prevent infinite loops
    const resizeObserver = new ResizeObserver(debouncedCalculateHeight);
    if (tableRef.current) {
      resizeObserver.observe(tableRef.current);
    }

    // Return cleanup function
    return () => {
      if (timeoutId) {
        clearTimeout(timeoutId);
      }
      window.removeEventListener('resize', handleResize);
      unsubscribeScroll(); // Unsubscribe from global scroll manager
      resizeObserver.disconnect();
    };
  }
}