export interface NCAnalyticsRecord {
  // Core identification
  id: number;
  sampleId: string;
  clientName: string;
  clientId: string;
  category: string;
  type: string;
  sampleName: string;
  strain: string | null;
  
  // Status and dates
  dateCompleted: string | null;
  lastModified: string | null;
  
  // Test information
  testPackages: string;
  assays: string;
  
  // Cannabinoid results (percentages)
  totalCannabinoids: string | null;
  totalThc: string | null;
  totalCbd: string | null;
  cbn: string | null;
  cbg: string | null;
  cbc: string | null;
  cbdv: string | null;
  d9Thc: string | null;
  thca: string | null;
  thcv: string | null;
  
  // Terpene results
  totalTerpenes: string | null;
  myrcene: string | null;
  caryophyllene: string | null;
  terpinolene: string | null;
  limonene: string | null;
  pinene: string | null;
  linalool: string | null;
  sLimonene: string | null; // s(-) limonene
  
  // Physical tests
  moisture: string | null;
  moistureStatus: string; // Pass, Fail
  
  // Safety test status results
  pesticideStatus: string; // Pass, Fail
  microbialsStatus: string; // Pass, Fail
  solventsStatus: string; // Pass, Fail
  homogeneityStatus: string; // Pass, Fail
  waterActivityStatus: string; // Pass, Fail
  metalsStatus: string; // Pass, Fail
  mycotoxinsStatus: string; // Pass, Fail
  foreignMatterStatus: string; // Pass, Fail
  
  // Regulatory information
  regulatorSampleNumber: string | null;
  regulatorBatchNumber: string | null;
  regulatorManifestNumber: string | null;
}

export interface AnalyticsPagedResult {
  items: NCAnalyticsRecord[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface AnalyticsFilterState {
  search: string;
  status?: string;
  clientName?: string;
  category?: string;
  finalStatus?: string;
  dateFrom?: Date | null;
  dateTo?: Date | null;
}

export interface AnalyticsStatsResponse {
  totalSamples: number;
  passedSamples: number;
  failedSamples: number;
  completedToday: number;
  averageCompletionTime: number;
  topCategories: Array<{
    category: string;
    count: number;
    passRate: number;
  }>;
  topClients: Array<{
    clientName: string;
    sampleCount: number;
    passRate: number;
  }>;
}