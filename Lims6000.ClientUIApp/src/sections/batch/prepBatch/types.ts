// TypeScript types for prep batch management
// Based on backend PrepBatchVm, PrepBatchSampleVm, and PrepBatchDashboardVm

export enum PrepBatchState {
  InProcess = 10,
  ReadyForAnalysis = 20,
  SentToAnalysis = 30
}

export interface PrepBatchSampleVm {
  assayRequestId: number;
  batchId?: number;
  batchPosition?: number;
  batchSampleNr?: string;
  clientName: string;
  comments?: string;
  description: string;
  significantFigures?: number;
  decimalFormatType?: string;
  dilution?: number;
  extractionVolumeMl?: number;
  itemCategoryName: string;
  itemTypeName: string;
  labSampleNr: string;
  metrcPackageNr?: string;
  numberOfReplicates?: number;
  panelNeededBy?: string;
  repNumber?: number;
  retest?: boolean;
  rush?: boolean;
  sampleId: number;
  sampleNeededBy?: string;
  sampleTypeName: string;
  sampleWeightG?: number;
  panTareG?: number;
  grossWetWeightG?: number;
}

export interface PrepBatchVm {
  prepBatchId?: number;
  prepBatchSopId: number;
  availableSlots: number;
  hasPendingChanges: boolean;
  isPrepBatchReady: boolean;
  labBatchId: string;
  labBatchIdDisplay: string;
  maxSamplesPerBatch?: number;
  panelGroupName: string;
  prepBatchState: PrepBatchState;
  samples: PrepBatchSampleVm[];
  sopName: string;
  usedSlots: number;
  createdOn?: string;
  startedBy?: string;
}

export interface EquipmentUsed {
  equipmentId: string;
  equipmentName: string;
  equipmentCode: string;
  calibrationDueDate?: string;
  lastCalibrationDate?: string;
}

export interface PrepBatchDashboardVm {
  prepBatchId?: number;
  prepBatchSopId: number;
  labBatchId: string;
  sopName: string;
  panelGroupName: string;
  prepBatchState: PrepBatchState;
  sampleCount: number;
  maxSamplesPerBatch?: number;
  createdOn?: string;
  preparedBy?: string;
  startedBy?: string;
  equipmentUsed?: EquipmentUsed[];
  samples?: PrepBatchSampleVm[];
}

export interface PrepBatchSopVm {
  batchSopId: number;
  defaultDilution?: number;
  defaultExtractionVolumeMl?: number;
  fullName: string;
  name: string;
  maxSamplesPerBatch?: number;
  nominalWeightG?: number;
  sop: string;
  weightToleranceG?: number;
}

export interface AvailableSample {
  assayRequestId: number;
  sampleId: number;
  sampleName: string;
  clientName: string;
  orderNumber: string;
  receivedDate: string;
  dueDate: string;
  isRush: boolean;
  testTypes: string[];
  sampleWeight: number;
  itemCategory: string;
  itemType: string;
  labSampleNr: string;
  metrcPackageNr?: string;
}


// SOP-driven BatchObject types for dynamic forms
export interface BatchObjectVm {
  $type: string;  // Discriminator for polymorphic types
  name: string;
  displayName: string;
  required: boolean;
  readOnly: boolean;
  section?: string;
  column: number;
  row?: number;  // Only for SingleValueBatchObjectVm
}

export interface SingleValueBatchObjectVm extends BatchObjectVm {
  row: number;
  batchObjectId: number;
}

export interface TextBatchObjectVm extends SingleValueBatchObjectVm {
  textValue?: string;
}

export interface DateTimeBatchObjectVm extends SingleValueBatchObjectVm {
  datePartOnly: boolean;
  dateTimeValue?: string;
}

export interface DoubleBatchObjectVm extends SingleValueBatchObjectVm {
  minDoubleValue?: number;
  maxDoubleValue?: number;
  precision?: number;
  doubleValue?: number;
}

export interface SelectionBatchObjectVm extends SingleValueBatchObjectVm {
  selector: SelectorVm;
}

export interface IdSelectionBatchObjectVm extends SelectionBatchObjectVm {
  selectionTypeId: number;
  selectedId?: number;
}

export interface LabAssetBatchObjectVm extends IdSelectionBatchObjectVm {}
export interface UserBatchObjectVm extends IdSelectionBatchObjectVm {
  role?: string;
  permission?: string;
}
export interface UserBatchObjectVm extends IdSelectionBatchObjectVm {}
export interface SopEnumSelectionBatchObjectVm extends IdSelectionBatchObjectVm {}
export interface InstrumentBatchObjectVm extends IdSelectionBatchObjectVm {}

export interface TableColumnBatchObjectVm extends BatchObjectVm {
  tableName: string;
  vmPropertyName: string;
  requiredMessage: string;
  minValueMessage: string;
  maxValueMessage: string;
  regexMessage: string;
  columnWidth: string;
}

export interface SelectorVm {
  items: { id: number; text: string; }[];
}

// Benchsheet procedure types
export interface BenchSheetProcedureVm {
  section: string;
  procedureName: string;
  items: BenchSheetProcedureItemVm[];
}

export interface BenchSheetProcedureItemVm {
  order: number;
  text: string;
  indentLevel: number;
  itemNumber: string;
}

// Benchsheet sample type - matches backend PrepBatchBenchSheetSampleVm exactly
export interface PrepBatchBenchSheetSampleVm {
  prepBatchId: number;
  prepBatchSampleId: number;
  batchPosition: number;
  batchSampleNr: string;
  repNumber: number;
  manifestPackageNr: string;
  manifestPackageNrLastFour: string;
  itemCategory: string;
  description: string;
  sampleType: string;
  significantDigits: number;
  decimalFormatType: string;
  sampleWeightGRequired: boolean;
  sampleWeightG?: number;
  dilutionRequired: boolean;
  dilution?: number;
  extractionVolumeMlRequired: boolean;
  extractionVolumeMl?: number;
  extractionVolumeUnit?: string;
  injectionVolumeRequired: boolean;
  injectionVolumeUl?: number;
  vessel?: number;
  panTareG?: number;
  grossWetWeightG?: number;
  wetWeightG?: number;
  wetWeightFormatted?: number;
  waterActivityAw?: number;
  rpd?: number;
  prepMethod: string;
  extractionSolution: string;
  comments: string;
  row: number;
}

// Main benchsheet ViewModel from backend
export interface PrepBatchBenchSheetVm {
  prepLogSopId: number;
  prepBatchSopId: number;
  prepBatchId: number;
  labId: number;
  reagentPrepLogBatchId?: number;
  nctlId: string;
  expiresOn?: string;
  preparedReagentLabAssetId: number;
  name: string;
  sop: string;
  version: string;
  fullName: string;
  labBatchId: string;
  
  maxSamplesPerBatch?: number;
  defaultDilution?: number;
  defaultExtractionVolumeMl?: number;
  defaultInjectionVolumnUl?: number;
  maxWeightG?: number;
  minWeightG?: number;
  prepBatchState: PrepBatchState;
  prepBatchStateDescription: string;
  
  // Computed weight properties
  nominalWeightG?: number;
  weightToleranceG?: number;
  
  // Grid layout helpers
  batchObjectMaxNumberOfColumns: number;
  batchObjectMaxNumberOfRows: number;
  
  // SOP-driven dynamic content
  singleValuedBatchObjects: SingleValueBatchObjectVm[];
  tableColumnBatchObjects: TableColumnBatchObjectVm[];
  batchObjects: BatchObjectVm[];
  
  // Sample and procedure data
  prepBatchSamples: PrepBatchBenchSheetSampleVm[];
  benchSheetSopProcedures: BenchSheetProcedureVm[];
  analystNotes: string;
}