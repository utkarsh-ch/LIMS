// Terpenes Results Types - matches backend TerpenesResultsRs

export interface TerpenesResultsRs {
    hasResults: boolean;
    overallStatus: string; // "PASS", "FAIL", "PENDING"
    analytes: TerpeneAnalyteRs[];
}

export interface TerpeneAnalyteRs {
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