// Residual Solvents Results Types - matches backend ResidualSolventsResultsRs

export interface ResidualSolventsResultsRs {
    hasResults: boolean;
    overallStatus: string;
    analytes: ResidualSolventAnalyteRs[];
}

export interface ResidualSolventAnalyteRs {
    analyteName: string;
    resultPpm?: number;
    limitPpm?: number;
    status: string;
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
