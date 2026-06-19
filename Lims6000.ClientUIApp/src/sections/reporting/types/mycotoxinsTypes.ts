// Mycotoxins Results Types - matches backend MycotoxinsResultsRs

export interface MycotoxinsResultsRs {
    hasResults: boolean;
    overallStatus: string; // "PASS", "FAIL", "PENDING"
    analytes: MycotoxinAnalyteRs[];
}

export interface MycotoxinAnalyteRs {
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