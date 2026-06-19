import React from 'react';
import { useSortable } from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';

interface DraggableTableRowProps {
  id: string;
  children: React.ReactNode;
  className?: string;
  style?: React.CSSProperties;
  disabled?: boolean;
  [key: string]: any;
}

const DraggableTableRow: React.FC<DraggableTableRowProps> = ({ 
  id, 
  children, 
  className = '', 
  style = {},
  disabled = false,
  ...props 
}) => {
  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ 
    id,
    disabled 
  });

  const draggableStyle = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
    position: 'relative' as const,
    zIndex: isDragging ? 1000 : 1,
    ...style,
  };

  // Add draggable class when dragging
  const combinedClassName = `${className} ${isDragging ? 'dragging' : ''}`.trim();

  return (
    <tr
      ref={setNodeRef}
      style={draggableStyle}
      className={combinedClassName}
      {...attributes}
      {...listeners}
      {...props}
    >
      {children}
    </tr>
  );
};

export default DraggableTableRow;