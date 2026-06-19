import React from 'react';
import { Collapse } from 'antd';
import { ProcedureItem } from './ProcedureItem';

const { Panel } = Collapse;

// Data structures from the doc
interface BenchSheetProcedureVm {
  section: string;
  procedureName: string;
  items: BenchSheetProcedureItemVm[];
}

interface BenchSheetProcedureItemVm {
  order: number;
  text: string;
  indentLevel: number;
  itemNumber: string;
}

interface ProcedureSectionProps {
  procedure: BenchSheetProcedureVm;
  isExpanded: boolean;
  onToggle: () => void;
  allowCompletion: boolean;
  onItemComplete?: (section: string, itemNumber: string) => void;
  completedItems: Set<string>;
  collapsible: boolean;
}

/**
 * Individual procedure section component with collapsible items
 * Following the Preliminary Plan architecture
 */
export const ProcedureSection: React.FC<ProcedureSectionProps> = ({
  procedure,
  isExpanded,
  onToggle,
  allowCompletion,
  onItemComplete,
  completedItems,
  collapsible
}) => {
  const sortedItems = [...procedure.items].sort((a, b) => a.order - b.order);

  if (!collapsible) {
    return (
      <div className="procedure-section" style={{ marginBottom: '16px' }}>
        <h4 style={{ 
          margin: '16px 0 12px 0',
          fontSize: '16px',
          fontWeight: '600',
          color: '#262626'
        }}>
          {procedure.procedureName}
        </h4>
        
        <div className="procedure-items">
          {sortedItems.map((item) => (
            <ProcedureItem
              key={`${procedure.section}-${item.itemNumber}`}
              item={item}
              section={procedure.section}
              allowCompletion={allowCompletion}
              onComplete={onItemComplete}
              isCompleted={completedItems.has(`${procedure.section}-${item.itemNumber}`)}
            />
          ))}
        </div>
      </div>
    );
  }

  return (
    <Collapse 
      activeKey={isExpanded ? [procedure.section] : []}
      onChange={onToggle}
      style={{ marginBottom: '8px' }}
    >
      <Panel 
        key={procedure.section}
        header={procedure.procedureName}
        style={{
          fontSize: '14px',
          fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif'
        }}
      >
        <div className="procedure-items">
          {sortedItems.map((item) => (
            <ProcedureItem
              key={`${procedure.section}-${item.itemNumber}`}
              item={item}
              section={procedure.section}
              allowCompletion={allowCompletion}
              onComplete={onItemComplete}
              isCompleted={completedItems.has(`${procedure.section}-${item.itemNumber}`)}
            />
          ))}
        </div>
      </Panel>
    </Collapse>
  );
};