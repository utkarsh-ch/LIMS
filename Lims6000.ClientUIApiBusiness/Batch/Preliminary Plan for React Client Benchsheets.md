# Preliminary Plan for React Client Benchsheets

## Overview
This document outlines the plan for migrating PrepBatch and AnalyticalBatch benchsheet functionality from Blazor to React, emphasizing shared components and dynamic rendering capabilities.

## 1. Shared Component Library Structure

```typescript
src/sections/batch/shared/
├── benchsheet/
│   ├── BenchsheetContainer (generic container)
│   ├── BenchsheetHeader
│   ├── BenchsheetProcedures
│   ├── BatchObjectsPanel/
│   │   ├── BatchObjectGrid
│   │   ├── BatchObjectRenderer
│   │   └── BatchObjectComponents/
│   │       ├── TextBatchObject
│   │       ├── DateTimeBatchObject
│   │       ├── DoubleBatchObject
│   │       ├── LabAssetBatchObject
│   │       ├── UserBatchObject
│   │       ├── SopEnumBatchObject
│   │       └── TableColumnBatchObject
│   ├── procedures/
│   │   ├── BenchsheetProcedures.tsx
│   │   ├── ProcedureSection.tsx
│   │   ├── ProcedureItem.tsx
│   │   └── ProcedureCheckbox.tsx
│   ├── BenchsheetFooter
│   └── hooks/
│       ├── useBenchsheet.ts
│       ├── useBatchObjects.ts
│       └── useSelectors.ts
├── prepBatch/
│   ├── PrepBatchBenchsheetPage
│   ├── PrepBatchSamplesGrid
│   └── usePrepBatchBenchsheet.ts
└── analyticalBatch/
    ├── AnalyticalBatchBenchsheetPage
    ├── AnalyticalBatchSamplesGrid
    └── useAnalyticalBatchBenchsheet.ts
```

## 2. API Layer Design

### New Endpoints Required

```typescript
// PrepBatch endpoints
GET  /api/prepbatch/{id}/benchsheet              // Full benchsheet VM
PUT  /api/prepbatch/{id}/benchsheet              // Save benchsheet

// AnalyticalBatch endpoints  
GET  /api/analyticalbatch/{id}/benchsheet        // Full benchsheet VM
PUT  /api/analyticalbatch/{id}/benchsheet        // Save benchsheet

// Shared selector endpoints
GET  /api/selectors/users/{roleId}
GET  /api/selectors/labassets/{typeId}
GET  /api/selectors/sopenums/{sopId}/{fieldName}
```

## 3. Generic Benchsheet Interfaces

```typescript
// Shared base interface
interface BenchsheetVm<TSample> {
  batchId: number;
  labBatchId: string;
  sopName: string;
  version: string;
  batchObjects: BatchObjectVm[];
  benchSheetSopProcedures: BenchSheetProcedureVm[];
  analystNotes: string;
  samples: TSample[];
}

// Specific implementations
interface PrepBatchBenchSheetVm extends BenchsheetVm<PrepBatchBenchSheetSampleVm> {
  prepBatchSopId: number;
  defaultExtractionVolumeMl?: number;
  defaultDilution?: number;
  maxWeightG?: number;
  minWeightG?: number;
  prepBatchState: PrepBatchState;
}

interface AnalyticalBatchBenchSheetVm extends BenchsheetVm<AnalyticalBatchSampleVm> {
  analyticalBatchSopId: number;
  instrumentId?: number;
  analyticalBatchState: AnalyticalBatchState;
}
```

## 4. Dynamic BatchObject Rendering Strategy

### Type Discriminator Approach

```typescript
// Base interface with discriminator
interface BatchObjectVm {
  $type: string;  // discriminator for polymorphic types
  name: string;
  displayName: string;
  required: boolean;
  readOnly: boolean;
  section?: string;
  column: number;
  row?: number;  // only for SingleValueBatchObjectVm
}

// Factory pattern for component selection
const BatchObjectRenderer: React.FC<{batchObject: BatchObjectVm}> = ({batchObject}) => {
  const components: Record<string, React.ComponentType<any>> = {
    'text': TextBatchObject,
    'dateTime': DateTimeBatchObject,
    'double': DoubleBatchObject,
    'labAsset': LabAssetBatchObject,
    'user': UserBatchObject,
    'sopEnum': SopEnumBatchObject,
    'tableColumn': TableColumnBatchObject
  };
  
  const Component = components[batchObject.$type];
  return Component ? <Component {...batchObject} /> : null;
};
```

### Grid Layout System for BatchObjects

```typescript
const BatchObjectGrid = ({ batchObjects }) => {
  const singleValueObjects = batchObjects.filter(bo => bo.row !== undefined);
  const maxRow = Math.max(...singleValueObjects.map(bo => bo.row));
  const maxCol = Math.max(...singleValueObjects.map(bo => bo.column));
  
  return (
    <div style={{
      display: 'grid',
      gridTemplateColumns: `repeat(${maxCol}, 1fr)`,
      gridTemplateRows: `repeat(${maxRow}, auto)`,
      gap: '1rem'
    }}>
      {singleValueObjects.map(bo => (
        <div 
          key={`${bo.row}-${bo.column}`}
          style={{
            gridRow: bo.row,
            gridColumn: bo.column
          }}
        >
          <BatchObjectRenderer batchObject={bo} />
        </div>
      ))}
    </div>
  );
};
```

## 5. Procedure Section Implementation

### Data Structures

```typescript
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
```

### Main Procedures Component

```tsx
interface BenchsheetProceduresProps {
  procedures: BenchSheetProcedureVm[];
  allowCompletion?: boolean;
  onItemComplete?: (section: string, itemNumber: string) => void;
  completedItems?: Set<string>;
  collapsible?: boolean;
}

const BenchsheetProcedures: React.FC<BenchsheetProceduresProps> = ({
  procedures,
  allowCompletion = true,
  onItemComplete,
  completedItems = new Set(),
  collapsible = true
}) => {
  const [expandedSections, setExpandedSections] = useState<Set<string>>(
    new Set(procedures.map(p => p.section))
  );

  return (
    <div className="benchsheet-procedures">
      <h3>Standard Operating Procedures</h3>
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
    </div>
  );
};
```

### Procedure Completion Tracking

```tsx
const useProcedureCompletion = (batchId: number, batchType: 'prep' | 'analytical') => {
  const [completedItems, setCompletedItems] = useState<Set<string>>(new Set());
  
  // Load saved completion state
  useEffect(() => {
    const saved = localStorage.getItem(`procedures-${batchType}-${batchId}`);
    if (saved) {
      setCompletedItems(new Set(JSON.parse(saved)));
    }
  }, [batchId, batchType]);
  
  const toggleItem = (section: string, itemNumber: string) => {
    const key = `${section}-${itemNumber}`;
    setCompletedItems(prev => {
      const next = new Set(prev);
      if (next.has(key)) {
        next.delete(key);
      } else {
        next.add(key);
      }
      
      // Persist to localStorage
      localStorage.setItem(
        `procedures-${batchType}-${batchId}`,
        JSON.stringify(Array.from(next))
      );
      
      return next;
    });
  };
  
  return { completedItems, toggleItem };
};
```

## 6. State Management Architecture

### React Query for Server State + Local State for Edits

```typescript
interface BenchsheetState {
  // Server data (via React Query)
  benchsheetVm: PrepBatchBenchSheetVm | AnalyticalBatchBenchSheetVm;
  selectors: Map<string, SelectorVm>;
  
  // Local edit state
  dirtyFields: Set<string>;
  batchObjectValues: Map<string, any>;
  sampleEdits: Map<number, Partial<any>>;
  validationErrors: Map<string, string>;
}

// Custom hook for benchsheet management
const useBenchsheet = <T extends BenchsheetVm<any>>(
  batchId: number,
  service: BenchsheetService<T>
) => {
  const queryClient = useQueryClient();
  
  const { data: benchsheet } = useQuery(
    ['benchsheet', service.endpoint, batchId],
    () => service.fetchBenchsheet(batchId)
  );
  
  const [localEdits, setLocalEdits] = useState<LocalEdits>({
    batchObjectValues: new Map(),
    sampleEdits: new Map(),
    notes: ''
  });
  
  const updateBatchObject = (id: string, value: any) => {
    setLocalEdits(prev => ({
      ...prev,
      batchObjectValues: new Map(prev.batchObjectValues).set(id, value)
    }));
  };
  
  const saveMutation = useMutation(
    (vm: T) => service.saveBenchsheet(batchId, vm),
    {
      onSuccess: () => {
        queryClient.invalidateQueries(['benchsheet', service.endpoint, batchId]);
        setLocalEdits({ batchObjectValues: new Map(), sampleEdits: new Map(), notes: '' });
      }
    }
  );
  
  return { 
    benchsheet, 
    localEdits,
    updateBatchObject, 
    save: saveMutation.mutate,
    isLoading: saveMutation.isLoading 
  };
};
```

## 7. Sample Grid Implementation

### Using AG-Grid for Complex Editing

```typescript
const PrepBatchSamplesGrid = ({ samples, onUpdate, tableColumnBatchObjects }) => {
  const columnDefs = useMemo(() => [
    { field: 'batchPosition', headerName: 'Pos', editable: false, width: 70 },
    { field: 'sampleName', headerName: 'Sample', editable: false },
    { field: 'sampleType', headerName: 'Type', editable: false },
    { field: 'weightG', headerName: 'Weight (g)', editable: true, type: 'numericColumn' },
    { field: 'moistureContent', headerName: 'Moisture %', editable: true },
    { field: 'dilution', headerName: 'Dilution', editable: true },
    { field: 'extractionVolumeMl', headerName: 'Volume (mL)', editable: true },
    // Dynamic columns from TableColumnBatchObjects
    ...tableColumnBatchObjects.map(tcbo => ({
      field: `tableColumn_${tcbo.name}`,
      headerName: tcbo.displayName,
      editable: !tcbo.readOnly
    }))
  ], [tableColumnBatchObjects]);
  
  return (
    <AgGridReact 
      rowData={samples}
      columnDefs={columnDefs}
      onCellValueChanged={onUpdate}
      singleClickEdit={true}
      stopEditingWhenCellsLoseFocus={true}
    />
  );
};
```

## 8. Generic Benchsheet Container

```tsx
interface BenchsheetContainerProps<T extends BenchsheetVm<any>> {
  benchsheetVm: T;
  batchType: 'prep' | 'analytical';
  onSave: (vm: T) => Promise<void>;
  samplesGridComponent: React.ComponentType<{samples: any[], onChange: any}>;
  additionalPanels?: React.ReactNode;
}

const BenchsheetContainer = <T extends BenchsheetVm<any>>({
  benchsheetVm,
  batchType,
  onSave,
  samplesGridComponent: SamplesGrid,
  additionalPanels
}: BenchsheetContainerProps<T>) => {
  const { completedItems, toggleItem } = useProcedureCompletion(
    benchsheetVm.batchId,
    batchType
  );
  
  return (
    <div className="benchsheet-container">
      <BenchsheetHeader vm={benchsheetVm} />
      
      <div className="benchsheet-body">
        <BenchsheetProcedures
          procedures={benchsheetVm.benchSheetSopProcedures}
          allowCompletion={true}
          onItemComplete={toggleItem}
          completedItems={completedItems}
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
```

## 9. Validation Strategy

### Mirror Server-Side FluentValidation Rules

```typescript
// Validation rule types
type ValidationRule = (value: any, batchObject: BatchObjectVm) => string | null;

// Validation rules by type
const validators: Record<string, ValidationRule> = {
  'text': (value, batchObject) => {
    if (batchObject.required && !value) 
      return `${batchObject.displayName} is required`;
    if (value?.length < 10) 
      return `${batchObject.displayName} must be at least 10 characters`;
    return null;
  },
  
  'labAsset': (value, batchObject) => {
    if (batchObject.required && !value) 
      return `${batchObject.displayName} is required`;
    return null;
  },
  
  'dateTime': (value, batchObject) => {
    if (batchObject.required && !value)
      return `${batchObject.displayName} is required`;
    if (value && new Date(value) > new Date())
      return `${batchObject.displayName} cannot be in the future`;
    return null;
  },
  
  'double': (value, batchObject: DoubleBatchObjectVm) => {
    if (batchObject.required && value === null)
      return `${batchObject.displayName} is required`;
    if (value < batchObject.minDoubleValue)
      return `${batchObject.displayName} must be at least ${batchObject.minDoubleValue}`;
    if (value > batchObject.maxDoubleValue)
      return `${batchObject.displayName} must be at most ${batchObject.maxDoubleValue}`;
    return null;
  }
};

// Validation hook
const useValidation = (batchObjects: BatchObjectVm[], values: Map<string, any>) => {
  const [errors, setErrors] = useState<Map<string, string>>(new Map());
  
  const validate = useCallback(() => {
    const newErrors = new Map<string, string>();
    
    batchObjects.forEach(bo => {
      const value = values.get(bo.name);
      const validator = validators[bo.$type];
      if (validator) {
        const error = validator(value, bo);
        if (error) {
          newErrors.set(bo.name, error);
        }
      }
    });
    
    setErrors(newErrors);
    return newErrors.size === 0;
  }, [batchObjects, values]);
  
  return { errors, validate };
};
```

## 10. Selector Data Management

```typescript
// Base selector service
abstract class SelectorService {
  private cache = new Map<string, { data: SelectorVm; timestamp: number }>();
  private cacheTimeout = 5 * 60 * 1000; // 5 minutes
  
  async fetchSelector(type: string, params: any): Promise<SelectorVm> {
    const cacheKey = `${type}-${JSON.stringify(params)}`;
    const cached = this.cache.get(cacheKey);
    
    if (cached && Date.now() - cached.timestamp < this.cacheTimeout) {
      return cached.data;
    }
    
    const data = await api.get(`/api/selectors/${type}`, { params });
    this.cache.set(cacheKey, { data, timestamp: Date.now() });
    return data;
  }
}

// React hook for selectors
const useSelector = (type: string, params: any) => {
  return useQuery(
    ['selector', type, params],
    () => selectorService.fetchSelector(type, params),
    { 
      staleTime: 5 * 60 * 1000,
      cacheTime: 10 * 60 * 1000 
    }
  );
};
```

## 11. Implementation Phases

### Phase 1: Core Infrastructure (Week 1-2)
- [ ] Set up folder structure
- [ ] Create base interfaces and types
- [ ] Implement API endpoints in PrepBatchController
- [ ] Create generic BenchsheetContainer component
- [ ] Implement basic BatchObject types (text, number, date)

### Phase 2: Complex Features (Week 3-4)
- [ ] Implement all BatchObject types
- [ ] Create Procedure section with completion tracking
- [ ] Implement sample grid with AG-Grid
- [ ] Add validation framework
- [ ] Implement selector data loading

### Phase 3: PrepBatch Specific (Week 5)
- [ ] Create PrepBatchBenchsheetPage
- [ ] Implement PrepBatch-specific sample grid
- [ ] Add weight tolerance calculations
- [ ] Test with real PrepBatch data

### Phase 4: AnalyticalBatch Specific (Week 6)
- [ ] Create AnalyticalBatchBenchsheetPage
- [ ] Implement AnalyticalBatch-specific features
- [ ] Add instrument selection
- [ ] Test with real AnalyticalBatch data

### Phase 5: Polish & Optimization (Week 7-8)
- [ ] Performance optimizations (memoization, virtual scrolling)
- [ ] Error handling and recovery
- [ ] Autosave functionality
- [ ] Print view optimization
- [ ] Keyboard navigation
- [ ] Comprehensive testing

## 12. Key Technical Considerations

### Performance Optimizations
- Use React.memo for BatchObject components to prevent unnecessary re-renders
- Implement virtual scrolling for large sample grids (>100 rows)
- Debounce save operations (500ms delay)
- Batch API calls where possible
- Use React Query for intelligent caching

### User Experience
- Autosave drafts to localStorage every 30 seconds
- Visual indicators for dirty/unsaved fields
- Keyboard navigation between form fields (Tab/Shift+Tab)
- Copy/paste support in sample grid
- Undo/redo functionality for recent changes
- Progress indicators during save operations

### Error Handling
- Optimistic updates with rollback on failure
- Field-level validation with immediate feedback
- Global error boundary for component failures
- Retry logic for failed API calls
- Offline mode with sync when connection restored

### Accessibility
- ARIA labels for all interactive elements
- Keyboard-only navigation support
- Screen reader compatible
- High contrast mode support
- Focus management for modal dialogs

## 13. Testing Strategy

### Unit Tests
- Individual BatchObject components
- Validation rules
- State management hooks
- Utility functions

### Integration Tests
- Full benchsheet workflow
- API integration
- Save/load cycle
- Validation flow

### E2E Tests
- Complete user journey from creation to completion
- Cross-browser testing
- Performance benchmarks
- Print output verification

## 14. Migration Strategy

### Parallel Operation
1. Deploy React version alongside Blazor
2. Add feature flag to toggle between versions
3. Gradual rollout to users
4. Monitor for issues
5. Deprecate Blazor version after successful migration

### Data Migration
- No data migration needed (using same backend)
- Ensure backward compatibility of saved data
- Test with existing production data

## 15. Success Metrics

- Page load time < 2 seconds
- Save operation < 1 second
- Zero data loss incidents
- 95% validation accuracy match with Blazor version
- User satisfaction score > 4.5/5
- Support ticket reduction by 30%

## Appendix: JSON Configuration for Polymorphic Types

Add to `BatchObjectVm.cs`:

```csharp
using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(TextBatchObjectVm), "text")]
[JsonDerivedType(typeof(DateTimeBatchObjectVm), "dateTime")]
[JsonDerivedType(typeof(DoubleBatchObjectVm), "double")]
[JsonDerivedType(typeof(LabAssetBatchObjectVm), "labAsset")]
[JsonDerivedType(typeof(UserBatchObjectVm), "user")]
[JsonDerivedType(typeof(SopEnumSelectionBatchObjectVm), "sopEnum")]
[JsonDerivedType(typeof(TableColumnBatchObjectVm), "tableColumn")]
public abstract class BatchObjectVm
{
    // existing properties
}
```

This ensures proper serialization/deserialization of the polymorphic BatchObject hierarchy between server and client.