// TypeScript types for METRC receiving functionality

export interface MetrcManifestListRs {
  id: number;
  manifestNumber: string;
  clientName: string;
  status: string;
  sampleCount: number;
  etaTime: string;
  etaMinutes: string;
  testCategories: string[];
  licenseNumber: string;
  createdDateTime?: string;
  estimatedArrivalDateTime?: string;
  shipperFacilityName: string;
  shipperFacilityLicenseNumber: string;
  recipientFacilityName: string;
  recipientFacilityLicenseNumber: string;
  transferStatus: TransferMetrcStatusEnum;
  confidentCannabisId?: string;
  driverVehicleLicenseNumber?: string;
}

export enum TransferMetrcStatusEnum {
  Pending = 0,
  InTransit = 1,
  Received = 2,
  Rejected = 3
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface MetrcManifestRefreshResult {
  success: boolean;
  recordsCount: number;
  message: string;
}

// API request types
export interface GetManifeststRequest {
  page?: number;
  pageSize?: number;
}

// Test category types
export interface TestCategoryRs {
  id: number;
  name: string;
  description?: string;
  isActive: boolean;
}

// Sample type types
export interface SampleTypeRs {
  id: number;
  name: string;
  description?: string;
  isActive: boolean;
}

// Item category types
export interface ItemCategoryRs {
  id: number;
  name: string;
  description?: string;
  isActive: boolean;
}

// Manifest samples types
export interface ManifestSamplesRs {
  manifestId: number;
  manifestNumber?: string;
  clientName: string;
  clientLicenseNumber: string;
  receivedDate?: string;
  samples: ManifestSampleRs[];
}

export interface ManifestSampleRs {
  sampleId: number;
  sampleNumber: number;
  labSampleNr: string;
  displayName: string;
  metrcPackageNr: string;
  productName: string;
  itemCategory: string;
  itemCategoryId: number;
  strain: string;
  notes?: string;
  validationError?: string;
  hasError: boolean;
  isSelected: boolean;
  confidentCannabisId?: string;
  sourcePackage?: string;
  testCategory?: string;
  testCategoryId?: number;
  sampleTypeId?: number;
  sampleType?: string;
  retest: boolean;
  rush: boolean;
  dpmEarlyStart?: boolean;
  shippedQuantity?: number;
  shippedUnit?: string;
  sourcePackageQuantity?: number;
  sourcePackageUnit?: string;
  grossWeight?: number;
  grossWeightUnit?: string;
  potencyTargetUnit?: string;
  potencyCategory?: string;
  potencyTargetType?: string;
  inhaled: boolean;
  solvent: boolean;
  limitedAnalytes: boolean;
  assays: AssayDeadlineInfo[];
}

export interface AssayDeadlineInfo {
  assayId: number;
  assayName: string;
  slug: string;
  isSelected: boolean;
  rush?: boolean;
  goalDue?: string;
  finalReportingDue?: string;
  prepBatchSopId?: number;
  analyticalBatchSopId?: number;
  potencyAnalytes?: PotencyAnalyteInfo[];
}

export interface PotencyAnalyteInfo {
  analyteId: number;
  analyteName: string;
  analyteCas?: string;
  low?: number;
  high?: number;
  target?: number;
  potencyOffTarget: boolean;
}

// Save Manifest Request/Response types
export interface SaveManifestRq {
  manifestId?: number;
  transferMetrcId: number;
  confidentCannabisId?: string;
  manifestNumber: string;
  driverVehicleLicenseNumber?: string;
  samples: SaveManifestSampleRq[];
}

export interface SaveManifestSampleRq {
  sampleId?: number;
  metrcPackageNr: string;
  productName?: string;
  itemCategoryId: number;
  testCategoryId?: number;
  strain?: string;
  notes?: string;
  confidentCannabisId?: string;
  sourcePackage?: string;
  sampleTypeId?: number;
  retest: boolean;
  dpmEarlyStart?: boolean;
  shippedQuantity?: number;
  shippedUnit?: string;
  sourcePackageQuantity?: number;
  sourcePackageUnit?: string;
  grossWeight?: number;
  grossWeightUnit?: string;
  potencyTargetUnit?: string;
  potencyCategoryId?: number;
  inhaled: boolean;
  solvent: boolean;
  limitedAnalytes: boolean;
  assays: SaveAssayRq[];
}

export interface SaveAssayRq {
  assayId: number;
  testCategoryId?: number;
  prepBatchSopId?: number;
  analyticalBatchSopId?: number;
  goalDue?: string;
  finalReportingDue?: string;
  isSelected: boolean;
  rush: boolean;
  potencyAnalytes: SavePotencyAnalyteRq[];
}

export interface SavePotencyAnalyteRq {
  analyteId: number;
  analyteCas?: string;
  low?: number;
  high?: number;
  target?: number;
  potencyOffTarget: boolean;
}

export interface SaveManifestRs {
  success: boolean;
  message: string;
  manifestId?: number;
  samplesCreated?: number;
  validationErrors?: string[];
  warnings?: string[];
}

export interface AssayAnalyteRs {
  analyteId: number;
  analyteName: string;
  analyteCas?: string;
}

export interface ManifestNumberValidationRs {
  isValid: boolean;
  errorMessage?: string;
}

export interface ValidateManifestNumberRequest {
  manifestId?: number;
  metrcManifestId: string;
}

export interface ValidatePackageNumberRequest {
  sampleId?: number;
  metrcPackageNr: string;
}

export interface PackageNumberValidationRs {
  isValid: boolean;
  errorMessage?: string;
}