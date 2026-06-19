import React from 'react';
import { ProcedureCheckbox } from './ProcedureCheckbox';

// Data structure from the doc
interface BenchSheetProcedureItemVm {
  order: number;
  text: string;
  indentLevel: number;
  itemNumber: string;
}

interface ProcedureItemProps {
  item: BenchSheetProcedureItemVm;
  section: string;
  allowCompletion: boolean;
  onComplete?: (section: string, itemNumber: string) => void;
  isCompleted: boolean;
}

/**
 * Individual procedure item with proper indentation and completion tracking
 * Following the Preliminary Plan architecture
 */
export const ProcedureItem: React.FC<ProcedureItemProps> = ({
  item,
  section,
  allowCompletion,
  onComplete,
  isCompleted
}) => {
  const indentPixels = item.indentLevel * 20; // 20px per indent level

  const handleComplete = () => {
    if (onComplete) {
      onComplete(section, item.itemNumber);
    }
  };

  return (
    <div 
      className="procedure-item"
      style={{
        display: 'flex',
        alignItems: 'flex-start',
        marginBottom: '8px',
        paddingLeft: `${indentPixels}px`,
        fontSize: '14px',
        lineHeight: '1.5'
      }}
    >
      {allowCompletion && (
        <ProcedureCheckbox
          checked={isCompleted}
          onChange={handleComplete}
          style={{ marginRight: '8px', marginTop: '2px' }}
        />
      )}
      
      <div style={{ flex: 1 }}>
        <span 
          style={{
            fontWeight: '500',
            marginRight: '8px',
            color: '#595959'
          }}
        >
          {item.itemNumber}
        </span>
        
        <span 
          style={{
            color: isCompleted ? '#52c41a' : '#262626',
            textDecoration: isCompleted ? 'line-through' : 'none'
          }}
        >
          {item.text}
        </span>
      </div>
    </div>
  );
};