import apiClient from '../../../api/client';
import { TerpenesInstrument, CalibrationDetails, LabDocumentRs, DocumentUploadRequest, RawDataImportRequest, RawDataImportResponse, InstrumentSampleData, FetchSampleDataRequest } from './types';

/**
 * Terpenes Analysis Service
 *
 * This service handles:
 * 1. Fetching instruments configured for terpenes analysis
 * 2. Managing calibration records and documents
 * 3. Upload/download of Method and Tuning files to/from Azure File Storage
 *
 * File Storage:
 * - All files (Method, Tuning, Calibration documents) are stored in Azure File Storage
 * - Files are uploaded as base64-encoded content via the API
 * - The backend handles Azure storage operations and returns file metadata
 * - Downloads are streamed as blobs with proper Content-Disposition headers
 */

/**
 * ServiceResponse wrapper from backend
 */
interface ServiceResponse<T> {
  success: boolean;
  message: string;
  data: T;
  validationErrors?: any[];
}

/**
 * Fetch all instruments for terpenes analysis
 */
export const fetchTerpenesInstruments = async (): Promise<TerpenesInstrument[]> => {
  const response = await apiClient.get<ServiceResponse<TerpenesInstrument[]>>('/Analysis/FetchTerpenesInstruments');
  return response.data?.data || [];
};

/**
 * Fetch calibration details for a specific instrument
 */
export const fetchInstrumentCalibrations = async (instrumentId: number): Promise<CalibrationDetails[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<CalibrationDetails[]>>(
      `/admin/FetchInstrumentCalibrationRss/${instrumentId}`
    );
    return response.data?.data || [];
  } catch (error) {
    console.error('Error fetching instrument calibrations:', error);
    return [];
  }
};

/**
 * Download a calibration document (now using InstrumentConfigurationFile)
 */
export const downloadCalibrationDocument = async (fileId: number): Promise<void> => {
  try {
    // Now using the unified download endpoint for all instrument configuration files
    const response = await apiClient.get(`/admin/DownloadInstrumentConfigurationFile/${fileId}`, {
      responseType: 'blob',
    });

    // Extract filename from Content-Disposition header
    const contentDisposition = response.headers['content-disposition'];
    let filename = 'calibration-document';
    if (contentDisposition) {
      const filenameMatch = contentDisposition.match(/filename="?(.+)"?/);
      if (filenameMatch) {
        filename = filenameMatch[1];
      }
    }

    // Create download link
    const url = window.URL.createObjectURL(new Blob([response.data]));
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  } catch (error) {
    console.error('Error downloading calibration document:', error);
    throw error;
  }
};

/**
 * Fetch instrument files (Method Files, Tuning Files, etc.)
 * Now uses the new InstrumentConfigurationFile table instead of LabDocument
 */
export const fetchInstrumentDocuments = async (instrumentId: number): Promise<LabDocumentRs[]> => {
  try {
    const response = await apiClient.get<ServiceResponse<any[]>>(`/admin/FetchInstrumentConfigurationFiles/${instrumentId}`);

    // Transform InstrumentConfigurationFileRs to match LabDocumentRs format for backward compatibility
    const files = response.data?.data || [];
    return files.map(file => ({
      labDocumentId: file.instrumentConfigurationFileId,
      name: file.name,
      folder: file.fileType, // Using FileType as folder
      documentType: file.fileType,
      docFormatType: 'Pdf',
      entityType: 'Instrument',
      entityId: instrumentId,
      entityName: '',
      active: file.active,
      labId: file.labId,
      versions: [{
        labDocumentVersionId: file.instrumentConfigurationFileId,
        labDocumentId: file.instrumentConfigurationFileId,
        version: file.version || '1.0',
        effectiveOn: file.effectiveOn || file.uploadedAt,
        fileStorageId: file.fileStorageId,
        active: file.active,
        fileName: file.fileName,
        fileSize: 0
      }]
    }));
  } catch (error) {
    console.error('Error fetching instrument configuration files:', error);
    return [];
  }
};

/**
 * Upload a new instrument file (Method or Tuning file)
 * Now uses the new InstrumentConfigurationFile table instead of LabDocument
 */
export const uploadInstrumentDocument = async (request: DocumentUploadRequest): Promise<LabDocumentRs | null> => {
  try {
    const uploadRequest = {
      instrumentId: request.entityId,
      name: request.name,
      fileType: request.documentType,
      version: request.version,
      effectiveOn: request.effectiveOn,
      fileName: request.fileName,
      description: '',
      fileContent: request.fileContent
    };

    const response = await apiClient.post<ServiceResponse<any>>(
      `/admin/UploadInstrumentConfigurationFile`,
      uploadRequest
    );

    // Transform response to match LabDocumentRs format
    const file = response.data?.data;
    if (!file) return null;

    return {
      labDocumentId: file.instrumentConfigurationFileId,
      name: file.name,
      folder: file.fileType,
      documentType: file.fileType,
      docFormatType: 'Pdf',
      entityType: 'Instrument',
      entityId: file.instrumentId,
      entityName: '',
      active: file.active,
      labId: file.labId,
      versions: [{
        labDocumentVersionId: file.instrumentConfigurationFileId,
        labDocumentId: file.instrumentConfigurationFileId,
        version: file.version || '1.0',
        effectiveOn: file.effectiveOn || file.uploadedAt,
        fileStorageId: file.fileStorageId,
        active: file.active,
        fileName: file.fileName,
        fileSize: 0
      }]
    };
  } catch (error) {
    console.error('Error uploading instrument configuration file:', error);
    throw error;
  }
};

/**
 * Download an instrument file by file storage ID
 * Now uses the new InstrumentConfigurationFile endpoint
 */
export const downloadInstrumentDocument = async (fileStorageId: number): Promise<void> => {
  try {
    const response = await apiClient.get(`/admin/DownloadInstrumentConfigurationFile/${fileStorageId}`, {
      responseType: 'blob',
    });

    // Extract filename from Content-Disposition header
    const contentDisposition = response.headers['content-disposition'];
    let filename = 'document';
    if (contentDisposition) {
      const filenameMatch = contentDisposition.match(/filename="?(.+)"?/);
      if (filenameMatch) {
        filename = filenameMatch[1];
      }
    }

    // Create download link
    const url = window.URL.createObjectURL(new Blob([response.data]));
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  } catch (error) {
    console.error('Error downloading instrument document:', error);
    throw error;
  }
};

/**
 * Import raw data from an instrument
 * Parses the file and stores results in the analytical batch
 */
export const importRawData = async (request: RawDataImportRequest): Promise<RawDataImportResponse> => {
  try {
    console.log('Calling importRawData API with:', {
      instrumentId: request.instrumentId,
      analyticalBatchId: request.analyticalBatchId,
      fileParserId: request.fileParserId,
      fileName: request.fileName,
      fileContentLength: request.fileContent?.length,
    });

    const response = await apiClient.post<ServiceResponse<RawDataImportResponse>>(
      '/Analysis/ImportRawData',
      request
    );

    console.log('Import API response:', response.data);

    if (!response.data?.success) {
      const errorMessage = response.data?.message || 'Failed to import raw data';
      console.error('Import failed:', errorMessage);
      throw new Error(errorMessage);
    }

    return response.data.data;
  } catch (error: any) {
    console.error('Error importing raw data:', error);

    // Extract detailed error information
    if (error.response) {
      console.error('Error response:', error.response.data);
      console.error('Error status:', error.response.status);

      // Throw a more detailed error
      const message = error.response.data?.message || error.response.data?.Message || error.message;
      throw new Error(message);
    }

    throw error;
  }
};

/**
 * Fetch instrument sample data for the raw data table
 */
export const fetchInstrumentSampleData = async (request: FetchSampleDataRequest): Promise<InstrumentSampleData[]> => {
  try {
    const response = await apiClient.post<ServiceResponse<InstrumentSampleData[]>>(
      `/Analysis/FetchInstrumentSampleData`,
      request
    );
    return response.data?.data || [];
  } catch (error) {
    console.error('Error fetching instrument sample data:', error);
    throw error;
  }
};
