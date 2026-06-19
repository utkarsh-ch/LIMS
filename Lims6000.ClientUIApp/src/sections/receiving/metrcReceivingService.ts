// src/sections/receiving/metrcReceivingService.ts
import { apiClient } from '../../api/config';
import { 
  MetrcManifestListRs, 
  PagedResult, 
  MetrcManifestRefreshResult, 
  GetManifeststRequest,
  ManifestSamplesRs,
  TestCategoryRs,
  SampleTypeRs,
  ItemCategoryRs,
  SaveManifestRq,
  SaveManifestRs,
  AssayAnalyteRs,
  ManifestNumberValidationRs,
  ValidateManifestNumberRequest,
  ValidatePackageNumberRequest,
  PackageNumberValidationRs
} from './types';

/**
 * Fetches pending METRC manifests with pagination
 * @param params Pagination parameters
 * @returns Promise with paginated manifest data
 */
export const fetchPendingManifests = async (
  params: GetManifeststRequest = {}
): Promise<PagedResult<MetrcManifestListRs>> => {
  try {
    const { page = 1, pageSize = 100 } = params;
    
    const response = await apiClient.get<{success: boolean, data: PagedResult<MetrcManifestListRs>, message: string}>(
      `/metrc-receiving/pending-manifests`,
      {
        params: { page, pageSize }
      }
    );

    if (!response.data?.success || !response.data.data) {
      throw new Error(response.data?.message || 'Failed to fetch pending manifests');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchPendingManifests:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    throw error;
  }
};

/**
 * Fetches active manifests with pagination
 * @param params Pagination parameters
 * @returns Promise with paginated manifest data
 */
export const fetchActiveManifests = async (
  params: GetManifeststRequest = {}
): Promise<PagedResult<MetrcManifestListRs>> => {
  try {
    const { page = 1, pageSize = 100 } = params;
    
    const response = await apiClient.get<{success: boolean, data: PagedResult<MetrcManifestListRs>, message: string}>(
      `/manifest-receiving/active-manifests`,
      {
        params: { page, pageSize }
      }
    );

    if (!response.data?.success || !response.data.data) {
      throw new Error(response.data?.message || 'Failed to fetch active manifests');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchActiveManifests:', error.message, error.response?.status);
    throw error;
  }
};

/**
 * Fetches archived manifests with pagination
 * @param params Pagination parameters
 * @returns Promise with paginated manifest data
 */
export const fetchArchivedManifests = async (
  params: GetManifeststRequest = {}
): Promise<PagedResult<MetrcManifestListRs>> => {
  try {
    const { page = 1, pageSize = 100 } = params;
    
    const response = await apiClient.get<{success: boolean, data: PagedResult<MetrcManifestListRs>, message: string}>(
      `/manifest-receiving/archive-manifests`,
      {
        params: { page, pageSize }
      }
    );

    if (!response.data?.success || !response.data.data) {
      throw new Error(response.data?.message || 'Failed to fetch archived manifests');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchArchivedManifests:', error.message, error.response?.status);
    throw error;
  }
};

/**
 * Refreshes METRC manifests from the METRC API
 * @returns Promise with refresh result
 */
export const refreshMetrcManifests = async (): Promise<MetrcManifestRefreshResult> => {
  try {
    const response = await apiClient.post<{success: boolean, data: MetrcManifestRefreshResult, message: string, validationErrors?: any[]}>(
      `/metrc-receiving/refresh`,
      {}, // empty body for POST request
      {
        timeout: 600000 // 10 minutes timeout for this specific request only
      }
    );

    // For HTTP-level errors, throw
    if (!response.data) {
      throw new Error('No response data received');
    }

    // For business-level failures, return the result so the UI can handle it
    if (!response.data.success) {
      let errorMessage = response.data.message || 'Failed to refresh METRC manifests';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      // Still return the data so the UI can access the error message
      return response.data.data || {
        success: false,
        recordsCount: 0,
        message: errorMessage
      };
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in refreshMetrcManifests:', error.message, error.response?.status);
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      const enhancedMessage = `${error.message}. Validation errors: ${validationMessages.join('; ')}`;
      throw new Error(enhancedMessage);
    }
    
    throw error;
  }
};

/**
 * Refreshes a specific METRC manifest from the METRC API
 * @param transferMetrcId The ID of the transfer to refresh
 * @returns Promise with refresh result
 */
export const refreshMetrcManifest = async (transferMetrcId: number): Promise<ManifestSamplesRs> => {
  try {
    const response = await apiClient.post<{success: boolean, data: ManifestSamplesRs, message: string, validationErrors?: any[]}>(
      `/metrc-receiving/refresh-manifest/${transferMetrcId}`
    );

    if (!response.data?.success || !response.data.data) {
      let errorMessage = response.data?.message || 'Failed to refresh METRC manifest';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in refreshMetrcManifest:', error.message, error.response?.status);
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      const enhancedMessage = `${error.message}. Validation errors: ${validationMessages.join('; ')}`;
      throw new Error(enhancedMessage);
    }
    
    throw error;
  }
};

/**
 * Gets details for a specific METRC transfer
 * @param transferId The ID of the transfer to retrieve
 * @returns Promise with transfer details
 */
export const fetchTransferDetails = async (transferId: number): Promise<any> => {
  try {
    const response = await apiClient.get(
      `/metrc-receiving/transfer/${transferId}`
    );

    if (!response.data) {
      throw new Error('Failed to fetch transfer details');
    }

    return response.data;
  } catch (error: any) {
    console.error('Error in fetchTransferDetails:', error.message, error.response?.status);
    throw error;
  }
};

/**
 * Receives/processes a METRC transfer
 * @param transferId The ID of the transfer to receive
 * @returns Promise with receive result
 */
export const receiveTransfer = async (transferId: number): Promise<any> => {
  try {
    const response = await apiClient.post(
      `/metrc-receiving/transfer/${transferId}/receive`
    );

    if (!response.data) {
      throw new Error('Failed to receive transfer');
    }

    return response.data;
  } catch (error: any) {
    console.error('Error in receiveTransfer:', error.message, error.response?.status);
    throw error;
  }
};

/**
 * Fetches manifest samples for configuration (from METRC)
 * @param metrcManifestId The ID of the METRC manifest
 * @returns Promise with manifest samples data
 */
export const fetchManifestSamples = async (metrcManifestId: number): Promise<ManifestSamplesRs> => {
  try {
    const response = await apiClient.get<{success: boolean, data: ManifestSamplesRs, message: string}>(
      `/metrc-receiving/metrc-manifest/${metrcManifestId}/samples`,
      {
        timeout: 120000 // 2 minutes timeout for fetching manifest samples
      }
    );

    if (!response.data?.success || !response.data.data) {
      throw new Error(response.data?.message || 'Failed to fetch manifest samples');
    }
    
    // Debug: Log the response to check for analyteCas in pending manifest samples
    
    // Check if any samples have assays with potency analytes
    if (response.data.data.samples && response.data.data.samples.length > 0) {
      response.data.data.samples.forEach((sample, sampleIndex) => {
        if (sample.assays && sample.assays.length > 0) {
          sample.assays.forEach((assay, assayIndex) => {
            if (assay.potencyAnalytes && assay.potencyAnalytes.length > 0) {
              assay.potencyAnalytes.forEach(pa => {
              });
            }
          });
        }
      });
    }
    
    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchManifestSamples:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    throw error;
  }
};

/**
 * Fetches samples for an active manifest (from our system)
 * @param manifestId The ID of the manifest
 * @returns Promise with manifest samples data
 */
export const fetchActiveManifestSamples = async (manifestId: number): Promise<ManifestSamplesRs> => {
  try {
    const response = await apiClient.get<{success: boolean, data: ManifestSamplesRs, message: string}>(
      `/manifest-receiving/manifest/${manifestId}/samples`,
      {
        timeout: 120000 // 2 minutes timeout for fetching active manifest samples
      }
    );

    if (!response.data?.success || !response.data.data) {
      throw new Error(response.data?.message || 'Failed to fetch active manifest samples');
    }
    
    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchActiveManifestSamples:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    throw error;
  }
};

/**
 * Fetches test categories for dropdown selection
 * @returns Promise with test categories data
 */
export const fetchTestCategories = async (): Promise<TestCategoryRs[]> => {
  try {
    const response = await apiClient.get<{success: boolean, data: TestCategoryRs[], message: string, validationErrors?: any[]}>(
      `/manifest-receiving/test-categories`
    );

    if (!response.data?.success || !response.data.data) {
      let errorMessage = response.data?.message || 'Failed to fetch test categories';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchTestCategories:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      const enhancedMessage = `${error.message}. Validation errors: ${validationMessages.join('; ')}`;
      throw new Error(enhancedMessage);
    }
    
    throw error;
  }
};

/**
 * Fetches sample types for dropdown selection
 * @returns Promise with sample types data
 */
export const fetchSampleTypes = async (): Promise<SampleTypeRs[]> => {
  try {
    const response = await apiClient.get<{success: boolean, data: SampleTypeRs[], message: string, validationErrors?: any[]}>(
      `/manifest-receiving/sample-types`
    );

    if (!response.data?.success || !response.data.data) {
      let errorMessage = response.data?.message || 'Failed to fetch sample types';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchSampleTypes:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      const enhancedMessage = `${error.message}. Validation errors: ${validationMessages.join('; ')}`;
      throw new Error(enhancedMessage);
    }
    
    throw error;
  }
};

/**
 * Fetches item categories for dropdown selection
 * @returns Promise with item categories data
 */
export const fetchItemCategories = async (): Promise<ItemCategoryRs[]> => {
  try {
    const response = await apiClient.get<{success: boolean, data: ItemCategoryRs[], message: string, validationErrors?: any[]}>(
      `/manifest-receiving/item-categories`
    );

    if (!response.data?.success || !response.data.data) {
      let errorMessage = response.data?.message || 'Failed to fetch item categories';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in fetchItemCategories:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      const enhancedMessage = `${error.message}. Validation errors: ${validationMessages.join('; ')}`;
      throw new Error(enhancedMessage);
    }
    
    throw error;
  }
};

/**
 * Saves/receives a METRC manifest with configured samples
 * @param request The save manifest request containing manifest ID and samples
 * @returns Promise with save result
 */
export const saveMetrcManifest = async (request: SaveManifestRq): Promise<SaveManifestRs> => {
  try {
    const response = await apiClient.post<{success: boolean, data: SaveManifestRs, message: string, validationErrors?: any[]}>(
      `/metrc-receiving/save-metrc-manifest`,
      request,
      {
        timeout: 300000 // 5 minutes timeout for manifest receiving
      }
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to save manifest';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors in a single line
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }
    
    return response.data.data;
  } catch (error: any) {
    console.error('Error in saveMetrcManifest:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      config: {
        url: error.config?.url,
        method: error.config?.method,
        headers: error.config?.headers
      }
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to save manifest';
    
    // If there are validation errors, append them to the message
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors in a single line
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    throw new Error(errorMessage);
  }
};

/**
 * Fetches assay analytes for a specific assay
 * @param assayId The assay ID to fetch analytes for
 * @returns Promise with analyte data
 */
export const fetchAssayAnalytes = async (assayId: number): Promise<AssayAnalyteRs[]> => {
  try {
    const response = await apiClient.get<{success: boolean, data: AssayAnalyteRs[], message: string, validationErrors?: any[]}>(
      `/manifest-receiving/assay/${assayId}/analytes`
    );

    if (!response.data.success) {
      let errorMessage = response.data.message || 'Failed to fetch assay analytes';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching panel analytes:', error);
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to fetch panel analytes';
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    throw new Error(errorMessage);
  }
};

/**
 * Saves/updates a manifest
 * @param manifestData The manifest data to save
 * @returns Promise with save result
 */
export const saveManifest = async (manifestData: SaveManifestRq): Promise<SaveManifestRs> => {
  try {
    const response = await apiClient.post<{success: boolean, data: SaveManifestRs, message: string, validationErrors?: any[]}>(
      `/manifest-receiving/save-manifest`,
      manifestData,
      {
        timeout: 300000 // 5 minutes timeout for manifest updates
      }
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to save manifest';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors in a single line
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in saveManifest:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to save manifest';
    
    // If there are validation errors, append them to the message
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors in a single line
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    throw new Error(errorMessage);
  }
};

/**
 * Generate CC Order for METRC transfer (pending manifest)
 * @param transferId The METRC transfer ID
 * @returns Promise with CC order result containing the generated CC ID
 */
export const generateCcOrderForMetrcTransfer = async (transferId: number): Promise<string> => {
  try {
    const response = await apiClient.get<{success: boolean, data: string, message: string, validationErrors?: any[]}>(
      `/metrc-receiving/generateccorder/${transferId}`
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to generate CC order';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors in a single line
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in generateCcOrderForMetrcTransfer:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to generate CC order';
    
    // If there are validation errors, append them to the message
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors in a single line
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    throw new Error(errorMessage);
  }
};

/**
 * Generate CC Order for active manifest
 * @param manifestId The manifest ID
 * @returns Promise with CC order result containing the generated CC ID
 */
export const generateCcOrderForManifest = async (manifestId: number): Promise<string> => {
  try {
    const response = await apiClient.get<{success: boolean, data: string, message: string, validationErrors?: any[]}>(
      `/manifest-receiving/generateccorder/${manifestId}`
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to generate CC order';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors in a single line
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in generateCcOrderForManifest:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to generate CC order';
    
    // If there are validation errors, append them to the message
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors in a single line
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    throw new Error(errorMessage);
  }
};

/**
 * Validates a manifest number for uniqueness and format
 * @param manifestId The manifest ID (null for new manifests)
 * @param metrcManifestId The METRC manifest ID to validate
 * @param labId The lab ID for validation context
 * @returns Promise with validation result
 */
export const validateManifestNumber = async (
  manifestId: number | null,
  metrcManifestId: string,
  labId: number
): Promise<ManifestNumberValidationRs> => {
  try {
    const response = await apiClient.get<{success: boolean, data: ManifestNumberValidationRs, message: string, validationErrors?: any[]}>(
      `/metrc-receiving/validate-manifest-number`,
      {
        params: {
          manifestId,
          metrcManifestId,
          labId
        }
      }
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to validate manifest number';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      // Return invalid result with error message
      return {
        isValid: false,
        errorMessage: errorMessage
      };
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in validateManifestNumber:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to validate manifest number';
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    // Return invalid result with error message instead of throwing
    return {
      isValid: false,
      errorMessage: errorMessage
    };
  }
};

/**
 * Validates a manifest number for active manifests (uses ManifestReceivingController)
 * @param manifestId The manifest ID
 * @param metrcManifestId The METRC manifest ID to validate
 * @returns Promise with validation result
 */
export const validateActiveManifestNumber = async (
  manifestId: number,
  metrcManifestId: string
): Promise<ManifestNumberValidationRs> => {
  try {
    const request: ValidateManifestNumberRequest = {
      manifestId,
      metrcManifestId
    };

    const response = await apiClient.post<{success: boolean, data: ManifestNumberValidationRs, message: string, validationErrors?: any[]}>(
      `/manifest-receiving/validate-manifest-number`,
      request
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to validate manifest number';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      // Return invalid result with error message
      return {
        isValid: false,
        errorMessage: errorMessage
      };
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in validateActiveManifestNumber:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to validate manifest number';
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    // Return invalid result with error message instead of throwing
    return {
      isValid: false,
      errorMessage: errorMessage
    };
  }
};

/**
 * Validates a package number for both active and pending manifests
 * @param sampleId The sample ID (optional, can be null for new samples)
 * @param metrcPackageNr The METRC package number to validate
 * @returns Promise with validation result
 */
export const validatePackageNumber = async (
  sampleId: number | null,
  metrcPackageNr: string
): Promise<PackageNumberValidationRs> => {
  try {
    const request: ValidatePackageNumberRequest = {
      sampleId: sampleId || undefined,
      metrcPackageNr
    };

    const response = await apiClient.post<{success: boolean, data: PackageNumberValidationRs, message: string, validationErrors?: any[]}>(
      `/manifest-receiving/validate-package-number`,
      request
    );

    if (!response.data?.success) {
      let errorMessage = response.data?.message || 'Failed to validate package number';
      
      // If there are validation errors, format them nicely
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          if (err.field && err.error) return `${err.field}: ${err.error}`;
          return 'Validation error';
        });
        
        // Combine the main message with validation errors
        errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
      }
      
      // Return invalid result with error message
      return {
        isValid: false,
        errorMessage: errorMessage
      };
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error in validatePackageNumber:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });
    
    // Build a comprehensive error message
    let errorMessage = error.response?.data?.message || error.message || 'Failed to validate package number';
    
    // Handle validation errors in catch block too
    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      const validationMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        if (err.field && err.error) return `${err.field}: ${err.error}`;
        return 'Validation error';
      });
      
      // Combine the main message with validation errors
      errorMessage = `${errorMessage}. Validation errors: ${validationMessages.join('; ')}`;
    }
    
    // Return invalid result with error message instead of throwing
    return {
      isValid: false,
      errorMessage: errorMessage
    };
  }
};

/**
 * Import manifest from Excel file
 * All data (manifest number, dates, samples) is read from the Excel file
 * @param file The Excel file to import
 * @returns Promise with import result
 */
export const importManifestFromFile = async (
  file: File
): Promise<{success: boolean, message: string, data?: string[]}> => {
  try {
    const formData = new FormData();
    formData.append('file', file);

    const response = await apiClient.post<{success: boolean, data: any, message: string, validationErrors?: any[]}>(
      `/manifest-receiving/import-manifest`,
      formData,
      {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
        timeout: 300000 // 5 minutes timeout for file upload
      }
    );

    if (!response.data?.success) {
      let errorMessages: string[] = [];

      // If there are validation errors, format them
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        errorMessages = response.data.validationErrors.map((err: any) => {
          if (typeof err === 'string') return err;
          if (err.errorMessage) return err.errorMessage;
          if (err.message) return err.message;
          return 'Validation error';
        });
      } else if (response.data?.data && Array.isArray(response.data.data)) {
        errorMessages = response.data.data;
      } else if (response.data?.message) {
        errorMessages = [response.data.message];
      }

      return {
        success: false,
        message: response.data?.message || 'Import failed',
        data: errorMessages
      };
    }

    return {
      success: true,
      message: response.data.message || 'Manifest imported successfully'
    };
  } catch (error: any) {
    console.error('Error in importManifestFromFile:', {
      message: error.message,
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data
    });

    // Build error messages from response
    let errorMessages: string[] = [];

    if (error.response?.data?.validationErrors && error.response.data.validationErrors.length > 0) {
      errorMessages = error.response.data.validationErrors.map((err: any) => {
        if (typeof err === 'string') return err;
        if (err.errorMessage) return err.errorMessage;
        if (err.message) return err.message;
        return 'Validation error';
      });
    } else if (error.response?.data?.data && Array.isArray(error.response.data.data)) {
      errorMessages = error.response.data.data;
    } else {
      errorMessages = [error.response?.data?.message || error.message || 'Failed to import manifest'];
    }

    return {
      success: false,
      message: error.response?.data?.message || error.message || 'Import failed',
      data: errorMessages
    };
  }
};

// Export as a default object
const metrcReceivingService = {
  fetchPendingManifests,
  fetchActiveManifests,
  fetchArchivedManifests,
  refreshMetrcManifests,
  refreshMetrcManifest,
  fetchTransferDetails,
  receiveTransfer,
  fetchManifestSamples,
  fetchActiveManifestSamples,
  fetchTestCategories,
  fetchSampleTypes,
  fetchItemCategories,
  saveMetrcManifest,
  fetchAssayAnalytes,
  saveManifest,
  generateCcOrderForMetrcTransfer,
  generateCcOrderForManifest,
  validateManifestNumber,
  validateActiveManifestNumber,
  validatePackageNumber,
  importManifestFromFile,
};

export default metrcReceivingService;