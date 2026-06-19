import React, { useState, useEffect, useCallback, useMemo } from 'react';
import {
  SearchOutlined,
  PlusOutlined,
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  DeleteOutlined,
  ExperimentOutlined,
  PaperClipOutlined,
} from '@ant-design/icons';
import {
  Typography,
  Spin,
  Alert,
  Input,
  Button,
  Space,
  message,
  Checkbox,
  Table,
  Modal,
  Form,
  Select,
  DatePicker,
  InputNumber,
  Popconfirm,
  Row,
  Col,
  Tag,
  Tooltip,
} from 'antd';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';

import { useUnsavedChanges } from '../../../contexts/NavigationProtectionContext';
import { AdminSelectors } from '../../shared/types/common';
import CardSection from '../../shared/components/CardSection';
import PageHeader from '../../shared/components/PageHeader';
import { fetchSelectors } from '../../shared/sharedService';
import { useLabContext } from '../auth/useLabContext';
import { fetchPurchasedReagentLabAssets, upsertPurchasedReagentLabAssets, fetchLabAssetTypes } from './labAssetService';
import { PurchasedReagentLabAssetRs, LabAssetTypeRs, ReferenceStandardConcentrationRs } from './types';
import DocumentManagerModal from './DocumentManagerModal';
import { validateNCTLIds, validatePurchasedReagentLabAssets } from './labAssetValidation';

const { Text } = Typography;
const { TextArea } = Input;

// Enhanced interface for API submission (matches server-side PurchasedReagentLabAssetVm)
interface PurchasedReagentWithConcentrations extends PurchasedReagentLabAssetRs {
  ReferenceStandardConcentrations: ReferenceStandardConcentrationRs[]; // Match server property name (PascalCase)
}

// Enhanced concentration interface with client-side tracking
interface EnhancedReferenceStandardConcentration extends ReferenceStandardConcentrationRs {
  uniqueId: string; // For client-side tracking
}

interface EnhancedPurchasedReagentLabAsset extends PurchasedReagentLabAssetRs {
  uniqueId: string;
  referenceStandardConcentrations: EnhancedReferenceStandardConcentration[]; // Match server property name
}

interface EnhancedLabAssetType extends LabAssetTypeRs {
  purchasedReagents: EnhancedPurchasedReagentLabAsset[];
}

// Field validation helper functions
const validateField = (fieldName: string, value: any, selectors?: AdminSelectors | null): string | null => {
  switch (fieldName) {
    case 'nctlId':
      if (!value?.trim()) return 'NCTL ID is required';
      if (value.length > 50) return 'NCTL ID cannot exceed 50 characters';
      break;
    case 'purchaseOrder':
      if (value && value.length > 250) return 'Purchase Order cannot exceed 250 characters';
      break;
    case 'manufacturer':
      if (value && value.length > 250) return 'Manufacturer cannot exceed 250 characters';
      break;
    case 'partNumber':
      if (value && value.length > 250) return 'Part Number cannot exceed 250 characters';
      break;
    case 'standardSolvent':
      if (value && value.length > 250) return 'Standard Solvent cannot exceed 250 characters';
      break;
    case 'concUoM':
      if (value && value.length > 50) return 'Concentration UoM cannot exceed 50 characters';
      break;
    case 'quantityUoM':
      if (value && value.length > 50) return 'Quantity UoM cannot exceed 50 characters';
      break;
    case 'unitSizeUoM':
      if (value && value.length > 50) return 'Unit Size UoM cannot exceed 50 characters';
      break;
    case 'lotNumber':
      if (value && value.length > 250) return 'Lot Number cannot exceed 250 characters';
      break;
    case 'storageLocation':
      if (value && value.length > 250) return 'Storage Location cannot exceed 250 characters';
      break;
    case 'storageConditions':
      if (value && value.length > 250) return 'Storage Conditions cannot exceed 250 characters';
      break;
    case 'status':
      if (!value?.trim()) return 'Status is required';
      if (value?.trim() && selectors?.reagentDispositions) {
        const validStatuses = selectors.reagentDispositions.map(item => item.label.replace(/\s+/g, ''));
        if (!validStatuses.includes(value)) return 'Please enter a valid reagent status';
      }
      break;
    case 'effectiveOn':
      if (!value) return 'Effective On date is required';
      break;
    case 'labAssetTypeId':
      if (!value || value <= 0) return 'Lab Asset Type is required';
      break;
  }
  return null;
};

const getFieldValidationStatus = (fieldName: string, value: any, selectors?: AdminSelectors | null): 'error' | undefined => {
  return validateField(fieldName, value, selectors) ? 'error' : undefined;
};

const PurchasedReagentLabAssetManagement: React.FC = () => {
  const { currentLab } = useLabContext();
  const [labAssetTypes, setLabAssetTypes] = useState<EnhancedLabAssetType[]>([]);
  const [originalData, setOriginalData] = useState<EnhancedLabAssetType[]>([]);
  const [selectors, setSelectors] = useState<AdminSelectors | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [filteredData, setFilteredData] = useState<EnhancedLabAssetType[]>([]);
  const [showInactive, setShowInactive] = useState<boolean>(false);
  const [showReferenceStandardOnly, setShowReferenceStandardOnly] = useState<boolean>(false);

  // Edit mode state
  const [editMode, setEditMode] = useState<boolean>(false);

  // Modal state for adding/editing assets
  const [modalVisible, setModalVisible] = useState<boolean>(false);
  const [editingAsset, setEditingAsset] = useState<EnhancedPurchasedReagentLabAsset | null>(null);
  const [editingAssetTypeId, setEditingAssetTypeId] = useState<number>(0);
  const [form] = Form.useForm();

  // Document manager modal state
  const [documentModalVisible, setDocumentModalVisible] = useState<boolean>(false);
  const [documentEntityId, setDocumentEntityId] = useState<number>(0);
  const [documentEntityName, setDocumentEntityName] = useState<string>('');
  const [documentEntityType, setDocumentEntityType] = useState<'LabAssetType' | 'LabAsset'>('LabAsset');

  // Enhanced change detection (excludes compound changes since they save separately)
  const hasDataChanges = useMemo(() => {
    if (originalData.length === 0 && labAssetTypes.length === 0) return false;
    
    const normalizeForComparison = (data: EnhancedLabAssetType[]) => data;
    
    const normalizedOriginal = normalizeForComparison(originalData);
    const normalizedCurrent = normalizeForComparison(labAssetTypes);
    
    return JSON.stringify(normalizedOriginal) !== JSON.stringify(normalizedCurrent);
  }, [originalData, labAssetTypes]);
  
  const hasUnsavedChanges = useMemo(() => {
    return editMode || hasDataChanges;
  }, [editMode, hasDataChanges]);

  // Generate unique ID
  const generateUniqueId = () => `temp_${Date.now()}_${Math.random()}`;

  // Check for validation errors to disable save button
  const hasValidationErrors = useMemo(() => {
    if (!editMode) return false;
    
    const allCurrentReagents = labAssetTypes.flatMap(at => at.purchasedReagents);
    const validationResult = validatePurchasedReagentLabAssets(allCurrentReagents, 'purchasedReagentLabAssetId', {
      includeInactive: false,
      requireNCTLId: true
    });
    
    return !validationResult.isValid;
  }, [labAssetTypes, editMode]);

  // Get validation errors for specific reagent
  const getReagentValidationErrors = useCallback((reagent: EnhancedPurchasedReagentLabAsset) => {
    if (!editMode) return [];
    
    const errors: string[] = [];
    
    // Check NCTL ID
    if (!reagent.nctlId?.trim()) {
      errors.push('Missing NCTL ID');
    } else {
      const allCurrentReagents = labAssetTypes.flatMap(at => at.purchasedReagents);
      const duplicateNCTLId = allCurrentReagents.find(r => 
        r.nctlId === reagent.nctlId &&
        r.purchasedReagentLabAssetId !== reagent.purchasedReagentLabAssetId &&
        r.active !== false
      );
      if (duplicateNCTLId) {
        errors.push('Duplicate NCTL ID');
      }
    }
    
    // Check concentration values for reference standards
    if (reagent.referenceStandardConcentrations) {
      reagent.referenceStandardConcentrations.forEach((concentration, index) => {
        if (concentration.chromatographicPurity <= 0 || concentration.chromatographicPurity > 100) {
          errors.push(`${concentration.standardCompound}: Invalid purity`);
        }
        if (concentration.measuredConcentration <= 0) {
          errors.push(`${concentration.standardCompound}: Invalid concentration`);
        }
      });
    }
    
    return errors;
  }, [labAssetTypes, editMode]);

  // Helper function to safely compare dates (handles both string and Date types)
  const compareDates = (date1: string | Date | null | undefined, date2: string | Date | null | undefined): boolean => {
    if (!date1 && !date2) return true;
    if (!date1 || !date2) return false;
    
    const time1 = typeof date1 === 'string' ? new Date(date1).getTime() : date1.getTime();
    const time2 = typeof date2 === 'string' ? new Date(date2).getTime() : date2.getTime();
    
    return time1 === time2;
  };

  // Load data function
  const loadData = useCallback(async () => {
    if (!currentLab?.labId) return;

    try {
      setLoading(true);
      setError(null);

      const [assetsData, assetTypesData, selectorsData] = await Promise.all([
        fetchPurchasedReagentLabAssets(currentLab.labId),
        fetchLabAssetTypes(currentLab.labId),
        fetchSelectors(currentLab.labId),
      ]);

      // Filter asset types to only Purchased Reagent types
      const purchasedReagentTypes = assetTypesData.filter(
        at => at.assetType === 'PurchasedReagent'
      );

      // Group assets by asset type and enhance with unique IDs
      const enhancedAssetTypes: EnhancedLabAssetType[] = purchasedReagentTypes.map(assetType => {
        const reagentsForType = assetsData.filter(asset => asset.labAssetTypeId === assetType.labAssetTypeId);
        
        const enhancedReagents: EnhancedPurchasedReagentLabAsset[] = reagentsForType.map(reagent => {
          // Debug: Log concentration data
          if (reagent.referenceStandardConcentrationRss && reagent.referenceStandardConcentrationRss.length > 0) {
            console.log(`Reagent ${reagent.nctlId} has ${reagent.referenceStandardConcentrationRss.length} concentrations:`, reagent.referenceStandardConcentrationRss);
          }
          
          return {
            ...reagent,
            uniqueId: generateUniqueId(),
            // Preserve existing concentrations from API, or empty array for new reagents
            referenceStandardConcentrations: (reagent.referenceStandardConcentrationRss || []).map(conc => ({
              ...conc,
              uniqueId: generateUniqueId() // Add client-side tracking ID
            })),
          };
        });

        return {
          ...assetType,
          purchasedReagents: enhancedReagents,
        };
      });

      setLabAssetTypes(enhancedAssetTypes);
      setOriginalData(JSON.parse(JSON.stringify(enhancedAssetTypes)));
      setSelectors(selectorsData);
    } catch (error) {
      console.error('Error loading data:', error);
      setError('Failed to load purchased reagent lab assets');
    } finally {
      setLoading(false);
    }
  }, [currentLab?.labId]);

  // Create reference concentrations from lab asset type compounds (matches Blazor pattern)
  const createReferenceConcentrationsForNewReagent = (labAssetTypeId: number): EnhancedReferenceStandardConcentration[] => {
    // Find the lab asset type and get its compounds
    const assetType = labAssetTypes.find(at => at.labAssetTypeId === labAssetTypeId);
    if (!assetType || !assetType.referenceStandardCompoundRss) {
      return [];
    }
    
    // Create reference concentrations for each compound defined at the asset type level
    // This matches the Blazor pattern: lines 235-242 in PurchasedReagentComponent.razor.cs
    return assetType.referenceStandardCompoundRss.map(compound => ({
      referenceStandardConcentrationId: 0, // New concentration, will get ID from server
      purchasedReagentLabAssetId: 0, // Will be set when reagent is saved
      referenceStandardCompoundId: compound.referenceStandardCompoundId, // Link to the compound definition
      standardCas: compound.standardCas,
      standardCompound: compound.standardName,
      targetCas: '', // These will be populated from server based on analyteId
      targetCompound: '', // These will be populated from server based on analyteId
      unitsOfMeasure: null, // Will be populated from server
      chromatographicPurity: null, // Default value - user needs to enter
      measuredConcentration: null, // Default value - user needs to enter
      active: true, // New concentrations are active by default
      uniqueId: generateUniqueId(), // Add client-side tracking ID
    }));
  };

  // Save function
  const saveAllChanges = useCallback(async (): Promise<boolean> => {
    try {
      setSaving(true);

      // Only include new and changed reagents (with concentrations)
      const changedReagents: PurchasedReagentWithConcentrations[] = [];
      
      labAssetTypes.forEach(assetType => {
        const originalAssetType = originalData.find(orig => orig.labAssetTypeId === assetType.labAssetTypeId);
        
        assetType.purchasedReagents.forEach(reagent => {
          let shouldInclude = false;
          
          // Find original reagent for comparison (define once, use everywhere)
          const originalReagent = originalAssetType?.purchasedReagents.find(
            orig => orig.purchasedReagentLabAssetId === reagent.purchasedReagentLabAssetId
          );
          
          // Check if it's a new reagent (ID <= 0)
          if (reagent.purchasedReagentLabAssetId <= 0) {
            shouldInclude = true;
          } else if (originalReagent) {
            // Compare key fields to detect changes
            const hasBasicChanges = (
              originalReagent.nctlId !== reagent.nctlId ||
              originalReagent.status !== reagent.status ||
              !compareDates(originalReagent.effectiveOn, reagent.effectiveOn) ||
              !compareDates(originalReagent.expiresOn, reagent.expiresOn) ||
              originalReagent.purchaseOrder !== reagent.purchaseOrder ||
              originalReagent.manufacturer !== reagent.manufacturer ||
              originalReagent.partNumber !== reagent.partNumber ||
              originalReagent.standardSolvent !== reagent.standardSolvent ||
              originalReagent.concentration !== reagent.concentration ||
              originalReagent.concUoM !== reagent.concUoM ||
              originalReagent.quantity !== reagent.quantity ||
              originalReagent.quantityUoM !== reagent.quantityUoM ||
              originalReagent.unitSize !== reagent.unitSize ||
              originalReagent.unitSizeUoM !== reagent.unitSizeUoM ||
              !compareDates(originalReagent.receivedOn, reagent.receivedOn) ||
              originalReagent.receivedById !== reagent.receivedById ||
              originalReagent.notes !== reagent.notes ||
              originalReagent.lotNumber !== reagent.lotNumber ||
              originalReagent.storageLocation !== reagent.storageLocation ||
              originalReagent.storageConditions !== reagent.storageConditions ||
              originalReagent.labAssetVendorId !== reagent.labAssetVendorId ||
              originalReagent.active !== reagent.active
            );
            
            // Check for changes in reference standard concentrations
            const hasConcentrationChanges = (() => {
              const originalConcentrations = originalReagent.referenceStandardConcentrations || [];
              const currentConcentrations = reagent.referenceStandardConcentrations || [];
              
              // Different number of concentrations
              if (originalConcentrations.length !== currentConcentrations.length) {
                return true;
              }
              
              // Compare each concentration
              return currentConcentrations.some(current => {
                const original = originalConcentrations.find(orig => 
                  orig.uniqueId === current.uniqueId || (orig.id > 0 && orig.id === current.id)
                );
                
                if (!original) {
                  console.log('Found new concentration:', current);
                  return true; // New concentration
                }
                
                // Check for changes in concentration values
                const hasChanges = (
                  original.analyteId !== current.analyteId ||
                  original.chromatographicPurity !== current.chromatographicPurity ||
                  original.measuredConcentration !== current.measuredConcentration
                );
                
                if (hasChanges) {
                  console.log('Found concentration changes:', {
                    original: {
                      chromatographicPurity: original.chromatographicPurity,
                      measuredConcentration: original.measuredConcentration
                    },
                    current: {
                      chromatographicPurity: current.chromatographicPurity,
                      measuredConcentration: current.measuredConcentration
                    }
                  });
                }
                
                return hasChanges;
              });
            })();
            
            if (hasBasicChanges || hasConcentrationChanges) {
              shouldInclude = true;
            }
          }
          
          if (shouldInclude) {
            // Debug: Compare original vs current reagent data
            console.log('=== REAGENT COMPARISON ===');
            console.log('Original reagent effectiveOn:', originalReagent?.effectiveOn);
            console.log('Current reagent effectiveOn:', reagent.effectiveOn);
            console.log('Original reagent all fields:', originalReagent ? Object.keys(originalReagent) : 'No original');
            console.log('Current reagent all fields:', Object.keys(reagent));
            
            // Check if effectiveOn is missing or different
            if (originalReagent && originalReagent.effectiveOn !== reagent.effectiveOn) {
              console.warn('EffectiveOn changed!', {
                original: originalReagent.effectiveOn,
                current: reagent.effectiveOn
              });
            }
            
            console.log('Including reagent for save:', {
              nctlId: reagent.nctlId,
              effectiveOn: reagent.effectiveOn,
              effectiveOnType: typeof reagent.effectiveOn,
              isDate: reagent.effectiveOn instanceof Date,
              status: reagent.status,
              labAssetTypeId: reagent.labAssetTypeId
            });
            
            // Convert back to API format including concentrations
            const apiReagent: PurchasedReagentWithConcentrations = {
              purchasedReagentLabAssetId: reagent.purchasedReagentLabAssetId,
              nctlId: reagent.nctlId,
              labAssetTypeId: reagent.labAssetTypeId,
              labAssetTypeName: reagent.labAssetTypeName,
              effectiveOn: (() => {
                let dateValue;
                
                if (reagent.effectiveOn instanceof Date) {
                  dateValue = reagent.effectiveOn.toISOString();
                } else if (reagent.effectiveOn && typeof reagent.effectiveOn === 'string') {
                  // Ensure it's a valid date string
                  const date = new Date(reagent.effectiveOn);
                  if (isNaN(date.getTime())) {
                    console.warn('Invalid date string, using current date as fallback:', reagent.effectiveOn);
                    dateValue = new Date().toISOString();
                  } else {
                    dateValue = reagent.effectiveOn;
                  }
                } else {
                  // Fallback to current date if effectiveOn is null/undefined/invalid
                  console.warn('Missing effectiveOn date, using current date as fallback:', reagent.effectiveOn);
                  dateValue = new Date().toISOString();
                }
                
                console.log('Final effectiveOn value being sent:', dateValue);
                return dateValue;
              })(),
              status: reagent.status,
              expiresOn: reagent.expiresOn instanceof Date ? reagent.expiresOn.toISOString() : reagent.expiresOn,
              purchaseOrder: reagent.purchaseOrder,
              manufacturer: reagent.manufacturer,
              partNumber: reagent.partNumber,
              standardSolvent: reagent.standardSolvent,
              concentration: reagent.concentration,
              concUoM: reagent.concUoM,
              quantity: reagent.quantity,
              quantityUoM: reagent.quantityUoM,
              unitSize: reagent.unitSize,
              unitSizeUoM: reagent.unitSizeUoM,
              receivedOn: reagent.receivedOn instanceof Date ? reagent.receivedOn.toISOString() : reagent.receivedOn,
              receivedById: reagent.receivedById,
              receivedByName: reagent.receivedByName,
              notes: reagent.notes,
              lotNumber: reagent.lotNumber,
              storageLocation: reagent.storageLocation,
              storageConditions: reagent.storageConditions,
              labAssetVendorId: reagent.labAssetVendorId,
              labAssetVendorName: reagent.labAssetVendorName,
              active: reagent.active,
              labId: reagent.labId,
              // Include reference concentrations (match server-side property name - PascalCase)
              // Strip out uniqueId before sending to API
              ReferenceStandardConcentrations: (reagent.referenceStandardConcentrations || []).map(({ uniqueId, ...conc }) => conc),
            };
            changedReagents.push(apiReagent);
          }
        });
      });
      
      console.log(`Saving ${changedReagents.length} changed/new reagents out of ${labAssetTypes.flatMap(at => at.purchasedReagents).length} total reagents`);
      
      // Debug: Log the concentration data being sent
      changedReagents.forEach((reagent, index) => {
        if (reagent.ReferenceStandardConcentrations && reagent.ReferenceStandardConcentrations.length > 0) {
          console.log(`Reagent ${index + 1} (${reagent.nctlId}):`, {
            concentrationCount: reagent.ReferenceStandardConcentrations.length,
            concentrations: reagent.ReferenceStandardConcentrations
          });
        }
      });

      // Skip saving if no changes (but allow saving in edit mode even if no changes detected)
      if (changedReagents.length === 0 && !editMode) {
        message.info('No changes to save');
        return true;
      }
      
      // If in edit mode but no changes detected, check if we have any reagents at all
      if (changedReagents.length === 0 && editMode) {
        const allReagents = labAssetTypes.flatMap(at => at.purchasedReagents);
        if (allReagents.length > 0) {
          // Include all reagents for consistency in edit mode
          labAssetTypes.forEach(assetType => {
            assetType.purchasedReagents.forEach(reagent => {
              changedReagents.push({
                purchasedReagentLabAssetId: reagent.purchasedReagentLabAssetId,
                labAssetTypeId: reagent.labAssetTypeId,
                nctlId: reagent.nctlId,
                status: reagent.status,
                effectiveOn: reagent.effectiveOn,
                expiresOn: reagent.expiresOn,
                purchaseOrder: reagent.purchaseOrder,
                manufacturer: reagent.manufacturer,
                partNumber: reagent.partNumber,
                standardSolvent: reagent.standardSolvent,
                concentration: reagent.concentration,
                concUoM: reagent.concUoM,
                quantity: reagent.quantity,
                quantityUoM: reagent.quantityUoM,
                notes: reagent.notes,
                active: reagent.active,
                labId: reagent.labId,
                ReferenceStandardConcentrations: concentrations[reagent.nctlId] || []
              });
            });
          });
        }
        
        if (changedReagents.length === 0) {
          message.info('No changes to save');
          setEditMode(false);
          return true;
        }
      }
      
      // Comprehensive client-side validation (matching server-side validation rules)
      const validationErrors: string[] = [];
      changedReagents.forEach((reagent, index) => {
        const reagentLabel = reagent.nctlId || `Reagent #${index + 1}`;
        
        // Required field validations
        if (!reagent.nctlId?.trim()) {
          validationErrors.push(`${reagentLabel}: NCTL ID is required`);
        }
        if (!reagent.labAssetTypeId || reagent.labAssetTypeId <= 0) {
          validationErrors.push(`${reagentLabel}: Lab Asset Type is required`);
        }
        if (!reagent.status?.trim()) {
          validationErrors.push(`${reagentLabel}: Status is required`);
        }

        // Length validations (matching server-side MaximumLength rules)
        if (reagent.nctlId && reagent.nctlId.length > 50) {
          validationErrors.push(`${reagentLabel}: NCTL ID cannot exceed 50 characters`);
        }
        if (reagent.purchaseOrder && reagent.purchaseOrder.length > 250) {
          validationErrors.push(`${reagentLabel}: Purchase Order cannot exceed 250 characters`);
        }
        if (reagent.manufacturer && reagent.manufacturer.length > 250) {
          validationErrors.push(`${reagentLabel}: Manufacturer cannot exceed 250 characters`);
        }
        if (reagent.partNumber && reagent.partNumber.length > 250) {
          validationErrors.push(`${reagentLabel}: Part Number cannot exceed 250 characters`);
        }
        if (reagent.standardSolvent && reagent.standardSolvent.length > 250) {
          validationErrors.push(`${reagentLabel}: Standard Solvent cannot exceed 250 characters`);
        }
        if (reagent.concUoM && reagent.concUoM.length > 50) {
          validationErrors.push(`${reagentLabel}: Concentration UoM cannot exceed 50 characters`);
        }
        if (reagent.quantityUoM && reagent.quantityUoM.length > 50) {
          validationErrors.push(`${reagentLabel}: Quantity UoM cannot exceed 50 characters`);
        }
        if (reagent.unitSizeUoM && reagent.unitSizeUoM.length > 50) {
          validationErrors.push(`${reagentLabel}: Unit Size UoM cannot exceed 50 characters`);
        }
        if (reagent.lotNumber && reagent.lotNumber.length > 250) {
          validationErrors.push(`${reagentLabel}: Lot Number cannot exceed 250 characters`);
        }
        if (reagent.storageLocation && reagent.storageLocation.length > 250) {
          validationErrors.push(`${reagentLabel}: Storage Location cannot exceed 250 characters`);
        }
        if (reagent.storageConditions && reagent.storageConditions.length > 250) {
          validationErrors.push(`${reagentLabel}: Storage Conditions cannot exceed 250 characters`);
        }

        // Status validation (must be valid ReagentDisposition enum)
        if (reagent.status?.trim() && selectors?.reagentDispositions) {
          const validStatuses = selectors.reagentDispositions.map(item => item.label.replace(/\s+/g, ''));
          if (!validStatuses.includes(reagent.status)) {
            validationErrors.push(`${reagentLabel}: Please enter a valid reagent status`);
          }
        }

        // Validate reference standard concentrations (matching Blazor validation)
        if (reagent.referenceStandardConcentrations && reagent.referenceStandardConcentrations.length > 0) {
          const invalidConcentrations = reagent.referenceStandardConcentrations.filter(c => {
            const isPurityInvalid = c.chromatographicPurity === null || c.chromatographicPurity === undefined || c.chromatographicPurity <= 0;
            const isConcentrationInvalid = c.measuredConcentration === null || c.measuredConcentration === undefined || c.measuredConcentration <= 0;
            return isPurityInvalid || isConcentrationInvalid;
          });
          
          if (invalidConcentrations.length > 0) {
            validationErrors.push(
              `${reagentLabel}: Reference Standard Concentrations with invalid values. ` +
              `Purity and Measured Concentration must be greater than 0.`
            );
          }
        }
      });

      // Comprehensive validation including NCTL IDs and concentration values
      const allCurrentReagents = labAssetTypes.flatMap(at => at.purchasedReagents);
      const validationResult = validatePurchasedReagentLabAssets(allCurrentReagents, 'purchasedReagentLabAssetId', {
        includeInactive: false,
        requireNCTLId: true
      });
      
      if (!validationResult.isValid) {
        validationErrors.push(...validationResult.errors);
      }

      if (validationErrors.length > 0) {
        message.error(`Please fix the following errors:\n${validationErrors.join('\n')}`);
        return false;
      }

      if (!currentLab?.labId) {
        message.error('No lab context available');
        return false;
      }

      // Save the changed reagents (including reference standard concentrations)
      await upsertPurchasedReagentLabAssets(changedReagents, currentLab.labId);
        
      // Re-fetch data to get updated state
      await loadData();
      
      message.success(`Successfully saved ${changedReagents.length} purchased reagent lab asset${changedReagents.length === 1 ? '' : 's'}`);
      setEditMode(false);
      return true;
    } catch (error) {
      console.error('Error saving assets:', error);
      message.error('Failed to save purchased reagent lab assets');
      return false;
    } finally {
      setSaving(false);
    }
  }, [labAssetTypes, hasDataChanges, editMode, currentLab?.labId, loadData]);

  useUnsavedChanges(hasUnsavedChanges, saveAllChanges);

  // Load data on mount
  useEffect(() => {
    loadData();
  }, [loadData]);

  // Filter data based on search and active status
  useEffect(() => {
    let filtered = labAssetTypes;

    // Filter by reference standard only
    if (showReferenceStandardOnly) {
      filtered = filtered.filter(assetType => assetType.referenceStandard);
    }

    // Filter by search text on asset type level (category, subcategory, subsubcategory)
    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(assetType => {
        const assetTypeMatches = (
          assetType.category?.toLowerCase().includes(searchLower) ||
          assetType.subCategory?.toLowerCase().includes(searchLower) ||
          assetType.subSubCategory?.toLowerCase().includes(searchLower)
        );

        // Check if any reagents match the search
        const reagentMatches = assetType.purchasedReagents.some(reagent => (
          reagent.nctlId?.toLowerCase().includes(searchLower) ||
          reagent.purchaseOrder?.toLowerCase().includes(searchLower) ||
          reagent.labAssetVendorName?.toLowerCase().includes(searchLower) ||
          reagent.manufacturer?.toLowerCase().includes(searchLower) ||
          reagent.partNumber?.toLowerCase().includes(searchLower) ||
          reagent.standardSolvent?.toLowerCase().includes(searchLower) ||
          reagent.concUoM?.toLowerCase().includes(searchLower) ||
          reagent.quantityUoM?.toLowerCase().includes(searchLower) ||
          reagent.unitSizeUoM?.toLowerCase().includes(searchLower) ||
          reagent.lotNumber?.toLowerCase().includes(searchLower) ||
          reagent.storageConditions?.toLowerCase().includes(searchLower) ||
          reagent.storageLocation?.toLowerCase().includes(searchLower) ||
          reagent.receivedByName?.toLowerCase().includes(searchLower) ||
          reagent.status?.toLowerCase().includes(searchLower) ||
          reagent.notes?.toLowerCase().includes(searchLower)
        ));

        return assetTypeMatches || reagentMatches;
      });
    }

    // Filter reagents within each asset type
    filtered = filtered.map(assetType => ({
      ...assetType,
      purchasedReagents: assetType.purchasedReagents.filter(reagent => {
        // Filter by active status
        if (!showInactive && reagent.active === false) {
          return false;
        }

        // If no search text, show all active reagents
        if (!searchText.trim()) {
          return true;
        }

        // Filter by search text
        const searchLower = searchText.toLowerCase();
        return (
          assetType.category?.toLowerCase().includes(searchLower) ||
          assetType.subCategory?.toLowerCase().includes(searchLower) ||
          assetType.subSubCategory?.toLowerCase().includes(searchLower) ||
          reagent.nctlId?.toLowerCase().includes(searchLower) ||
          reagent.purchaseOrder?.toLowerCase().includes(searchLower) ||
          reagent.labAssetVendorName?.toLowerCase().includes(searchLower) ||
          reagent.manufacturer?.toLowerCase().includes(searchLower) ||
          reagent.partNumber?.toLowerCase().includes(searchLower) ||
          reagent.standardSolvent?.toLowerCase().includes(searchLower) ||
          reagent.concUoM?.toLowerCase().includes(searchLower) ||
          reagent.quantityUoM?.toLowerCase().includes(searchLower) ||
          reagent.unitSizeUoM?.toLowerCase().includes(searchLower) ||
          reagent.lotNumber?.toLowerCase().includes(searchLower) ||
          reagent.storageConditions?.toLowerCase().includes(searchLower) ||
          reagent.storageLocation?.toLowerCase().includes(searchLower) ||
          reagent.receivedByName?.toLowerCase().includes(searchLower) ||
          reagent.status?.toLowerCase().includes(searchLower) ||
          reagent.notes?.toLowerCase().includes(searchLower)
        );
      }),
    }));

    // Keep asset types that match category/subcategory search even if no reagents match
    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(assetType => {
        const assetTypeMatches = (
          assetType.category?.toLowerCase().includes(searchLower) ||
          assetType.subCategory?.toLowerCase().includes(searchLower) ||
          assetType.subSubCategory?.toLowerCase().includes(searchLower)
        );
        
        return assetTypeMatches || assetType.purchasedReagents.length > 0;
      });
    }

    setFilteredData(filtered);
  }, [labAssetTypes, searchText, showInactive, showReferenceStandardOnly]);

  // Event handlers
  const handleStartEdit = () => {
    setEditMode(true);
  };

  const handleCancelEdit = () => {
    if (hasDataChanges) {
      Modal.confirm({
        title: 'Discard Changes?',
        content: 'You have unsaved changes. Are you sure you want to discard them?',
        onOk: () => {
          setLabAssetTypes(JSON.parse(JSON.stringify(originalData)));
          setEditMode(false);
        },
      });
    } else {
      setEditMode(false);
    }
  };

  const handleAdd = (assetTypeId: number) => {
    // Enable edit mode if not already enabled
    if (!editMode) {
      setEditMode(true);
    }

    // Find the asset type name for the dropdown
    const assetType = labAssetTypes.find(at => at.labAssetTypeId === assetTypeId);
    
    const newAsset: EnhancedPurchasedReagentLabAsset = {
      purchasedReagentLabAssetId: 0,
      nctlId: '',
      labAssetTypeId: assetTypeId,
      labAssetTypeName: assetType?.category || '',
      effectiveOn: new Date(),
      status: '',
      expiresOn: null,
      purchaseOrder: null,
      manufacturer: null,
      partNumber: null,
      standardSolvent: null,
      concentration: null,
      concUoM: null,
      quantity: null,
      quantityUoM: null,
      unitSize: null,
      unitSizeUoM: null,
      receivedOn: null,
      receivedById: null,
      receivedByName: null,
      notes: null,
      lotNumber: null,
      storageLocation: null,
      storageConditions: null,
      labAssetVendorId: null,
      labAssetVendorName: null,
      active: true,
      labId: currentLab?.labId || 0,
      uniqueId: generateUniqueId(),
      referenceStandardConcentrations: createReferenceConcentrationsForNewReagent(assetTypeId),
    };

    setEditingAsset(newAsset);
    setEditingAssetTypeId(assetTypeId);
    form.resetFields();
    form.setFieldsValue({
      ...newAsset,
      labAssetTypeId: assetTypeId,
      effectiveOn: dayjs(newAsset.effectiveOn),
      expiresOn: newAsset.expiresOn ? dayjs(newAsset.expiresOn) : null,
      receivedOn: newAsset.receivedOn ? dayjs(newAsset.receivedOn) : null,
    });
    setModalVisible(true);
  };

  const handleEditAsset = (asset: EnhancedPurchasedReagentLabAsset) => {
    setEditingAsset({ ...asset });
    setEditingAssetTypeId(asset.labAssetTypeId);
    form.resetFields();
    form.setFieldsValue({
      ...asset,
      effectiveOn: asset.effectiveOn ? dayjs(asset.effectiveOn) : null,
      expiresOn: asset.expiresOn ? dayjs(asset.expiresOn) : null,
      receivedOn: asset.receivedOn ? dayjs(asset.receivedOn) : null,
    });
    setModalVisible(true);
  };

  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();
      
      if (!editingAsset) return;

      // Additional modal-level NCTL ID validation
      const allCurrentReagents = labAssetTypes.flatMap(at => at.purchasedReagents);
      const duplicateNCTLId = allCurrentReagents.find(reagent => 
        reagent.nctlId === values.nctlId &&
        reagent.purchasedReagentLabAssetId !== (editingAsset?.purchasedReagentLabAssetId || -1) &&
        reagent.active !== false
      );

      if (duplicateNCTLId) {
        message.error('NCTL ID already exists. NCTL IDs must be unique.');
        return;
      }

      const updatedAsset: EnhancedPurchasedReagentLabAsset = {
        ...editingAsset,
        ...values,
        effectiveOn: values.effectiveOn ? values.effectiveOn.toDate() : new Date(),
        expiresOn: values.expiresOn ? values.expiresOn.toDate() : null,
        receivedOn: values.receivedOn ? values.receivedOn.toDate() : null,
      };

      // Update lab asset types data
      setLabAssetTypes(prev => 
        prev.map(assetType => {
          if (assetType.labAssetTypeId === editingAssetTypeId) {
            if (editingAsset.purchasedReagentLabAssetId <= 0) {
              // Adding new asset
              return {
                ...assetType,
                purchasedReagents: [...assetType.purchasedReagents, updatedAsset],
              };
            } else {
              // Editing existing asset
              return {
                ...assetType,
                purchasedReagents: assetType.purchasedReagents.map(reagent =>
                  reagent.uniqueId === editingAsset.uniqueId ? updatedAsset : reagent
                ),
              };
            }
          }
          return assetType;
        })
      );

      // Close modal and reset form (no automatic save to backend)
      setModalVisible(false);
      setEditingAsset(null);
      setEditingAssetTypeId(0);
      form.resetFields();
      
      // Show success message for local update
      const action = editingAsset.purchasedReagentLabAssetId <= 0 ? 'added' : 'updated';
      message.success(`Asset ${action} successfully. Click "Save All Changes" to save to server.`);
    } catch (error) {
      console.error('Validation failed:', error);
    }
  };

  const handleModalCancel = () => {
    setModalVisible(false);
    setEditingAsset(null);
    setEditingAssetTypeId(0);
    form.resetFields();
  };

  const handleDelete = (asset: EnhancedPurchasedReagentLabAsset, assetTypeId: number) => {
    setLabAssetTypes(prev =>
      prev.map(assetType => {
        if (assetType.labAssetTypeId === assetTypeId) {
          if (asset.purchasedReagentLabAssetId < 0) {
            // Remove new item completely
            return {
              ...assetType,
              purchasedReagents: assetType.purchasedReagents.filter(r => r.uniqueId !== asset.uniqueId),
            };
          } else {
            // Mark existing item as inactive
            return {
              ...assetType,
              purchasedReagents: assetType.purchasedReagents.map(r =>
                r.uniqueId === asset.uniqueId ? { ...r, active: false } : r
              ),
            };
          }
        }
        return assetType;
      })
    );
  };

  const handleActivate = (asset: EnhancedPurchasedReagentLabAsset, assetTypeId: number) => {
    setLabAssetTypes(prev =>
      prev.map(assetType => {
        if (assetType.labAssetTypeId === assetTypeId) {
          return {
            ...assetType,
            purchasedReagents: assetType.purchasedReagents.map(r =>
              r.uniqueId === asset.uniqueId ? { ...r, active: true } : r
            ),
          };
        }
        return assetType;
      })
    );
  };

  // Handle concentration updates within reagent sub-grids
  const handleConcentrationUpdate = (
    reagent: EnhancedPurchasedReagentLabAsset, 
    concentration: EnhancedReferenceStandardConcentration, 
    field: 'chromatographicPurity' | 'measuredConcentration', 
    value: number | null
  ) => {
    console.log('=== CONCENTRATION UPDATE ===');
    console.log('Reagent:', reagent.nctlId);
    console.log('Concentration uniqueId:', concentration.uniqueId);
    console.log('Field:', field);
    console.log('New value:', value);
    console.log('Old value:', concentration[field]);
    
    setLabAssetTypes(prev => {
      const updated = prev.map(assetType => ({
        ...assetType,
        purchasedReagents: assetType.purchasedReagents.map(r => {
          if (r.uniqueId === reagent.uniqueId) {
            const updatedConcentrations = r.referenceStandardConcentrations?.map(c => 
              c.uniqueId === concentration.uniqueId 
                ? { ...c, [field]: value }
                : c
            ) || [];
            
            console.log('Updated concentrations for reagent:', updatedConcentrations);
            
            return {
              ...r,
              referenceStandardConcentrations: updatedConcentrations,
            };
          }
          return r;
        }),
      }));
      
      console.log('State updated successfully');
      return updated;
    });
  };

  // Document manager handlers
  const handleShowDocuments = (entityId: number, entityName: string, entityType: 'LabAssetType' | 'LabAsset' = 'LabAsset') => {
    // If modal is already open but for a different entity, just update the entity
    if (documentModalVisible && (documentEntityId !== entityId || documentEntityType !== entityType)) {
      setDocumentEntityId(entityId);
      setDocumentEntityName(entityName);
      setDocumentEntityType(entityType);
    } else {
      // Open modal for new entity
      setDocumentEntityId(entityId);
      setDocumentEntityName(entityName);
      setDocumentEntityType(entityType);
      setDocumentModalVisible(true);
    }
  };

  const handleDocumentModalClose = (visible: boolean) => {
    setDocumentModalVisible(visible);
    if (!visible) {
      // Only reset entity info when modal is actually closed
      setDocumentEntityId(0);
      setDocumentEntityName('');
      setDocumentEntityType('LabAsset');
    }
  };

  // Note: Individual reagent concentration management removed
  // Compound management is now handled at the Lab Asset Type level

  // Get filtered lab asset types for dropdown
  const purchasedReagentLabAssetTypes = useMemo(() => {
    return selectors?.labAssetTypes?.filter(lat => 
      lat.label?.includes('Purchased Reagent') || lat.label?.includes('purchased reagent')
    ) || [];
  }, [selectors?.labAssetTypes]);

  // Main table columns for Lab Asset Types
  const assetTypeColumns: ColumnsType<EnhancedLabAssetType> = [
    {
      title: 'Category',
      dataIndex: 'category',
      key: 'category',
      width: 300,
      render: (text, record) => (
        <Space>
          <Text strong>{text || '-'}</Text>
          {record.referenceStandard && <Tag color="blue">Reference Standard</Tag>}
          {record.active === false && <Tag color="red">Inactive</Tag>}
        </Space>
      ),
      sorter: (a, b) => (a.category || '').localeCompare(b.category || ''),
    },
    {
      title: 'Sub Category',
      dataIndex: 'subCategory',
      key: 'subCategory',
      width: 200,
      render: (text) => text || '-',
      sorter: (a, b) => (a.subCategory || '').localeCompare(b.subCategory || ''),
    },
    {
      title: 'Sub Sub Category',
      dataIndex: 'subSubCategory',
      key: 'subSubCategory',
      width: 200,
      render: (text) => text || '-',
      sorter: (a, b) => (a.subSubCategory || '').localeCompare(b.subSubCategory || ''),
    },
    {
      title: 'Reagents',
      key: 'reagents',
      width: 150,
      render: (_, record) => {
        const count = record.purchasedReagents?.filter(r => showInactive || r.active !== false).length || 0;
        return (
          <>
          <Tag color={count > 0 ? 'green' : 'default'}>
            {count} {count === 1 ? 'Reagent' : 'Reagents'}
          </Tag>
          </>
        );
      },
    },
    {
      title: 'Actions',
      key: 'actions',
      width: 340,
      render: (_, record) => (
        <Space>
          <Tooltip title="Add Reagent">
            <Button
              type="primary"
              size="small"
              icon={<PlusOutlined />}
              onClick={(e) => {
                e.stopPropagation();
                handleAdd(record.labAssetTypeId);
              }}
              disabled={!editMode}
            >
              Add Reagent
            </Button>
          </Tooltip>
          <Tooltip title="Manage Documents">
            <Button
              type="link"
              icon={<PaperClipOutlined />}
              onClick={(e) => {
                e.stopPropagation();
                handleShowDocuments(record.labAssetTypeId, `${record.category} - ${record.assetType}`, 'LabAssetType');
              }}
              size="small"
              style={{ color: '#1890ff' }}
            />
          </Tooltip>
        </Space>
      ),
    },
  ];

  // Expandable row render for purchased reagents
  const expandedRowRender = (record: EnhancedLabAssetType) => {
    const reagentColumns: ColumnsType<EnhancedPurchasedReagentLabAsset> = [
      {
        title: 'NCTL ID',
        dataIndex: 'nctlId',
        key: 'nctlId',
        width: 250,
        render: (text, reagent) => {
          const validationErrors = getReagentValidationErrors(reagent);
          const hasErrors = validationErrors.length > 0;
          
          return (
            <Space>
              <Text strong style={{ color: hasErrors ? '#ff4d4f' : 'inherit' }}>
                {text || '-'}
              </Text>
              {reagent.active === false && <Tag color="red">Inactive</Tag>}
              {hasErrors && (
                <Tooltip title={
                  <div>
                    <div style={{ fontWeight: 'bold', marginBottom: 4 }}>Validation Errors:</div>
                    {validationErrors.map((error, index) => (
                      <div key={index}>• {error}</div>
                    ))}
                  </div>
                }>
                  <Tag color="error" style={{ cursor: 'help' }}>
                    {validationErrors.length} Error{validationErrors.length === 1 ? '' : 's'}
                  </Tag>
                </Tooltip>
              )}
            </Space>
          );
        },
      },
      {
        title: 'Purchase Order',
        dataIndex: 'purchaseOrder',
        key: 'purchaseOrder',
        width: 350,
        render: (text) => text || '-',
      },
      {
        title: 'LabAsset Vendor',
        dataIndex: 'labAssetVendorName',
        key: 'labAssetVendorName',
        width: 350,
        render: (text) => text || '-',
      },
      {
        title: 'Manufacturer',
        dataIndex: 'manufacturer',
        key: 'manufacturer',
        width: 300,
        render: (text) => text || '-',
      },
      {
        title: 'Part Number',
        dataIndex: 'partNumber',
        key: 'partNumber',
        width: 300,
        render: (text) => text || '-',
      },
      {
        title: 'Standard Solvent',
        dataIndex: 'standardSolvent',
        key: 'standardSolvent',
        width: 300,
        render: (text) => text || '-',
      },
      {
        title: 'Concentration',
        dataIndex: 'concentration',
        key: 'concentration',
        width: 250,
        render: (value) => value || '-',
      },
      {
        title: 'Conc Units',
        dataIndex: 'concUoM',
        key: 'concUoM',
        width: 220,
        render: (text) => text || '-',
      },
      {
        title: 'Quantity',
        dataIndex: 'quantity',
        key: 'quantity',
        width: 220,
        render: (value) => value || '-',
      },
      {
        title: 'Quantity Units',
        dataIndex: 'quantityUoM',
        key: 'quantityUoM',
        width: 140,
        render: (text) => text || '-',
      },
      {
        title: 'Unit Size',
        dataIndex: 'unitSize',
        key: 'unitSize',
        width: 220,
        render: (value) => value || '-',
      },
      {
        title: 'Unit Size (UoM)',
        dataIndex: 'unitSizeUoM',
        key: 'unitSizeUoM',
        width: 160,
        render: (text) => text || '-',
      },
      {
        title: 'Lot Number',
        dataIndex: 'lotNumber',
        key: 'lotNumber',
        width: 250,
        render: (text) => text || '-',
      },
      {
        title: 'Storage Conditions',
        dataIndex: 'storageConditions',
        key: 'storageConditions',
        width: 180,
        render: (text) => text || '-',
      },
      {
        title: 'Storage Location',
        dataIndex: 'storageLocation',
        key: 'storageLocation',
        width: 160,
        render: (text) => text || '-',
      },
      {
        title: 'Received On',
        dataIndex: 'receivedOn',
        key: 'receivedOn',
        width: 220,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Received By',
        dataIndex: 'receivedByName',
        key: 'receivedByName',
        width: 300,
        render: (text) => text || '-',
      },
      {
        title: 'Expires On',
        dataIndex: 'expiresOn',
        key: 'expiresOn',
        width: 220,
        render: (date) => date ? dayjs(date).format('MM/DD/YYYY') : '-',
      },
      {
        title: 'Status',
        dataIndex: 'status',
        key: 'status',
        width: 300,
        render: (text) => {
          if (!text) return '-';
          // Convert enum name back to description for display
          // Find the matching description from selectors
          const statusItem = selectors?.reagentDispositions?.find(item => {
            const enumName = item.label.replace(/\s+/g, '');
            return enumName === text;
          });
          return statusItem ? statusItem.label : text;
        },
      },
      {
        title: 'Notes',
        dataIndex: 'notes',
        key: 'notes',
        width: 450,
        render: (text) => text || '-',
      },
      {
        title: 'Active',
        dataIndex: 'active',
        key: 'active',
        width: 180,
        render: (active) => (
          active !== false ? (
            <Tag color="green">Active</Tag>
          ) : (
            <Tag color="red">Inactive</Tag>
          )
        ),
      },
      {
        title: 'Actions',
        key: 'actions',
        width: 300,
        fixed: 'right',
        render: (_, reagent) => {
          // Check if this is a reference standard
          const assetType = labAssetTypes.find(at => at.labAssetTypeId === record.labAssetTypeId);
          const isReferenceStandard = assetType?.referenceStandard;
          
          return (
            <Space>
              <Tooltip title="Edit">
                <Button
                  type="link"
                  icon={<EditOutlined />}
                  onClick={() => handleEditAsset(reagent)}
                  disabled={!editMode}
                  size="small"
                />
              </Tooltip>
              {reagent.purchasedReagentLabAssetId > 0 && (
                <Tooltip title="Manage Documents">
                  <Button
                    type="link"
                    icon={<PaperClipOutlined />}
                    onClick={() => handleShowDocuments(reagent.purchasedReagentLabAssetId, reagent.nctlId, 'LabAsset')}
                    size="small"
                    style={{ color: '#1890ff' }}
                  />
                </Tooltip>
              )}
              {reagent.active !== false ? (
                <Tooltip title="Mark as inactive">
                  <Popconfirm
                    title="Mark as inactive?"
                    description="This will mark the reagent as inactive."
                    onConfirm={() => handleDelete(reagent, record.labAssetTypeId)}
                    okText="Yes"
                    cancelText="No"
                    disabled={!editMode}
                  >
                    <Button
                      type="link"
                      icon={<DeleteOutlined />}
                      danger
                      disabled={!editMode}
                      size="small"
                    />
                  </Popconfirm>
                </Tooltip>
              ) : (
                <Tooltip title="Activate">
                  <Button
                    type="link"
                    onClick={() => handleActivate(reagent, record.labAssetTypeId)}
                    disabled={!editMode}
                    size="small"
                    style={{ color: '#52c41a' }}
                  >
                    Activate
                  </Button>
                </Tooltip>
              )}
            </Space>
          );
        },
      },
    ];

    // Filter reagents based on showInactive prop
    const filteredReagents = record.purchasedReagents
      ? showInactive
        ? record.purchasedReagents
        : record.purchasedReagents.filter(r => r.active !== false)
      : [];

    // Expandable row render for reference concentrations (populated from lab asset type compounds)
    const expandedReagentRowRender = (reagent: EnhancedPurchasedReagentLabAsset) => {
      // Only show concentrations for reference standards
      if (!record.referenceStandard) {
        return null;
      }

      const concentrationColumns = [
        {
          title: 'Standard Compound',
          dataIndex: 'standardCompound',
          key: 'standardCompound',
          width: 250,
          render: (text: string) => <Text strong>{text || '-'}</Text>,
        },
        {
          title: 'Standard CAS',
          dataIndex: 'standardCas',
          key: 'standardCas',
          width: 150,
          render: (text: string) => text || '-',
        },
        {
          title: 'Target Compound',
          dataIndex: 'targetCompound',
          key: 'targetCompound',
          width: 250,
          render: (text: string) => text || '-',
        },
        {
          title: 'Target CAS',
          dataIndex: 'targetCas',
          key: 'targetCas',
          width: 150,
          render: (text: string) => text || '-',
        },
        {
          title: 'Chromatographic Purity (%)',
          dataIndex: 'chromatographicPurity',
          key: 'chromatographicPurity',
          width: 200,
          render: (value: number, concentration: EnhancedReferenceStandardConcentration) => {
            const hasError = editMode && (value === null || value === undefined || value <= 0);
            return editMode ? (
              <div style={{ width: '100%' }}>
                <InputNumber
                  value={value || undefined}
                  min={0.01}
                  max={100}
                  precision={2}
                  style={{ 
                    width: '100%',
                    borderColor: hasError ? '#ff4d4f' : undefined
                  }}
                  onChange={(val) => {
                    const validatedValue = val && val > 0 && val <= 100 ? val : 0;
                    handleConcentrationUpdate(reagent, concentration, 'chromatographicPurity', validatedValue);
                  }}
                  placeholder="Enter purity %"
                  status={hasError ? 'error' : undefined}
                />
                {hasError && (
                  <div style={{ 
                    color: '#ff4d4f', 
                    fontSize: '12px', 
                    marginTop: '2px',
                    lineHeight: '1.2'
                  }}>
                    Purity must be greater than 0%
                  </div>
                )}
              </div>
            ) : (
              <span style={{
                color: value > 0 ? 'inherit' : '#d9d9d9'
              }}>
                {value !== null && value > 0 ? `${value}%` : 'Not set'}
              </span>
            );
          },
        },
        {
          title: 'Measured Concentration',
          dataIndex: 'measuredConcentration',
          key: 'measuredConcentration',
          width: 200,
          render: (value: number, concentration: EnhancedReferenceStandardConcentration) => {
            const hasError = editMode && (value === null || value === undefined || value <= 0);
            return editMode ? (
              <div style={{ width: '100%' }}>
                <InputNumber
                  value={value || undefined}
                  min={0.0001}
                  precision={4}
                  style={{ 
                    width: '100%',
                    borderColor: hasError ? '#ff4d4f' : undefined
                  }}
                  onChange={(val) => {
                    const validatedValue = val && val > 0 ? val : 0;
                    handleConcentrationUpdate(reagent, concentration, 'measuredConcentration', validatedValue);
                  }}
                  placeholder="Enter concentration"
                  status={hasError ? 'error' : undefined}
                />
                {hasError && (
                  <div style={{ 
                    color: '#ff4d4f', 
                    fontSize: '12px', 
                    marginTop: '2px',
                    lineHeight: '1.2'
                  }}>
                    Concentration must be greater than 0
                  </div>
                )}
              </div>
            ) : (
              <span style={{
                color: value > 0 ? 'inherit' : '#d9d9d9'
              }}>
                {value !== null && value > 0 ? value.toString() : 'Not set'}
              </span>
            );
          },
        },
        {
          title: 'Units of Measure',
          dataIndex: 'unitsOfMeasure',
          key: 'unitsOfMeasure',
          width: 150,
          render: (text: string) => text || '-',
        },
      ];

      // Add active column when in edit mode
      if (editMode) {
        concentrationColumns.push({
          title: 'Active',
          dataIndex: 'active',
          key: 'active',
          width: 100,
          render: (active: boolean, concentration: EnhancedReferenceStandardConcentration) => (
            <Checkbox
              checked={active !== false}
              onChange={(e) => {
                // Update the active status
                setLabAssetTypes(prev => {
                  const updated = prev.map(assetType => ({
                    ...assetType,
                    purchasedReagents: assetType.purchasedReagents.map(r => {
                      if (r.uniqueId === reagent.uniqueId) {
                        const updatedConcentrations = r.referenceStandardConcentrations?.map(c => 
                          c.uniqueId === concentration.uniqueId 
                            ? { ...c, active: e.target.checked }
                            : c
                        ) || [];
                        
                        return {
                          ...r,
                          referenceStandardConcentrations: updatedConcentrations,
                        };
                      }
                      return r;
                    }),
                  }));
                  return updated;
                });
              }}
            />
          ),
        });
      }

      // Get concentrations for this reagent - filter by active status if not in edit mode
      const allConcentrations = reagent.referenceStandardConcentrations || [];
      const filteredConcentrations = editMode 
        ? allConcentrations // Show all in edit mode so inactive ones can be reactivated
        : allConcentrations.filter(c => c.active !== false);

      return (
        <div style={{ 
          margin: '0 32px', 
          paddingLeft: '16px', 
          borderLeft: '2px solid #f0f0f0',
          backgroundColor: '#fafafa',
          borderRadius: '4px',
          padding: '12px 16px'
        }}>
          <Row justify="space-between" align="middle" style={{ marginBottom: '8px' }}>
            <Col>
              <Space>
                <Text type="secondary">
                  Reference Standard Concentrations
                </Text>
                {editMode && (
                  <Tooltip title="Values are editable when in Edit Mode. Purity and Concentration must be greater than 0.">
                    <Tag color="orange" size="small">Editable</Tag>
                  </Tooltip>
                )}
              </Space>
            </Col>
            <Col>
              {filteredConcentrations.length > 0 && (
                <Text type="secondary" style={{ fontSize: '12px' }}>
                  {filteredConcentrations.length} compound{filteredConcentrations.length === 1 ? '' : 's'}
                </Text>
              )}
            </Col>
          </Row>
          {filteredConcentrations && filteredConcentrations.length > 0 ? (
            <Table
              columns={concentrationColumns}
              dataSource={filteredConcentrations}
              rowKey="uniqueId"
              pagination={false}
              size="small"
              rowClassName={(record) => {
                if (record.active === false) {
                  return 'inactive-row';
                }
                if (editMode) {
                  const hasErrors = record.chromatographicPurity <= 0 || record.measuredConcentration <= 0;
                  return hasErrors ? 'concentration-row-error' : 'concentration-row-editable';
                }
                return '';
              }}
              scroll={{ x: 'max-content' }}
            />
          ) : (
            <div style={{ 
              textAlign: 'center', 
              padding: '20px',
              backgroundColor: '#fff',
              borderRadius: '4px',
              border: '1px dashed #d9d9d9'
            }}>
              <Text type="secondary">
                No reference concentrations configured.
                {record.referenceStandard ? (
                  <><br />Reference standard concentrations will appear here after entering Certificate of Analysis data.</>
                ) : (
                  <><br />This asset type is not marked as a Reference Standard.</>
                )}
              </Text>
            </div>
          )}
        </div>
      );
    };

    return (
      <div style={{ margin: '0 16px' }}>
        <Text type="secondary" style={{ marginBottom: '8px', display: 'block' }}>
          Purchased Reagents{' '}
          {!showInactive &&
            filteredReagents.length < (record.purchasedReagents?.length || 0) &&
            `(${filteredReagents.length} of ${record.purchasedReagents?.length} shown - some are inactive)`}
        </Text>
        {filteredReagents && filteredReagents.length > 0 ? (
          <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
            <Table
              columns={reagentColumns}
              dataSource={filteredReagents}
              rowKey="uniqueId"
              pagination={false}
              size="small"
              expandable={record.referenceStandard ? {
                expandedRowRender: expandedReagentRowRender,
                expandRowByClick: true,
                rowExpandable: (reagent) => {
                  const isExpandable = record.referenceStandard && (reagent.referenceStandardConcentrations?.length || 0) > 0;
                  console.log(`Reagent ${reagent.nctlId} expandable: ${isExpandable}, referenceStandard: ${record.referenceStandard}, concentrations: ${reagent.referenceStandardConcentrations?.length || 0}`);
                  return isExpandable;
                },
              } : undefined}
              rowClassName={(reagent: EnhancedPurchasedReagentLabAsset) => 
                reagent.active === false ? 'inactive-row' : ''
              }
            />
          </div>
        ) : (
          <Text type="secondary">
            {showInactive
              ? 'No reagents configured for this asset type'
              : "No active reagents found. Use 'Show Inactive' to view inactive reagents."}
          </Text>
        )}
      </div>
    );
  };

  // Render edit mode controls
  const renderEditModeControls = () => {
    if (editMode) {
      return (
        <Space>
          <Button
            type="primary"
            icon={<SaveOutlined />}
            onClick={saveAllChanges}
            loading={saving}
            disabled={hasValidationErrors}
            style={{ 
              backgroundColor: hasValidationErrors ? '#f5f5f5' : '#52c41a', 
              borderColor: hasValidationErrors ? '#d9d9d9' : '#52c41a',
              color: hasValidationErrors ? '#666' : '#fff'
            }}
            title={hasValidationErrors ? 'Please fix validation errors before saving' : 'Save all changes'}
          >
            Save All Changes
          </Button>
          <Button icon={<CloseOutlined />} onClick={handleCancelEdit} disabled={saving}>
            Cancel
          </Button>
        </Space>
      );
    }

    return (
      <Button type="primary" icon={<EditOutlined />} onClick={handleStartEdit}>
        Edit
      </Button>
    );
  };

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
        <div style={{ marginTop: 16 }}>Loading purchased reagent lab assets...</div>
      </div>
    );
  }

  if (error) {
    return (
      <Alert
        message="Error"
        description={error}
        type="error"
        showIcon
        style={{ margin: '20px' }}
      />
    );
  }

  const actionsExtra = (
    <Space>
      <Input
        placeholder="Search assets..."
        prefix={<SearchOutlined />}
        value={searchText}
        onChange={(e) => setSearchText(e.target.value)}
        style={{ width: 300 }}
        allowClear
        disabled={saving}
      />
      {renderEditModeControls()}
    </Space>
  );

  return (
    <>
      <style>
        {`
          .ant-table-thead > tr > th {
            white-space: nowrap !important;
          }
          
          .concentration-row-editable {
            background-color: #f6ffed !important;
          }
          
          .concentration-row-error {
            background-color: #fff2f0 !important;
          }
          
          .concentration-row-error:hover {
            background-color: #fff2f0 !important;
          }
          
          .concentration-row-editable:hover {
            background-color: #f6ffed !important;
          }
          
          .inactive-row {
            background-color: #f5f5f5 !important;
            color: #8c8c8c !important;
          }
          
          .inactive-row:hover {
            background-color: #f5f5f5 !important;
          }
        `}
      </style>
      <PageHeader
        title="Purchased Reagent Lab Assets"
        subtitle={`Manage purchased reagent inventory for ${currentLab?.labName || 'Unknown Lab'}`}
        extra={
          hasUnsavedChanges ? (
            <div
              style={{
                padding: '8px 16px',
                background: editMode ? '#fff7e6' : '#fffbe6',
                border: `1px solid ${editMode ? '#ffd591' : '#ffe58f'}`,
                borderRadius: '4px',
              }}
            >
              <Text type="warning">
                {editMode ? '✏️ Edit Mode Active' : '⚠️ You have unsaved changes'}
              </Text>
            </div>
          ) : null
        }
      />

      {error && (
        <Alert
          message="Error"
          description={error}
          type="error"
          showIcon
          style={{ marginBottom: 16 }}
        />
      )}

      {editMode && hasValidationErrors && (
        <Alert
          message="Validation Errors Detected"
          description="Please fix all validation errors before saving. Check the error indicators next to reagent names for details."
          type="warning"
          showIcon
          style={{ marginBottom: 16 }}
        />
      )}

      <CardSection title="Purchased Reagent Lab Assets" extra={actionsExtra}>
        <div style={{ marginBottom: 16, textAlign: 'right' }}>
          <Space>
            <Checkbox
              checked={showInactive}
              onChange={(e) => setShowInactive(e.target.checked)}
            >
              Show Inactive
            </Checkbox>
            <Checkbox
              checked={showReferenceStandardOnly}
              onChange={(e) => setShowReferenceStandardOnly(e.target.checked)}
            >
              Show Only Reference Standards
            </Checkbox>
          </Space>
        </div>

        <Spin spinning={loading}>
          <Table
            columns={assetTypeColumns}
            dataSource={filteredData}
            rowKey="labAssetTypeId"
            expandable={{
              expandedRowRender,
              expandRowByClick: true,
            }}
            pagination={{
              showSizeChanger: true,
              showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} asset types`,
            }}
            size="middle"
            scroll={{ x: 1030 }}
            tableLayout="fixed"
            style={{ width: '100%', tableLayout: 'fixed' }}
            rowClassName={(record: EnhancedLabAssetType) => 
              record.active === false ? 'inactive-row' : ''
            }
          />

          {filteredData.length === 0 && !loading && (
            <div style={{ textAlign: 'center', padding: 50, color: '#999' }}>
              No lab asset types found for purchased reagents.
            </div>
          )}
        </Spin>
      </CardSection>

      {/* Add/Edit Modal */}
      <Modal
        title={editingAsset?.purchasedReagentLabAssetId && editingAsset.purchasedReagentLabAssetId > 0 ? 'Edit Reagent' : 'Add Reagent'}
        open={modalVisible}
        onOk={handleModalOk}
        onCancel={handleModalCancel}
        width={800}
        okText="Save"
      >
        <Form
          form={form}
          layout="vertical"
          initialValues={{
            active: true,
          }}
        >
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="nctlId"
                label="NCTL ID"
                rules={[
                  { required: true, message: 'NCTL ID is required' },
                  { max: 50, message: 'NCTL ID cannot exceed 50 characters' },
                  {
                    validator: (_, value) => {
                      if (!value) return Promise.resolve();
                      
                      const allCurrentReagents = labAssetTypes.flatMap(at => at.purchasedReagents);
                      const duplicateNCTLId = allCurrentReagents.find(reagent => 
                        reagent.nctlId === value &&
                        reagent.purchasedReagentLabAssetId !== (editingAsset?.purchasedReagentLabAssetId || -1) &&
                        reagent.active !== false
                      );

                      if (duplicateNCTLId) {
                        return Promise.reject(new Error('NCTL ID already exists. NCTL IDs must be unique.'));
                      }
                      return Promise.resolve();
                    }
                  }
                ]}
              >
                <Input maxLength={50} />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                name="labAssetTypeId"
                label="Lab Asset Type"
                rules={[{ required: true, message: 'Lab Asset Type is required' }]}
              >
                <Select disabled={!!editingAssetTypeId} value={editingAssetTypeId || editingAsset?.labAssetTypeId}>
                  {labAssetTypes?.map((item, index) => (
                    <Select.Option key={item.labAssetTypeId || `temp-${index}`} value={item.labAssetTypeId}>
                      {[item.category, item.subCategory, item.subSubCategory].filter(Boolean).join(' → ')}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="status"
                label="Status"
                rules={[{ required: true, message: 'Status is required' }]}
              >
                <Select>
                  {selectors?.reagentDispositions?.map((item, index) => {
                    // Convert description to enum name dynamically
                    // "In Use" -> "InUse", "Loss On Drying" -> "LossOnDrying", etc.
                    const enumName = item.label.replace(/\s+/g, '');
                    return (
                      <Select.Option key={item.id || `temp-${index}`} value={enumName}>
                        {item.label}
                      </Select.Option>
                    );
                  })}
                </Select>
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                name="effectiveOn"
                label="Effective On"
                rules={[{ required: true, message: 'Effective On date is required' }]}
              >
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item name="manufacturer" label="Manufacturer">
                <Input maxLength={250} />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item name="partNumber" label="Part Number">
                <Input maxLength={250} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item name="lotNumber" label="Lot Number">
                <Input maxLength={250} />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item name="purchaseOrder" label="Purchase Order">
                <Input maxLength={250} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item name="standardSolvent" label="Standard Solvent">
                <Input maxLength={150} />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item name="expiresOn" label="Expires On">
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={8}>
              <Form.Item name="concentration" label="Concentration">
                <InputNumber style={{ width: '100%' }} step={0.01} />
              </Form.Item>
            </Col>
            <Col span={8}>
              <Form.Item name="concUoM" label="Conc. UoM">
                <Select allowClear>
                  {selectors?.concUoMs?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.label}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
            <Col span={8}>
              <Form.Item name="quantity" label="Quantity">
                <InputNumber style={{ width: '100%' }} step={0.01} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={8}>
              <Form.Item name="quantityUoM" label="Quantity Units">
                <Select allowClear>
                  {selectors?.quantityUoMs?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.label}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
            <Col span={8}>
              <Form.Item name="unitSize" label="Unit Size">
                <InputNumber style={{ width: '100%' }} step={0.01} />
              </Form.Item>
            </Col>
            <Col span={8}>
              <Form.Item name="unitSizeUoM" label="Unit Size (UoM)">
                <Select allowClear>
                  {selectors?.unitSizeUoMs?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.label}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={12}>
              <Form.Item name="storageConditions" label="Storage Conditions">
                <Select allowClear>
                  {selectors?.storageConditions?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.label}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item name="storageLocation" label="Storage Location">
                <Select allowClear>
                  {selectors?.storageLocations?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.label}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={16}>
            <Col span={8}>
              <Form.Item name="receivedOn" label="Received On">
                <DatePicker style={{ width: '100%' }} />
              </Form.Item>
            </Col>
            <Col span={8}>
              <Form.Item name="receivedById" label="Received By">
                <Select allowClear placeholder={selectors?.nbPurchasers?.length === 0 ? "No NBPurchaser users found" : "Select user"}>
                  {selectors?.nbPurchasers?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.id}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
            <Col span={8}>
              <Form.Item name="labAssetVendorId" label="LabAsset Vendor">
                <Select allowClear placeholder={selectors?.labAssetVendors?.length === 0 ? "No vendors found for this lab" : "Select vendor"}>
                  {selectors?.labAssetVendors?.map((item, index) => (
                    <Select.Option key={item.id || `temp-${index}`} value={item.id}>
                      {item.label}
                    </Select.Option>
                  ))}
                </Select>
              </Form.Item>
            </Col>
          </Row>

          <Form.Item name="notes" label="Notes">
            <TextArea rows={3} />
          </Form.Item>

          <Form.Item name="active" valuePropName="checked">
            <Checkbox>Active</Checkbox>
          </Form.Item>
        </Form>
      </Modal>

      {/* Document Manager Modal */}
      <DocumentManagerModal
        visible={documentModalVisible}
        onVisibleChange={handleDocumentModalClose}
        entityType={documentEntityType}
        entityId={documentEntityId}
        entityName={documentEntityName}
      />
    </>
  );
};

export default PurchasedReagentLabAssetManagement;