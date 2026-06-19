import React from 'react';
import { useSortable } from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';

interface SortableTableRowProps {
  id: string;
  children: React.ReactNode;
  className?: string;
  style?: React.CSSProperties;
  [key: string]: any;
}

const SortableTableRow: React.FC<SortableTableRowProps> = ({ 
  id, 
  children, 
  className = '', 
  style = {},
  ...props 
}) => {
  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id });

  const sortableStyle = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.8 : 1, // Less transparent when dragging
    position: 'relative' as const,
    zIndex: isDragging ? 1000 : 1,
    cursor: isDragging ? 'grabbing' : 'grab',
    ...style,
  };

  // Add draggable class when dragging
  const combinedClassName = `${className} ${isDragging ? 'dragging' : ''}`.trim();

  return (
    <tr
      ref={setNodeRef}
      style={sortableStyle}
      className={combinedClassName}
      {...attributes}
      {...listeners}
      {...props}
    >
      {children}
    </tr>
  );
};

export default SortableTableRow;