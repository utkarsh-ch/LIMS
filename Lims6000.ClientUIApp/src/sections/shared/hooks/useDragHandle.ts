import { useEffect, useRef } from 'react';

export const useDragHandle = (itemId: string, disabled: boolean = false) => {
  const handleRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (disabled || !handleRef.current) return;

    const handleElement = handleRef.current;
    const rowElement = handleElement.closest('tr') as any;
    
    if (!rowElement || !rowElement._dragListeners) return;

    const listeners = rowElement._dragListeners;
    
    console.log('Drag listeners found:', listeners);
    
    // Apply drag listeners only to the handle element
    const cleanupFunctions: Array<() => void> = [];

    Object.entries(listeners).forEach(([eventName, handler]) => {
      console.log('Processing listener:', eventName, typeof handler);
      if (typeof handler === 'function') {
        // DndKit uses specific event names, not "on" prefixed ones
        if (eventName === 'onPointerDown' || eventName === 'onKeyDown') {
          const eventType = eventName.slice(2).toLowerCase(); // Remove 'on' prefix and lowercase
          handleElement.addEventListener(eventType, handler as EventListener);
          cleanupFunctions.push(() => {
            handleElement.removeEventListener(eventType, handler as EventListener);
          });
        }
      }
    });

    // Cleanup function
    return () => {
      cleanupFunctions.forEach(cleanup => cleanup());
    };
  }, [itemId, disabled]);

  return handleRef;
};