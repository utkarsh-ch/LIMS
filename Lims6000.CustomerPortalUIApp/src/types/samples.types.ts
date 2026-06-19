export interface NCSample {
  // Core fields
  id: number;
  sampleNumber: string;
  coa: string;
  name: string;
  strain: string;
  clientName: string;
  order: string;
  orderStatus: string;
  status: string;
  tests: string[];
  lastUpdated: string | null;
  
  // Compliance fields
  compliance: string;
  metrcSample: string;
  metrcStatus: string;
  secondaryClientName?: string;
  manifestId: string;
  category: string;
  type: string;
  production?: string;
  
  // Batch/Production fields (TBD - not in backend yet)
  externalBatchId?: string;
  batchSize?: string;
  lotId?: string;
  lotSize?: string;
  productionRunId?: string;
  productionRunSize?: string;
  weightOnHand?: string;
  
  // Date and tracking fields
  dateCreated: string | null;
  dateReceived: string | null;
  dateCompleted: string | null;
  thcTotal?: string; // TBD - needs calculation from analytes
  cbdTotal?: string; // TBD - needs calculation from analytes
  licenseNumber: string;
  labId: string;
}

export interface SamplesPagedResult {
  items: NCSample[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface SamplesApiResponse {
  success: boolean;
  data: SamplesPagedResult;
  message: string;
}

export interface SamplesFilterState {
  search: string;
  status?: string;
  clientName?: string;
  dateFrom?: Date | null;
  dateTo?: Date | null;
}