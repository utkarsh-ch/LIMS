// src/features/labAssets/labAssetService.ts
import { apiClient } from '../../../api/config';
import { ServiceResponse, ValidationError } from '../../shared/types/common';

import { InstrumentTypeRs, LabAssetVendorRs, LabAssetTypeRs, PurchasedReagentLabAssetRs, PreparedReagentLabAssetRs, DurableLabAssetRs, LabDocumentRs, LabDocumentVersionRs, CreateFolderRequest, DocumentUploadRequest, UpdateEffectiveDateRequest, InstrumentCalibrationRs, AddInstrumentCalibrationRequest } from './types';

/**
 * Fetches all instrument types for the lab
 * @returns Promise with array of InstrumentTypeRs data
 */
export const fetchInstrumentTypes = async (): Promise<InstrumentTypeRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<InstrumentTypeRs[]>>(
      `/admin/FetchInstrumentTypeRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch instrument types');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching instrument types:', error);
    throw error;
  }
};

/**
 * Saves changes to instrument types
 * @param instrumentTypes The array of instrument type data to save
 * @returns Promise with the saved InstrumentTypeRs[]
 */
export const upsertInstrumentTypes = async (
  instrumentTypes: InstrumentTypeRs[]
): Promise<InstrumentTypeRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<InstrumentTypeRs[]>>(
      `/admin/UpsertInstrumentTypeRss`,
      instrumentTypes
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save instrument types');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving instrument types:', error);
    throw error;
  }
};

/**
 * Fetches all lab asset vendors for the lab
 * @returns Promise with array of LabAssetVendorRs data
 */
export const fetchLabAssetVendors = async (): Promise<LabAssetVendorRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<LabAssetVendorRs[]>>(
      `/admin/FetchLabAssetVendorRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch lab asset vendors');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching lab asset vendors:', error);
    throw error;
  }
};

/**
 * Saves changes to lab asset vendors
 * @param vendors The array of lab asset vendor data to save
 * @returns Promise with the saved LabAssetVendorRs[]
 */
export const upsertLabAssetVendors = async (
  vendors: LabAssetVendorRs[]
): Promise<LabAssetVendorRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<LabAssetVendorRs[]>>(
      `/admin/UpsertLabAssetVendorRss`,
      vendors
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to save lab asset vendors');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving lab asset vendors:', error);
    throw error;
  }
};

/**
 * Fetches all lab asset types for the lab
 * @param labId The lab ID (passed explicitly for consistency)
 * @returns Promise with array of LabAssetTypeRs data
 */
export const fetchLabAssetTypes = async (labId?: number): Promise<LabAssetTypeRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<LabAssetTypeRs[]>>(
      `/admin/FetchLabAssetTypeRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch lab asset types');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching lab asset types:', error);
    throw error;
  }
};

/**
 * Saves changes to lab asset types
 * @param assetTypes The array of lab asset type data to save
 * @param labId The lab ID (passed explicitly for consistency)
 * @returns Promise with the saved LabAssetTypeRs[]
 */
export const upsertLabAssetTypes = async (
  assetTypes: LabAssetTypeRs[],
  labId?: number
): Promise<LabAssetTypeRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<LabAssetTypeRs[]>>(
      `/admin/UpsertLabAssetTypeRss`,
      assetTypes
    );

    if (!response.data || response.data.success === false) {
      // Handle validation errors specifically
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessage = response.data.validationErrors
          .map(err => `${err.propertyName}: ${err.errorMessage}`)
          .join('; ');
        throw new Error(validationMessage);
      }
      throw new Error(response.data?.message || 'Failed to save lab asset types');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving lab asset types:', error);
    // Re-throw the error to preserve the exact validation message
    throw error;
  }
};

/**
 * Fetches all purchased reagent lab assets for the lab
 * @param labId The lab ID (passed explicitly for consistency)
 * @returns Promise with array of PurchasedReagentLabAssetRs data
 */
export const fetchPurchasedReagentLabAssets = async (labId?: number): Promise<PurchasedReagentLabAssetRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<PurchasedReagentLabAssetRs[]>>(
      `/admin/FetchPurchasedReagentLabAssetRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch purchased reagent lab assets');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching purchased reagent lab assets:', error);
    throw error;
  }
};

/**
 * Saves changes to purchased reagent lab assets
 * @param assets The array of purchased reagent lab asset data to save
 * @param labId The lab ID (passed explicitly for consistency)
 * @returns Promise with the saved PurchasedReagentLabAssetRs[]
 */
export const upsertPurchasedReagentLabAssets = async (
  assets: PurchasedReagentLabAssetRs[],
  labId?: number
): Promise<PurchasedReagentLabAssetRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<PurchasedReagentLabAssetRs[]>>(
      `/admin/UpsertPurchasedReagentLabAssetRss`,
      assets,
      {
        timeout: 300000, // 5 minutes timeout for large purchased reagent data
      }
    );

    if (!response.data || response.data.success === false) {
      // Handle validation errors specifically
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessage = response.data.validationErrors
          .map(err => `${err.propertyName}: ${err.errorMessage}`)
          .join('; ');
        throw new Error(validationMessage);
      }
      throw new Error(response.data?.message || 'Failed to save purchased reagent lab assets');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving purchased reagent lab assets:', error);
    // Re-throw the error to preserve the exact validation message
    throw error;
  }
};


/**
 * Fetches all prepared reagent lab assets for the lab
 * @param labId The lab ID (passed explicitly for consistency)
 * @returns Promise with array of PreparedReagentLabAssetRs data
 */
export const fetchPreparedReagentLabAssets = async (labId?: number): Promise<PreparedReagentLabAssetRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<PreparedReagentLabAssetRs[]>>(
      `/admin/FetchPreparedReagentLabAssetRss`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch prepared reagent lab assets');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching prepared reagent lab assets:', error);
    throw error;
  }
};

/**
 * Saves changes to prepared reagent lab assets
 * @param assets The array of prepared reagent lab asset data to save
 * @param labId The lab ID (passed explicitly for consistency)
 * @returns Promise with the saved PreparedReagentLabAssetRs[]
 */
export const upsertPreparedReagentLabAssets = async (
  assets: PreparedReagentLabAssetRs[],
  labId?: number
): Promise<PreparedReagentLabAssetRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<PreparedReagentLabAssetRs[]>>(
      `/admin/UpsertPreparedReagentLabAssetRss`,
      assets
    );

    if (!response.data || response.data.success === false) {
      // Handle validation errors specifically
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessage = response.data.validationErrors
          .map(err => `${err.propertyName}: ${err.errorMessage}`)
          .join('; ');
        throw new Error(validationMessage);
      }
      throw new Error(response.data?.message || 'Failed to save prepared reagent lab assets');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error saving prepared reagent lab assets:', error);
    // Re-throw the error to preserve the exact validation message
    throw error;
  }
};

/**
 * Document Management Functions
 * Following Blazor DocumentManagerPopupComponent patterns
 */

/**
 * Fetches all documents for a specific entity
 * @param entityType The entity type (LabAssetType, LabAsset, InstrumentType, Instrument)
 * @param entityId The entity ID
 * @returns Promise with array of LabDocumentRs data
 */
export const fetchLabDocuments = async (
  entityType: 'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument',
  entityId: number
): Promise<LabDocumentRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<LabDocumentRs[]>>(
      `/admin/FetchLabDocuments`,
      {
        params: {
          entityType,
          entityId
        }
      }
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch lab documents');
    }

    return response.data.data || [];
  } catch (error: any) {
    console.error('Error fetching lab documents:', error);
    throw error;
  }
};


/**
 * Creates a new document folder
 * @param request The folder creation request
 * @returns Promise with the created LabDocumentRs
 */
export const createDocumentFolder = async (
  request: CreateFolderRequest
): Promise<LabDocumentRs> => {
  try {
    const response = await apiClient.post<ServiceResponse<LabDocumentRs>>(
      `/admin/CreateDocumentFolder`,
      request
    );

    if (!response.data || response.data.success === false) {
      // Handle validation errors specifically
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessage = response.data.validationErrors
          .map(err => `${err.propertyName}: ${err.errorMessage}`)
          .join('; ');
        throw new Error(validationMessage);
      }
      throw new Error(response.data?.message || 'Failed to create document folder');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error creating document folder:', error);
    throw error;
  }
};

/**
 * Uploads a document file
 * @param uploadRequest The upload request with file and metadata
 * @returns Promise with the created/updated LabDocumentRs
 */
export const uploadDocument = async (uploadRequest: DocumentUploadRequest): Promise<LabDocumentRs> => {
  try {
    const response = await apiClient.post<ServiceResponse<LabDocumentRs>>(
      `/admin/UploadDocument`,
      uploadRequest,
      {
        timeout: 120000, // 2 minutes timeout for file uploads
      }
    );

    if (!response.data || response.data.success === false) {
      // Handle validation errors specifically
      if (response.data?.validationErrors && response.data.validationErrors.length > 0) {
        const validationMessage = response.data.validationErrors
          .map(err => `${err.propertyName}: ${err.errorMessage}`)
          .join('; ');
        throw new Error(validationMessage);
      }
      throw new Error(response.data?.message || 'Failed to upload document');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error uploading document:', error);
    throw error;
  }
};

/**
 * Downloads a document file
 * @param fileStorageId The file storage ID to download
 * @returns Promise that triggers file download
 */
export const downloadDocument = async (fileStorageId: number): Promise<void> => {
  try {
    const response = await apiClient.get(
      `/admin/DownloadDocument/${fileStorageId}`,
      {
        responseType: 'blob',
      }
    );

    // Get content type from response headers
    const contentType = response.headers['content-type'] || 'application/octet-stream';
    
    // Create blob with proper content type
    const blob = new Blob([response.data], { type: contentType });
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    
    // Try to get filename from response headers
    const contentDisposition = response.headers['content-disposition'];
    let filename = 'document';
    if (contentDisposition) {
      const match = contentDisposition.match(/filename="(.+)"/);
      if (match) {
        filename = match[1];
      }
    }
    
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  } catch (error: any) {
    console.error('Error downloading document:', error);
    throw error;
  }
};

/**
 * Updates document effective date
 * @param request The update request with version ID and new date
 * @returns Promise with updated LabDocumentVersionRs
 */
export const updateDocumentEffectiveDate = async (
  request: UpdateEffectiveDateRequest
): Promise<LabDocumentVersionRs> => {
  try {
    const response = await apiClient.put<ServiceResponse<LabDocumentVersionRs>>(
      `/admin/UpdateDocumentEffectiveDate`,
      request
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to update document effective date');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error updating document effective date:', error);
    throw error;
  }
};

/**
 * Deletes a document (marks as inactive)
 * @param labDocumentId The document ID to delete
 * @returns Promise indicating success
 */
export const deleteDocument = async (labDocumentId: number): Promise<void> => {
  try {
    const response = await apiClient.delete<ServiceResponse<void>>(
      `/admin/DeleteDocument/${labDocumentId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to delete document');
    }
  } catch (error: any) {
    console.error('Error deleting document:', error);
    throw error;
  }
};


// Durable Lab Assets
export const fetchDurableLabAssets = async (labId: number): Promise<DurableLabAssetRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<DurableLabAssetRs[]>>(
      `/admin/FetchDurableLabAssetRss/${labId}`
    );
    return response.data.data || [];
  } catch (error: any) {
    console.error('Error fetching durable lab assets:', error);
    throw error;
  }
};

export const upsertDurableLabAssets = async (
  assets: DurableLabAssetRs[],
  labId: number
): Promise<DurableLabAssetRs[]> => {
  try {
    const response = await apiClient.put<ServiceResponse<DurableLabAssetRs[]>>(
      `/admin/UpsertDurableLabAssetRss/${labId}`,
      assets
    );
    return response.data.data || [];
  } catch (error: any) {
    console.error('Error saving durable lab assets:', error);
    throw error;
  }
};

// Export as a default object
const labAssetsService = {
  fetchInstrumentTypes,
  upsertInstrumentTypes,
  fetchLabAssetVendors,
  upsertLabAssetVendors,
  fetchLabAssetTypes,
  upsertLabAssetTypes,
  fetchPurchasedReagentLabAssets,
  upsertPurchasedReagentLabAssets,
  fetchPreparedReagentLabAssets,
  upsertPreparedReagentLabAssets,
  fetchDurableLabAssets,
  upsertDurableLabAssets,
  // Document management functions
  fetchLabDocuments,
  createDocumentFolder,
  uploadDocument,
  downloadDocument,
  updateDocumentEffectiveDate,
  deleteDocument,
};

// ============================================================================
// INSTRUMENT CALIBRATION FUNCTIONS
// ============================================================================

/**
 * Fetches all calibration records for a specific instrument
 * @param instrumentId The instrument ID
 * @returns Promise with array of InstrumentCalibrationRs data
 */
export const fetchInstrumentCalibrations = async (
  instrumentId: number
): Promise<InstrumentCalibrationRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<InstrumentCalibrationRs[]>>(
      `/admin/FetchInstrumentCalibrationRss/${instrumentId}`
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to fetch instrument calibrations');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error fetching instrument calibrations:', error);
    throw error;
  }
};

/**
 * Adds a new calibration record for an instrument
 * @param request The calibration data to save
 * @returns Promise with the saved InstrumentCalibrationRs
 */
export const addInstrumentCalibration = async (
  request: AddInstrumentCalibrationRequest
): Promise<InstrumentCalibrationRs> => {
  try {
    const response = await apiClient.post<ServiceResponse<InstrumentCalibrationRs>>(
      `/admin/AddInstrumentCalibration`,
      request
    );

    if (!response.data || response.data.success === false) {
      throw new Error(response.data?.message || 'Failed to add instrument calibration');
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error adding instrument calibration:', error);
    throw error;
  }
};

export default labAssetsService;
