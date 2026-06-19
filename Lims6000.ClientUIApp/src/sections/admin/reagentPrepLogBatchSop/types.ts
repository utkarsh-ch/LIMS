// src/sections/admin/reagentPrepLogBatchSop/types.ts

import { BatchSopRs } from '../../shared/types/batchSops';

/**
 * ReagentPrepLogBatchSopRs
 * 
 * Represents a reagent preparation log batch SOP in the laboratory system.
 * This SOP defines the standard operating procedures for preparing reagents.
 * 
 * API Endpoints:
 * - GET: /api/admin/FetchReagentPrepLogBatchSopRss/{labId}
 * - PUT: /api/admin/UpsertReagentPrepLogBatchSopRss/{labId}
 */
export interface ReagentPrepLogBatchSopRs extends BatchSopRs {
  /**
   * Primary key identifier
   * @ui No display, not editable
   */
  reagentPrepLogBatchSopId: number;

  /**
   * Reference to the lab asset type that will be produced
   * @validation Required, must be greater than zero
   * @ui Dropdown control. Use AdminSelectors.LabAssetTypes
   */
  labAssetTypeId: number | null;

  /**
   * Number of days until the prepared reagent expires
   * @validation Required, must be greater than zero
   */
  expiryDays: number | null;

  /**
   * Date when this SOP becomes effective
   * @validation Required, must be greater than DateTime.MinValue
   */
  effectiveOn: Date | null;
}