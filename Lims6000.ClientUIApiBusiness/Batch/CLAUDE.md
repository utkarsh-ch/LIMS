# North Coast Testing Laboratory (NCTL) Business Overview

## Company Overview
North Coast Testing Laboratory (NCTL) operates two certified marijuana testing laboratories in Ohio and Michigan. The company provides state-mandated quality testing for marijuana (plant material) and processed products for both recreational and medical use.

## Key Business Entities

### Customers and Licensing
- **Clients**: Marijuana growers and processors (medical/recreational)
- **Licenses**: Clients hold one or more state licenses (plant material, recreational processed, medical processed, etc.)
- **Manifests**: Created under specific client licenses

### Product Categories
- **State Level**: Official "Item Categories" assigned by customers
- **Lab Level**: "Sample Types" assigned by lab to guide preparation methods

### Testing Requirements
- **Assays/Panels/Tests** (synonymous terms):
  - Cannabinoids
  - Terpenes
  - Residual Solvents
  - Pesticides
  - Mycotoxins
  - Microbials
  - Heavy Metals
  - Others

## Workflow Process

### 1. Sample Intake
- Customers create Manifests in METRC (state's third-party data system)
- Manifests register batches as "Packages" with strain/product info
- State adds required tests for each package
- Lab downloads Manifests from METRC
- Licensed transporter picks up packages
- Receiving stores packages in vault
- Packages become "Samples" or "Manifest Samples" in LIMS

### 2. Sample Preparation
- Technicians take aliquots from Manifest Samples
- Preparation method depends on: Sample Type, Item Category, Assay, and Instrument requirements
- Aliquots grouped into **Preparation Batches** (PrepBatch)
- Includes QC samples (duplicates, internal standards)

#### Lab Assets
The laboratory tracks lab assets to ensure quality control and enable traceability. Since equipment accuracy and reagent quality directly impact test results, tracking which specific assets were used in each batch allows the lab to investigate quality issues and maintain compliance.

When preparing customer samples and control samples for batches, analysts use various equipment and reagents called **Lab Assets**:

**Three Types of Lab Assets:**
1. **Durable Lab Assets**: Equipment used repeatedly
   - Balances
   - Pipettes
   - Chromatography columns
   - Other reusable equipment

2. **Purchased Reagent Lab Assets**: Materials bought and used as-is
   - Solvents
   - Standards
   - Other chemicals

3. **Prepared Reagent Lab Assets**: Mixed in the lab
   - Created from Purchased Reagents and/or other Prepared Reagents
   - Used in batches until exhausted

#### Lab Asset Tracking and Quality Control
- Lab assets used in batch preparation are identified and tracked with batch information
- Many assets can affect preparation quality or measurement accuracy:
  - Balance accuracy
  - Pipette volumetric accuracy
  - Other equipment precision
- Tracking enables QC/QA analysts to:
  - Observe statistics across batches
  - Create control charts for specific lab assets
  - Identify systematic deviations caused by particular assets
  - Investigate when a lab asset is suspected of causing quality issues

### 3. Analysis
- PrepBatches combined into **Analytical Batches**
- Additional QC samples added for measurement quality
- Samples loaded into racks and introduced to instruments
- Instruments produce result files uploaded to LIMS

### 4. Review and Reporting
- Lab Analysts review results and control measurements
- QC evaluation determines PASS/FAIL status
- Results reported to state via API or CSV through METRC
- Certificate of Analysis (CoA) generated with all assay results

## Regulatory Compliance
- State sets concentration limits for compounds/analytes
- Limits vary by: Item Category, Test Category, and product destination (R&D vs. consumer)
- LIMS maintains limit tables and issues PASS/FAIL determinations
- Note: "Compounds" and "Analytes" are equivalent terms (includes non-compounds like microbials)

## Key Deliverables
1. Signed Certificate of Analysis (CoA)
2. Results transmission to state (CSV/API via METRC)

## LIMS6000 Key Tables
- Clients, Client Licenses, License Types
- Manifests, Samples
- SamplePanels (individual tests)
- PrepBatch, AnalyticalBatch
- Instrument, Instrument Type
- Compound/Analyte limit tables
- LabAssetType (SKU-like catalog), LabAsset (inventory with TPH)
- LabAssetBatchObject (tracks assets used in batches)

## LIMS Modeling of Laboratory Processes

### SOP Implementation
- Lab's official SOPs (Standard Operating Procedures) are modeled in the system
- Key aspects automated for workflow efficiency

### Batch Creation
- **PrepBatches** created from **PrepBatchSops**
- **AnalyticalBatches** created from **AnalyticalBatchSops**
- SOPs govern batch creation and specify required lab assets

### Technical Implementation
- C# polymorphic classes model SOP graphs
- Entity Framework with **Table Per Hierarchy (TPH)** mapping
- Both PrepBatchSops and AnalyticalBatchSops stored in single **BatchSop table**

### SOP Graph Contents
- Required control samples for each batch type
- Analysis procedures
- QC (Quality Control) rules for results evaluation
- SOP Fields that specify required lab assets

### SOP Fields
- SOPs contain a list of lab assets that must be solicited during batch creation
- The **SopField** list in the SOP graph defines which lab assets are required
- During batch creation:
  - SopFields generate corresponding **BatchObject** UI controls
  - These controls are presented to the user for lab asset selection
  - Selected assets are tracked with the batch for quality control
- This automation ensures:
  - Consistent adherence to SOPs
  - Proper documentation of assets used
  - Traceability for quality investigations

### SopField and BatchObject Technical Implementation
- **SopField** (TPH hierarchy): Template/blueprint for batch data collection
  - SingleValueSopField types: DateTime, Double, Text, LabAsset, InstrumentType, User, SopEnum
  - TableColumnSopField types: For tabular data entry
  - Each SopField has a `CreateBatchObject()` factory method
  
- **BatchObject** (TPH hierarchy): Actual values entered during batch creation
  - Mirrors SopField types (e.g., LabAssetSopField → LabAssetBatchObject)
  - Stores user selections and inputs for each batch instance
  
- **Key Relationships**:
  - BatchSop → SopField (one-to-many): SOPs define required fields
  - SopField → BatchObject (one-to-many): Fields generate value storage
  - Batch → BatchObject (one-to-many): Batches contain field values
  - LabAssetBatchObject → LabAsset: Links specific assets to batches

## Lab Asset Modeling

### Lab Asset Schema Overview
- **LabAssetType**: Catalog/SKU-like master records for asset specifications
- **LabAsset**: Actual inventory tracking with polymorphic types
- **LabAssetBatchObject**: Junction table linking assets to batches for traceability

### Technical Implementation
- C# polymorphic classes model different asset types
- Entity Framework with **Table Per Hierarchy (TPH)** mapping
- All lab asset types stored in single **LabAsset table** with discriminator

### TPH Class Hierarchy
1. **LabAsset** (abstract base class)
   - Common properties: NCTLId, LabAssetTypeId, etc.

2. **DurableLabAsset** (discriminator: "dur")
   - Equipment that requires calibration
   - Properties: LastCalibratedOn, NextCalibrationOn, SerialNr, etc.

3. **ReagentLabAsset** (abstract intermediate)
   - **PurchasedReagentLabAsset** (discriminator: "pur")
     - Vendor information, lot numbers, concentrations
   - **PreparedReagentLabAsset** (discriminator: "prep")
     - Links to preparation logs and constituent reagents

### Quality Tracking Features
- Each asset instance has unique identifier (NCTLId)
- Batch-to-asset associations enable:
  - Statistical analysis across batches
  - Control charting for specific assets
  - Root cause analysis for quality deviations
  - Equipment calibration tracking

### Instruments vs Lab Assets
Most assay results come from measurements made with scientific instruments (HPLC-Mass Spectrometers, GC-Mass Spectrometers, etc.). While instruments could be considered Durable Lab Assets, they are modeled separately:
- **InstrumentType** and **Instrument** tables: Track the instruments themselves
- **InstrumentPeripheral** table: Models peripheral components (e.g., HPLC columns)
- Instrument peripherals may also be tracked as Lab Assets when they need individual tracking

### Reference Standards: SKU vs Instance Model

Reference standards are a special type of purchased reagent that contains known concentrations of specific compounds. The system models these using a two-level approach:

#### LabAssetType Level (The SKU/Catalog)
- Functions like a **part number or SKU** in an inventory system
- Represents a specific reference standard product that can be ordered repeatedly
- Defines **which compounds** are expected to be in the standard
- Example: "EPA 8270 Semivolatile Standard Mix" - always contains the same 50 compounds
- **ReferenceStandardCompound** records define the expected compound list for the SKU

#### ReagentLabAsset Level (Individual Bottles/Containers)
- Each **physical bottle or container** gets its own record
- Has a unique NCTL ID for tracking and quality control
- References the LabAssetType (SKU) it represents
- **ReferenceStandardConcentration** records store actual concentration values:
  - Only on PurchasedReagentLabAsset: Values from vendor's Certificate of Analysis (CoA)
  - PreparedReagentLabAsset: Concentrations calculated on-demand by tracing back through preparation chain

#### Why This Two-Level Approach?
1. **Consistency**: All bottles of the same SKU contain the same compounds
2. **Variability**: Each bottle has slightly different actual concentrations
3. **Traceability**: Track which specific bottle (with its specific concentrations) was used in each batch
4. **Efficiency**: Define compounds once at the SKU level, enter only concentrations for each bottle

#### Typical Workflow
1. **Setup**: Define a LabAssetType for "EPA Standard Mix" with its expected compounds
2. **Purchase**: Order multiple bottles of this standard from a vendor
3. **Receiving**: Create a PurchasedReagentLabAsset record for each bottle received
4. **CoA Entry**: Enter the concentration values from each bottle's Certificate of Analysis
5. **Usage**: When preparing batches, select specific bottles whose concentrations are tracked

This design ensures complete traceability while minimizing data entry redundancy.

### Reagent Preparation Process

The laboratory often needs to prepare reagents by mixing or diluting other reagents (both purchased and previously prepared). The system tracks this process to maintain complete traceability and enable concentration calculations.

#### ReagentPrepLogBatchSop (The Recipe)
- Defines **Standard Operating Procedures** for preparing specific reagent types
- Links to a `LabAssetType` that represents what will be produced
- Specifies `ExpiryDays` - how long the prepared reagent remains viable
- Contains the preparation instructions and required components

#### ReagentPrepLogBatch (The Execution)
- Represents an actual execution of a ReagentPrepLogBatchSop
- Inherits from `Batch` base class (like PrepBatch and AnalyticalBatch)
- Creates a `PreparedReagentLabAsset` as its output
- Tracks all inputs through `BatchObjects`:
  - Which specific reagent bottles were used (via LabAssetBatchObject)
  - Volumes or weights measured
  - Equipment used (balances, pipettes)
  - Environmental conditions
  - Analyst performing the preparation

#### PreparedReagentLabAsset (The Product)
- The resulting reagent created by the preparation process
- Links back to the `ReagentPrepLogBatch` that created it
- Inherits all tracking from ReagentLabAsset base class
- Will contain calculated concentrations based on:
  - Input reagent concentrations
  - Dilution factors
  - Mixing ratios

#### Concentration Calculation Through Preparation Chain
The system calculates concentrations on-demand by tracing through the preparation chain:

1. **Source Data**: Only PurchasedReagentLabAsset stores ReferenceStandardConcentration records (from vendor CoAs)
2. **Preparation Tracking**: ReagentLabAssetBatchObject records exact amounts used in each preparation step
3. **On-Demand Calculation**: When concentrations are needed for a PreparedReagentLabAsset:
   - Trace back to the ReagentPrepLogBatch that created it
   - Find all ReagentLabAssetBatchObjects showing inputs and amounts
   - For purchased reagents, use their stored concentrations
   - For prepared reagents used as inputs, recursively trace back to source
   - Apply dilution calculations based on recorded amounts
4. **Multi-Step Support**: Calculations work through any number of preparation steps
5. **Full Traceability**: Complete chain from any prepared reagent back to original purchased standards

**Key Design Decision**: ReferenceStandardConcentration is only stored on PurchasedReagentLabAsset. This avoids data redundancy and ensures calculations always reflect actual amounts used rather than pre-calculated estimates.

#### BatchObjects Role in Reagent Preparation
The `BatchObject` hierarchy (following the SopField pattern) captures:
- `LabAssetBatchObject`: Links to specific reagent bottles used
- `ReagentLabAssetBatchObject`: Specialized version for reagent preparation that extends LabAssetBatchObject with:
  - `Amount` (decimal): The quantity of reagent used
  - `UnitOfMeasure` (string): Units like "mL", "g", "mg", etc.
  - `Notes` (string): Any preparation-specific notes
- `DoubleBatchObject`: Captures volumes, weights, dilution factors
- `DateTimeBatchObject`: Records preparation date/time
- Additional fields as defined by the SOP

#### Reagent Tracking Implementation
The system uses specialized SopField and BatchObject classes for reagent preparation:

**ReagentLabAssetSopField**:
- Inherits from `LabAssetSopField`
- Used specifically in `ReagentPrepLogBatchSop` to define required reagent inputs
- Creates `ReagentLabAssetBatchObject` instances during batch creation
- TPH discriminator: "reagent"

**ReagentLabAssetBatchObject**:
- Nested class within `LabAssetBatchObject` 
- Captures the specific reagent used along with quantity and notes
- Enables precise concentration calculations based on actual amounts used
- TPH discriminator: "reagent"

This comprehensive tracking ensures:
- **Compliance**: All SOPs are followed and documented
- **Traceability**: Complete chain of custody from purchased standards to final test results
- **Quality Control**: Ability to investigate issues by examining specific reagent preparations
- **Concentration Accuracy**: Calculated concentrations based on actual measured values, not nominal values
- **Quantitative Tracking**: Exact amounts and units for all reagents used in preparation

---

# LIMS6000 Project Context

## Overview
This is a Laboratory Information Management System (LIMS) solution that provides a unified user experience through a React-based SPA frontend that seamlessly integrates both React and legacy Blazor pages.

### Version History
- **Legacy System**: Production system using Blazor Server for UI (integrated into unified experience)
- **LIMS6000**: New version with enhanced business features and React SPA as primary interface

### Current Technology Stack
- Backend: ASP.NET Core / C# (.NET)
- Frontend: React/TypeScript SPA (ClientUIApp) - Primary UI shell
- Legacy Pages: Blazor Server pages embedded within React SPA
- Database: Entity Framework Core with SQL Server
- API: RESTful APIs with JWT authentication for React, Cookie authentication for embedded Blazor

## Key Components

### Backend Projects
- **NCLims.App**: Main web application (Legacy - Blazor Server) ⚠️ DEPRECATED
- **NCLims.Business**: Core business logic and services (Shared between legacy and new)
- **NCLims.Data**: Entity Framework data access layer (Shared)
- **NCLims.Models**: Domain models and entities (Shared)
- **NCLims.ClientApiBusiness**: Client API business logic (Shared)
- **Lims6000.ClientUIApiBusiness**: Client UI API services ✅ NEW - For React frontend

### Frontend Projects
- **Lims6000.ClientUIApp**: React TypeScript application ✅ NEW - Primary UI going forward
- **LimsAdminClient**: Admin client application ✅ NEW
- **Blazor UI** (in NCLims.App): Legacy UI components ⚠️ DEPRECATED

### Testing Projects
- **NCLims.App.Tests**: Application tests
- **NCLims.BusinessTests**: Business logic tests
- **NCLims.Data.Tests**: Data layer tests
- **SmokeTests**: Integration/smoke tests

### Key Features
- Sample management and tracking
- Analytical batch processing
- Test result management
- Certificate of Analysis (CoA) generation
- Metrc integration (cannabis compliance)
- Confident Cannabis integration
- File parsing for various instrument types
- Report generation and queuing

## Development Guidelines
- Follow existing code conventions and patterns
- Use Entity Framework migrations for database changes
- Maintain separation of concerns between layers
- Write unit tests for new features
- Use dependency injection throughout

## Important Files
- `appsettings.json`: Configuration settings
- `Startup.cs` / `Program.cs`: Application initialization
- Entity configurations in Data project
- Service classes in Business project

## Development Approach

### Migration Strategy
- New features should be built for React frontend only
- Legacy Blazor code is maintained for bug fixes only
- Shared business logic remains in NCLims.Business
- API endpoints should be added to ClientUIApiControllers for React consumption
- Avoid adding new Blazor pages/components

### Code Organization
- **Legacy Code**: Blazor components, Pages/*.razor files
- **New Code**: 
  - React components in ClientUIApp/src
  - API controllers in ClientUIApiControllers
  - **NewBatch folders**: Contains new LIMS6000 business logic (temporary location until reorganization)
- **Shared Code**: Business logic, data access, models

### Naming Conventions
- **New Projects**: Should start with "Lims6000" prefix (e.g., Lims6000.ClientUIApp, Lims6000.ClientUIApiBusiness)
- **Legacy Projects**: Use "NCLims" prefix (being phased out)
- **NewBatch Folders**: Contains new LIMS6000 features but located within legacy project structure (NCLims.Business/NewBatch/, etc.)


## Unified Navigation System

### Database-Driven Navigation
The LIMS6000 application uses a single, unified navigation system driven by the NavMenuItem database table:
- **Single Menu Source**: All navigation items come from the NavMenuItem table
- **React/Blazor Transparency**: Users don't know or care whether a page is React or Blazor
- **Seamless Experience**: Both page types render within the same React SPA shell

### How It Works
1. **NavMenuItem Table**: Contains all navigation entries with URLs
   - React pages: URLs include `/client/` prefix (e.g., `/client/admin/compound-management`)
   - Blazor pages: URLs use root paths (e.g., `/Manifests`, `/receiving/manifests`)

2. **Smart Navigation Logic**: The React navigation system detects page type:
   - React routes navigate within the SPA
   - Blazor routes redirect to a special embedded view

3. **Blazor Page Integration**:
   - Blazor pages load in an iframe with `?embedded=true` parameter
   - The parameter hides Blazor's native navigation
   - Page titles from NavMenuItem display above the embedded content
   - Maintains full Blazor functionality including SignalR connections

### User Experience
From the user's perspective:
- One consistent sidebar navigation
- One unified application experience
- No distinction between React and Blazor pages
- All pages appear to be part of the same application

## Deployment Architecture

### Integrated Deployment
Both the Blazor app and React client deploy together to the same Azure Web App:
- **Blazor App**: Served at root `/` (provides embedded pages)
- **React Client**: Served at `/client/` (primary LIMS6000 UI shell)
- **API**: Shared endpoints at `/api/`

### How It Works
1. **Build Integration**: 
   - React app (Lims6000.ClientUIApp) is a project in the VS solution
   - Building the solution automatically runs `npm run build`
   - Output goes to `dist/` folder

2. **Publish Process**:
   - NCLims.App.csproj has a publish target that copies React dist to `wwwroot/client/`
   - Visual Studio Publish builds everything first, then deploys
   - Single publish action deploys both Blazor and React apps

3. **Routing Configuration**:
   - Startup.cs routes `/client/*` requests to React app
   - All other routes fall back to Blazor (except `/api/*`)

### Environment-Specific Settings
- **Development**: React app uses `http://localhost:50511/api`
- **Production**: React app uses relative `/api` paths (same domain)
- Configured in `Lims6000.ClientUIApp/src/config/appConfig.ts`

## Common Tasks
- Run migrations: `dotnet ef database update`
- Build solution: `dotnet build`
- Run tests: `dotnet test`
- Start React app: `npm start` (in Lims6000.ClientUIApp folder)
- Start legacy Blazor app: Run NCLims.App project
- **Deploy to Azure**: Right-click NCLims.App → Publish (deploys everything)

## PrepBatch and Benchsheet React Migration

### View Model Reusability
- **PrepBatchBenchSheetVm** and related VMs in NCLims.Business are designed to be framework-agnostic and can be reused for React clients
- These VMs are located in `NCLims.Business/Lims6000/` and should be served through new API controllers in `ClientUIApiControllers`

### Polymorphic BatchObject Serialization
When creating API endpoints for PrepBatch operations, the polymorphic `BatchObjectVm` hierarchy requires proper JSON serialization attributes:
- Add `[JsonPolymorphic]` and `[JsonDerivedType]` attributes to `BatchObjectVm` base class in `NCLims.Models/DTOs/`
- This ensures proper type discrimination for: TextBatchObjectVm, LabAssetBatchObjectVm, DateTimeBatchObjectVm, DoubleBatchObjectVm, UserBatchObjectVm, SopEnumSelectionBatchObjectVm, TableColumnBatchObjectVm

### BatchObject Dynamic Forms
- BatchObjects are SOP-driven dynamic fields that must be rendered based on their type
- Single-value objects use Row/Column positioning for grid layouts
- Table-column objects represent tabular data entry
- Each BatchObject type requires corresponding React components for proper rendering

### Selector Data Requirements
PrepBatch forms require several selector endpoints:
- User selectors (by role)
- Lab asset selectors (by type and expiry date)
- SOP enum selectors (by SOP configuration)
- These should be exposed through API endpoints for client-side dropdowns

### Service Layer Pattern
- Use existing `IPrepBatchBenchSheetService` and `IPrepBatchService` from NCLims.Business
- Follow the established pattern: Controller → Service → Entity Framework context
- Ensure complete eager loading of navigation properties before JSON serialization

### Data Loading Considerations
- PrepBatchBenchSheetVm uses Entity Framework Plus `.Future()` for query optimization
- Ensure all navigation properties are loaded to avoid lazy loading issues during serialization
- Consider payload size for benchsheets with many samples

### Validation Strategy
- FluentValidation validators in the VMs can be reused
- Consider client-side validation in React using the same rules
- Server-side validation remains authoritative

### File Organization
- New React components: `Lims6000.ClientUIApp/src/sections/batch/prepBatch/`
- New API controllers: `NCLims.App/ClientUIApiControllers/PrepBatchController.cs`
- Shared business logic remains in: `NCLims.Business/Lims6000/`
- New CUIAB services: `Lims6000.ClientUIApiBusiness/Batch/`

### Existing Blazor Implementation (To Be Replaced)

The following describes how the current Blazor application creates and manages PrepBatch benchsheets. This workflow needs to be replicated in the React client:

#### 1. PrepBatch Creation Flow (Before Benchsheet)
The Blazor app creates a PrepBatch before the benchsheet can be displayed:
```csharp
PrepBatchService.CreateNewPrepBatchGraph()
```
- Creates new `PrepBatch` entity with:
  - PrepBatchSop (the SOP template)
  - Lab batch ID (e.g., "PR12345")
  - Initial state: `InProcess`
  - User and timestamp info
- Adds manifest samples from selected AssayRequests
- Adds control samples defined by the SOP
- Creates BatchObjects from SopFields in the SOP

#### 2. Benchsheet Display Flow
When user navigates to the Blazor benchsheet page:
```csharp
PrepBatchBenchSheet.OnInitializedAsync()
  → GetReadyForAnalysisData()
    → PrepBatchBenchSheetService.GetPrepBatchBenchSheet(prepBatchId)
      → PrepBatchBenchSheetVm.FetchBatchBenchSheetVms()
```

#### 3. Data Assembly Process
`FetchBatchBenchSheetVms` performs these key steps:

a) **Load PrepBatch data** with Future() queries for optimization:
   - Basic PrepBatch/SOP info
   - BatchObjects (dynamic fields)
   - Manifest samples
   - Control samples
   - Duplicate control samples

b) **Transform entities to VMs**:
   - Creates `BatchObjectVm` instances from `BatchObject` entities
   - Creates `PrepBatchBenchSheetSampleVm` for each sample
   - Builds `BenchSheetProcedureVm` from SOP procedures

c) **Load selector data** for dropdowns:
   - User selectors (by role)
   - Lab asset selectors (by type/expiry)
   - SOP enum selectors

d) **Generate TableColumn objects**:
   - Creates empty `TableColumnBatchObjectVm` for tabular data entry
   - These don't exist in DB yet, created from SopField definitions

#### 4. Save Flow
```csharp
PrepBatchBenchSheetService.UpsertPrepBatchBenchSheet(vm)
```
- Updates SingleValueBatchObjects with user entries
- Updates sample table (weights, dilutions, etc.)
- Updates analyst notes
- Saves all changes through EF

#### Key Implementation Notes for React Migration
- **Two-phase process**: PrepBatch must exist before benchsheet can be displayed
- **SOP-driven**: The SOP defines what fields appear on the benchsheet
- **Mixed data sources**: Some data from DB (samples, existing batch objects), some generated on-the-fly (table columns)
- **Eager loading critical**: Uses Include() and Future() to avoid N+1 queries
- **State management**: React app will need to manage complex nested state for BatchObjects and samples
- **Validation**: Must replicate FluentValidation rules on client side

## Entity Framework Service Pattern

### Constructor Pattern
When creating a service that needs to perform database operations through Entity Framework, use the following constructor pattern:

```csharp
public class AdminService : IAdminService
{
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly SelectorService _selectorService;

    public AdminService(
        INCLimsContextFactory ctxFactory, 
        SelectorService selectorService)
    {
        _ctxFactory = ctxFactory;
        _selectorService = selectorService;
    }
}
```

Key points:
- Include `INCLimsContextFactory` as a constructor parameter
- Store the factory reference in a readonly private field
- Use dependency injection to provide the factory

### Method-Level Context Usage
In the stateless client/server architecture, most operations should use the unit of work pattern with method-scoped Entity Framework contexts:

```csharp
public async Task<List<PrepBatchSopSelectionRs>> FetchPrepBatchSopSelectionResponse(int labId)
{
    await using var ctx = _ctxFactory.Create;
    var query = ctx.PrepBatchSops
        .Where(pbsop => pbsop.LabId == labId);
    var ret = await PrepBatchSopSelectionRs.FetchPrepBatchSopSelectionRs(query);
    return ret;
}
```

Key points:
- Use `await using var ctx = _ctxFactory.Create;` to get a method-scoped context
- Perform business logic operations on the context
- Save changes through EF before method completion
- Context is automatically disposed at method end
- Each method represents a unit of work with its own context lifecycle
- Only use explicit `using` blocks when special circumstances require it

## Common Path Shortcuts
For convenience in conversations, use these shortcuts:
- **CUIAB** → `Lims6000.ClientUIApiBusiness` project
- **CUIA** → `Lims6000.ClientUIApp` project
- **CUIAC** → `NCLims.App/ClientUIApiControllers` folder