// Event-driven system for managing menu field updates
// Provides decoupled communication between EditableCell and NavMenuItemManagement

export interface FieldChangeEvent {
  recordId: number;
  field: string;
  newValue: any;
  oldValue: any;
  timestamp: number;
  source: string; // For debugging - which component emitted the event
}

export type EventListener = (data: FieldChangeEvent) => void;

/**
 * Singleton event manager for menu field updates
 * Provides type-safe event emission and subscription
 */
export class MenuUpdateEventManager {
  private static instance: MenuUpdateEventManager;
  private listeners: Map<string, EventListener[]> = new Map();

  private constructor() {}

  static getInstance(): MenuUpdateEventManager {
    if (!MenuUpdateEventManager.instance) {
      MenuUpdateEventManager.instance = new MenuUpdateEventManager();
    }
    return MenuUpdateEventManager.instance;
  }

  /**
   * Subscribe to field change events
   * @param eventType - Event type to listen for (e.g., 'field:changed')
   * @param callback - Function to call when event is emitted
   * @returns Unsubscribe function
   */
  subscribe(eventType: string, callback: EventListener): () => void {
    if (!this.listeners.has(eventType)) {
      this.listeners.set(eventType, []);
    }

    const eventListeners = this.listeners.get(eventType)!;
    eventListeners.push(callback);


    // Return unsubscribe function
    return () => {
      const listeners = this.listeners.get(eventType);
      if (listeners) {
        const index = listeners.indexOf(callback);
        if (index > -1) {
          listeners.splice(index, 1);

          // Clean up empty event types
          if (listeners.length === 0) {
            this.listeners.delete(eventType);
          }
        }
      }
    };
  }

  /**
   * Emit a field change event to all subscribers
   * @param eventType - Event type to emit (e.g., 'field:changed')
   * @param data - Event data to send to listeners
   */
  emit(eventType: string, data: FieldChangeEvent): void {
    const listeners = this.listeners.get(eventType);

    if (!listeners || listeners.length === 0) {
      return;
    }


    // Emit to all listeners
    listeners.forEach((listener, index) => {
      try {
        listener(data);
      } catch (error) {
      }
    });
  }

  /**
   * Get current listener count for debugging
   */
  getListenerCount(eventType: string): number {
    return this.listeners.get(eventType)?.length || 0;
  }

  /**
   * Get all active event types for debugging
   */
  getActiveEventTypes(): string[] {
    return Array.from(this.listeners.keys());
  }

  /**
   * Clear all listeners (useful for testing)
   */
  clear(): void {
    this.listeners.clear();
  }
}

// Export commonly used event types as constants
export const EVENT_TYPES = {
  FIELD_CHANGED: 'field:changed',
  MENU_UPDATED: 'menu:updated',
  RECORD_SAVED: 'record:saved'
} as const;