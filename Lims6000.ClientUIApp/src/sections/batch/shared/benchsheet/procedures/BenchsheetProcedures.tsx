import React, { useState } from 'react';
import { Card } from 'antd';
import { ProcedureSection } from './ProcedureSection';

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

interface BenchsheetProceduresProps {
  procedures: BenchSheetProcedureVm[];
  allowCompletion?: boolean;
  onItemComplete?: (section: string, itemNumber: string) => void;
  completedItems?: Set<string>;
  collapsible?: boolean;
}

/**
 * Main Procedures Component following the Preliminary Plan architecture
 * Handles SOP procedure display with completion tracking
 */
export const BenchsheetProcedures: React.FC<BenchsheetProceduresProps> = ({
  procedures,
  allowCompletion = true,
  onItemComplete,
  completedItems = new Set(),
  collapsible = true
}) => {
  const [expandedSections, setExpandedSections] = useState<Set<string>>(
    new Set(procedures.map(p => p.section))
  );

  const toggleSection = (section: string) => {
    setExpandedSections(prev => {
      const next = new Set(prev);
      if (next.has(section)) {
        next.delete(section);
      } else {
        next.add(section);
      }
      return next;
    });
  };

  if (!procedures || procedures.length === 0) {
    return (
      <Card title="Standard Operating Procedures" style={{ marginBottom: '16px' }}>
        <div style={{ 
          padding: '16px',
          textAlign: 'center',
          color: '#999',
          fontSize: '14px'
        }}>
          No procedures defined for this SOP
        </div>
      </Card>
    );
  }

  return (
    <Card 
      title="Standard Operating Procedures" 
      className="benchsheet-procedures"
      style={{ marginBottom: '16px' }}
    >
      {procedures.map((procedure) => (
        <ProcedureSection
          key={procedure.section}
          procedure={procedure}
          isExpanded={expandedSections.has(procedure.section)}
          onToggle={() => toggleSection(procedure.section)}
          allowCompletion={allowCompletion}
          onItemComplete={onItemComplete}
          completedItems={completedItems}
          collapsible={collapsible}
        />
      ))}
    </Card>
  );
};