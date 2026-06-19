// src/sections/admin/labAssets/labAssetValidation.ts

/**
 * Centralized validation utilities for lab assets
 */

import { ReferenceStandardConcentrationRs } from './types';

export interface LabAssetWithNCTLId {
  nctlId: string;
  active?: boolean;
  // Asset-specific ID field (e.g., purchasedReagentLabAssetId, durableLabAssetId, etc.)
  id?: number;
}

/**
 * Validates NCTL IDs for duplicates within a collection of lab assets
 * Uses the same logic as the server-side validation (Blazor pattern)
 * @param assets Array of assets to validate
 * @param idField Name of the ID field to use for self-exclusion
 * @param includeInactive Whether to include inactive assets in validation (default: false)
 * @returns Array of duplicate NCTL IDs found
 */
export function validateDuplicateNCTLIds<T extends Record<string, any>>(
  assets: T[],
  idField: string,
  includeInactive: boolean = false
): string[] {
  const duplicateNCTLIds: string[] = [];

  // Filter assets based on criteria
  const assetsToCheck = assets.filter(asset => {
    // Skip if no NCTL ID
    if (!asset.nctlId?.trim()) return false;
    
    // Skip inactive assets if not including them
    if (!includeInactive && asset.active === false) return false;
    
    return true;
  });

  // Check each asset for duplicates using Blazor logic
  assetsToCheck.forEach(assetToCheck => {
    const hasDuplicate = assetsToCheck.some(otherAsset => 
      otherAsset.nctlId === assetToCheck.nctlId &&
      otherAsset[idField] !== assetToCheck[idField] // Don't flag the item as duplicate of itself
    );
    
    if (hasDuplicate && !duplicateNCTLIds.includes(assetToCheck.nctlId)) {
      duplicateNCTLIds.push(assetToCheck.nctlId);
    }
  });

  return duplicateNCTLIds;
}

/**
 * Validates that all assets have non-empty NCTL IDs
 * @param assets Array of assets to validate
 * @param includeInactive Whether to include inactive assets in validation (default: false)
 * @returns Number of assets with empty NCTL IDs
 */
export function validateEmptyNCTLIds<T extends LabAssetWithNCTLId>(
  assets: T[],
  includeInactive: boolean = false
): number {
  const assetsToCheck = assets.filter(asset => {
    if (!includeInactive && asset.active === false) return false;
    return true;
  });

  return assetsToCheck.filter(asset => !asset.nctlId?.trim()).length;
}

/**
 * Comprehensive NCTL ID validation for lab assets
 * @param assets Array of assets to validate
 * @param idField Name of the ID field for self-exclusion (e.g., 'purchasedReagentLabAssetId', 'durableLabAssetId')
 * @param options Validation options
 * @returns Validation result with errors
 */
export interface NCTLValidationOptions {
  includeInactive?: boolean;
  requireNCTLId?: boolean;
}

export interface NCTLValidationResult {
  isValid: boolean;
  errors: string[];
}

export function validateNCTLIds<T extends Record<string, any>>(
  assets: T[],
  idField: string,
  options: NCTLValidationOptions = {}
): NCTLValidationResult {
  const { includeInactive = false, requireNCTLId = true } = options;
  const errors: string[] = [];

  // Check for duplicates using Blazor pattern
  const duplicates = validateDuplicateNCTLIds(assets, idField, includeInactive);
  if (duplicates.length > 0) {
    errors.push(`Duplicate NCTL IDs found: ${duplicates.join(', ')}`);
  }

  // Check for empty NCTL IDs if required
  if (requireNCTLId) {
    const emptyCount = validateEmptyNCTLIds(assets, includeInactive);
    if (emptyCount > 0) {
      errors.push(`${emptyCount} asset(s) missing NCTL ID`);
    }
  }

  return {
    isValid: errors.length === 0,
    errors
  };
}

/**
 * Validates reference standard concentrations for proper values
 * @param concentrations Array of concentration records to validate
 * @param reagentNCTLId NCTL ID of the reagent for error reporting
 * @returns Validation result with specific errors
 */
export function validateReferenceStandardConcentrations(
  concentrations: ReferenceStandardConcentrationRs[],
  reagentNCTLId: string
): NCTLValidationResult {
  const errors: string[] = [];
  
  concentrations.forEach((concentration, index) => {
    const compoundLabel = concentration.standardCompound || `Compound #${index + 1}`;
    const reagentLabel = reagentNCTLId || 'Unknown Reagent';
    
    // Validate chromatographic purity
    if (concentration.chromatographicPurity === null || 
        concentration.chromatographicPurity === undefined || 
        concentration.chromatographicPurity <= 0 || 
        concentration.chromatographicPurity > 100) {
      errors.push(`${reagentLabel} - ${compoundLabel}: Chromatographic Purity must be between 0.01% and 100%`);
    }
    
    // Validate measured concentration
    if (concentration.measuredConcentration === null || 
        concentration.measuredConcentration === undefined || 
        concentration.measuredConcentration <= 0) {
      errors.push(`${reagentLabel} - ${compoundLabel}: Measured Concentration must be greater than 0`);
    }
  });
  
  return {
    isValid: errors.length === 0,
    errors
  };
}

/**
 * Validates all reagents and their concentrations for purchased reagent lab assets
 * @param reagents Array of reagents with their concentrations
 * @param options Validation options
 * @returns Comprehensive validation result
 */
export function validatePurchasedReagentLabAssets<T extends Record<string, any>>(
  reagents: T[],
  idField: string,
  options: NCTLValidationOptions = {}
): NCTLValidationResult {
  const allErrors: string[] = [];
  
  // Validate NCTL IDs
  const nctlValidation = validateNCTLIds(reagents, idField, options);
  allErrors.push(...nctlValidation.errors);
  
  // Validate reference standard concentrations for each reagent
  reagents.forEach(reagent => {
    if (reagent.referenceStandardConcentrations && Array.isArray(reagent.referenceStandardConcentrations)) {
      const concentrationValidation = validateReferenceStandardConcentrations(
        reagent.referenceStandardConcentrations,
        reagent.nctlId || 'Unknown'
      );
      allErrors.push(...concentrationValidation.errors);
    }
  });
  
  return {
    isValid: allErrors.length === 0,
    errors: allErrors
  };
}