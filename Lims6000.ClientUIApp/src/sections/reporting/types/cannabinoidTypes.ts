// Cannabinoid Results Types - matches backend CannabinoidResultsResponse.cs

export interface CannabinoidResultsRs {
    hasResults: boolean;
    overallStatus: 'Pass' | 'Fail' | 'Complete' | 'No Results' | 'Missing Results' | 'Partial Results' | 'PENDING' | 'OFF-TARGET';
    analytes: CannabinoidAnalyteRs[];
}

export interface CannabinoidAnalyteRs {
    analyteName: string;
    averageMgG?: number;
    isTotal: boolean;
    replicates: CannabinoidReplicateRs[];
}

export interface CannabinoidReplicateRs {
    replicateNumber: number;
    concentrationMgG?: number;
    concentrationPercent?: number;
}


export interface CannabinoidAnalyteUpdateRequest {
    sampleAssayId: number;
    analyteId: number;
    manualResult?: number;
    notes?: string;
}

export interface CannabinoidAnalyteUpdateRs {
    success: boolean;
    message: string;
    updatedAnalyte?: CannabinoidAnalyteRs;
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