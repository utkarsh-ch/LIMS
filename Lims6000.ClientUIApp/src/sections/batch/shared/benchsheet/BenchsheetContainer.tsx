import React from 'react';
import { BenchsheetHeader } from './BenchsheetHeader';
import { BenchsheetProcedures } from './BenchsheetProcedures';
import { BatchObjectsPanel } from './BatchObjectsPanel';
import { BenchsheetFooter } from './BenchsheetFooter';

// Base interface with discriminator following the doc
interface BenchsheetVm<TSample> {
  batchId: number;
  labBatchId: string;
  sopName: string;
  version: string;
  batchObjects: any[]; // BatchObjectVm[]
  benchSheetSopProcedures: any[]; // BenchSheetProcedureVm[]
  analystNotes: string;
  samples: TSample[];
}

interface BenchsheetContainerProps<T extends BenchsheetVm<any>> {
  benchsheetVm: T;
  batchType: 'prep' | 'analytical';
  onSave: (vm: T) => Promise<void>;
  samplesGridComponent: React.ComponentType<{samples: any[], onChange: any}>;
  additionalPanels?: React.ReactNode;
}

/**
 * Generic Benchsheet Container following the Preliminary Plan architecture
 * Provides unified layout for both PrepBatch and AnalyticalBatch benchsheets
 */
export const BenchsheetContainer = <T extends BenchsheetVm<any>>({
  benchsheetVm,
  batchType,
  onSave,
  samplesGridComponent: SamplesGrid,
  additionalPanels
}: BenchsheetContainerProps<T>) => {
  
  const handleSampleChange = (samples: any[]) => {
    // TODO: Implement sample change handling
  };

  return (
    <div className="benchsheet-container">
      <BenchsheetHeader vm={benchsheetVm} />
      
      <div className="benchsheet-body">
        <BenchsheetProcedures
          procedures={benchsheetVm.benchSheetSopProcedures}
          allowCompletion={true}
          completedItems={new Set()}
          collapsible={true}
        />
        
        <BatchObjectsPanel 
          batchObjects={benchsheetVm.batchObjects}
          batchId={benchsheetVm.batchId}
        />
        
        <SamplesGrid 
          samples={benchsheetVm.samples}
          onChange={handleSampleChange}
        />
        
        {additionalPanels}
      </div>
      
      <BenchsheetFooter 
        notes={benchsheetVm.analystNotes}
        onSave={() => onSave(benchsheetVm)}
      />
    </div>
  );
};