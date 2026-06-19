// Heavy Metals Results Types - matches backend HeavyMetalsResultsRs

export interface HeavyMetalsResultsRs {
    hasResults: boolean;
    overallStatus: 'Pass' | 'Fail' | 'Complete' | 'No Results' | 'Missing Results' | 'Partial Results' | 'PENDING' | 'OFF-TARGET';
    analytes: HeavyMetalAnalyteRs[];
}

export interface HeavyMetalAnalyteRs {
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