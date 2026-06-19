# METRC Receiving - Panel to Assay Migration

## Migration Status: IN PROGRESS

This document tracks the ongoing migration from Panel-based to Assay-based architecture for the METRC receiving workflow.

## Context

The LIMS system is migrating from a Panel/SamplePanel/SamplePanelAnalyte model to an Assay/SampleAssay/SampleAnalyteReportableResult model. The Panel, SamplePanel, and SamplePanelAnalyte models have been **DELETED** from the codebase.

### Key Model Changes
- `Panel` → `Assay`
- `SamplePanel` → `SampleAssay`
- `SamplePanelAnalyte` → `SampleAnalyteReportableResult`
- `Panel.Slug` → Use `SlugConstants.Assays.*` instead of `SlugConstants.Panels.*`

### Architecture Notes
- **Assay Model**: Flatter structure without parent-child relationships (unlike old Panel model)
- **SOP Assignment**: SampleAssay now has `PrepBatchSopId` and `AnalyticalBatchSopId` properties
- **Test Category**: Moved from Panel-level to SampleAssay-level via `TestCategoryId`

## Completed Work (Session: 2025-10-28)

### Backend - Response Models ✅
**File**: `Lims6000.ClientUIApiBusiness/Receiving/Responses/ManifestSamplesRs.cs`
- ✅ Uncommented entire file
- ✅ Updated `AssayDeadlineInfo` class (line 277-289)
  - Changed from `PanelId`/`PanelName` to `AssayId`/`AssayName`
  - Added `Slug` property
  - Removed parent panel category fields
- ✅ Updated `FetchManifestSamples` to use `SampleAssays` instead of `SamplePanels`
- ✅ Updated extension methods to use `Assay` instead of `Panel`

### Backend - Request Models ✅
**File**: `Lims6000.ClientUIApiBusiness/Receiving/Requests/SaveManifestRq.cs`
- ✅ Updated `SaveAssayRq` class (line 60-71)
  - Changed `PanelId` → `AssayId`
  - Added `TestCategoryId`, `PrepBatchSopId`, `AnalyticalBatchSopId`
  - Kept `GoalDue`, `FinalReportingDue`, `IsSelected`, `Rush`
  - Kept `PotencyAnalytes` collection

### Backend - MetrcReceivingService ✅
**File**: `Lims6000.ClientUIApiBusiness/Receiving/MetrcReceivingService.cs`

**Completed Methods**:
1. ✅ **SaveMetrcManifest** (lines 289-552)
   - Uncommented with stub for CreateSampleAssays
   - Handles TransferMetrc to Manifest/Sample creation
   - Validation fully implemented
   - **STUB**: CreateSampleAssays method at line 554 needs implementation

2. ✅ **GetMetrcManifestSamples** (lines 1194-1315)
   - Fully implemented with Assay support
   - Converts METRC test names to Assays
   - Ohio DPM special logic: auto-selects Terpenes assay
   - Helper methods:
     - `GetSelectedAssays` (lines 1317-1342)
     - `MarkTestsAsSelected` (lines 1344-1451)
     - `ProcessMetrcTestNameToTestCategory` (lines 1453-1529)

3. ⚠️ **RefreshMetrcManifest** (lines 1531-1534)
   - NotImplementedException
   - **BLOCKER**: Depends on IMetrcApiServiceJwt (entire NCLims.MetrcApi project is commented out)

4. ⚠️ **ProcessCcOrder** (lines 1536-1543)
   - NotImplementedException
   - **BLOCKER 1**: Assay model missing `CcTestPackageId` property (requires database migration)
   - **BLOCKER 2**: CcOrderRq classes entirely commented out in `Requests/CcOrderRq.cs`

**Validation Methods** ✅:
- ✅ ValidateMetrcManifestNumber (lines 798-864)
- ✅ ValidateDriverVehicleLicense (lines 866-903)
- ✅ ValidateManifestSamples (lines 905-989)
- All converted from Panel to Assay references

### Backend - Controllers ✅
**File**: `NCLims.App/ClientUIApiControllers/MetrcReceivingController.cs`
- ✅ Uncommented entire controller
- ✅ Removed unused IManifestReceivingService dependency
- ✅ Builds successfully with 0 errors

**Working API Endpoints**:
- ✅ GET `/api/metrc-receiving/pending-manifests`
- ✅ POST `/api/metrc-receiving/refresh` (will throw NotImplemented)
- ✅ GET `/api/metrc-receiving/metrc-manifest/{transferMetrcId}/samples`
- ✅ POST `/api/metrc-receiving/save-metrc-manifest` (needs CreateSampleAssays impl)
- ✅ POST `/api/metrc-receiving/refresh-manifest/{transferMetrcId}` (will throw NotImplemented)
- ✅ GET `/api/metrc-receiving/generateccorder/{id}` (will throw NotImplemented)

### Frontend - TypeScript Types ✅
**File**: `Lims6000.ClientUIApp/src/sections/receiving/types.ts`
- ✅ Updated `AssayDeadlineInfo` interface (lines 127-136)
  - Changed `panelId` → `assayId`
  - Changed `panelName` → `assayName`
  - Removed `categoryId`, `categoryName`
  - Added `slug` property
- ✅ Updated `SaveAssayRq` interface (lines 187-197)
  - Changed `panelId` → `assayId`
  - Added `testCategoryId`, `prepBatchSopId`, `analyticalBatchSopId`

## Remaining Work

### PRIORITY 1: Critical Path to Basic Functionality

#### 1. Implement CreateSampleAssays Method
**File**: `Lims6000.ClientUIApiBusiness/Receiving/MetrcReceivingService.cs` (line 554)
**Status**: Stub exists, needs full implementation
**Description**: Core method that creates SampleAssay entities from SaveAssayRq list
**Requirements**:
- Create SampleAssay for each SaveAssayRq where IsSelected = true
- Set AssayId, TestCategoryId, PrepBatchSopId, AnalyticalBatchSopId
- Create AssayRequest with Rush, GoalDue (NeededBy - 3 days), FinalReportingDue (NeededBy)
- Create SampleAnalyteReportableResults for potency analytes (POT assay only)
- Handle potency targets: if Target.HasValue, set Low=High=Target; else use Low/High separately
- Set Active=true, Deleted=false for all created entities

**Key Business Logic**:
```csharp
// For each SaveAssayRq where IsSelected = true:
var sampleAssay = new SampleAssay
{
    SampleId = sample.Id,
    AssayId = assayRq.AssayId,
    TestCategoryId = assayRq.TestCategoryId,
    PrepBatchSopId = assayRq.PrepBatchSopId,
    AnalyticalBatchSopId = assayRq.AnalyticalBatchSopId,
    Active = true,
    Deleted = false
};

// Create AssayRequest if Rush or deadlines specified
if (assayRq.Rush || assayRq.FinalReportingDue.HasValue)
{
    var assayRequest = new AssayRequest
    {
        SampleAssayId = sampleAssay.Id,
        Rush = assayRq.Rush,
        NeededBy = assayRq.FinalReportingDue ?? DateTime.Now.AddDays(3),
        Active = true,
        Deleted = false
    };
    sampleAssay.AssayRequests.Add(assayRequest);
}

// For POT assays with potency analytes
if (assay.Slug == SlugConstants.Assays.POTENCY && assayRq.PotencyAnalytes?.Any() == true)
{
    foreach (var potencyAnalyte in assayRq.PotencyAnalytes)
    {
        var result = new SampleAnalyteReportableResult
        {
            SampleAssayId = sampleAssay.Id,
            AnalyteId = potencyAnalyte.AnalyteId,
            PotencyTargetLow = potencyAnalyte.Target ?? potencyAnalyte.Low,
            PotencyTargetHigh = potencyAnalyte.Target ?? potencyAnalyte.High,
            Active = true,
            Deleted = false
        };
        sampleAssay.SampleAnalyteReportableResults.Add(result);
    }
}
```

**Related Code to Reference**:
- Old Panel logic: `ManifestReceivingService.cs` (commented out, lines 427-534) - UpdateSamplePanels method
- Assay queries: Use `ctx.Assays.Where(a => a.Id == assayRq.AssayId).FirstOrDefaultAsync()`
- SlugConstants: Use `SlugConstants.Assays.POTENCY` not `SlugConstants.Panels.POTENCY`

#### 2. Update Frontend React Components
**Files**: TBD (need to find which components consume the receiving types)
**Status**: Not started
**Description**: Update React components to use new Assay-based property names
**Search for**:
- Components referencing `panelId`, `panelName`, `categoryId` from AssayDeadlineInfo
- Components building SaveAssayRq with old property names
- Any hardcoded references to Panel in METRC receiving UI

**Commands to find components**:
```bash
# Find React components using the types
grep -r "AssayDeadlineInfo\|SaveAssayRq" Lims6000.ClientUIApp/src/sections/receiving --include="*.tsx" --include="*.ts"
```

### PRIORITY 2: Manifest Editor Support

#### 3. Migrate ManifestReceivingService (LARGE TASK)
**File**: `Lims6000.ClientUIApiBusiness/Receiving/ManifestReceivingService.cs`
**Status**: Entirely commented out (lines 1-1366)
**Description**: Complete service for manifest editor functionality
**Blocking**: ManifestReceivingController.cs cannot be uncommented until this is done

**Major Methods to Migrate** (all reference Panel/SamplePanel):
- `GetActiveManifests` / `GetActiveManifestsPaged` (lines 59-100)
- `GetHistoryManifests` / `GetHistoryManifestsPaged` (lines 102-143)
- `GetManifestSamples` (lines 145-165) - Fetches manifest with SamplePanels
- `SaveManifest` (lines 167-339) - Updates manifest and SamplePanels
- `UpdateSampleFromRequest` (lines 341-425) - Updates SamplePanel selections
- `UpdateSamplePanels` (lines 427-534) - Creates/updates/deletes SamplePanels
- `GetPanelAnalytes` (lines 536-559) - Needs Assay analyte equivalent
- `UpdatePotencyAnalytes` (lines 561-618) - Update to SampleAnalyteReportableResult
- `GetTestCategories` (lines 1007-1028)
- `GetPanelsByTestCategory` (lines 1030-1070) - Change to GetAssaysByTestCategory
- `CalculateDeadline` (lines 1172-1176)
- `ProcessCcOrder` (lines 1204-1240) - Confident Cannabis integration

**Key Changes Needed**:
- Line 215-233: Change from `Include(m => m.Samples).ThenInclude(s => s.SamplePanels)` to `SampleAssays`
- Line 285-287: Change `ctx.Samples.Include(s => s.SamplePanels)` to `s.SampleAssays`
- Line 291: Call `UpdateSampleAssays` instead of `UpdateSamplePanels`
- Line 411-421: Update `SamplePanels` to `SampleAssays` with `TestCategoryId`
- Line 427-534: Complete rewrite - UpdateSamplePanels → UpdateSampleAssays
- Line 436-438: Change `ctx.Panels` to `ctx.Assays`
- Line 443: `sp.PanelId` → `sa.AssayId`
- Line 466-476: Create SampleAssay instead of SamplePanel (no parent-child relationship)
- Line 479-482: Change PanelAnalyte queries to Assay-based analyte retrieval
- Line 570: Change `panel?.Slug` to `assay?.Slug` and use `SlugConstants.Assays.POTENCY`
- Line 579-616: Update SamplePanelAnalyte to SampleAnalyteReportableResult
- Line 974: Change `SlugConstants.Panels.MICROBIALS` to `SlugConstants.Assays.MICROBIALS`
- Line 1030-1070: Remove PanelPanels parent-child relationship logic
- Line 1256-1259: Change `ctx.Panels` to `ctx.Assays`
- Line 1303: `panel?.CcTestPackageId` → `assay?.CcTestPackageId` (property doesn't exist yet!)

**Validation Methods in ManifestReceivingService**:
- Lines 620-645: ValidateManifestRequest - Update Panel references
- Lines 957-999: ValidateEarlyStartRequiresMicrobials - Change to Assays
- Lines 1273-1321: ValidateDataForCCOrder - Change Panel to Assay

#### 4. Uncomment ManifestReceivingController
**File**: `NCLims.App/ClientUIApiControllers/ManifestReceivingController.cs`
**Status**: Entirely commented out (lines 1-420)
**Depends on**: ManifestReceivingService migration (task #3)
**Description**: API controller for manifest editor functionality

**API Endpoints to Enable**:
- GET `/api/manifest-receiving/active-manifests` - Active manifest list
- GET `/api/manifest-receiving/history-manifests` - Historical manifests
- GET `/api/manifest-receiving/archive-manifests` - Archived manifests
- GET `/api/manifest-receiving/manifest/{manifestId}/samples` - Manifest samples editor
- POST `/api/manifest-receiving/save-manifest` - Save manifest edits
- GET `/api/manifest-receiving/panel/{panelId}/analytes` - Change to assay analytes
- GET `/api/manifest-receiving/test-categories` - Test categories
- GET `/api/manifest-receiving/test-category/{testCategoryId}/panels` - Change to assays
- GET `/api/manifest-receiving/generateccorder/{id}` - CC order generation
- POST `/api/manifest-receiving/validate-manifest-number` - Manifest validation
- POST `/api/manifest-receiving/validate-package-number` - Package validation
- GET `/api/manifest-receiving/sample-types` - Sample types
- POST `/api/manifest-receiving/get-needed-by` - Deadline calculation
- GET `/api/manifest-receiving/item-categories` - Item categories

**Changes Needed**:
- Line 171: Change endpoint from `panel/{panelId}/analytes` to `assay/{assayId}/analytes`
- Line 217: Change endpoint from `test-category/{testCategoryId}/panels` to `.../assays`

### PRIORITY 3: Confident Cannabis Integration

#### 5. Add CcTestPackageId to Assay Model
**File**: `NCLims.Models/Lims6000/Assay.cs`
**Status**: Property doesn't exist
**Description**: Add CC integration property to Assay model
**Requirements**:
- Add `public int? CcTestPackageId { get; set; }` property to Assay class
- Create database migration to add column to Assays table
- Migrate existing Panel.CcTestPackageId values to Assays table

#### 6. Migrate CcOrderRq Classes
**File**: `Lims6000.ClientUIApiBusiness/Receiving/Requests/CcOrderRq.cs`
**Status**: Entirely commented out (lines 1-203)
**Description**: Request models for Confident Cannabis order creation
**Depends on**: Task #5 (Assay.CcTestPackageId)

**Classes to Migrate**:
- `CcOrderRq` class - Main CC order request
- `CcOrderSampleRq` class - CC sample within order
- `FromTransferMetrc` factory method - Create CC order from METRC transfer

**Key Changes Needed**:
- Change Panel references to Assay throughout
- Update to use `assay.CcTestPackageId` instead of `panel.CcTestPackageId`
- Update sample.SamplePanels to sample.SampleAssays

#### 7. Implement ProcessCcOrder
**File**: `Lims6000.ClientUIApiBusiness/Receiving/MetrcReceivingService.cs` (lines 1536-1543)
**Status**: NotImplementedException stub
**Depends on**: Tasks #5 and #6
**Description**: Generate Confident Cannabis orders from METRC transfers

### PRIORITY 4: METRC API Integration

#### 8. Migrate IMetrcApiServiceJwt
**File**: `NCLims.MetrcApi/IMetrcApiServiceJwt.cs` (entire project commented out)
**Status**: Entire NCLims.MetrcApi project is commented out
**Description**: METRC API integration service
**Blocking**: RefreshMetrcManifest method

**Migration Scope**: UNKNOWN - need to assess NCLims.MetrcApi project
**Likely Changes**:
- Update to use Assay model instead of Panel
- Update required test mapping logic

#### 9. Implement RefreshMetrcManifest
**File**: `Lims6000.ClientUIApiBusiness/Receiving/MetrcReceivingService.cs` (lines 1531-1534)
**Status**: NotImplementedException stub
**Depends on**: Task #8 (IMetrcApiServiceJwt migration)
**Description**: Refresh manifest data from METRC API

### PRIORITY 5: Testing

#### 10. End-to-End Testing
**Description**: Test complete METRC receiving workflow
**Test Cases**:
1. Fetch pending METRC manifests
2. Load manifest samples with assays
3. Select/deselect assays for samples
4. Set potency targets for POT assay
5. Save METRC manifest (creating SampleAssays)
6. Verify SampleAssays created correctly in database
7. Load manifest in manifest editor
8. Edit sample assays
9. Save manifest edits
10. Generate reports for samples with new assay structure

## Known Issues and Blockers

### BLOCKER 1: CreateSampleAssays Not Implemented
- **Impact**: Cannot save METRC manifests with assay selections
- **File**: `MetrcReceivingService.cs` line 554
- **Status**: Stub exists, needs implementation
- **Priority**: CRITICAL - blocks basic METRC receiving functionality

### BLOCKER 2: ManifestReceivingService Commented Out
- **Impact**: Manifest editor functionality unavailable
- **File**: `ManifestReceivingService.cs` entire file
- **Status**: Requires extensive Panel→Assay migration
- **Priority**: HIGH - blocks manifest editing workflow

### BLOCKER 3: Assay.CcTestPackageId Missing
- **Impact**: Cannot generate Confident Cannabis orders
- **File**: `NCLims.Models/Lims6000/Assay.cs`
- **Status**: Property doesn't exist, requires database migration
- **Priority**: MEDIUM - only affects CC integration

### BLOCKER 4: IMetrcApiServiceJwt Commented Out
- **Impact**: Cannot refresh manifests from METRC API
- **File**: `NCLims.MetrcApi` entire project
- **Status**: Unknown scope of required migration
- **Priority**: MEDIUM - manual refresh workaround available

## Architecture Decisions

### SOP Assignment Pattern
AssayRequest now tracks SOP assignments at the request level rather than at the assay level:
- `PrepBatchSopId` - Which prep batch SOP to use for this sample's assay
- `AnalyticalBatchSopId` - Which analytical batch SOP to use

This allows different samples to use different SOPs for the same assay.

### Test Category Assignment
TestCategory has moved from being associated with Panel (parent-child) to being directly on SampleAssay:
- Old: `Panel.TestCategory` (via parent panel)
- New: `SampleAssay.TestCategoryId`

This provides more flexibility as samples can have different test categories for the same assay.

### Potency Targets
Potency targets are now stored in SampleAnalyteReportableResult:
- Target mode: `PotencyTargetLow == PotencyTargetHigh`
- Range mode: `PotencyTargetLow < PotencyTargetHigh`

Frontend sends either Target OR (Low + High), backend normalizes to Low/High storage.

### Assay vs Panel Structure
Key difference: **Assay model has NO parent-child relationship**
- Old Panel model: Parent panels (composites) contained child panels
- New Assay model: Flat structure, all assays are equal
- Test grouping: Now handled via TestCategory association
- Bundle grouping: Handled via AssayBundle table

## Related Files

### Backend Files
- `Lims6000.ClientUIApiBusiness/Receiving/MetrcReceivingService.cs` - METRC receiving service
- `Lims6000.ClientUIApiBusiness/Receiving/ManifestReceivingService.cs` - Manifest editor service (commented out)
- `Lims6000.ClientUIApiBusiness/Receiving/Responses/ManifestSamplesRs.cs` - Response models
- `Lims6000.ClientUIApiBusiness/Receiving/Requests/SaveManifestRq.cs` - Request models
- `Lims6000.ClientUIApiBusiness/Receiving/Requests/CcOrderRq.cs` - CC order models (commented out)
- `NCLims.App/ClientUIApiControllers/MetrcReceivingController.cs` - METRC API endpoints
- `NCLims.App/ClientUIApiControllers/ManifestReceivingController.cs` - Manifest editor endpoints (commented out)
- `NCLims.Models/Lims6000/Assay.cs` - Assay model
- `NCLims.Models/Lims6000/SampleAssay.cs` - SampleAssay model
- `NCLims.Models/Lims6000/AssayRequest.cs` - AssayRequest model
- `NCLims.Models/Lims6000/SampleAnalyteReportableResult.cs` - Potency target storage
- `Lims6000.ClientUIApiBusiness/Helper/SlugConstants.cs` - Assay slug constants

### Frontend Files
- `Lims6000.ClientUIApp/src/sections/receiving/types.ts` - TypeScript types
- TBD: React components (need to search for usage)

## Quick Reference: Property Name Mapping

| Old (Panel) | New (Assay) | Notes |
|-------------|-------------|-------|
| Panel | Assay | Model name |
| PanelId | AssayId | Primary key |
| PanelName | AssayName | Display name |
| Panel.Slug | Assay.Slug | Identifier string |
| SamplePanel | SampleAssay | Join table |
| SamplePanel.PanelId | SampleAssay.AssayId | Foreign key |
| SamplePanel.TestCategoryId | SampleAssay.TestCategoryId | Same name, moved location |
| SamplePanel.GoalDue | AssayRequest.NeededBy - 3 days | Calculation changed |
| SamplePanel.NeededBy | AssayRequest.NeededBy | Final reporting deadline |
| SamplePanel.Rush | AssayRequest.Rush | Moved to AssayRequest |
| SamplePanelAnalyte | SampleAnalyteReportableResult | Analyte results |
| SamplePanelAnalyte.PotencyTargetLow | SampleAnalyteReportableResult.PotencyTargetLow | Same name |
| SamplePanelAnalyte.PotencyTargetHigh | SampleAnalyteReportableResult.PotencyTargetHigh | Same name |
| SlugConstants.Panels.POTENCY | SlugConstants.Assays.POTENCY | Constant name changed |
| SlugConstants.Panels.MICROBIALS | SlugConstants.Assays.MICROBIALS | Constant name changed |
| SlugConstants.Panels.TERPENES | SlugConstants.Assays.TERPENES | Constant name changed |
| Panel.CcTestPackageId | Assay.CcTestPackageId | **Property doesn't exist yet!** |

## Contact / Questions

For questions about this migration, refer to:
- Solution-level CLAUDE.md for overall architecture
- `NCLims.Models/Lims6000/CLAUDE.md` for new Assay model documentation
- `Lims6000.ClientUIApiBusiness/CLAUDE.md` for API patterns

## Reporting Section Migration Status

### Overview
The reporting section (`MetrcReportingService.cs`) is entirely commented out (~1,204 lines) and requires extensive Panel→Assay migration similar to `ManifestReceivingService.cs`.

### Frontend Updates Completed ✅
**File**: `Lims6000.ClientUIApp/src/sections/reporting/types.ts`

Updated TypeScript types:
- `PanelTypes` enum → `AssayTypes` enum (deprecated old enum kept for backwards compatibility)
- `AssayBadgeRs.panelType` → `AssayBadgeRs.assayType`
- `ReportableAssayRs.panelId` → `ReportableAssayRs.assayId`
- Added `AssaySelectionRs` interface (kept `PanelSelectionRs` deprecated)

### Backend Migration - Partial ✅ (Session: 2025-10-28 Continued)

**File**: `Lims6000.ClientUIApiBusiness/Receiving/MetrcReportingService.cs`

**Status**: Service now compiles with stub implementations

**Completed Work**:
1. ✅ Uncommented interface IMetrcReportingService (lines 22-55)
   - Updated method signatures from Panel to Assay terminology
   - Changed `GetPanels()` → `GetAssays()`
   - Changed `selectedPanelIds` → `selectedAssayIds` in method parameters

2. ✅ Uncommented class and constructor (lines 57-86)
   - Commented out unavailable dependencies: ICcApiService, IMetrcApiServiceJwt
   - All available dependencies properly injected

3. ✅ Created selector methods (lines 210-235)
   - `GetSampleStatuses()` - Returns test status constants
   - `GetClients()` - Returns active clients for current lab
   - `GetAssays()` - Returns active assays for current lab

4. ✅ Created stub implementations for all interface methods (lines 88-131, 1068-1117)
   - All Get*Results methods throw NotImplementedException with message: "Result retrieval requires UiReporterFactory implementation"
   - All sample queue methods throw NotImplementedException with message: "Sample queue methods require Panel→Assay migration"
   - All report generation methods throw NotImplementedException with appropriate messages
   - All CC/METRC integration methods throw NotImplementedException

5. ✅ Created helper methods
   - `ValidateSampleAndGetState()` (lines 1053-1066) - Validates sample access and returns state abbreviation

6. ✅ Created response type classes
   - **CannabinoidResultsRs.cs** - Cannabinoid results structure
   - **ForeignMatterResultsRs.cs** - Foreign matter results structure
   - **HeavyMetalsResultsRs.cs** - Heavy metals results structure
   - **MicrobialsResultsRs.cs** - Microbials results structure
   - **MycotoxinsResultsRs.cs** - Mycotoxins results structure
   - **TerpenesResultsRs.cs** - Terpenes results structure
   - **PesticidesResultsRs.cs** - Pesticides results structure
   - **WaterActivityResultsRs.cs** - Water activity results structure
   - **MoistureContentResultsRs.cs** - Moisture content results structure
   - **ReportPreviewRs.cs** - Report preview response with ReportableAssayRs nested class
   - **DownloadReportResponse.cs** - (already existed)
   - **GenerateReportsResponse.cs** - (already existed)
   - **SendToCcResponse.cs** - (already existed)
   - **SendToMetrcResponse.cs** - (already existed)
   - **SendToCcAndMetrcResponse.cs** - (already existed)

7. ✅ Created extension methods
   - **QueryableExtensions.cs** - Extension methods for projecting queries to response models
   - `ProjectToClientSelectionRs()` - Projects Client queries to ClientSelectionRs
   - `ProjectToAssaySelectionRs()` - Projects Assay queries to AssaySelectionRs

8. ✅ Registered service in Startup.cs (line 282)
   - `services.AddScoped<IMetrcReportingService, MetrcReportingService>();`

**Build Status**: ✅ **Compiles successfully with 0 errors**

**API Controller Status**: ⚠️ MetrcReportingController.cs is still commented out - needs to be uncommented after full implementation

### Backend Migration - Remaining Work 🚫 BLOCKED

**File**: `Lims6000.ClientUIApiBusiness/Receiving/MetrcReportingService.cs`

**Major Methods Requiring Migration**:

1. **GetPanels** (lines 227-235) → **GetAssays**
   - Change `ctx.Panels` to `ctx.Assays`
   - Change `PanelSelectionRs` to `AssaySelectionRs`
   - Remove `PanelTypes.Composite` filter (Assay model doesn't have types)

2. **Sample Queue Methods** (lines 169-208)
   - `GetNonReportedSamples`
   - `GetReportedSamples`
   - `GetArchiveSamples`
   - All use `BuildSampleBaseQuery` which includes `SamplePanels` (lines 892-908)
   - Change: `.Include(s => s.SamplePanels)` → `.Include(s => s.SampleAssays)`
   - Change: `.ThenInclude(sp => sp.Panel)` → `.ThenInclude(sa => sa.Assay)`

3. **Report Preview Methods** (lines 237-343)
   - `GetReportPreview` - Lines 254, 269: Change from `ReportableAssayRs.FetchReportableAssays` to use Assay
   - `RegenerateReportPreview` - Lines 309: Change `FetchReportableAssaysByPanelIds` to `FetchReportableAssaysByAssayIds`
   - Lines 272, 278, 319, 328: Change `panelIds` parameter to `assayIds`

4. **Report Generation Methods** (lines 345-608)
   - `GenerateReports` - Lines 358-361: Change `ctx.SamplePanels` to `ctx.SampleAssays`
   - `GenerateReportsForSample` - Lines 448, 483, 506, 510, 537, 538, 581, 582: Change `SamplePanel` to `SampleAssay`
   - `ProcessRealCoa` - Line 510: Change `p.Panel.Name` to `a.Assay.Name`
   - `GeneratePdfForPreview`, `GenerateCsvForPreview` - Multiple SamplePanel references

5. **Send to CC/METRC Methods** (lines 622-1179)
   - `SendToConfidentCannabis` - Lines 633-636: Change `ctx.SamplePanels` to `ctx.SampleAssays`
   - `SendToMetrc` - Lines 767-770, 1079-1082: Change `ctx.SamplePanels` to `ctx.SampleAssays`
   - `SendToCcAndMetrc` - Depends on above methods

6. **Filter Methods** (lines 954-1051)
   - `ApplySearchFilter` - Lines 977-979: Change `s.SamplePanels.Any(sp => sp.Panel.Slug...` to `s.SampleAssays.Any(sa => sa.Assay.Slug...`
   - `ApplyAssayFilter` - Lines 1005-1007: Change `sp.Panel.Id` to `sa.AssayId`
   - `ApplyDueDateFilter` - Lines 1019-1022: Change `sp.GoalDue` to `ar.NeededBy` (moved to AssayRequest)

### Key Changes Summary

| Line Range | Method | Change Description |
|------------|--------|-------------------|
| 227-235 | GetPanels → GetAssays | Change ctx.Panels to ctx.Assays, return AssaySelectionRs |
| 254 | GetReportPreview | FetchReportableAssays to use Assay model |
| 269, 272, 278 | GetReportPreview | panelIds → assayIds |
| 293-343 | RegenerateReportPreview | selectedPanelIds → selectedAssayIds throughout |
| 358-361 | GenerateReports | ctx.SamplePanels → ctx.SampleAssays |
| 428-471 | GenerateReportsForSample | SamplePanel → SampleAssay, Panel → Assay |
| 483-517 | ProcessRealCoa | SamplePanel → SampleAssay references |
| 519-547 | GeneratePdfForPreview | SamplePanel → SampleAssay |
| 562-594 | GenerateCsvForPreview | SamplePanel → SampleAssay |
| 633-636 | SendToConfidentCannabis | ctx.SamplePanels → ctx.SampleAssays |
| 767-770, 1079-1082 | SendToMetrc | ctx.SamplePanels → ctx.SampleAssays |
| 892-908 | BuildSampleBaseQuery | .Include(s => s.SamplePanels) → .Include(s => s.SampleAssays) |
| 913, 919-926, 933-938 | Build query methods | SamplePanels → SampleAssays |
| 977-979 | ApplySearchFilter | sp.Panel → sa.Assay |
| 1005-1007 | ApplyAssayFilter | sp.Panel.Id → sa.AssayId |
| 1019-1022 | ApplyDueDateFilter | sp.GoalDue → ar.NeededBy (AssayRequest) |

### Dependencies

**MetrcReportingController.cs** is also commented out and depends on this service:
- File: `NCLims.App/ClientUIApiControllers/MetrcReportingController.cs`
- Lines 216-236: GetPanels endpoint needs to call GetAssays
- All other endpoints depend on MetrcReportingService migration

### Estimated Effort

**Large Migration** (~4-6 hours):
- Similar scope to ManifestReceivingService (~1,200 lines)
- Requires updating all EF queries from SamplePanel to SampleAssay
- Report generation logic uses SamplePanel extensively
- CSV/PDF reporters may have Panel dependencies in NCLims.Business

### Frontend Component Updates Needed

After backend migration, these components will need updates:
- `SampleReporting.tsx` - May reference `panelType`, `panelId`
- `SampleTable.tsx` - May reference Panel properties
- `GenerateReportsPreviewModal.tsx` - May reference Panel selection
- `sampleReportingService.ts` - API calls may reference Panel endpoints

---

**Last Updated**: 2025-10-28
**Migration Started**: Previous session
**Migration Status**:
- **Receiving**: ~60% complete (METRC receiving functional with stubs)
- **Reporting**: Service structure complete and compiles, full implementation pending
  - Basic infrastructure in place (response types, extension methods, service registration)
  - All methods have NotImplementedException stubs indicating required work
  - Ready for incremental implementation as features are needed
