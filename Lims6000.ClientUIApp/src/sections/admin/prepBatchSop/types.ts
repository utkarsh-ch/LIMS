// src/models/types/prepBatchSops.ts
// Type definitions for prep batch SOPs

import { BatchSopRs, BatchSopSelectionRs } from '../../shared/types/batchSops';

/**
 * Manifest Sample Prep Batch SOP Response
 */
export interface ManifestSamplePrepBatchSopRs {
  /**
   * Primary Key, no display, not editable
   * @validation Required
   */
  manifestSamplePrepBatchSopId: number;

  /**
   * No display, not editable
   * @validation Required
   */
  batchSopId: number;

  /**
   * Sample type
   * @validation Required
   * @ui Dropdown populated with AdminSelectors.ManifestSampleTypeItems
   */
  manifestSampleTypeId: number | null;

  /**
   * Panel group
   * @validation Required
   * @ui Dropdown populated with AdminSelectors.PanelGroupItems
   */
  panelGroupId: number | null;

  /**
   * List of panels
   * @ui Display only. Not editable
   */
  panels: string;

  /**
   * Date when the configuration becomes effective
   * @validation Required
   * @ui ISO 8601 format is the default for System.Text.Json
   * @default DateTime.MaxValue
   */
  effectiveDate: string | null;
}

/**
 * Prep Batch Control Sample Analyte SOP Specification Response
 */
export interface PrepBatchControlSampleAnalyteSopSpecificationRs {
  /** Primary Key. No display, no edit */
  controlSampleAnalyteSopSpecificationId: number;

  /** Foreign Key. No display, no edit */
  prepBatchSopControlSampleId: number;

  /**
   * Analyte
   * @validation Required
   * @ui Dropdown control. Use AdminSelectors.Compounds
   */
  analyteId: number | null;

  /** Expected recovery percentage */
  expectedRecovery: number | null;

  /** QC type */
  qCType: number | null;
}

/**
 * Prep Batch SOP Control Sample Response
 */
export interface PrepBatchSopControlSampleRs {
  /** Primary Key. No display */
  prepBatchSopControlSampleId: number;

  /**
   * Position in the batch
   * @validation Required
   * @ui Dropdown control. Use AdminSelectors.SopBatchPositionTypes
   */
  sopBatchPositionType: string | null;

  /**
   * Order for control samples
   * @validation Required
   */
  controlSampleOrder: number | null;

  /** First QC factor */
  qCFactor1: number | null;

  /** Second QC factor */
  qCFactor2: number | null;

  /** Lower bound of QC target range */
  qCTargetRangeLow: number | null;

  /** Upper bound of QC target range */
  qCTargetRangeHigh: number | null;

  /** Number of historical days to consider */
  historicalDays: number | null;

  /**
   * Control sample specification
   * @validation Required
   * @ui Dropdown Control. Use AdminSelectors.ControlSampleSpecifications
   */
  controlSampleSpecification: number | null;

  /** Collection of control sample analyte specifications */
  controlSampleAnalyteSpecificationRss: PrepBatchControlSampleAnalyteSopSpecificationRs[];
}

/**
 * Prep Batch SOP Duplicate Control Sample Response
 */
export interface PrepBatchSopDupControlSampleRs extends PrepBatchSopControlSampleRs {
  /** Partner control sample ID */
  partnerSopControlSampleId: number | null;
}

/**
 * Prep Batch SOP Selection Response
 */
export interface PrepBatchSopSelectionRs extends BatchSopSelectionRs {
  /** Collection of sample configurations */
  manifestSamplePrepBatchSopRss?: ManifestSamplePrepBatchSopRs[];

  /**
   * Type discriminator
   * @internal Used by API for polymorphic deserialization
   */
  $type: string;
}

/**
 * Prep Batch SOP Response
 */
export interface PrepBatchSopRs extends BatchSopRs {
  /**
   * Maximum number of samples per batch
   */
  maxSamplesPerBatch: number | null;

  /**
   * Default dilution factor
   */
  defaultDilution: number | null;

  /**
   * Default extraction volume in milliliters
   */
  defaultExtractionVolumeMl: number | null;

  /**
   * Default injection volume in microliters
   */
  defaultInjectionVolumeUl: number | null;

  /**
   * Maximum sample weight in grams
   */
  maxWeightG: number | null;

  /**
   * Minimum sample weight in grams
   */
  minWeightG: number | null;

  /** Collection of sample type configurations for this SOP */
  manifestSamplePrepBatchSopRss: ManifestSamplePrepBatchSopRs[];

  /** Collection of control samples for this SOP */
  prepBatchSopControlSamples: PrepBatchSopControlSampleRs[];
}
