// Foreign Matter Results Types - matches backend ForeignMatterResultsResponse.cs

export interface ForeignMatterResultsRs {
    hasResults: boolean;
    overallStatus: string; // "PASS", "FAIL", "PENDING"
    analytes: ForeignMatterAnalyteRs[];
}

export interface ForeignMatterAnalyteRs {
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