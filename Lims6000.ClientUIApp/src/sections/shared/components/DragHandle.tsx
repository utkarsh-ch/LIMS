import React, { useEffect, useState } from 'react';
import { HolderOutlined } from '@ant-design/icons';

interface DragHandleProps {
  id: string;
  disabled?: boolean;
}

const DragHandle: React.FC<DragHandleProps> = ({ id, disabled = false }) => {
  const [dragListeners, setDragListeners] = useState<any>(null);

  useEffect(() => {
    // Find the parent row and extract drag listeners
    const findRowWithListeners = () => {
      const currentElement = document.querySelector(`[data-row-key="${id}"]`);
      if (currentElement) {
        const listenersData = currentElement.getAttribute('data-drag-listeners');
        if (listenersData) {
          try {
            setDragListeners(JSON.parse(listenersData));
          } catch (e) {
            console.warn('Failed to parse drag listeners:', e);
          }
        }
      }
    };

    // Initial attempt
    findRowWithListeners();

    // Retry after a short delay in case the row isn't ready yet
    const timeout = setTimeout(findRowWithListeners, 100);

    return () => clearTimeout(timeout);
  }, [id]);

  return (
    <div
      className="drag-handle"
      title="Drag to reorder"
      style={{ 
        cursor: disabled ? 'not-allowed' : 'grab',
        opacity: disabled ? 0.5 : 1
      }}
      {...(disabled ? {} : dragListeners)}
      onMouseDown={(e) => {
        if (!disabled) {
          // Prevent drag from interfering with row selection
          e.stopPropagation();
        }
      }}
    >
      <HolderOutlined />
    </div>
  );
};

export default DragHandle;