import React, { useEffect, useRef } from 'react';
import { HolderOutlined } from '@ant-design/icons';

interface DragHandleIconProps {
  itemId: string;
  disabled?: boolean;
}

const DragHandleIcon: React.FC<DragHandleIconProps> = ({ itemId, disabled = false }) => {
  const handleRef = useRef<HTMLDivElement>(null);

  console.log(`DragHandleIcon rendering for itemId: ${itemId}, disabled: ${disabled}`);

  useEffect(() => {
    console.log(`DragHandleIcon useEffect running for itemId: ${itemId}`);
    
    if (disabled) {
      console.log(`DragHandleIcon disabled for itemId: ${itemId}`);
      return;
    }
    
    if (!handleRef.current) {
      console.log(`No handleRef.current for itemId: ${itemId}`);
      return;
    }

    const handleElement = handleRef.current;
    const rowElement = handleElement.closest('tr[data-sortable-id]') as any;
    
    console.log(`DragHandleIcon found elements:`, {
      itemId,
      handleElement,
      rowElement,
      hasDataSortableId: rowElement?.getAttribute('data-sortable-id')
    });
    
    if (!rowElement) {
      console.warn('No row element found for drag handle');
      return;
    }

    // Use the setActivatorNodeRef from the parent row to make this handle the drag activator
    if (rowElement._setActivatorNodeRef) {
      rowElement._setActivatorNodeRef(handleElement);
    }

    // Apply drag listeners to the handle
    if (rowElement._dragListeners) {
      Object.entries(rowElement._dragListeners).forEach(([key, handler]) => {
        if (typeof handler === 'function') {
          (handleElement as any)[key] = handler;
        }
      });
    }

    // Apply attributes to the handle
    if (rowElement._dragAttributes) {
      Object.entries(rowElement._dragAttributes).forEach(([key, value]) => {
        handleElement.setAttribute(key, value as string);
      });
    }

  }, [itemId, disabled]);

  return (
    <div
      ref={handleRef}
      className="drag-handle"
      title="Drag to reorder"
      style={{ 
        cursor: disabled ? 'not-allowed' : 'grab',
        opacity: disabled ? 0.5 : 1
      }}
      onMouseDown={(e) => {
        if (!disabled) {
          e.stopPropagation();
        }
      }}
    >
      <HolderOutlined />
    </div>
  );
};

export default DragHandleIcon;