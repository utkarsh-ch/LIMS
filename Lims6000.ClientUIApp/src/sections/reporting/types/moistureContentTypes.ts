// Moisture Content Results Types - matches backend MoistureContentResultsRs

export interface MoistureContentResultsRs {
    hasResults: boolean;
    overallStatus: string; // "PASS", "FAIL", "PENDING"
    analytes: MoistureContentAnalyteRs[];
}

export interface MoistureContentAnalyteRs {
    analyteName: string;
    resultPpm: number | null;
    limitPpm: number | null;
    status: string | null;
}

// Service Response wrapper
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