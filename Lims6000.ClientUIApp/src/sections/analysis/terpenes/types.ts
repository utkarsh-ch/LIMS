/**
 * Types for Terpenes Analysis Dashboard
 *
 * File Storage Architecture:
 * - Method Files and Tuning Files are stored in Azure File Storage
 * - Files are uploaded/downloaded via /admin/UploadDocument and /admin/DownloadDocument endpoints
 * - Each file is represented as a LabDocumentRs with versioning support
 * - Files are associated with instruments via entityType='Instrument' and entityId=instrumentId
 *
 * Analytical Batch Integration:
 * - When creating an analytical batch, selected Method and Tuning files are stored as
 *   LabAssetBatchObject entries in the AnalyticalBatch.BatchObjects collection
 * - Each BatchObject references the LabDocument via LabAssetId
 * - This allows the batch to track which specific version of each file was used
 */

export interface TerpenesInstrument {
  instrumentId: number;
  name: string;
  instrumentTypeId: number;
  instrumentTypeName: string;
  active: boolean;
  lastCalibrationDate?: string;
  calibrationDueDate?: string;
  calibratedBy?: string;
  correlationCoefficient?: number;
  columnInfo?: ColumnInfo;
}

/**
 * Information about a GC column installed on an instrument
 * Columns are tracked as DurableLabAssets with PeripheralType = "Column"
 */
export interface ColumnInfo {
  /** Manufacturer of the column (e.g., "Restek") */
  manufacturer?: string;
  /** Manufacturer part number (e.g., "PN 16094") */
  partNumber?: string;
  /** Serial number of the column */
  serialNumber?: string;
}

export interface TerpenesInstrumentSelector {
  instrumentId: number;
  name: string;
  lastUsed?: string;
  isDefault?: boolean;
}

export interface CalibrationDetails {
  instrumentCalibrationId: number;
  instrumentId: number;
  calibrationDate: string;
  correlationCoefficient: number;
  performedByUserId: number;
  performedByName: string | null;
  electronicSignatureName: string;
  affirmationText: string;
  recordedDateTime: string;
  recordedByUserId: number;
  recordedByName: string | null;
  documents: CalibrationDocument[];
}

export interface CalibrationDocument {
  instrumentConfigurationFileId: number; // Updated from instrumentCalibrationDocumentId
  instrumentCalibrationId: number;
  fileStorageId: number;
  fileName: string;
  description: string;
  uploadedAt: string;
  uploadedByUserId: number;
  uploadedByName: string;
  active: boolean;
}

export interface AnalyticalBatchInfo {
  batchId: string;
  analysisDate: string;
  analyst: string;
  instrument: string;
  sop: string;
}

export interface LabDocumentRs {
  labDocumentId: number;
  name: string;
  folder: string;
  documentType: string;
  docFormatType: string;
  entityType: string;
  entityId: number;
  entityName: string;
  active: boolean;
  labId: number;
  versions: LabDocumentVersionRs[];
}

export interface LabDocumentVersionRs {
  labDocumentVersionId: number;
  labDocumentId: number;
  version: string;
  effectiveOn: string;
  fileStorageId: number;
  active: boolean;
  fileName: string;
  fileSize: number;
}

export interface DocumentUploadRequest {
  entityType: string;
  entityId: number;
  folder: string;
  documentType: string;
  name: string;
  version: string;
  effectiveOn: string;
  fileContent: string;
  fileName: string;
  labId: number;
}

/**
 * Sample Data Types for Raw Data Table
 *
 * Database Architecture:
 * - InstrumentFile: Represents a data file imported from the instrument (stored in Azure)
 * - InstrumentSample: Individual sample within a file (one row in the table)
 * - InstrumentSampleAnalyte: Individual analyte measurement (one dynamic column value)
 */

export interface InstrumentSampleData {
  instrumentSampleId: number;

  // Fixed columns
  labSampleNr: string;          // Sample ID
  fileName: string;              // From InstrumentFile.ApplicationOutputFilePath
  clientName?: string;           // From manifest chain
  sampleWeightG?: number;        // Weight (G)
  volumeML?: number;             // EV (mL) - converted from liters
  dilution?: number;             // DF

  // Metadata
  acquiredOn: string;            // For sorting by "Analyzed" date (ISO format)
  rawSampleName?: string;        // Original name from instrument

  // Dynamic analyte results - keyed by analyte name
  analyteResults: Record<string, AnalyteResult>;
}

export interface AnalyteResult {
  analyteId: number;
  analyteName: string;
  measuredResult: number | null;  // Numeric value, null for non-detect
  rawMeasuredResult: string;      // Original string from instrument (may be "ND", "<LOQ", etc.)
  isNonDetect: boolean;           // True if should display as "ND"
  retentionTime?: number;
  peakArea?: number;
  peakHeight?: number;
}

export interface InstrumentFileInfo {
  instrumentFileId: number;
  fileName: string;
  applicationName: string;
  applicationVersion: string;
  acquiredOn: string;
  importedOn: string;
  instrumentName: string;
  operatorName?: string;
  analystName?: string;
}

/**
 * Request to fetch sample data for an analytical batch
 */
export interface FetchSampleDataRequest {
  analyticalBatchId?: number;
  instrumentId?: number;
  startDate?: string;
  endDate?: string;
}

export interface RawDataImportRequest {
  instrumentId: number;
  analyticalBatchId?: number;
  fileParserId: number;
  fileContent: string;
  fileName: string;
  notes?: string;
}

export interface RawDataImportResponse {
  analysisStartTimestamp?: string;
  analysisEndTimestamp?: string;
  qcResults?: QCResults;
  processedSampleCount: number;
  processedResultCount: number;
  analyticalBatchId: number;
  fileStorageId: number;
  warnings: string[];
  infoMessages: string[];
}

export interface QCResults {
  sscStatus?: string;
  icvStatus?: string;
  internalStandardsStatus?: string;
  sscResults: QCAnalyteResult[];
  icvResults: QCAnalyteResult[];
  internalStandardResults: QCAnalyteResult[];
}

export interface QCAnalyteResult {
  analyteName: string;
  measuredValue?: number;
  expectedValue?: number;
  recoveryPercent?: number;
  passed: boolean;
  failureReason?: string;
}
