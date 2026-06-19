# Assay Schema Documentation - Lims6000

## Overview

This document describes the new Lims6000 schema structure for managing laboratory assays, samples, and analytical results. The new schema replaces the legacy Lims5000 Panel-based structure with a more streamlined Assay-based model that better reflects the laboratory's actual workflow.

## Key Terminology Changes from Lims5000 to Lims6000

| Legacy (Lims5000) | New (Lims6000) | Description |
|-------------------|----------------|-------------|
| PanelGroup | **Assay** | Represents a type of test (e.g., Cannabinoids, Terpenes, Pesticides/Microbials) |
| Panel | *(deprecated)* | Previously separate Panels like Pesticides and Microbials are now unified under single Assays |
| PanelPanel | **AssayBundle** | Groups multiple Assays together for bundled testing |
| SamplePanel | **SampleAssay** | Links a Sample to an Assay (one per Sample+Assay regardless of retests) |
| SamplePanelAnalyte | **SampleAnalyteReportableResult** | Aggregates all measurements for an analyte under the same assay |

## Core Concepts

### Assays
- Have a **Name** and **Slug**
- The **Slug** is used during Manifest importing to determine which Assays are required for testing
- Examples: Cannabinoids, Terpenes, Pesticides/Microbials
- In the new system, Pesticides and Microbials that were separate Panels with the same PanelGroup are now a single Assay

### AssayBundles
- Group multiple Assays together
- Have a **Name** and **Slug**  
- Allow manifest imports to request multiple Assays via a single AssayBundle Slug
- Many-to-many relationship with Assays (an Assay can appear in multiple bundles)

### Key Improvements
1. **No duplicate SampleAssay records for retests** - Only one SampleAssay per Sample+Assay combination
2. **Aggregated results** - All measurements for an analyte under the same assay are aggregated in SampleAnalyteReportableResult
3. **Better workflow modeling** - The structure now faithfully represents the lab's actual testing workflow

## Schema Diagram

```
┌─────────────────────────────────────────────────────────────────────────┐
│                               MANIFEST                                  │
├─────────────────────────────────────────────────────────────────────────┤
│ + Id                                                                    │
│ + MetrcManifestId (string)                                             │
│ + LabManifestNr (int)                                                  │
│ + ReceivedOn (DateTime)                                                │
│ + ClientStateLicenseId (int?)                                          │
│ + LabId (int)                                                          │
│ + StateId (int)                                                        │
└──────────────────────┬──────────────────────────────────────────────────┘
                       │ 1
                       │
                       │ * (ICollection<Sample>)
                       ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                                SAMPLE                                   │
├─────────────────────────────────────────────────────────────────────────┤
│ + Id                                                                    │
│ + LabSampleNr (int)                                                    │
│ + MetrcPackageNr (string)                                              │
│ + ItemCategoryId (int)                                                 │
│ + ManifestId (int) [FK]                                                │
│ + BundledSlug (string) - drives Assay selection                        │
│ + BundledPanelSlugs (string) - drives Assay selection                  │
│ + Retest (bool)                                                        │
│ + ReceivedOn (DateTime?)                                               │
└──────────────────────┬──────────────────────────────────────────────────┘
                       │ 1
                       │
                       │ * (ICollection<SampleAssay>)
                       ▼
┌─────────────────────────────────────────────────────────────────────────┐
│                            SAMPLE ASSAY                                 │
│               (One per Sample+Assay, regardless of retests)             │
├─────────────────────────────────────────────────────────────────────────┤
│ + Id                                                                    │
│ + SampleId (int) [FK]                                                  │
│ + AssayId (int) [FK]                                                   │
│ + PassFailComplete (enum)                                              │
│ + PrepBatchSopId (int)                                                 │
│ + AnalyticalBatchSopId (int)                                           │
│ + TestCategoryId (int?)                                                │
└────────┬───────────────────────────┬────────────────────────────────────┘
         │                           │
         │ * (ICollection            │ * (ICollection
         │   <AssayRequest>)         │   <SampleAnalyteReportableResult>)
         ▼                           ▼
┌──────────────────────┐    ┌─────────────────────────────────────────────┐
│    ASSAY REQUEST     │    │     SAMPLE ANALYTE REPORTABLE RESULT       │
├──────────────────────┤    │    (Aggregates all measurements for an      │
│ + Id                 │    │     Analyte under the same Assay)          │
│ + SampleAssayId [FK] │    ├─────────────────────────────────────────────┤
│ + RequestedOn        │    │ + Id                                        │
│ + NeededBy           │    │ + SampleAssayId (int) [FK]                 │
│ + FromManifest       │    │ + AnalyteId (int) [FK]                     │
│ + NumberOfReplicates │    │ + AverageResult (double?)                   │
│ + PrepBatchId (int?) │    │ + ContainerResult (double?)                 │
│ + PassFailComplete   │    │ + ServingResult (double?)                   │
│ + Comments           │    │ + LLoq (double?)                            │
│ + Rush               │    │ + ULoq (double?)                            │
└──────────────────────┘    │ + ActionLimit (double?)                     │
                            │ + Failed (bool?)                            │
                            │ + CompleteResultSet (bool)                  │
                            └─────────────────────────────────────────────┘

Supporting Entities:
┌─────────────────────────────┐        ┌────────────────────────────────┐
│           ASSAY             │   *  * │        ASSAY BUNDLE           │
├─────────────────────────────┤◄──────►├────────────────────────────────┤
│ + Name (string)             │        │ + Name (string)                │
│ + Slug (string)             │        │ + Slug (string)                │
│ + LabId (int)               │        │ + LabId (int)                  │
│ + Price (decimal?)          │        │ + Assays (ICollection<Assay>)  │
│ + TestCategoryId (int?)     │        └────────────────────────────────┘
│ + AssayBundle               │
│   (ICollection<AssayBundle>)│
└─────────────────────────────┘
         Many-to-Many
    (likely via junction table)
```

## Workflow

### Manifest Import Process
1. **Manifest** is imported, creating rows in the Manifest and Sample tables
2. **SampleAssay** records are created for each type of assay required (driven by Slugs)
3. **AssayRequest** is created to track testing requirements
4. On first batch creation for testing, **SampleAnalyteReportableResult** rows are added

### Key Points
- Only **one SampleAssay** per Sample and Assay combination, regardless of retests
- All measurements for an analyte are **aggregated** in SampleAnalyteReportableResult
- Retesting does NOT create duplicate SampleAssay records

## Reporting on Sample Results

To generate comprehensive reports on a Sample's measurement results, the following graph needs to be fetched:

### Core Result Path
- **Sample** → **SampleAssays** → **SampleAnalyteReportableResults**
  - Provides all aggregated analytical results for each analyte tested under each assay

### Required Context Information

| Entity | Accessed Via | Provides |
|--------|--------------|----------|
| **Manifest** | Sample.ManifestId | Client/License info, Received date, METRC tracking |
| **Assay** | SampleAssay.AssayId | Test name and category, What was actually tested |
| **PrepBatchSop** | SampleAssay.PrepBatchSopId | Sample preparation methods, Extraction protocols |
| **AnalyticalBatchSop** | SampleAssay.AnalyticalBatchSopId | Analytical methods used, Instrument parameters, QC criteria |
| **Analyte** | SampleAnalyteReportableResult.AnalyteId | Analyte name, Limits/thresholds, Display order |

This graph structure provides everything needed for comprehensive reporting:
- What was tested (Assays)
- How it was prepared and analyzed (BatchSops)
- The aggregated results (SampleAnalyteReportableResults)
- Pass/fail status at both the assay and analyte levels
- Complete chain of custody (Manifest)

The key advantage is that **SampleAnalyteReportableResult** aggregates ALL measurements including retests, providing a complete analytical picture without traversing multiple retest records.

## Migration Notes

When migrating from Lims5000 to Lims6000:
- PanelGroup data maps to → Assay
- PanelPanel data maps to → AssayBundle  
- SamplePanel data maps to → SampleAssay (with consolidation for retests)
- SamplePanelAnalyte data maps to → SampleAnalyteReportableResult (with aggregation)

**Note:** No mapping or migrations have been created yet - only the C# model classes have been modified to reflect this new structure.