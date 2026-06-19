// src/models/types/labAssets.ts
// Type definitions for laboratory assets and instruments

/**
 * Instrument Peripheral
 *
 * EXCEPTION TO STANDARD PATTERN:
 * 1. This entity uses a unique constraint (InstrumentId, PeripheralType)
 * 2. HARD DELETE IMPLEMENTATION: Unlike most other configuration objects that use soft delete
 *    with an Active flag, this entity supports permanent deletion
 * 3. CLIENT IMPLEMENTATION REQUIREMENTS:
 *    - UI should display delete controls for these items
 *    - No "Active" filtering should be applied (no Active property exists)
 *    - Client should confirm with users that deletion is permanent
 *    - When items are removed from the list on client side, they will be permanently deleted in database
 */
export interface InstrumentPeripheralRs {
  /** Primary Key. No display, no edit */
  instrumentPeripheralId: number;

  /**
   * Foreign key to parent. No display, no edit.
   * @validation unique constraint on InstrumentId and PeripheralType
   */
  instrumentId: number;

  /**
   * Lab asset assigned as a peripheral
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.DurableLabAssets
   */
  durableLabAssetId: number | null;

  /**
   * Type of peripheral
   * @validation unique constraint on InstrumentId and PeripheralType
   * @ui Combobox control. Choices come from AdminSelectors.PeripheralTypes.
   *     As a combobox, the user can enter something that is not one of the choices.
   * @maxLength 250
   */
  peripheralType: string | null;

  // No active flag per backend exception
}

/**
 * Instrument Calibration Record
 *
 * Tracks calibration events for instruments with user attestation,
 * electronic signature, and supporting documentation.
 *
 * IMMUTABLE RECORD: Once created, calibration records cannot be edited
 * to maintain audit trail integrity.
 */
export interface InstrumentCalibrationRs {
  /** Primary Key. No display, no edit */
  instrumentCalibrationId: number;

  /** Foreign key to parent instrument. No display, no edit */
  instrumentId: number;

  /**
   * Date and time when calibration was completed
   * @validation Required
   * @ui DateTime picker
   */
  calibrationDate: Date | string;

  /**
   * Correlation coefficient (R² value) from calibration
   * @validation Required, must be between 0 and 1
   */
  correlationCoefficient: number;

  /**
   * User who performed the calibration
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.userLabs
   */
  performedByUserId: number;

  /** Display name of user who performed calibration (for UI) */
  performedByName?: string;

  /**
   * Electronic signature name typed by user
   * @validation Required
   * @maxLength 250
   */
  electronicSignatureName: string;

  /**
   * User's attestation text affirming calibration validity
   * @validation Required
   */
  affirmationText: string;

  /**
   * Date and time when this record was created
   * @ui Display only
   */
  recordedDateTime: Date | string;

  /**
   * User who entered this calibration record
   * @ui Display only
   */
  recordedByUserId: number;

  /** Display name of user who recorded the calibration (for UI) */
  recordedByName?: string;

  /** Associated documents uploaded with this calibration */
  documents: LabDocumentRs[];
}

/**
 * Request to add a new instrument calibration
 */
export interface AddInstrumentCalibrationRequest {
  instrumentId: number;
  calibrationDate: string;
  correlationCoefficient: number;
  performedByUserId: number;
  electronicSignatureName: string;
  affirmationText: string;
  labId: number;
  documents: DocumentUploadRequest[];
}

/**
 * Laboratory instrument
 */
export interface InstrumentRs {
  /** Primary Key. No display, no edit */
  instrumentId: number;

  /** Foreign key to parent. No display, no edit */
  instrumentTypeId: number;

  /**
   * Name of the instrument
   * @validation Required, unique for all Names
   * @maxLength 150
   */
  name: string | null;

  /**
   * Last preventative maintenance date
   * @ui Date part only
   */
  lastPM?: Date | string | null;

  /**
   * Next preventative maintenance date
   * @ui Date part only
   */
  nextPm?: Date | string | null;

  /** Whether the instrument is out of service */
  outOfService: boolean;

  /**
   * Software version of the instrument
   * @maxLength 100
   */
  softwareVersion?: string | null;

  /**
   * Firmware version of the instrument
   * @maxLength 100
   */
  firmwareVersion?: string | null;

  /**
   * Whether the instrument is active
   * @default true (for new records)
   */
  active?: boolean;

  /** Collection of peripherals associated with this instrument */
  instrumentPeripheralRss: InstrumentPeripheralRs[];
}

/**
 * Instrument Type Analyte
 *
 * EXCEPTION TO STANDARD PATTERN:
 * 1. This entity uses a composite key (InstrumentTypeId, AnalyteAlias) instead of a
 *    single primary key ID field
 * 2. HARD DELETE IMPLEMENTATION: Unlike most other configuration objects that use soft delete
 *    with an Active flag, this entity supports permanent deletion
 * 3. CLIENT IMPLEMENTATION REQUIREMENTS:
 *    - UI should display delete controls for these items
 *    - No "Active" filtering should be applied (no Active property exists)
 *    - Client should confirm with users that deletion is permanent
 *    - When items are removed from the list on client side, they will be permanently deleted in database
 */
export interface InstrumentTypeAnalyteRs {
  /**
   * Foreign key to parent instrument type
   * @ui No display, no edit.
   */
  instrumentTypeId: number;

  /**
   * Foreign key to analyte
   * @validation Required, unique constraint with instrumentTypeId and analyteAlias
   * @ui Dropdown control. Use AdminSelectors.Compounds
   */
  analyteId: number | null;

  /**
   * Alias name for the analyte specific to this instrument type
   * @validation Required
   * @maxLength 150
   */
  analyteAlias: string;

  /** Display name of the analyte (UI only, not persisted) */
  analyteName?: string;

  // No active flag per backend exception
}

/**
 * Instrument Type
 */
export interface InstrumentTypeRs {
  /** Primary Key. No display, no edit */
  instrumentTypeId: number;

  /**
   * Name of the instrument type
   * @validation Required, unique in the list
   * @maxLength 150
   */
  name: string | null;

  /**
   * Type of measurement performed by this instrument
   * @validation Required
   * @maxLength 150
   */
  measurementType: string;

  /**
   * Folder path where instrument data is stored
   * @validation Required
   * @maxLength 250
   */
  dataFolder: string;

  /** Threshold for peak area saturation */
  peakAreaSaturationThreshold: number | null;

  /**
   * Type of file parser used for instrument data files
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.InstrumentFileParserTypes
   */
  instrumentFileParser: string | null;

  /**
   * Whether the instrument type is active
   * @default true (for new records)
   */
  active?: boolean;

  /**
   * Laboratory context
   * @validation Required for API calls
   */
  labId: number;

  /** Collection of instruments of this type */
  instrumentRss: InstrumentRs[];

  /** Collection of analytes associated with this instrument type */
  instrumentTypeAnalyteRss: InstrumentTypeAnalyteRs[];
}

/**
 * LabAssetVendorRs
 * 
 * Represents a vendor for laboratory assets in the system.
 * 
 * API Endpoints:
 * - GET: /api/admin/FetchLabAssetVendorRss/{labId}
 * - PUT: /api/admin/UpsertLabAssetVendorRss/{labId}
 */
export interface LabAssetVendorRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  labAssetVendorId: number;

  /**
   * Name of the vendor
   * @validation Required, must be unique within lab
   * @maxLength 250
   */
  name: string;

  /**
   * Primary address line
   * @maxLength 250
   */
  address1: string | null;

  /**
   * Secondary address line
   * @maxLength 250
   */
  address2: string | null;

  /**
   * City
   * @maxLength 250
   */
  city: string | null;

  /**
   * State or province
   * @maxLength 250
   */
  state: string | null;

  /**
   * Postal/ZIP code
   * @maxLength 250
   * @format Should follow postal code format
   */
  postalCode: string | null;

  /**
   * Country
   * @maxLength 250
   */
  country: string | null;

  /**
   * Phone number
   * @maxLength 250
   */
  phone: string | null;

  /**
   * Fax number
   * @maxLength 250
   */
  fax: string | null;

  /**
   * Primary contact name
   * @maxLength 250
   */
  contactName: string | null;

  /**
   * Email address
   * @validation Valid email format when provided
   * @maxLength 250
   */
  email: string | null;

  /**
   * Website URL
   * @maxLength 250
   */
  website: string | null;

  /**
   * Vendor status
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.labAssetVendorStatus
   */
  status: string;

  /**
   * Whether the vendor is active
   * @default true (for new records)
   */
  active: boolean;

  /**
   * Laboratory context
   * @validation Required for API calls
   */
  labId: number;
}

/**
 * PurchasedReagentLabAssetRs
 * 
 * Represents a purchased reagent lab asset (inventory item) in the system.
 * Tracks individual reagent purchases with vendor, receiving, and storage information.
 * 
 * API Endpoints:
 * - GET: /api/admin/FetchPurchasedReagentLabAssetRss/{labId}
 * - PUT: /api/admin/UpsertPurchasedReagentLabAssetRss/{labId}
 */
export interface PurchasedReagentLabAssetRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  purchasedReagentLabAssetId: number;

  /**
   * NCTL identifier - unique identifier for this lab asset
   * @validation Required, max length 50, must be unique across all lab assets
   */
  nctlId: string;

  /**
   * Foreign key to LabAssetType
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.labAssetTypes filtered by AssetType = PurchasedReagent
   */
  labAssetTypeId: number;

  /**
   * Display name of the lab asset type (for UI purposes)
   */
  labAssetTypeName?: string;

  /**
   * Date when this asset becomes effective
   * @validation Required
   * @ui Date picker
   */
  effectiveOn: Date | string;

  /**
   * Current status of the reagent
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.reagentDispositions
   */
  status: string;

  /**
   * Expiration date of the reagent
   * @ui Date picker
   */
  expiresOn?: Date | string | null;

  /**
   * Purchase order number
   * @maxLength 250
   */
  purchaseOrder?: string | null;

  /**
   * Manufacturer name
   * @maxLength 250
   */
  manufacturer?: string | null;

  /**
   * Manufacturer part number
   * @maxLength 250
   */
  partNumber?: string | null;

  /**
   * Standard solvent used
   * @maxLength 250
   */
  standardSolvent?: string | null;

  /**
   * Concentration value
   * @ui Numeric input with decimal support
   */
  concentration?: number | null;

  /**
   * Concentration unit of measure
   * @maxLength 50
   */
  concUoM?: string | null;

  /**
   * Quantity value
   * @ui Numeric input with decimal support
   */
  quantity?: number | null;

  /**
   * Quantity unit of measure
   * @maxLength 50
   */
  quantityUoM?: string | null;

  /**
   * Unit size value
   * @ui Numeric input with decimal support
   */
  unitSize?: number | null;

  /**
   * Unit size unit of measure
   * @maxLength 50
   */
  unitSizeUoM?: string | null;

  /**
   * Date when the reagent was received
   * @ui Date picker
   */
  receivedOn?: Date | string | null;

  /**
   * User who received the reagent
   * @ui Dropdown control. Choices come from AdminSelectors.userLabs (users with access to current lab)
   */
  receivedById?: number | null;

  /**
   * Display name of the user who received the reagent (for UI purposes)
   */
  receivedByName?: string | null;

  /**
   * Additional notes about the reagent
   * @ui Textarea
   */
  notes?: string | null;

  /**
   * Lot number from manufacturer
   * @maxLength 250
   */
  lotNumber?: string | null;

  /**
   * Storage location within the lab
   * @maxLength 250
   */
  storageLocation?: string | null;

  /**
   * Storage conditions required
   * @maxLength 250
   */
  storageConditions?: string | null;

  /**
   * Vendor who supplied this reagent
   * @ui Dropdown control. Choices come from AdminSelectors.labAssetVendors
   */
  labAssetVendorId?: number | null;

  /**
   * Display name of the vendor (for UI purposes)
   */
  labAssetVendorName?: string | null;

  /**
   * Whether the asset is active
   * @default true (for new records)
   */
  active: boolean;

  /**
   * Laboratory context
   * @validation Required for API calls
   */
  labId: number;

  /**
   * Collection of reference standard concentrations
   * Only populated when the associated LabAssetType has referenceStandard=true
   */
  referenceStandardConcentrationRss?: ReferenceStandardConcentrationRs[];

}

/**
 * ReferenceStandardConcentrationRs
 * 
 * Represents concentration information for reference standard compounds.
 * Used for purchased reagents that are reference standards.
 * 
 * Note: This is a child entity of PurchasedReagentLabAsset and supports hard delete
 * for records that haven't been persisted (negative IDs).
 */
export interface ReferenceStandardConcentrationRs {
  /**
   * Primary key identifier, no display, no edit
   */
  referenceStandardConcentrationId: number;
  
  /**
   * Foreign key to parent. No display, no edit.
   */
  purchasedReagentLabAssetId: number;
  
  /**
   * Foreign key to compound. No display, no edit.
   */
  referenceStandardCompoundId: number;
  
  /**
   * For display only, no edit.
   * CAS registry number of the standard compound
   */
  standardCas: string;

  /**
   * Compound name for display purposes, no edit.
   */
  standardCompound: string;
  
  /**
   * For display only, no edit.
   * CAS registry number of the target compound
   */
  targetCas: string;
  
  /**
   * For display only, no edit.
   * Name of the target compound
   */
  targetCompound: string;

  /**
   * For display only, no edit.
   * Units of measure for the concentration
   */
  unitsOfMeasure: string | null;

  /**
   * Chromatographic purity percentage
   * @validation Optional, but if provided must be between 0-100
   */
  chromatographicPurity: number | null;

  /**
   * Measured concentration value
   * @validation Optional, but if provided must be greater than 0
   */
  measuredConcentration: number | null;

  /**
   * Whether the concentration is active
   * @default true (for new records)
   */
  active: boolean;
}

/**
 * PreparedReagentLabAssetRs
 * 
 * Represents a prepared reagent lab asset (reagent created/prepared in the lab) in the system.
 * These are reagents that have been mixed or prepared according to lab procedures.
 * 
 * API Endpoints:
 * - GET: /api/admin/FetchPreparedReagentLabAssetRss/{labId}
 * - PUT: /api/admin/UpsertPreparedReagentLabAssetRss/{labId}
 */
export interface PreparedReagentLabAssetRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  preparedReagentLabAssetId: number;

  /**
   * NCTL identifier - unique identifier for this lab asset
   * @validation Required, max length 50, must be unique across all lab assets
   */
  nctlId: string;

  /**
   * Foreign key to LabAssetType
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.labAssetTypes filtered by AssetType = PreparedReagent
   */
  labAssetTypeId: number;

  /**
   * Display name of the lab asset type (for UI purposes)
   */
  labAssetTypeName?: string;

  /**
   * Date when this asset becomes effective
   * @validation Required
   * @ui Date picker
   */
  effectiveOn: Date | string;

  /**
   * Current status of the reagent
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.reagentDispositions
   */
  status: string;

  /**
   * Expiration date of the reagent
   * @ui Date picker
   */
  expiresOn?: Date | string | null;

  /**
   * Reagent Prep Log Batch ID that created this prepared reagent
   * Links to the batch preparation process
   */
  reagentPrepLogBatchId?: number | null;

  /**
   * Display name of the reagent prep log batch (for UI purposes)
   */
  reagentPrepLogBatchName?: string | null;

  /**
   * Whether the asset is active
   * @default true (for new records)
   */
  active: boolean;

  /**
   * Laboratory context
   * @validation Required for API calls
   */
  labId: number;
}

/**
 * ReferenceStandardCompoundRs
 * 
 * Represents a compound within a reference standard for laboratory assets.
 * Only applicable when parent LabAssetType has AssetType='PurchasedReagent' and ReferenceStandard=true.
 * 
 * Validation Rules:
 * - StandardCas: Required, max 150 characters
 * - StandardName: Required, max 150 characters
 * - NominalConcentration: Required, must be greater than 0
 * - MixturePercent: Optional, must be 0-100 if provided
 * - Unique constraint: (LabAssetTypeId, AnalyteId)
 */
export interface ReferenceStandardCompoundRs {
    /**
     * Primary key identifier (no display, not editable)
     */
    referenceStandardCompoundRsId: number;

    /**
     * Foreign key to parent LabAssetType (no display, not editable)
     */
    labAssetTypeId: number;

    /**
     * CAS registry number for the standard
     * @validation Required
     * @maxLength 150
     */
    standardCas: string;

    /**
     * Name of the standard compound
     * @validation Required
     * @maxLength 150
     */
    standardName: string;

    /**
     * Nominal concentration of the compound
     * @validation Required, must be greater than 0
     */
    nominalConcentration: number | null;

    /**
     * Percentage of compound in mixture
     * @validation Optional, must be between 0-100
     */
    mixturePercent: number | null;

    /**
     * Associated analyte
     * @validation Unique constraint with labAssetTypeId
     * @ui Dropdown control. Choices come from AdminSelectors.compounds
     */
    analyteId: number | null;

    /**
     * Whether the compound is active
     * @default true (for new records)
     */
    active: boolean;
}

/**
 * ReferenceStandardCompoundRs
 * 
 * Represents a compound within a reference standard for laboratory assets.
 * Only applicable when parent LabAssetType has AssetType='PurchasedReagent' and ReferenceStandard=true.
 * 
 * Validation Rules:
 * - StandardCas: Required, max 150 characters
 * - StandardName: Required, max 150 characters
 * - NominalConcentration: Required, must be greater than 0
 * - MixturePercent: Optional, must be 0-100 if provided
 * - Unique constraint: (LabAssetTypeId, AnalyteId)
 */
export interface ReferenceStandardCompoundRs {
    /**
     * Primary key identifier (no display, not editable)
     */
    referenceStandardCompoundRsId: number;

    /**
     * Foreign key to parent LabAssetType (no display, not editable)
     */
    labAssetTypeId: number;

    /**
     * CAS registry number for the standard
     * @validation Required
     * @maxLength 150
     */
    standardCas: string;

    /**
     * Name of the standard compound
     * @validation Required
     * @maxLength 150
     */
    standardName: string;

    /**
     * Nominal concentration of the compound
     * @validation Required, must be greater than 0
     */
    nominalConcentration: number | null;

    /**
     * Percentage of compound in mixture
     * @validation Optional, must be between 0-100
     */
    mixturePercent: number | null;

    /**
     * Associated analyte
     * @validation Unique constraint with labAssetTypeId
     * @ui Dropdown control. Choices come from AdminSelectors.compounds
     */
    analyteId: number | null;

    /**
     * Whether the compound is active
     * @default true (for new records)
     */
    active: boolean;
}

/**
* LabAssetTypeRs
*
* Represents a laboratory asset type (catalog/SKU-like master record) in the system.
* Defines specifications for different categories of lab assets.
*
* API Endpoints:
* - GET: /api/admin/FetchLabAssetTypeRss/{labId}
* - PUT: /api/admin/UpsertLabAssetTypeRss/{labId}
*/
export interface LabAssetTypeRs {
    /**
     * Primary key identifier (no display, not editable)
     */
    labAssetTypeId: number;

    /**
     * Main category classification
     * @validation Required, part of unique constraint with subCategory, subSubCategory, assetType
     * @maxLength 250
     */
    category: string;

    /**
     * Sub-category classification
     * @validation Part of unique constraint with category, subSubCategory, assetType
     * @maxLength 250
     */
    subCategory: string | null;

    /**
     * Sub-sub-category classification
     * @validation Part of unique constraint with category, subCategory, assetType
     * @maxLength 250
     */
    subSubCategory: string | null;

    /**
     * Specifications (PO numbers, SOP references, etc.)
     * @maxLength 250
     */
    specification: string | null;

    /**
     * Storage condition requirements
     * @maxLength 250
     */
    storageConditions: string | null;

    /**
     * Type of asset (PurchasedReagent, PreparedReagent, DurableAsset)
     * @validation Required, part of unique constraint
     * @ui Dropdown control. Choices come from AdminSelectors.assetTypes
     */
    assetType: string;

    /**
     * Whether this is a reference standard
     * @default false
     */
    referenceStandard: boolean;

    /**
     * Unit of measure for concentration
     * @maxLength 250
     */
    concentrationUoM: string | null;

    /**
     * Date when this asset type becomes effective
     * @validation Required
     * @ui Date picker
     */
    effectiveOn: Date | string;

    /**
     * Whether the asset type is active
     * @default true (for new records)
     */
    active: boolean;

    /**
     * Laboratory context
     * @validation Required for API calls
     */
    labId: number;

    /**
     * Collection of reference standard compounds
     * @validation Only allowed when assetType='PurchasedReagent' and referenceStandard=true
     * @validation Each analyteId must be unique within the collection
     */
    referenceStandardCompoundRss: ReferenceStandardCompoundRs[];
}

/**
 * Document/Attachment types following Blazor patterns
 */

/**
 * Document folder information
 */
/**
 * Lab document response - matches backend LabDocumentRs
 */
export interface LabDocumentRs {
  /** Document ID */
  labDocumentId: number;
  /** Document name */
  name: string;
  /** Folder name for organization */
  folder: string;
  /** Document type category */
  documentType: string;
  /** Document format type */
  docFormatType: string;
  /** Entity type this document belongs to */
  entityType: 'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument';
  /** Entity ID this document belongs to */
  entityId: number;
  /** Name of the bound entity */
  entityName: string;
  /** Whether document is active */
  active: boolean;
  /** Lab ID for context */
  labId: number;
  /** Document versions with file information */
  versions: LabDocumentVersionRs[];
}

/**
 * Document version information - matches backend LabDocumentVersionRs
 */
export interface LabDocumentVersionRs {
  /** Version identifier */
  labDocumentVersionId: number;
  /** Parent document ID */
  labDocumentId: number;
  /** Version string */
  version: string;
  /** Effective date of this version */
  effectiveOn: string;
  /** File storage ID for download */
  fileStorageId: number;
  /** Whether this version is active */
  active: boolean;
  /** Original filename */
  fileName: string;
  /** File size in bytes */
  fileSize: number;
}

/**
 * File upload request for documents - matches backend DocumentUploadRequest
 */
export interface DocumentUploadRequest {
  /** Type of entity */
  entityType: 'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument';
  /** ID of the entity */
  entityId: number;
  /** Folder name for organization */
  folder: string;
  /** Document type category */
  documentType: string;
  /** Document name */
  name: string;
  /** Version string */
  version: string;
  /** Effective date */
  effectiveOn: string;
  /** File content as base64 */
  fileContent: string;
  /** Original filename */
  fileName: string;
  /** Lab ID for context */
  labId: number;
}

/**
 * Request for creating document folders - matches backend CreateFolderRequest
 */
export interface CreateFolderRequest {
  /** Type of entity */
  entityType: 'LabAssetType' | 'LabAsset' | 'InstrumentType' | 'Instrument';
  /** ID of the entity */
  entityId: number;
  /** Folder name */
  folderName: string;
  /** Document type category */
  documentType: string;
}

/**
 * Request for updating document effective dates - matches backend UpdateEffectiveDateRequest
 */
export interface UpdateEffectiveDateRequest {
  /** Document version ID */
  labDocumentVersionId: number;
  /** New effective date */
  effectiveOn: string;
}

/**
 * DurableLabAssetRs
 * 
 * Represents a durable lab asset (equipment that requires calibration) in the system.
 * These are physical equipment items like balances, pipettes, instruments, etc.
 * 
 * API Endpoints:
 * - GET: /api/admin/FetchDurableLabAssetRss/{labId}
 * - PUT: /api/admin/UpsertDurableLabAssetRss/{labId}
 */
export interface DurableLabAssetRs {
  /**
   * Primary key identifier (no display, not editable)
   */
  durableLabAssetId: number;

  /**
   * NCTL identifier - unique identifier for this lab asset
   * @validation Required, max length 50, must be unique across all lab assets
   * @ui Standard text input
   */
  nctlId: string;

  /**
   * Foreign key to LabAssetType
   * @validation Required
   * @ui Dropdown control. Choices come from AdminSelectors.LabAssetTypes filtered by AssetType = DurableAsset
   */
  labAssetTypeId: number;

  /**
   * Display name of the lab asset type (for UI purposes)
   */
  labAssetTypeName: string;

  /**
   * Date when this asset becomes effective
   * @validation Required
   * @ui Date picker
   */
  effectiveOn: Date;

  /**
   * Whether the asset is out of service
   * @ui Checkbox control
   */
  outOfService: boolean;

  /**
   * Date when this asset was last calibrated
   * @ui Date picker
   */
  lastCalibratedOn: Date | null;

  /**
   * Date when this asset needs next calibration
   * @ui Date picker
   */
  nextCalibrationOn: Date | null;

  /**
   * Date when this asset was purchased
   * @ui Date picker
   */
  purchasedOn: Date | null;

  /**
   * Date when this asset should be retired
   * @ui Date picker
   */
  retireOn: Date | null;

  /**
   * Physical location of the asset
   * @maxLength 250
   * @ui Standard text input
   */
  location: string | null;

  /**
   * Manufacturer name
   * @maxLength 250
   * @ui Standard text input
   */
  manufacturer: string | null;

  /**
   * Model information
   * @maxLength 250
   * @ui Standard text input
   */
  model: string | null;

  /**
   * Serial number
   * @maxLength 250
   * @ui Standard text input
   */
  serialNr: string | null;

  /**
   * User responsible for calibration coordination
   * @ui Dropdown control. Choices come from AdminSelectors.UserLabs (users with NBCalibrationCoordinator role)
   */
  calibrationCoordinatorId: number | null;

  /**
   * Display name of the calibration coordinator (for UI purposes)
   */
  calibrationCoordinatorName: string | null;

  /**
   * User who owns this asset
   * @ui Dropdown control. Choices come from AdminSelectors.UserLabs (users with NBAssetOwner role)
   */
  assetOwnerId: number | null;

  /**
   * Display name of the asset owner (for UI purposes)
   */
  assetOwnerName: string | null;

  /**
   * Whether the asset is active
   * @default true (for new records)
   */
  active: boolean;

  /**
   * Laboratory context
   * @validation Required for API calls
   */
  labId: number;
}

