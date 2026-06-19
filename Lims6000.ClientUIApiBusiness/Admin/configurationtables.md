# Configuration Tables Documentation

## Overview
Configuration tables in the LIMS6000 system provide flexible, lab-specific settings that control system behavior without requiring code changes. These tables enable multi-tenant configuration management while maintaining data integrity and consistency.

## dbEnum Table

### Purpose
The dbEnum table serves as a **dynamic enumeration system** that allows each laboratory to define their own dropdown values for various system features. Unlike hard-coded enums in the application code, dbEnum provides:

- **Lab-specific configurations**: Each lab can have different dropdown options
- **Runtime flexibility**: Values can be added/modified without code changes
- **Type safety**: Values are grouped by enum type for organization
- **Soft deletion**: Values can be deactivated rather than deleted

### Table Structure
```sql
dbEnum
├── dbEnumId (int) - Primary key
├── Name (string, 150) - The display value in dropdowns
├── Enum (string, 150) - The enum type/category
├── LabId (int) - Foreign key to Lab table
├── Active (bool) - Soft delete flag
└── [Unique constraint on (Name, Enum, LabId)]
```

### Key Enum Types - Detailed Usage

The system defines seven primary enum types as static constants in the `DBEnum` class. Each serves a specific purpose in the LIMS workflow:

#### 1. **ConcUomPurchaseReagentEnum** - Concentration Units for Purchased Reagents
- **Purpose**: Defines units of measurement for reagent concentrations
- **Common Values**: mg/mL, µg/µL, g/L, M (molar), mM (millimolar), % (percent)
- **Used In**: 
  - `PurchasedReagentLabAsset.ConcUoM` field
  - Purchased Reagent management screens
  - Reference Standard concentration calculations
- **Business Context**: Critical for accurate dilution calculations and ensuring proper reagent preparation

#### 2. **QuantityUoMPurchasedReagent** - Quantity Units for Purchased Reagents
- **Purpose**: Defines units for measuring reagent quantities/volumes
- **Common Values**: mL, L, µL, g, kg, mg
- **Used In**:
  - `PurchasedReagentLabAsset.QuantityUoM` field
  - Inventory tracking and management
  - Reagent consumption calculations
- **Business Context**: Tracks inventory levels and helps calculate when to reorder

#### 3. **UnitSizeUoMPurchasedReagent** - Container Size Units
- **Purpose**: Defines units for reagent container sizes
- **Common Values**: mL, L, g, kg, vials, bottles, packs
- **Used In**:
  - `PurchasedReagentLabAsset.UnitSizeUoM` field
  - Purchase order specifications
  - Vendor catalog integration
- **Business Context**: Standardizes how reagents are ordered from suppliers

#### 4. **StoreConditionsPurchasedReagent** - Storage Conditions
- **Purpose**: Defines temperature and environmental storage requirements
- **Common Values**: 
  - "-80°C Freezer"
  - "-20°C Freezer"
  - "2-8°C Refrigerated"
  - "Room Temperature (15-25°C)"
  - "Controlled Room Temperature"
  - "Desiccator"
  - "Flammables Cabinet"
- **Used In**:
  - `PurchasedReagentLabAsset.StorageConditions` field
  - Storage compliance tracking
  - Stability monitoring
- **Business Context**: Ensures reagents are stored properly to maintain integrity and comply with regulations

#### 5. **LocationPurchasedReagent** - Physical Storage Locations
- **Purpose**: Defines specific locations within the laboratory
- **Common Values**:
  - "Lab A - Freezer 1"
  - "Lab B - Chemical Storage"
  - "Stockroom - Shelf 3"
  - "Cold Room - Rack 2"
  - "Flammables Cabinet A"
- **Used In**:
  - `PurchasedReagentLabAsset.StorageLocation` field
  - Inventory location tracking
  - Lab asset audits
- **Business Context**: Enables quick location of reagents and supports inventory audits

#### 6. **LabDocumentTypeSlug** - Document Type Categories
- **Purpose**: Categorizes laboratory documentation
- **Common Values**:
  - "sop" - Standard Operating Procedures
  - "validation" - Validation documents
  - "certificate" - Certificates of Analysis
  - "manual" - Equipment manuals
  - "training" - Training materials
  - "audit" - Audit reports
- **Used In**:
  - `LabDocument.DocumentType` field
  - Document management system
  - Compliance tracking
  - Version control for lab procedures
- **Business Context**: Organizes documentation for regulatory compliance and quality management

#### 7. **NBInstrumentPeripheralTypeSlug** - Instrument Peripheral Types
- **Purpose**: Categorizes equipment accessories and peripherals
- **Common Values**:
  - "autosampler" - Automated sample handlers
  - "detector" - Various detector types
  - "pump" - Pumping systems
  - "column" - Chromatography columns
  - "software" - Control software
  - "datalogger" - Data acquisition systems
- **Used In**:
  - `InstrumentPeripheral.PeripheralType` field
  - Instrument configuration management
  - Equipment maintenance tracking
  - Method development documentation
- **Business Context**: Tracks instrument configurations for method reproducibility and maintenance scheduling

### Usage Pattern

#### 1. Fetching Values for Dropdowns
The `SelectorService` provides a method to fetch dbEnum values for a specific type:

```csharp
// Fetch all storage conditions for a lab
var storageConditions = await selectorService.DBEnums(
    labId: 1001, 
    enumName: "StoreConditionsPurchasedReagent",
    orderByKey: true,
    isFirstElementBlank: false
);
```

This returns a `SelectorVm` containing key-value pairs where:
- **Key**: The Name field (display value)
- **Value**: The dbEnumId (for database references)

#### 2. Admin Management Interface
Administrators can manage dbEnum values through the UI at `/client/admin/basic-tables/dbenums`:

- **View all enum values** grouped by type
- **Add new values** with temporary negative IDs
- **Edit existing values** (maintaining uniqueness)
- **Filter by enum type** for easier management
- **Bulk save changes** to persist all modifications

#### 3. Validation Rules
- **Uniqueness**: Name must be unique within the same Enum type and Lab
- **Required fields**: Both Name and Enum are required
- **Lab context**: Each value is scoped to a specific laboratory
- **No hard deletion**: Existing records cannot be deleted, only deactivated

### Implementation Example: Purchased Reagent Management

When managing purchased reagents, the system uses multiple dbEnum types to populate dropdowns:

```csharp
// In LabAssetService.cs
var concUoMSelector = await selectorService.DBEnums(labId, DBEnum.ConcUomPurchaseReagentEnum, true, false);
var quantityUoMSelector = await selectorService.DBEnums(labId, DBEnum.QuantityUoMPurchasedReagent, true, false);
var storageConditions = await selectorService.DBEnums(labId, DBEnum.StoreConditionsPurchasedReagent, true, false);
var storageLocations = await selectorService.DBEnums(labId, DBEnum.LocationPurchasedReagent, true, false);
```

These selectors are then passed to the UI to populate dropdown controls, ensuring that each lab sees only their configured options.

### Benefits

1. **Multi-tenancy Support**: Each lab maintains its own set of values
2. **No Code Changes Required**: New dropdown options can be added through the UI
3. **Data Integrity**: Unique constraints prevent duplicate values
4. **Audit Trail**: Soft deletion preserves historical data
5. **Type Organization**: Enum types group related values together
6. **Performance**: Values are cached and efficiently queried

### Security Considerations

- **Lab Isolation**: Labs cannot see or modify other labs' enum values
- **Role-Based Access**: Only administrators can modify dbEnum values
- **Validation**: All changes are validated before persistence
- **Referential Integrity**: Values referenced by other tables cannot be deleted

### Best Practices

1. **Naming Conventions**: Use clear, descriptive names for enum types
2. **Documentation**: Document new enum types in the code where they're defined
3. **Migration**: When adding new enum types, consider providing default values
4. **Consistency**: Use the same enum type name throughout the codebase
5. **Validation**: Always validate that selected values exist in the database

## Other Configuration Tables - Detailed Analysis

While dbEnum provides dynamic dropdown values, the LIMS system includes numerous specialized configuration tables that define the core operational structure of each laboratory:

### 1. **TestCategory** - Testing Service Categories
- **Purpose**: Defines broad categories of testing services offered by the laboratory
- **Table Structure**:
  - `TestCategoryId` (int) - Primary key
  - `Name` (string, 50) - Category name
  - `Description` (string, 250) - Detailed description
  - `StateId` (int) - State-level configuration
  - `CcTestPackageId` (int?) - Confident Cannabis integration ID
  - `Active` (bool) - Soft delete flag
- **Used In**:
  - Sample receiving to determine testing requirements
  - NeededBy table for turnaround time configuration
  - Reporting and compliance tracking
- **Common Values**: "Potency", "Microbials", "Pesticides", "Heavy Metals", "Mycotoxins", "Terpenes"
- **Business Context**: Organizes testing services for regulatory compliance and client ordering

### 2. **Panel & PanelGroup** - Test Panel Configurations
- **Purpose**: Defines specific test panels (collections of analytes) that can be performed
- **Panel Table Structure**:
  - `PanelId` (int) - Primary key
  - `Name` (string, 150) - Panel display name
  - `Slug` (string, 10) - Short identifier
  - `PanelType` (enum) - Type of testing (Cannabinoid, Pesticides, etc.)
  - `PanelGroupId` (int?) - Parent group reference
  - `LabId` (int) - Lab-specific configuration
  - `SignificantDigits` (int) - Result precision
  - `ScaleFactor` (double) - Result scaling
  - `Units` (string) - Result units
  - `Price` (decimal?) - Panel pricing
  - `Active` (bool) - Soft delete flag
- **PanelGroup Structure**:
  - Groups related panels together
  - Hierarchical organization
  - Lab-specific groupings
- **Used In**:
  - Sample testing workflows
  - Result entry and calculation
  - COA (Certificate of Analysis) generation
  - Pricing and invoicing
- **Business Context**: Core of laboratory testing capabilities and method definitions

### 3. **ItemType & ItemCategory** - Product Classification
- **Purpose**: Classifies types of products/samples that can be tested
- **ItemType Structure**:
  - `ItemTypeId` (int) - Primary key
  - `Name` (string, 250) - Type name (e.g., "Cannabis Products")
  - `StateId` (int) - State regulations
  - `ReportPercent` (bool) - Result reporting format
  - `Active` (bool) - Soft delete flag
- **ItemCategory Structure**:
  - `ItemCategoryId` (int) - Primary key
  - `Name` (string, 150) - Category name
  - `ItemTypeId` (int) - Parent type
  - `SuppressQfQn` (bool) - Quality flag suppression
  - `SuppressLimits` (bool) - Limit suppression
  - `CcSampleTypeId` (int?) - External system mapping
- **Used In**:
  - Sample registration and categorization
  - Determining applicable test requirements
  - Regulatory compliance rules
- **Common Categories**: "Flower", "Concentrate", "Edible", "Topical", "Tincture"
- **Business Context**: Ensures proper testing protocols based on product type

### 4. **NavMenuItem** - Dynamic Navigation System
- **Purpose**: Database-driven navigation menu structure
- **Table Structure**:
  - `NavMenuItemId` (int) - Primary key
  - `MenuKey` (enum) - Menu location identifier
  - `Name` (string, 50) - Display name
  - `Slug` (string, 50) - URL slug
  - `Url` (string, 250) - Navigation URL
  - `Icon` (string, 500) - Icon identifier
  - `Order` (int) - Display order
  - `ParentItemId` (int?) - Hierarchical parent
  - `LabId` (int) - Lab-specific menus
  - `PageTitle` (string, 250) - Page title
- **Used In**:
  - Rendering application navigation
  - Access control and permissions
  - Dynamic menu customization per lab
- **Business Context**: Allows labs to customize their navigation structure without code changes

### 5. **ControlSampleSpecification** - QC Sample Requirements
- **Purpose**: Defines quality control sample specifications for batch testing
- **Table Structure**:
  - `ControlSampleSpecificationId` (int) - Primary key
  - `ControlSampleType` (enum) - QC sample type
  - `Description` (string, 250) - Specification details
  - `Category` (enum) - Sample category (Blank, Matrix, Neat)
  - `AnalysisType` (enum) - Analysis methodology
  - `QCSource` (enum) - Data source for QC
  - `PassCriteria` (enum) - Pass/fail criteria
  - `QCCondition` (enum) - Conditional requirements
  - `LabId` (int) - Lab-specific QC rules
  - `Active` (bool) - Soft delete flag
- **Control Sample Types**: RBIS, SBIS, ICV, LCS, MS, MSD, DUP, etc.
- **Used In**:
  - Batch quality control validation
  - Ensuring test result reliability
  - Regulatory compliance documentation
- **Business Context**: Critical for maintaining testing accuracy and meeting regulatory QC requirements

### 6. **NeededBy** - Turnaround Time Configuration
- **Purpose**: Defines turnaround time requirements for different test categories
- **Table Structure**:
  - `NeededById` (int) - Primary key
  - `TestCategoryId` (int) - Test category reference
  - `ReceivedDow` (DayOfWeek) - Receipt day
  - `NeededByDow` (DayOfWeek) - Due day
  - `NeededByTime` (string, 5) - Due time (HH:mm)
  - `MicroSelected` (bool?) - Microbial test flag
  - `IsEarlyStart` (bool) - Rush processing
  - `DeadlineType` (enum) - Goal vs. hard deadline
  - `LabId` (int) - Lab-specific rules
- **Used In**:
  - Sample scheduling and prioritization
  - SLA management
  - Client expectations management
- **Business Context**: Ensures samples are processed within regulatory and contractual timeframes

### 7. **PotencyCategory** - Potency Classification Rules
- **Purpose**: Defines categories for potency-based product classification
- **Table Structure**:
  - `PotencyCategoryId` (int) - Primary key
  - `Name` (string, 150) - Category name
  - `Description` (string, 250) - Category description
  - `StateId` (int) - State-specific regulations
  - `Active` (bool) - Soft delete flag
- **Used In**:
  - Product labeling requirements
  - Compliance with state potency limits
  - Result interpretation
- **Common Categories**: "High THC", "Low THC", "CBD Dominant", "Balanced"
- **Business Context**: Ensures products meet state-mandated potency classifications

### 8. **Analyte (Compound)** - Chemical Compounds Database
- **Purpose**: Master list of all testable chemical compounds
- **Table Structure**:
  - `AnalyteId` (int) - Primary key
  - `CAS` (string, 50) - CAS Registry Number
  - `Name` (string, 150) - Compound name
  - `CcCompoundName` (string, 150) - External system name
  - `Active` (bool) - Soft delete flag
- **Related Tables**:
  - `PanelAnalyte` - Links analytes to panels
  - `AnalyteLimit` - Regulatory limits
  - `InstrumentTypeAnalyte` - Instrument capabilities
- **Used In**:
  - Defining what compounds can be tested
  - Result entry and validation
  - Regulatory limit checking
- **Business Context**: Core reference data for all chemical testing

### 9. **FileParser & FileParserField** - Data Import Configuration
- **Purpose**: Configures how to parse instrument data files
- **FileParser Structure**:
  - `FileParserId` (int) - Primary key
  - `Version` (string, 50) - Parser version
  - `FileType` (enum) - File format (CSV, TXT, XLSX)
  - `FieldDelimiter` (enum) - Field separator
  - `SampleMultiplicity` (enum) - Single/multi sample
  - `InstrumentTypeId` (int) - Associated instrument
- **FileParserField Structure**:
  - Field mappings and validation rules
  - Data transformation specifications
  - Required/optional field definitions
- **Used In**:
  - Automated instrument data import
  - Result file processing
  - Data validation and transformation
- **Business Context**: Enables automated data capture from various instrument formats

### 10. **CcSampleCategory & CcSampleType** - External System Mapping
- **Purpose**: Maps internal categories to Confident Cannabis system
- **CcSampleCategory Structure**:
  - `CcId` (int) - External system ID
  - `Name` (string, 50) - Category name
  - `DefaultCcSampleProductionMethodId` (int) - Production method
- **CcSampleType Structure**:
  - Child types within categories
  - External system synchronization
- **Used In**:
  - Data exchange with Confident Cannabis
  - Regulatory reporting
  - Industry standardization
- **Business Context**: Ensures compatibility with industry-standard cannabis tracking systems

### 11. **ClientPricing** - Custom Pricing Configuration
- **Purpose**: Defines client-specific pricing for panels
- **Table Structure**:
  - `ClientPricingId` (int) - Primary key
  - `ClientId` (int) - Client reference
  - `PanelId` (int) - Panel reference
  - `Value` (decimal?) - Price or discount
  - `IsPercent` (bool) - Percentage vs. fixed price
- **Used In**:
  - Invoice generation
  - Quote preparation
  - Client-specific pricing agreements
- **Business Context**: Enables flexible pricing strategies per client

### Common Patterns Across Configuration Tables

1. **Multi-tenancy**: Most tables include LabId or StateId for data isolation
2. **Soft Deletion**: Active flag instead of hard deletes
3. **Hierarchical Relationships**: Parent-child structures for organization
4. **External Integration**: Mapping fields for third-party systems
5. **Validation Rules**: Unique constraints and required fields
6. **Audit Fields**: Created/Modified timestamps (via BaseModel)
7. **Fetch/Upsert Pattern**: Bulk operations for efficiency

### 12. **Lab & State** - Multi-Tenant Foundation
- **Lab Table Structure**:
  - `LabId` (int) - Primary key
  - `Name` (string, 250) - Lab name
  - `Slug` (string, 10) - Short identifier
  - `LabToken` (Guid) - Unique lab identifier
  - `StateId` (int) - State association
  - `Address` (string, 500) - Physical address
  - `ContactEmail` (string, 50) - Contact email
  - `ContactPhoneNumber` (string, 50) - Contact phone
  - `Code` (string, 30) - Lab code
  - API Keys for integrations (CC, Metrc)
- **State Table Structure**:
  - `StateId` (int) - Primary key
  - `Name` (string, 150) - State name
  - `Abbreviation` (string, 2) - State code
  - `RegulationName` (string, 150) - Regulatory body name
  - `IsDefault` (bool) - Default state flag
  - `IncludeCoaFile` (bool) - COA requirements
- **Business Context**: Foundation of multi-tenancy and regulatory compliance

### 13. **Client & ClientStateLicense** - Customer Management
- **Client Table Structure**:
  - `ClientId` (int) - Primary key
  - `Name` (string, 150) - Legal name
  - `DbaName` (string, 150) - DBA name
  - `ContactFirstName/LastName` - Contact info
  - `Address1/2, City, PostalCode` - Location
  - `Phone/Email` - Contact methods
  - `LabId` (int) - Lab association
  - `CcClientId` (int?) - External system ID
  - `Logo` (byte[]) - Client branding
- **ClientStateLicense Structure**:
  - Links clients to state licenses
  - License numbers and types
  - Expiration tracking
- **Business Context**: Customer relationship management and compliance tracking

### 14. **InstrumentType & Instrument** - Equipment Configuration
- **InstrumentType Structure**:
  - `InstrumentTypeId` (int) - Primary key
  - `Name` (string) - Type name
  - `MeasurementType` (string) - What it measures
  - `DataFolder` (string) - Data location
  - `PeakAreaSaturationThreshold` (int?) - Technical limits
  - `InstrumentFileParser` (enum) - Parser type
  - `LabId` (int) - Lab ownership
- **Instrument Structure**:
  - Individual instruments of each type
  - Serial numbers and calibration
  - Location and status tracking
- **Business Context**: Equipment management and data acquisition configuration

### 15. **PrepBatchSop & AnalyticalBatchSop** - Standard Operating Procedures
- **PrepBatchSop Structure**:
  - `PrepBatchSopId` (int) - Primary key
  - `Name` (string, 150) - SOP name
  - `Sop` (string, 50) - SOP number
  - `Version` (string, 10) - Version control
  - `SopGroup` (string, 50) - Grouping
  - `MaxSamplesPerBatch` (int?) - Batch limits
  - `DefaultDilution` (double?) - Standard dilution
  - `DefaultExtractionVolumeMl` (double?) - Extraction volume
  - `MinWeightG/MaxWeightG` (double?) - Sample weights
  - `LabId` (int) - Lab specific
- **AnalyticalBatchSop Structure**:
  - Similar base structure to PrepBatchSop
  - Links to analytical methods
  - QC requirements per method
- **Business Context**: Standardizes laboratory procedures for consistency and compliance

### 16. **LabAssetType & LabAssetVendor** - Asset Management
- **LabAssetType Structure**:
  - `LabAssetTypeId` (int) - Primary key
  - `Name` (string, 150) - Asset type name
  - `AssetType` (enum) - Category (Durable, Reagent)
  - `LabId` (int) - Lab specific
  - `Active` (bool) - Status
- **LabAssetVendor Structure**:
  - `LabAssetVendorId` (int) - Primary key
  - `Name` (string, 150) - Vendor name
  - `ContactInfo` - Vendor details
  - `LabId` (int) - Lab specific
- **Business Context**: Tracks laboratory assets and supplier relationships

### 17. **ClientLicenseType & ClientLicenseCategory** - License Classifications
- **ClientLicenseType Structure**:
  - `ClientLicenseTypeId` (int) - Primary key
  - `Name` (string, 150) - License type
  - `StateId` (int) - State specific
  - `Active` (bool) - Status
- **ClientLicenseCategory Structure**:
  - Categories of licenses
  - Regulatory requirements
  - Compliance tracking
- **Business Context**: Manages various license types required for cannabis businesses

### 18. **User, Role & Permissions** - Access Control
- **User Structure**:
  - Standard ASP.NET Identity user
  - Email, username, authentication
- **Role Structure**:
  - Role-based access control
  - Hierarchical permissions
- **UserLab Structure**:
  - Links users to labs
  - Lab-specific roles
  - Default lab selection
- **UserLabRole & UserLabPermission**:
  - Lab-specific role assignments
  - Granular permissions per lab
- **Business Context**: Multi-tenant security and access control

### 19. **LabCounter** - Sequence Generation
- **Table Structure**:
  - `LabCounterId` (int) - Primary key
  - `CounterType` (string) - Counter category
  - `CurrentValue` (int) - Current sequence
  - `LabId` (int) - Lab specific
- **Business Context**: Generates unique identifiers for samples, batches, etc.

### 20. **DoCType** - Document of Compliance Types
- **Table Structure**:
  - `DoCTypeId` (int) - Primary key
  - `Name` (string, 150) - Document type
  - `Description` (string) - Details
  - `StateId` (int) - State regulations
- **Business Context**: Compliance documentation requirements

### 21. **Reason** - Standardized Reason Codes
- **Table Structure**:
  - `ReasonId` (int) - Primary key
  - `Code` (string, 50) - Reason code
  - `Description` (string) - Full description
  - `Category` (string) - Reason category
  - `LabId` (int) - Lab specific
- **Business Context**: Standardizes reasons for various actions (cancellations, failures, etc.)

### 22. **DefaultManifestSampleType** - Sample Type Defaults
- **Table Structure**:
  - Maps manifest types to default sample types
  - State-specific configurations
  - Default test panel assignments
- **Business Context**: Automates sample type selection based on manifest data

### 23. **CompoundClass** - Chemical Classifications
- **Table Structure**:
  - `CompoundClassId` (int) - Primary key
  - `Name` (string, 150) - Class name
  - `Description` (string) - Details
  - Groups related compounds
- **Business Context**: Organizes compounds for reporting and limits

### 24. **PanelAnalyte** - Panel-Analyte Relationships
- **Table Structure**:
  - Links panels to analytes
  - Display order
  - Required/optional flags
  - Calculation formulas
  - Effective dates for changes
- **Business Context**: Defines what compounds are tested in each panel

### 25. **InstrumentTypeAnalyte & InstrumentTypeAnalyteLoq** - Instrument Capabilities
- **InstrumentTypeAnalyte Structure**:
  - Links instrument types to analytes they can measure
  - Method specifications
- **InstrumentTypeAnalyteLoq Structure**:
  - Limits of quantitation per instrument
  - Method detection limits
  - Reporting limits
- **Business Context**: Defines analytical capabilities and limits

### 26. **AnalyteLimit** - Regulatory Limits
- **Table Structure**:
  - `AnalyteLimitId` (int) - Primary key
  - `AnalyteId` (int) - Compound reference
  - `StateId` (int) - State regulations
  - `ItemCategoryId` (int?) - Product-specific
  - `UpperLimit/LowerLimit` (double?) - Thresholds
  - `Units` (string) - Measurement units
  - Effective dates
- **Business Context**: Enforces regulatory compliance limits

### 27. **AnalyteStateFileFormat & AnalyteCoAFormat** - Reporting Formats
- **AnalyteStateFileFormat**:
  - State-required reporting formats
  - Field mappings
  - Submission requirements
- **AnalyteCoAFormat**:
  - COA display formats
  - Significant figures
  - Units and scaling
- **Business Context**: Ensures compliant reporting formats

### 28. **LabLicense** - Laboratory Licenses
- **Table Structure**:
  - Lab's own licenses
  - License numbers and types
  - Expiration tracking
  - Regulatory compliance
- **Business Context**: Tracks lab's operational licenses

### 29. **ManifestSampleTypePrepBatchSop** - Sample-SOP Mappings
- **Table Structure**:
  - Maps sample types to prep SOPs
  - Default SOP selection
  - Validation rules
- **Business Context**: Automates SOP selection based on sample type

### 30. **SopField, SopProcedure, SopEnumType** - SOP Components
- **SopField**: Data fields in SOPs
- **SopProcedure**: Step-by-step procedures
- **SopEnumType**: Dropdown options in SOPs
- **Business Context**: Defines structured SOP documentation

### Common Patterns Across Configuration Tables

1. **Multi-tenancy**: Most tables include LabId or StateId for data isolation
2. **Soft Deletion**: Active flag instead of hard deletes
3. **Hierarchical Relationships**: Parent-child structures for organization
4. **External Integration**: Mapping fields for third-party systems
5. **Validation Rules**: Unique constraints and required fields
6. **Audit Fields**: Created/Modified timestamps (via BaseModel)
7. **Fetch/Upsert Pattern**: Bulk operations for efficiency

## Summary

The LIMS6000 configuration tables create a comprehensive, flexible system that:
- **Flexible**: Runtime-configurable without code changes
- **Isolated**: Lab-specific configurations in a multi-tenant system
- **Maintainable**: Clear structure and consistent patterns
- **Secure**: Proper validation and access controls

This design allows the system to adapt to different laboratory requirements while maintaining a single codebase, making it ideal for a multi-tenant LIMS application serving diverse laboratory operations.