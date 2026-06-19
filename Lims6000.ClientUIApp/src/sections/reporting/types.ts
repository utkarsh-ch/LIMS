export enum AssayTypes {
    Composite = 0,
    Cannabinoid = 1,
    ForeignMatter = 2,
    HeavyMetals = 3,
    Microbial = 4,
    MoistureContent = 5,
    Mycotoxins = 6,
    Pesticides = 7,
    WaterActivity = 8,
    ResidualSolvents = 9,
    Terpenes = 10,
    ChemicalResidueLC = 11,
    ChemicalResidueGC = 12,
    VitaminEAcetate = 13,
    Homogeneity = 14,
    ChemicalResidueLC1 = 15,
    ChemicalResidueLC2 = 16,
    Nutrients = 17,
    Virus = 18,
    PlantSex = 19,
    MCTOils = 20,
    ConversionOil = 21,
    StecSal = 22,
    PlantPathogens = 23
}

// Deprecated: Use AssayTypes instead
export enum PanelTypes {
    Composite = 0,
    Cannabinoid = 1,
    ForeignMatter = 2,
    HeavyMetals = 3,
    Microbial = 4,
    MoistureContent = 5,
    Mycotoxins = 6,
    Pesticides = 7,
    WaterActivity = 8,
    ResidualSolvents = 9,
    Terpenes = 10,
    ChemicalResidueLC = 11,
    ChemicalResidueGC = 12,
    VitaminEAcetate = 13,
    Homogeneity = 14,
    ChemicalResidueLC1 = 15,
    ChemicalResidueLC2 = 16,
    Nutrients = 17,
    Virus = 18,
    PlantSex = 19,
    MCTOils = 20,
    ConversionOil = 21,
    StecSal = 22,
    PlantPathogens = 23
}

export interface SampleQueueRs {
    sampleId: number;
    sampleId_Display: string;
    manifestNumber: string;
    product: string;
    client: string;
    testCategory: string;
    metrcTag: string;
    ccOrderVerified: boolean;
    assays: AssayBadgeRs[];
    dueDateTime: string;
    dueDateFormatted: string;
    dueTimeFormatted: string;
    hasFailedTests: boolean;
    grossWeight?: number;
    grossWeightUnit?: string;
}

export interface AssayBadgeRs {
    code: string;
    name: string;
    status: string;
    isCompleted: boolean;
    isFailed: boolean;
    isInProgress: boolean;
    isNotStarted: boolean;
    assayType: number; // Changed from panelType
    potencyResults?: PotencyResultsRs;
    heavyMetalsResults?: HeavyMetalsResultsRs;
    pesticidesResults?: PesticidesResultsRs;
    microbialResults?: MicrobialResultsRs;
}

export interface PotencyResultsRs {
    overallStatus: string;
    hasDilutionNote: boolean;
    analytes: PotencyAnalyteRs[];
}

export interface PotencyAnalyteRs {
    analyteName: string;
    rep1MgG?: number;
    rep2MgG?: number;
    reportableMgG?: number;
    reportablePercent?: number;
}

export interface HeavyMetalsResultsRs {
    overallStatus: string;
    analytes: HeavyMetalAnalyteRs[];
}

export interface HeavyMetalAnalyteRs {
    analyteName: string;
    resultPpm?: number;
    limitPpm?: number;
    status: string;
}

export interface PesticidesResultsRs {
    overallStatus: string;
    analytes: PesticideAnalyteRs[];
}

export interface PesticideAnalyteRs {
    analyteName: string;
    resultPpm: string;
    limitPpm?: number;
    status: string;
}

export interface MicrobialResultsRs {
    tests: MicrobialTestRs[];
}

export interface MicrobialTestRs {
    testName: string;
    status: string;
    resultCfuG: string;
    analyst: string;
    batch: string;
    readoutEta: string;
}

export interface SampleQueuePagedResponse {
    samples: SampleQueueRs[];
    totalSamples: number;
    filteredTotal: number;  // Total matching current filters
    totalInProgress: number;
    totalFailed: number;
    totalReadyToReport: number;
    totalRecentlyReported: number;
    page: number;
    pageSize: number;
    totalPages: number;
    totalDueToday: number;
    totalDueTomorrow: number;
    totalDPMEarlyStart: number;
    totalPassed: number;
    totalNotBatched: number;
}

export interface SampleStatusCountsRs {
    totalSamples: number;
    filteredTotal: number;
    readyToReport: number;
    inProgress: number;
    failed: number;
    recentlyReported: number;
    dueToday: number;
    dueTomorrow: number;
    dpmEarlyStart: number;
    passed: number;
    notBatched: number;
}

export interface ReportPreviewRs {
    sampleId: number;
    pdfContentBase64: string; // Base64 encoded PDF content
    pdfFileName: string;
    csvContent: string; // CSV content as plain text
    csvFileName: string;
    reportableAssays: ReportableAssayRs[];
}

export interface ReportableAssayRs {
    name: string;
    code: string;
    assayId: number; // Changed from panelId
    isSelected: boolean;
    isAvailable: boolean;
}

export interface SampleInformationRs {
    labId: string;
    product: string;
    type: string;
    testCategory: string;
}

export interface TestResultsSummaryRs {
    potency: string;
    totalYeastAndMold: string;
    totalColiforms: string;
    bileTolerantGramNegative: string;
    eColi: string;
    salmonella: string;
    heavyMetals: string;
    pesticides: string;
}

export interface CsvExportRowRs {
    reportDate: string;
    metrcTag: string;
    analyte: string;
    result: string;
    passFail: string;
    note: string;
}

export type TabKey = 'DueToday' | 'DueTomorrow' | 'DPMEarlyStart' | 'NotReported' | 'Reported' | 'Archive';

export interface SampleReportingState {
    activeTab: TabKey;
    searchTerm: string;
    currentPage: number;
    pageSize: number;
    isLoading: boolean;
    sampleData?: SampleQueuePagedResponse;
    statusCounts?: SampleStatusCountsRs;
}

export interface ServiceResponse<T> {
    success: boolean;
    message: string;
    data?: T;
    validationErrors?: ValidationError[];
}

export interface ValidationError {
    propertyName: string;
    errorMessage: string;
}

// Re-export cannabinoid types for convenience
export type {
    CannabinoidResultsRequest,
    CannabinoidResultsRs,
    CannabinoidAnalyteRs,
    CannabinoidMetadataRs
} from './types/cannabinoidTypes';

// Re-export terpenes types for convenience
export type {
    TerpenesResultsRs,
    TerpeneAnalyteRs
} from './types/terpenesTypes';

// Re-export mycotoxins types for convenience
export type {
    MycotoxinsResultsRs,
    MycotoxinAnalyteRs
} from './types/mycotoxinsTypes';

// Re-export foreign matter types for convenience
export type {
    ForeignMatterResultsRs,
    ForeignMatterAnalyteRs
} from './types/foreignMatterTypes';

// Re-export moisture content types for convenience
export type {
    MoistureContentResultsRs,
    MoistureContentAnalyteRs
} from './types/moistureContentTypes';

export interface ClientSelectionRs {
    id: number;
    name: string;
}

export interface AssaySelectionRs {
    id: number;
    name: string;
}

// Deprecated: Use AssaySelectionRs instead
export interface PanelSelectionRs {
    id: number;
    name: string;
}

// Water Activity Types - matches backend WaterActivityResultsRs.cs
export interface WaterActivityResultsRs {
    hasResults: boolean;
    overallStatus: string; // "PASS", "FAIL", "PENDING"
    analytes: WaterActivityAnalyteRs[];
}

export interface WaterActivityAnalyteRs {
    analyteName: string;
    resultPpm: number | null;
    limitPpm: number | null;
    status: string | null;
}

// Microbials Types - matches backend MicrobialsResultsRs.cs
export interface MicrobialsResultsRs {
    hasResults: boolean;
    overallStatus: string; // "PASS", "FAIL", "PENDING"
    analytes: MicrobialAnalyteRs[];
}

export interface MicrobialAnalyteRs {
    testName: string;
    status: string | null;
    result: string | null;
    analyst: string | null;
    batch: string | null;
    readoutEta: string; // Placeholder - not in original
}

// Generate Reports Types - matches backend GenerateReportsResponse.cs
export interface GenerateReportsResponse {
    totalRequested: number;
    successful: number;
    failed: number;
    results: ReportResult[];
    downloadFiles: DownloadFile[];
}

export interface ReportResult {
    sampleId: number;
    success: boolean;
    error: string;
    pdfFilePath: string;
    csvFilePath: string;
}

export interface DownloadFile {
    fileName: string;
    contentType: string;
    content: string; // Base64 encoded content
    sampleId: number;
    fileType: string; // "PDF" or "CSV"
}

// Send to CC Types - matches backend SendToCcResponse.cs
export interface SendToCcResponse {
    totalRequested: number;
    successful: number;
    failed: number;
    results: CcResult[];
}

export interface CcResult {
    sampleId: number;
    success: boolean;
    error: string;
    ccOrderId: string;
}

// Send to Metrc Types - matches backend SendToMetrcResponse.cs
export interface SendToMetrcResponse {
    totalRequested: number;
    successful: number;
    failed: number;
    results: MetrcResult[];
}

export interface MetrcResult {
    sampleId: number;
    success: boolean;
    error: string;
    metrcTransactionId: string;
}

// Download Report Types
export interface DownloadReportResponse {
    sampleId: number;
    format: string;
    files: DownloadFileRs[];
}

export interface DownloadFileRs {
    fileName: string;
    contentType: string;
    content: string; // Base64 encoded content
    fileType: string; // "PDF" or "CSV"
}