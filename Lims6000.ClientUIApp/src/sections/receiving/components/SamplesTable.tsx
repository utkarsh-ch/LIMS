import React, { useState, useCallback, useEffect } from 'react';
import { Table, Input, Button, Space, message, Tag, Spin, Select, Tooltip, DatePicker, Checkbox, Card, Radio, InputNumber, Divider, Modal } from 'antd';
import { SaveOutlined, CloseOutlined, ReloadOutlined, PlusOutlined, DeleteOutlined, ThunderboltOutlined, ExportOutlined, ExclamationCircleOutlined } from '@ant-design/icons';

const { TextArea } = Input;
import dayjs, { Dayjs } from 'dayjs';

import { ManifestSamplesRs, ManifestSampleRs, TestCategoryRs, SampleTypeRs, ItemCategoryRs, SaveManifestRq, SaveManifestSampleRq, SaveAssayRq, SavePotencyAnalyteRq, MetrcManifestListRs, AssayAnalyteRs, PotencyAnalyteInfo } from '../types';
import metrcReceivingService from '../metrcReceivingService';
import { useTheme } from '../../../contexts/ThemeContext';

// Weight units constant - shared across components
const WEIGHT_UNITS = [
  { value: 'g', label: 'g' },
  { value: 'mg', label: 'mg' },
  { value: 'kg', label: 'kg' },
  { value: 'oz', label: 'oz' },
  { value: 'lb', label: 'lb' },
  { value: 'each', label: 'each' },
];

// Sample Weights/Quantities Section Component - defined outside to prevent re-renders
interface SampleWeightsSectionProps {
  sample: ManifestSampleRs;
  onUpdateShipped: (sampleId: number, quantity?: number, unit?: string) => void;
  onUpdateSourcePkg: (sampleId: number, quantity?: number, unit?: string) => void;
  onUpdateGrossWeight: (sampleId: number, weight?: number, unit?: string) => void;
  readOnly?: boolean;
}

const SampleWeightsSection: React.FC<SampleWeightsSectionProps> = ({
  sample,
  onUpdateShipped,
  onUpdateSourcePkg,
  onUpdateGrossWeight,
  readOnly
}) => {
  return (
    <Card size="small" title="Sample Weights/Qtys" style={{ width: '100%', height: '100%' }}>
      <Space direction="vertical" style={{ width: '100%' }} size="middle">
        {/* Shipped */}
        <div>
          <div style={{ marginBottom: '8px' }}>
            <strong>Shipped:</strong>
          </div>
          <Space.Compact style={{ width: '100%' }}>
            <InputNumber
              placeholder="Quantity"
              value={sample.shippedQuantity}
              onChange={(value) => onUpdateShipped(sample.sampleId, value || undefined, sample.shippedUnit)}
              changeOnBlur
              style={{ flex: 1 }}
              disabled={readOnly}
            />
            <Select
              value={sample.shippedUnit || 'g'}
              onChange={(value) => onUpdateShipped(sample.sampleId, sample.shippedQuantity, value)}
              style={{ width: '80px' }}
              disabled={readOnly}
            >
              {WEIGHT_UNITS.map(unit => (
                <Select.Option key={unit.value} value={unit.value}>
                  {unit.label}
                </Select.Option>
              ))}
            </Select>
          </Space.Compact>
        </div>

        {/* Source Package */}
        <div>
          <div style={{ marginBottom: '8px' }}>
            <strong>Source Pkg:</strong>
          </div>
          <Space.Compact style={{ width: '100%' }}>
            <InputNumber
              placeholder="Quantity"
              value={sample.sourcePackageQuantity}
              onChange={(value) => onUpdateSourcePkg(sample.sampleId, value || undefined, sample.sourcePackageUnit)}
              changeOnBlur
              style={{ flex: 1 }}
              disabled={readOnly}
            />
            <Select
              value={sample.sourcePackageUnit || 'g'}
              onChange={(value) => onUpdateSourcePkg(sample.sampleId, sample.sourcePackageQuantity, value)}
              style={{ width: '80px' }}
              disabled={readOnly}
            >
              {WEIGHT_UNITS.map(unit => (
                <Select.Option key={unit.value} value={unit.value}>
                  {unit.label}
                </Select.Option>
              ))}
            </Select>
          </Space.Compact>
        </div>

        {/* Gross Weight */}
        <div>
          <div style={{ marginBottom: '8px' }}>
            <strong>Gross Wt:</strong>
          </div>
          <Space.Compact style={{ width: '100%' }}>
            <InputNumber
              placeholder="Weight"
              value={sample.grossWeight}
              onChange={(value) => onUpdateGrossWeight(sample.sampleId, value || undefined, sample.grossWeightUnit)}
              changeOnBlur
              style={{ flex: 1 }}
              disabled={readOnly}
            />
            <Select
              value={sample.grossWeightUnit || 'g'}
              onChange={(value) => onUpdateGrossWeight(sample.sampleId, sample.grossWeight, value)}
              style={{ width: '80px' }}
              disabled={readOnly}
            >
              {WEIGHT_UNITS.map(unit => (
                <Select.Option key={unit.value} value={unit.value}>
                  {unit.label}
                </Select.Option>
              ))}
            </Select>
          </Space.Compact>
        </div>
      </Space>
    </Card>
  );
};

interface SamplesTableProps {
  data: ManifestSamplesRs | null;
  loading: boolean;
  manifestRecord?: MetrcManifestListRs;
  onSave: (samples: ManifestSampleRs[]) => Promise<void>;
  onCancel: () => void;
  onRefresh?: () => Promise<void>;
  isActiveManifest?: boolean; // Add prop to determine if this is an active manifest
  editedManifestNumber?: string; // Edited manifest number from parent
  readOnly?: boolean; // Add prop to make the table completely read-only
}

const SamplesTable: React.FC<SamplesTableProps> = ({
  data,
  loading,
  manifestRecord,
  onSave,
  onCancel,
  onRefresh,
  isActiveManifest = false,
  editedManifestNumber,
  readOnly = false,
}) => {
  const { themeMode, currentTheme } = useTheme();
  const [editedSamples, setEditedSamples] = useState<ManifestSampleRs[]>([]);
  const [saving, setSaving] = useState(false);
  const [testCategories, setTestCategories] = useState<TestCategoryRs[]>([]);
  const [testCategoriesLoading, setTestCategoriesLoading] = useState(false);
  const [sampleTypes, setSampleTypes] = useState<SampleTypeRs[]>([]);
  const [sampleTypesLoading, setSampleTypesLoading] = useState(false);
  const [itemCategories, setItemCategories] = useState<ItemCategoryRs[]>([]);
  const [itemCategoriesLoading, setItemCategoriesLoading] = useState(false);
  const [expandedSampleRows, setExpandedSampleRows] = useState<Set<number>>(new Set());

  // State for potency targets (assay analytes)
  const [assayAnalytes, setAssayAnalytes] = useState<Record<number, AssayAnalyteRs[]>>({});
  const [analytesLoading, setAnalytesLoading] = useState<Set<number>>(new Set());

  // State for manifest-level CC ID and generate order functionality
  const [manifestCcId, setManifestCcId] = useState<string>('');
  const [generatingCcOrder, setGeneratingCcOrder] = useState(false);

  // State for editable package numbers and validation
  const [editingPackageNumbers, setEditingPackageNumbers] = useState<Record<number, string>>({});
  const [packageNumberErrors, setPackageNumberErrors] = useState<Record<number, string>>({});
  const [validatingPackageNumbers, setValidatingPackageNumbers] = useState<Set<number>>(new Set());

  // Initialize edited samples when data changes
  React.useEffect(() => {
    if (data?.samples) {
      if (testCategories.length > 0) {
        // Map test category IDs to names for proper display
        const samplesWithCategoryNames = data.samples.map(sample => {
          // Preserve testCategoryId explicitly
          const updatedSample = {
            ...sample,
            testCategoryId: sample.testCategoryId,
          };

          if (sample.testCategoryId) {
            // Fix: test categories have 'testCategoryId' property, not 'id'
            const category = testCategories.find(cat => cat.testCategoryId === sample.testCategoryId || cat.id === sample.testCategoryId);
            return {
              ...updatedSample,
              testCategory: category?.name || sample.testCategory
            };
          }
          return updatedSample;
        });
        setEditedSamples([...samplesWithCategoryNames]);
      } else {
        // Just set samples as-is
        setEditedSamples([...data.samples]);
      }
    }
  }, [data, testCategories]);

  // Initialize manifest CC ID from manifestRecord
  React.useEffect(() => {
    if (manifestRecord) {
      setManifestCcId(manifestRecord.confidentCannabisId || '');
    }
  }, [manifestRecord]);

  // Fetch test categories when component mounts
  useEffect(() => {
    const fetchTestCategoriesData = async () => {
      try {
        setTestCategoriesLoading(true);
        const categories = await metrcReceivingService.fetchTestCategories();
        setTestCategories(categories);
      } catch (error: any) {
        console.error('Error fetching test categories:', error);
        message.error('Failed to load test categories');
      } finally {
        setTestCategoriesLoading(false);
      }
    };

    fetchTestCategoriesData();
  }, []);

  // Fetch sample types when component mounts
  useEffect(() => {
    const fetchSampleTypesData = async () => {
      try {
        setSampleTypesLoading(true);
        const types = await metrcReceivingService.fetchSampleTypes();
        setSampleTypes(types);
      } catch (error: any) {
        console.error('Error fetching sample types:', error);
        message.error('Failed to load sample types');
      } finally {
        setSampleTypesLoading(false);
      }
    };

    fetchSampleTypesData();
  }, []);

  // Fetch item categories when component mounts
  useEffect(() => {
    const fetchItemCategoriesData = async () => {
      try {
        setItemCategoriesLoading(true);
        const categories = await metrcReceivingService.fetchItemCategories();
        setItemCategories(categories);
      } catch (error: any) {
        console.error('Error fetching item categories:', error);
        message.error('Failed to load item categories');
      } finally {
        setItemCategoriesLoading(false);
      }
    };

    fetchItemCategoriesData();
  }, []);


  // Update CC ID for a specific sample
  const updateCcId = useCallback((sampleId: number, ccId: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, confidentCannabisId: ccId || null }
          : sample
      )
    );
  }, []);

  // Update test category for a specific sample
  const updateTestCategory = useCallback((sampleId: number, categoryId: number | undefined | null) => {
    // Convert undefined or null to null for consistency
    const normalizedCategoryId = categoryId ?? null;

    if (normalizedCategoryId === null) {
      // Handle clear selection case
      setEditedSamples(prev =>
        prev.map(sample =>
          sample.sampleId === sampleId
            ? {
                ...sample,
                testCategoryId: null,
                testCategory: ''
              }
            : sample
        )
      );
    } else {
      // Handle normal selection case - categoryId should be a number
      const numericCategoryId = Number(normalizedCategoryId);
      // Fix: test categories have 'testCategoryId' property, not 'id'
      const selectedCategory = testCategories.find(cat => cat.testCategoryId === numericCategoryId || cat.id === numericCategoryId);
      setEditedSamples(prev =>
        prev.map(sample => {
          if (sample.sampleId === sampleId) {
            return {
              ...sample,
              testCategoryId: numericCategoryId,
              testCategory: selectedCategory?.name || ''
            };
          }
          return sample;
        })
      );
    }
  }, [testCategories]);

  // Update sample type for a specific sample
  const updateSampleType = useCallback((sampleId: number, sampleTypeId: number | undefined) => {
    if (!sampleTypeId) {
      // Handle clear selection
      setEditedSamples(prev =>
        prev.map(sample =>
          sample.sampleId === sampleId
            ? {
                ...sample,
                sampleTypeId: undefined,
                sampleType: ''
              }
            : sample
        )
      );
    } else {
      const selectedSampleType = sampleTypes.find(type => type.id === sampleTypeId);
      setEditedSamples(prev =>
        prev.map(sample =>
          sample.sampleId === sampleId
            ? {
                ...sample,
                sampleTypeId: sampleTypeId,
                sampleType: selectedSampleType?.name || ''
              }
            : sample
        )
      );
    }
  }, [sampleTypes]);

  // Update item category for a specific sample
  const updateItemCategory = useCallback((sampleId: number, itemCategoryName: string | undefined) => {
    if (!itemCategoryName) {
      // Handle clear selection case
      setEditedSamples(prev =>
        prev.map(sample =>
          sample.sampleId === sampleId
            ? {
                ...sample,
                itemCategoryId: 0,
                itemCategory: ''
              }
            : sample
        )
      );
    } else {
      // Handle normal selection case
      const selectedCategory = itemCategories.find(cat => cat.name === itemCategoryName);
      
      setEditedSamples(prev => 
        prev.map(sample => 
          sample.sampleId === sampleId 
            ? { 
                ...sample, 
                itemCategoryId: selectedCategory?.id || 0,
                itemCategory: itemCategoryName 
              }
            : sample
        )
      );
    }
  }, [itemCategories]);


  // Toggle assay selection for a specific sample
  const updateAssaySelection = useCallback((sampleId: number, assayId: number, isSelected: boolean) => {
    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay =>
                assay.assayId === assayId
                  ? { ...assay, isSelected }
                  : assay
              )
            }
          : sample
      )
    );
  }, []);

  // Update assay goal due date
  const updateAssayGoalDue = useCallback((sampleId: number, assayId: number, date: Dayjs | null) => {
    // Use format() instead of toISOString() to preserve local time without timezone conversion
    const dateString = date ? date.format('YYYY-MM-DDTHH:mm:ss') : undefined;
    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay =>
                assay.assayId === assayId
                  ? { ...assay, goalDue: dateString }
                  : assay
              )
            }
          : sample
      )
    );
  }, []);

  // Update assay final reporting due date
  const updateAssayFinalReportingDue = useCallback((sampleId: number, assayId: number, date: Dayjs | null) => {
    // Use format() instead of toISOString() to preserve local time without timezone conversion
    const dateString = date ? date.format('YYYY-MM-DDTHH:mm:ss') : undefined;
    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay =>
                assay.assayId === assayId
                  ? { ...assay, finalReportingDue: dateString }
                  : assay
              )
            }
          : sample
      )
    );
  }, []);

  // Update sample retest flag
  const updateRetest = useCallback((sampleId: number, retest: boolean) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, retest }
          : sample
      )
    );
  }, []);

  // Update sample rush flag
  const updateRush = useCallback((sampleId: number, rush: boolean) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, rush }
          : sample
      )
    );
  }, []);

  // Update sample DPM Early Start flag
  const updateDpmEarlyStart = useCallback((sampleId: number, dpmEarlyStart: boolean) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, dpmEarlyStart }
          : sample
      )
    );
  }, []);

  // Update sample notes
  const updateNotes = useCallback((sampleId: number, notes: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, notes }
          : sample
      )
    );
  }, []);

  // Update METRC Package Number for a specific sample
  const updateMetrcPackageNr = useCallback((sampleId: number, metrcPackageNr: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, metrcPackageNr }
          : sample
      )
    );
  }, []);

  // Update strain for a specific sample
  const updateStrain = useCallback((sampleId: number, strain: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, strain: strain || null }
          : sample
      )
    );
  }, []);

  // Update product name (item name) for a specific sample
  const updateProductName = useCallback((sampleId: number, productName: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, productName: productName || null }
          : sample
      )
    );
  }, []);

  // Calculate earliest due dates for each sample
  const getEarliestDueDates = (sample: ManifestSampleRs) => {
    if (!sample.assays || sample.assays.length === 0) {
      return { goalDue: '-', finalReportingDue: '-' };
    }

    const selectedAssays = sample.assays.filter(assay => assay.isSelected);
    if (selectedAssays.length === 0) {
      return { goalDue: '-', finalReportingDue: '-' };
    }

    const goalDues = selectedAssays
      .map(assay => {
        return assay.goalDue;
      })
      .filter(date => {
        const isValid = date && date !== null && date !== undefined;
        return isValid;
      })
      .sort();
    
    const finalDues = selectedAssays
      .map(assay => {
        return assay.finalReportingDue;
      })
      .filter(date => {
        const isValid = date && date !== null && date !== undefined;
        return isValid;
      })
      .sort();

    const result = {
      goalDue: goalDues.length > 0 ? goalDues[0] : '-',
      finalReportingDue: finalDues.length > 0 ? finalDues[0] : '-'
    };
    
    return result;
  };

  // Format date for display
  const formatDate = (dateStr?: string) => {
    
    if (!dateStr) {
      return '-';
    }
    
    if (dateStr === '-') {
      return '-';
    }
    
    try {
      const date = new Date(dateStr);
      
      if (isNaN(date.getTime())) {
        return dateStr;
      }
      
      const formatted = date.toLocaleDateString();
      return formatted;
    } catch (error) {
      return dateStr;
    }
  };

  // Truncate text with ellipsis (deprecated - using CSS ellipsis instead)
  const truncateText = (text: string, maxLength: number = 15) => {
    if (text.length <= maxLength) return text;
    return text.substring(0, maxLength) + '...';
  };

  // Helper function to find potency assay for a sample
  const getPotencyAssay = (sample: ManifestSampleRs) => {
    return sample.assays.find(assay =>
      assay.assayName &&
      (assay.assayName.toLowerCase().includes('cannabinoid') ||
       assay.assayName.toLowerCase().includes('pot') ||
       assay.slug?.toLowerCase().startsWith('pot'))
    );
  };

  // Helper function to get all selected potency assays
  const getSelectedPotencyAssays = (sample: ManifestSampleRs) => {
    return sample.assays.filter(assay =>
      assay.assayName &&
      (assay.assayName.toLowerCase().includes('cannabinoid') ||
       assay.assayName.toLowerCase().includes('pot') ||
       assay.slug?.toLowerCase().startsWith('pot')) &&
      assay.isSelected
    );
  };

  // Helper function to check if any potency assay is selected
  const isPotencyAssaySelected = (sample: ManifestSampleRs) => {
    // Check if ANY potency assay is selected (POT, POTF, POTP, or cannabinoid)
    return sample.assays.some(assay =>
      assay.assayName &&
      (assay.assayName.toLowerCase().includes('cannabinoid') ||
       assay.assayName.toLowerCase().includes('pot') ||
       assay.slug?.toLowerCase().startsWith('pot')) &&
      assay.isSelected
    );
  };

  // Fetch analytes for a panel
  const fetchAnalytesForAssay = async (assayId: number) => {
    if (assayAnalytes[assayId]) {
      return; // Already loaded
    }

    try {
      setAnalytesLoading(prev => new Set(prev.add(assayId)));
      const analytes = await metrcReceivingService.fetchAssayAnalytes(assayId);
      setAssayAnalytes(prev => ({ ...prev, [assayId]: analytes }));
    } catch (error: any) {
      console.error('Error fetching assay analytes:', error);
      message.error(`Failed to load analytes: ${error.message}`);
    } finally {
      setAnalytesLoading(prev => {
        const updated = new Set(prev);
        updated.delete(assayId);
        return updated;
      });
    }
  };

  // Update potency target unit for a sample
  const updatePotencyTargetUnit = useCallback((sampleId: number, unit: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, potencyTargetUnit: unit }
          : sample
      )
    );
  }, []);

  // Add new potency target
  const addPotencyTarget = useCallback((sampleId: number, analyteId: number, target?: number, low?: number, high?: number) => {
    // Get all selected potency assays for this sample
    const sample = editedSamples.find(s => s.sampleId === sampleId);
    if (!sample) {
      return;
    }

    // Find selected potency assays (POT, POTF, POTP, or assays with "cannabinoid" in name)
    const selectedPotencyAssays = sample.assays.filter(a =>
      a.isSelected &&
      a.assayName &&
      (a.assayName.toLowerCase().includes('cannabinoid') ||
       a.assayName.toLowerCase().includes('pot') ||
       a.slug?.toLowerCase().startsWith('pot'))
    );

    if (selectedPotencyAssays.length === 0) {
      return;
    }

    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay => {
                // Add potency target to all selected potency assays
                const isSelectedPotencyAssay = selectedPotencyAssays.some(pa => pa.assayId === assay.assayId);
                return isSelectedPotencyAssay
                  ? {
                      ...assay,
                      potencyAnalytes: [
                        ...(assay.potencyAnalytes || []),
                        {
                          analyteId,
                          analyteName: assayAnalytes[assay.assayId]?.find(a => a.analyteId === analyteId)?.analyteName || '',
                          analyteCas: assayAnalytes[assay.assayId]?.find(a => a.analyteId === analyteId)?.analyteCas || '',
                          target,
                          low,
                          high,
                          potencyOffTarget: false
                        }
                      ]
                    }
                  : assay;
              })
            }
          : sample
      )
    );
  }, [editedSamples, assayAnalytes]);

  // Remove potency target
  const removePotencyTarget = useCallback((sampleId: number, analyteId: number) => {
    // Get all selected potency assays for this sample
    const sample = editedSamples.find(s => s.sampleId === sampleId);
    if (!sample) return;

    // Find selected potency assays (POT, POTF, POTP, or assays with "cannabinoid" in name)
    const selectedPotencyAssays = sample.assays.filter(a =>
      a.isSelected &&
      a.assayName &&
      (a.assayName.toLowerCase().includes('cannabinoid') ||
       a.assayName.toLowerCase().includes('pot') ||
       a.slug?.toLowerCase().startsWith('pot'))
    );

    if (selectedPotencyAssays.length === 0) return;

    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay => {
                // Remove potency target from all selected potency assays
                const isSelectedPotencyAssay = selectedPotencyAssays.some(pa => pa.assayId === assay.assayId);
                return isSelectedPotencyAssay
                  ? {
                      ...assay,
                      potencyAnalytes: assay.potencyAnalytes?.filter(pa => pa.analyteId !== analyteId) || []
                    }
                  : assay;
              })
            }
          : sample
      )
    );
  }, [editedSamples]);

  // Update potency target values
  const updatePotencyTarget = useCallback((sampleId: number, analyteId: number, field: 'target' | 'low' | 'high', value?: number) => {
    // Get all selected potency assays for this sample
    const sample = editedSamples.find(s => s.sampleId === sampleId);
    if (!sample) return;

    // Find selected potency assays (POT, POTF, POTP, or assays with "cannabinoid" in name)
    const selectedPotencyAssays = sample.assays.filter(a =>
      a.isSelected &&
      a.assayName &&
      (a.assayName.toLowerCase().includes('cannabinoid') ||
       a.assayName.toLowerCase().includes('pot') ||
       a.slug?.toLowerCase().startsWith('pot'))
    );

    if (selectedPotencyAssays.length === 0) return;

    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay => {
                // Update potency target in all selected potency assays
                const isSelectedPotencyAssay = selectedPotencyAssays.some(pa => pa.assayId === assay.assayId);
                return isSelectedPotencyAssay
                  ? {
                      ...assay,
                      potencyAnalytes: assay.potencyAnalytes?.map(pa =>
                        pa.analyteId === analyteId
                          ? { ...pa, [field]: value }
                          : pa
                      ) || []
                    }
                  : assay;
              })
            }
          : sample
      )
    );
  }, [editedSamples]);

  // Update assay rush status
  const updateAssayRush = useCallback((sampleId: number, assayId: number, rush: boolean) => {
    setEditedSamples(prev =>
      prev.map(sample =>
        sample.sampleId === sampleId
          ? {
              ...sample,
              assays: sample.assays.map(assay =>
                assay.assayId === assayId
                  ? { ...assay, rush }
                  : assay
              )
            }
          : sample
      )
    );
  }, []);

  // Update shipped quantity and unit
  const updateShipped = useCallback((sampleId: number, quantity?: number, unit?: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { 
              ...sample, 
              shippedQuantity: quantity || null,
              shippedUnit: unit !== undefined ? unit : sample.shippedUnit
            }
          : sample
      )
    );
  }, []);

  // Update source package quantity and unit
  const updateSourcePackage = useCallback((sampleId: number, quantity?: number, unit?: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { 
              ...sample, 
              sourcePackageQuantity: quantity || null,
              sourcePackageUnit: unit !== undefined ? unit : sample.sourcePackageUnit
            }
          : sample
      )
    );
  }, []);

  // Update gross weight and unit
  const updateGrossWeight = useCallback((sampleId: number, weight?: number, unit?: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { 
              ...sample, 
              grossWeight: weight || null,
              grossWeightUnit: unit !== undefined ? unit : sample.grossWeightUnit
            }
          : sample
      )
    );
  }, []);

  // Parse date string to dayjs object
  const parseDate = (dateStr?: string): Dayjs | null => {
    if (!dateStr || dateStr === '-') return null;
    try {
      const parsed = dayjs(dateStr);
      return parsed.isValid() ? parsed : null;
    } catch {
      return null;
    }
  };

  // Get goal due date from sample (from individual field or earliest assay date)

  // Handle receive manifest with confirmation
  const showReceiveManifestConfirmation = () => {
    const actionText = isActiveManifest ? 'update' : 'receive';
    const titleText = isActiveManifest ? 'Update Manifest' : 'Receive Manifest';
    const isDarkMode = themeMode.includes('dark');
    
    Modal.confirm({
      title: titleText,
      icon: <ExclamationCircleOutlined style={{ color: isDarkMode ? '#faad14' : '#faad14' }} />,
      content: `Are you sure you want to ${actionText} this manifest? This action will process all the configured samples and their settings.`,
      okText: `Yes, ${actionText} manifest`,
      cancelText: 'Cancel',
      onOk: handleReceiveManifest,
      okButtonProps: {
        danger: false,
        type: 'primary'
      },
      cancelButtonProps: {
        style: {
          borderColor: isDarkMode ? currentTheme.token.colorBorder : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined
        }
      },
      centered: true,
      style: { 
        top: 'auto'
      },
      styles: {
        content: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined
        },
        header: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined,
          borderBottom: isDarkMode ? `1px solid ${currentTheme.token.colorBorder}` : undefined
        },
        body: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined
        },
        footer: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          borderTop: isDarkMode ? `1px solid ${currentTheme.token.colorBorder}` : undefined
        }
      }
    });
  };

  // Handle receive manifest
  const handleReceiveManifest = async () => {
    if (!data) {
      message.error('No manifest data available');
      return;
    }

    if (!manifestRecord) {
      message.error('Manifest information not available');
      return;
    }

    try {
      setSaving(true);
      
      // Convert ManifestSampleRs[] to SaveManifestSampleRq[]
      const convertedSamples: SaveManifestSampleRq[] = editedSamples.map(sample => {
        return {
        sampleId: sample.sampleId,
        metrcPackageNr: sample.metrcPackageNr,
        productName: sample.productName || null,
        itemCategoryId: sample.itemCategoryId,
        testCategoryId: sample.testCategoryId || null,
        strain: sample.strain || null,
        notes: sample.notes || null,
        confidentCannabisId: sample.confidentCannabisId || null,
        sourcePackage: sample.sourcePackage || null,
        sampleTypeId: sample.sampleTypeId || null,
        retest: sample.retest || false,
        dpmEarlyStart: sample.dpmEarlyStart || false,
        shippedQuantity: sample.shippedQuantity ? Number(sample.shippedQuantity) : null,
        shippedUnit: sample.shippedUnit || null,
        sourcePackageQuantity: sample.sourcePackageQuantity ? Number(sample.sourcePackageQuantity) : null,
        sourcePackageUnit: sample.sourcePackageUnit || null,
        grossWeight: sample.grossWeight ? Number(sample.grossWeight) : null,
        grossWeightUnit: sample.grossWeightUnit || null,
        potencyTargetUnit: sample.potencyTargetUnit || null,
        potencyCategoryId: null, // Backend doesn't send this, only potencyCategory string
        inhaled: sample.inhaled || false,
        solvent: sample.solvent || false,
        limitedAnalytes: sample.limitedAnalytes || false,
        assays: sample.assays.map(assay => ({
          assayId: assay.assayId,
          testCategoryId: sample.testCategoryId || undefined, // Use the sample's test category
          prepBatchSopId: assay.prepBatchSopId || undefined, // Pass SOP if available
          analyticalBatchSopId: assay.analyticalBatchSopId || undefined, // Pass SOP if available
          goalDue: assay.goalDue || undefined,
          finalReportingDue: assay.finalReportingDue || undefined,
          isSelected: assay.isSelected,
          rush: assay.rush || false,
          potencyAnalytes: assay.potencyAnalytes ? assay.potencyAnalytes.map(pa => ({
            analyteId: pa.analyteId,
            analyteCas: pa.analyteCas || '',
            low: pa.low || undefined,
            high: pa.high || undefined,
            target: pa.target || undefined,
            potencyOffTarget: pa.potencyOffTarget || false
          })) : []
        }))
      };
      });

      // Prepare the save request based on whether it's active or pending
      let result: any;
      
      if (isActiveManifest) {
        // For active manifests, use the update API
        const updateRequest: SaveManifestRq = {
          manifestId: data.manifestId, // Use the actual manifest ID for updates
          transferMetrcId: manifestRecord.id,
          confidentCannabisId: manifestCcId || null,
          manifestNumber: editedManifestNumber || manifestRecord.manifestNumber || '',
          driverVehicleLicenseNumber: manifestRecord?.driverVehicleLicenseNumber || null,
          samples: convertedSamples
        };

        // Call the update API
        result = await metrcReceivingService.saveManifest(updateRequest);
      } else {
        // For pending manifests, use the receive API
        const saveRequest: SaveManifestRq = {
          manifestId: null, // For new manifests, this should be null
          transferMetrcId: manifestRecord.id,
          confidentCannabisId: manifestCcId || null,
          manifestNumber: editedManifestNumber || manifestRecord.manifestNumber || '',
          driverVehicleLicenseNumber: manifestRecord?.driverVehicleLicenseNumber || null,
          samples: convertedSamples
        };
        
        // Call the save API
        result = await metrcReceivingService.saveMetrcManifest(saveRequest);
      }

      // Show success message with details
      let successMessage = isActiveManifest ? 'Manifest updated successfully!' : 'Manifest received successfully!';
      if (result.samplesCreated) {
        successMessage += ` ${result.samplesCreated} samples were created.`;
      }
      if (result.message && result.message !== successMessage) {
        successMessage = result.message;
      }

      message.success(successMessage);

      // Call the original onSave callback for any additional processing
      await onSave(editedSamples);

      // Display warnings if any exist
      if (result.warnings && result.warnings.length > 0) {
        Modal.warning({
          title: 'Some assays could not be created',
          width: 600,
          centered: true,
          content: (
            <div>
              <p>The following issues were encountered:</p>
              <ul style={{ maxHeight: '300px', overflowY: 'auto' }}>
                {result.warnings.map((warning, index) => (
                  <li key={index} style={{ marginBottom: '8px' }}>{warning}</li>
                ))}
              </ul>
              <p style={{ marginTop: '16px', fontWeight: 'bold' }}>
                Please contact your administrator to configure the missing SOPs for these assays.
              </p>
            </div>
          ),
          onOk: async () => {
            // Refresh the grid after user acknowledges the warning
            if (onRefresh) {
              await onRefresh();
            }
          }
        });
      } else {
        // No warnings - refresh immediately
        if (onRefresh) {
          await onRefresh();
        }
      }
    } catch (error: any) {
      console.error('Error receiving manifest:', error);

      // Check if there are validation errors
      if (error.validationErrors && Array.isArray(error.validationErrors) && error.validationErrors.length > 0) {
        Modal.error({
          title: 'Validation Failed',
          width: 700,
          centered: true,
          content: (
            <div>
              <p style={{ marginBottom: '12px' }}>Please fix the following issues:</p>
              <ul style={{ maxHeight: '400px', overflowY: 'auto', paddingLeft: '20px' }}>
                {error.validationErrors.map((err: string, index: number) => (
                  <li key={index} style={{ marginBottom: '8px', lineHeight: '1.5' }}>
                    {err}
                  </li>
                ))}
              </ul>
            </div>
          ),
        });
      } else {
        // Generic error message
        message.error(error.message || 'Failed to receive manifest');
      }
    } finally {
      setSaving(false);
    }
  };

  // Handle refresh manifest
  const handleRefreshManifest = async () => {
    if (!onRefresh) return;
    
    try {
      await onRefresh();
      message.success('Manifest refreshed successfully');
    } catch (error: any) {
      console.error('Error refreshing manifest:', error);
      message.error(error.message || 'Failed to refresh manifest');
    }
  };

  // Handle generate CC order with confirmation
  const showGenerateCcOrderConfirmation = () => {
    const isDarkMode = themeMode.includes('dark');
    
    Modal.confirm({
      title: 'Generate Confident Cannabis Order',
      icon: <ExclamationCircleOutlined style={{ color: isDarkMode ? '#faad14' : '#faad14' }} />,
      content: 'Are you sure you want to generate an order on Confident Cannabis? This will create a new order based on the current manifest samples.',
      okText: 'Yes, generate order',
      cancelText: 'Cancel',
      onOk: handleGenerateCcOrder,
      okButtonProps: {
        danger: false,
        type: 'primary'
      },
      cancelButtonProps: {
        style: {
          borderColor: isDarkMode ? currentTheme.token.colorBorder : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined
        }
      },
      centered: true,
      style: { 
        top: 'auto'
      },
      styles: {
        content: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined
        },
        header: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined,
          borderBottom: isDarkMode ? `1px solid ${currentTheme.token.colorBorder}` : undefined
        },
        body: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          color: isDarkMode ? currentTheme.token.colorText : undefined
        },
        footer: {
          backgroundColor: isDarkMode ? currentTheme.token.colorBgElevated : undefined,
          borderTop: isDarkMode ? `1px solid ${currentTheme.token.colorBorder}` : undefined
        }
      }
    });
  };

  // Handle generate CC order
  const handleGenerateCcOrder = async () => {
    if (!manifestRecord) {
      message.error('Manifest information not available');
      return;
    }

    try {
      setGeneratingCcOrder(true);
      
      let ccId: string;
      if (isActiveManifest) {
        // For active manifests, use the manifest ID (data.manifestId)
        ccId = await metrcReceivingService.generateCcOrderForManifest(data?.manifestId || manifestRecord.id);
      } else {
        // For pending manifests, use the METRC transfer ID
        ccId = await metrcReceivingService.generateCcOrderForMetrcTransfer(manifestRecord.id);
      }

      // Update the local CC ID state
      setManifestCcId(ccId);
      
      message.success('CC order generated successfully');
    } catch (error: any) {
      console.error('Error generating CC order:', error);
      message.error(error.message || 'Failed to generate CC order');
    } finally {
      setGeneratingCcOrder(false);
    }
  };

  // Handle package number validation on blur
  const handlePackageNumberBlur = async (sampleId: number, newPackageNumber: string) => {
    // Clear any existing error for this sample
    setPackageNumberErrors(prev => {
      const updated = { ...prev };
      delete updated[sampleId];
      return updated;
    });

    // If the package number hasn't changed, skip validation
    const originalSample = editedSamples.find(sample => sample.sampleId === sampleId);
    if (originalSample && newPackageNumber === originalSample.sourcePackage) {
      return;
    }

    try {
      setValidatingPackageNumbers(prev => new Set(prev.add(sampleId)));
      
      const validationResult = await metrcReceivingService.validatePackageNumber(
        sampleId,
        newPackageNumber
      );

      if (!validationResult.isValid) {
        setPackageNumberErrors(prev => ({
          ...prev,
          [sampleId]: validationResult.errorMessage || 'Invalid package number'
        }));
        message.error(validationResult.errorMessage || 'Invalid package number');
      } else {
        // Validation passed
        message.success('Package number is valid');
      }
    } catch (error: any) {
      console.error('Error validating package number:', error);
      const errorMessage = error.message || 'Failed to validate package number';
      setPackageNumberErrors(prev => ({
        ...prev,
        [sampleId]: errorMessage
      }));
      message.error(errorMessage);
    } finally {
      setValidatingPackageNumbers(prev => {
        const updated = new Set(prev);
        updated.delete(sampleId);
        return updated;
      });
    }
  };

  // Handle package number change
  const handlePackageNumberChange = (sampleId: number, newPackageNumber: string) => {
    setEditedSamples(prev => 
      prev.map(sample => 
        sample.sampleId === sampleId 
          ? { ...sample, sourcePackage: newPackageNumber }
          : sample
      )
    );
  };

  // Potency Targets Section Component
  const PotencyTargetsSection: React.FC<{
    sample: ManifestSampleRs;
    assayAnalytes: Record<number, AssayAnalyteRs[]>;
    analytesLoading: Set<number>;
    onUpdatePotencyTargetUnit: (sampleId: number, unit: string) => void;
    onAddPotencyTarget: (sampleId: number, analyteId: number, target?: number, low?: number, high?: number) => void;
    onRemovePotencyTarget: (sampleId: number, analyteId: number) => void;
    onUpdatePotencyTarget: (sampleId: number, analyteId: number, field: 'target' | 'low' | 'high', value?: number) => void;
    onFetchAnalytes: (assayId: number) => Promise<void>;
    readOnly?: boolean;
  }> = ({
    sample,
    assayAnalytes,
    analytesLoading,
    onUpdatePotencyTargetUnit,
    onAddPotencyTarget,
    onRemovePotencyTarget,
    onUpdatePotencyTarget,
    onFetchAnalytes
  }) => {
    const [selectedAnalyteId, setSelectedAnalyteId] = useState<number | undefined>();
    const [targetMode, setTargetMode] = useState<'single' | 'range'>('single');
    const [targetValue, setTargetValue] = useState<number | undefined>();
    const [lowValue, setLowValue] = useState<number | undefined>();
    const [highValue, setHighValue] = useState<number | undefined>();

    // Get all selected potency assays
    const selectedPotencyAssays = getSelectedPotencyAssays(sample);

    // Combine analytes from all selected potency assays
    const allAnalytes: AssayAnalyteRs[] = [];
    const loadingAssays: number[] = [];
    const allExistingTargets: PotencyAnalyteInfo[] = [];

    selectedPotencyAssays.forEach(assay => {
      const analytesForAssay = assayAnalytes[assay.assayId] || [];
      allAnalytes.push(...analytesForAssay);

      if (analytesLoading.has(assay.assayId)) {
        loadingAssays.push(assay.assayId);
      }

      if (assay.potencyAnalytes) {
        allExistingTargets.push(...assay.potencyAnalytes);
      }
    });

    // Remove duplicates based on analyteId
    const uniqueAnalytes = allAnalytes.filter((analyte, index, self) =>
      index === self.findIndex((a) => a.analyteId === analyte.analyteId)
    );

    const analytes = uniqueAnalytes;
    const isAnalytesLoading = loadingAssays.length > 0;

    // Enrich existing targets with analyte names from the analytes list
    const existingTargets = allExistingTargets.map(target => {
      const analyte = uniqueAnalytes.find(a => a.analyteId === target.analyteId);
      return {
        ...target,
        analyteName: analyte?.analyteName || analyte?.analyteCas || `Analyte ${target.analyteId}`,
      };
    });

    // Load analytes for all selected potency assays
    React.useEffect(() => {
      selectedPotencyAssays.forEach(assay => {
        const analytesForAssay = assayAnalytes[assay.assayId];
        const isLoading = analytesLoading.has(assay.assayId);

        if (!analytesForAssay?.length && !isLoading) {
          onFetchAnalytes(assay.assayId);
        }
      });
    }, [selectedPotencyAssays, assayAnalytes, analytesLoading, onFetchAnalytes]);

    // Reset form when analyte is added
    const resetForm = () => {
      setSelectedAnalyteId(undefined);
      setTargetValue(undefined);
      setLowValue(undefined);
      setHighValue(undefined);
    };

    const handleAddTarget = () => {
      if (!selectedAnalyteId) {
        message.warning('Please select an analyte');
        return;
      }

      // Check if target already exists
      if (existingTargets.some(t => t.analyteId === selectedAnalyteId)) {
        message.warning('Target for this analyte already exists');
        return;
      }

      if (targetMode === 'single') {
        if (targetValue === undefined || targetValue === null) {
          message.warning('Please enter a target value');
          return;
        }
        onAddPotencyTarget(sample.sampleId, selectedAnalyteId, targetValue);
      } else {
        if (lowValue === undefined || lowValue === null || highValue === undefined || highValue === null) {
          message.warning('Please enter both low and high values');
          return;
        }
        if (lowValue >= highValue) {
          message.warning('Low value must be less than high value');
          return;
        }
        onAddPotencyTarget(sample.sampleId, selectedAnalyteId, undefined, lowValue, highValue);
      }

      resetForm();
    };

    const unit = sample.potencyTargetUnit || 'mg/g';

    return (
      <div style={{ width: '100%', height: '100%' }}>
        <Card
          size="small"
          title={
            <Space>
              <span>Potency Targets</span>
              <Radio.Group
                value={unit}
                onChange={(e) => onUpdatePotencyTargetUnit(sample.sampleId, e.target.value)}
                size="small"
                disabled={readOnly}
                buttonStyle="solid"
              >
                <Radio.Button value="mg/g">mg/g</Radio.Button>
                <Radio.Button value="%">%</Radio.Button>
              </Radio.Group>
            </Space>
          }
          style={{ width: '100%', height: '100%' }}
          styles={{ body: { padding: '12px' } }}
        >
          {/* Existing Targets - Compact List */}
          {existingTargets.length > 0 && (
            <div style={{ marginBottom: '12px' }}>
              {existingTargets.map(record => (
                <div
                  key={record.analyteId}
                  style={{
                    display: 'flex',
                    alignItems: 'center',
                    padding: '6px 8px',
                    marginBottom: '4px',
                    background: 'rgba(0,0,0,0.02)',
                    borderRadius: '4px',
                    border: '1px solid rgba(0,0,0,0.06)'
                  }}
                >
                  <span style={{ width: '65%', fontWeight: 500, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap', flexShrink: 0 }}>
                    {record.analyteName}
                  </span>
                  <div style={{ width: '35%', display: 'flex', alignItems: 'center', gap: '8px', justifyContent: 'flex-end' }}>
                    {record.target !== undefined && record.target !== null ? (
                      <Space size={4}>
                        <InputNumber
                          value={record.target}
                          onChange={(value) => onUpdatePotencyTarget(sample.sampleId, record.analyteId, 'target', value || undefined)}
                          size="small"
                          style={{ width: '100%', minWidth: '80px' }}
                          disabled={readOnly}
                          controls={false}
                        />
                        <span style={{ color: '#666', fontSize: '12px', whiteSpace: 'nowrap' }}>{unit}</span>
                      </Space>
                    ) : (
                      <Space size={4}>
                        <InputNumber
                          value={record.low}
                          onChange={(value) => onUpdatePotencyTarget(sample.sampleId, record.analyteId, 'low', value || undefined)}
                          size="small"
                          style={{ width: '80px' }}
                          disabled={readOnly}
                          controls={false}
                          placeholder="Low"
                        />
                        <span style={{ color: '#999' }}>–</span>
                        <InputNumber
                          value={record.high}
                          onChange={(value) => onUpdatePotencyTarget(sample.sampleId, record.analyteId, 'high', value || undefined)}
                          size="small"
                          style={{ width: '80px' }}
                          disabled={readOnly}
                          controls={false}
                          placeholder="High"
                        />
                        <span style={{ color: '#666', fontSize: '12px', whiteSpace: 'nowrap' }}>{unit}</span>
                      </Space>
                    )}
                    <Button
                      type="text"
                      danger
                      size="small"
                      icon={<DeleteOutlined />}
                      onClick={() => onRemovePotencyTarget(sample.sampleId, record.analyteId)}
                      disabled={readOnly}
                    />
                  </div>
                </div>
              ))}
            </div>
          )}

          {/* Add New Target - Inline */}
          <div style={{
            display: 'flex',
            alignItems: 'center',
            gap: '8px',
            flexWrap: 'wrap',
            padding: existingTargets.length > 0 ? '8px 0 0 0' : '0',
            borderTop: existingTargets.length > 0 ? '1px dashed rgba(0,0,0,0.1)' : 'none'
          }}>
            <Select
              placeholder="Add analyte..."
              value={selectedAnalyteId}
              onChange={setSelectedAnalyteId}
              loading={isAnalytesLoading}
              style={{ width: '160px' }}
              size="small"
              disabled={readOnly}
              showSearch
              optionFilterProp="children"
            >
              {analytes?.filter(analyte => !existingTargets.some(t => t.analyteId === analyte.analyteId))
                .map(analyte => (
                  <Select.Option key={analyte.analyteId} value={analyte.analyteId}>
                    {analyte.analyteName}
                  </Select.Option>
                ))}
            </Select>

            <Radio.Group
              value={targetMode}
              onChange={(e) => setTargetMode(e.target.value)}
              size="small"
              disabled={readOnly}
              optionType="button"
              buttonStyle="solid"
            >
              <Radio.Button value="single">Target</Radio.Button>
              <Radio.Button value="range">Range</Radio.Button>
            </Radio.Group>

            {targetMode === 'single' ? (
              <Space size={4}>
                <InputNumber
                  placeholder="Value"
                  value={targetValue}
                  onChange={setTargetValue}
                  style={{ width: '80px' }}
                  size="small"
                  disabled={readOnly}
                />
                <span style={{ color: '#666', fontSize: '12px' }}>{unit}</span>
              </Space>
            ) : (
              <Space size={4}>
                <InputNumber
                  placeholder="Low"
                  value={lowValue}
                  onChange={setLowValue}
                  style={{ width: '70px' }}
                  size="small"
                  disabled={readOnly}
                />
                <span style={{ color: '#999' }}>–</span>
                <InputNumber
                  placeholder="High"
                  value={highValue}
                  onChange={setHighValue}
                  style={{ width: '70px' }}
                  size="small"
                  disabled={readOnly}
                />
                <span style={{ color: '#666', fontSize: '12px' }}>{unit}</span>
              </Space>
            )}

            <Button
              type="primary"
              size="small"
              icon={<PlusOutlined />}
              onClick={handleAddTarget}
              disabled={!selectedAnalyteId || readOnly}
            >
              Add
            </Button>
          </div>
        </Card>
      </div>
    );
  };

  // Render assays table for expanded row
  const renderAssaysTable = (sample: ManifestSampleRs) => {
    const assayColumns = [
      {
        title: 'Assay',
        key: 'assay',
        width: 200,
        render: (_: any, assay: any) => (
          <Space>
            <Checkbox
              checked={assay.isSelected}
              onChange={(e) => updateAssaySelection(sample.sampleId, assay.assayId, e.target.checked)}
              disabled={readOnly}
            />
            <span>{assay.assayName}</span>
          </Space>
        ),
      },
      {
        title: 'Category',
        key: 'category',
        width: 120,
        render: (_: any, assay: any) => assay.categoryName || '-',
      },
      {
        title: 'Goal Due',
        key: 'goalDue',
        width: 160,
        render: (_: any, assay: any) => {
          const goalDueDate = parseDate(assay.goalDue);
          return (
            <DatePicker
              value={goalDueDate}
              onChange={(date) => updateAssayGoalDue(sample.sampleId, assay.assayId, date)}
              size="small"
              style={{ width: '100%' }}
              placeholder="Select goal due"
              showTime
              format="MM/DD/YYYY HH:mm"
              disabled={readOnly}
            />
          );
        },
      },
      {
        title: 'Final Reporting Due',
        key: 'finalReportingDue',
        width: 180,
        render: (_: any, assay: any) => {
          const finalReportingDueDate = parseDate(assay.finalReportingDue);
          return (
            <DatePicker
              value={finalReportingDueDate}
              onChange={(date) => updateAssayFinalReportingDue(sample.sampleId, assay.assayId, date)}
              size="small"
              style={{ width: '100%' }}
              placeholder="Select final reporting due"
              showTime
              format="MM/DD/YYYY HH:mm"
              disabled={readOnly}
            />
          );
        },
      },
      {
        title: 'Rush',
        key: 'rush',
        width: 80,
        align: 'center' as const,
        render: (_: any, assay: any) => (
          <Button
            type={assay.rush ? 'primary' : 'default'}
            size="small"
            icon={<ThunderboltOutlined />}
            onClick={() => updateAssayRush(sample.sampleId, assay.assayId, !assay.rush)}
            style={{
              color: assay.rush ? '#fff' : '#faad14',
              borderColor: assay.rush ? '' : '#faad14'
            }}
            disabled={readOnly}
          />
        ),
      },
    ];

    return (
      <div style={{ padding: '16px' }} className="samples-table-container">
        <h4>Configure Sample {sample.sampleNumber}</h4>
        
        {/* Sample Type and Options - Horizontal Layout */}
        <div style={{ marginBottom: '16px', display: 'flex', alignItems: 'flex-start', gap: '24px' }}>
          {/* Sample Type Selection */}
          <div style={{ flex: '0 0 300px' }}>
            <div style={{ marginBottom: '8px' }}>
              <strong>Sample Type:</strong>
            </div>
            <Select
              value={sample.sampleTypeId && sampleTypes.some(t => t.id === sample.sampleTypeId) ? sample.sampleTypeId : undefined}
              placeholder="Select sample type"
              onChange={(value) => updateSampleType(sample.sampleId, value)}
              loading={sampleTypesLoading}
              style={{ width: '100%' }}
              allowClear
              disabled={readOnly}
              optionFilterProp="children"
            >
              {sampleTypes.map(type => (
                <Select.Option key={type.id} value={type.id}>
                  {type.name}
                </Select.Option>
              ))}
            </Select>
          </div>

          {/* Sample Options - Horizontal Layout */}
          <div style={{ flex: '1' }}>
            <div style={{ marginBottom: '8px' }}>
              <strong>Sample Options:</strong>
            </div>
            <Space>
              <Checkbox
                checked={sample.retest || false}
                onChange={(e) => updateRetest(sample.sampleId, e.target.checked)}
                disabled={readOnly}
              >
                Retest
              </Checkbox>
              <Checkbox
                checked={sample.dpmEarlyStart || false}
                onChange={(e) => updateDpmEarlyStart(sample.sampleId, e.target.checked)}
                disabled={readOnly}
              >
                DPM Early Start
              </Checkbox>
            </Space>
          </div>
        </div>

        {/* Assays Section */}
        <div>
          <h5>Assays</h5>
          <Table
            columns={assayColumns}
            dataSource={sample.assays || []}
            rowKey="assayId"
            pagination={false}
            size="small"
            bordered
          />
        </div>

        {/* Sample Cards Section - Side by Side */}
        <div style={{ marginTop: '16px', display: 'flex', gap: '16px', alignItems: 'stretch' }}>
          {/* Sample Weights/Qtys Card - Always shown */}
          <div style={{ flex: '1', display: 'flex' }}>
            <SampleWeightsSection
              sample={sample}
              onUpdateShipped={updateShipped}
              onUpdateSourcePkg={updateSourcePackage}
              onUpdateGrossWeight={updateGrossWeight}
              readOnly={readOnly}
            />
          </div>

          {/* Potency Targets Card - Only show if potency assay is selected */}
          <div style={{ flex: '1', display: 'flex' }}>
            {isPotencyAssaySelected(sample) ? (
              <PotencyTargetsSection
                sample={sample}
                assayAnalytes={assayAnalytes}
                analytesLoading={analytesLoading}
                onUpdatePotencyTargetUnit={updatePotencyTargetUnit}
                onAddPotencyTarget={addPotencyTarget}
                onRemovePotencyTarget={removePotencyTarget}
                onUpdatePotencyTarget={updatePotencyTarget}
                onFetchAnalytes={fetchAnalytesForAssay}
                readOnly={readOnly}
              />
            ) : (
              <Card 
                size="small" 
                title="Potency Targets"
                style={{ width: '100%' }}
              >
                <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', color: '#999', fontStyle: 'italic', minHeight: '200px' }}>
                  Select a Potency assay to configure potency targets
                </div>
              </Card>
            )}
          </div>
        </div>

        {/* Notes Section - Full Width */}
        <div style={{ marginTop: '16px' }}>
          <Card size="small" title="Notes" style={{ width: '100%' }}>
            <TextArea
              placeholder="Enter sample notes..."
              value={sample.notes || ''}
              onChange={(e) => updateNotes(sample.sampleId, e.target.value)}
              rows={3}
              style={{ width: '100%' }}
              disabled={readOnly}
            />
          </Card>
        </div>
      </div>
    );
  };

  const columns = [
    {
      title: 'CC ID',
      key: 'ccId',
      width: 120,
      render: (_: any, record: ManifestSampleRs) => (
        <Input
          placeholder="Enter CC ID"
          value={record.confidentCannabisId || ''}
          onChange={(e) => updateCcId(record.sampleId, e.target.value)}
          size="small"
          disabled={readOnly}
        />
      ),
    },
    {
      title: 'METRC Tag',
      key: 'metrcPackageNr',
      width: 140,
      render: (_: any, record: ManifestSampleRs) => (
        <Input
          placeholder="Enter METRC tag"
          value={record.metrcPackageNr || ''}
          onChange={(e) => updateMetrcPackageNr(record.sampleId, e.target.value)}
          size="small"
          style={{ fontFamily: 'monospace' }}
          disabled={readOnly}
        />
      ),
    },
    {
      title: 'Strain',
      key: 'strain',
      width: 140,
      render: (_: any, record: ManifestSampleRs) => (
        <Input
          placeholder="Enter strain"
          value={record.strain || ''}
          onChange={(e) => updateStrain(record.sampleId, e.target.value)}
          size="small"
          disabled={readOnly}
        />
      ),
    },
    {
      title: 'Source Package',
      dataIndex: 'sourcePackage',
      key: 'sourcePackage',
      width: 140,
      render: (text?: string, record?: ManifestSampleRs) => {
        if (!record) return '-';
        
        const isValidating = validatingPackageNumbers.has(record.sampleId);
        const hasError = packageNumberErrors[record.sampleId];
        const editingValue = editingPackageNumbers[record.sampleId];
        
        return (
          <div>
            <Input
              value={editingValue !== undefined ? editingValue : (text || '')}
              onChange={(e) => {
                setEditingPackageNumbers(prev => ({
                  ...prev,
                  [record.sampleId]: e.target.value
                }));
              }}
              onBlur={(e) => {
                const newValue = e.target.value.trim();
                if (newValue && newValue !== text) {
                  // Update the sample data
                  handlePackageNumberChange(record.sampleId, newValue);
                  // Validate the package number
                  handlePackageNumberBlur(record.sampleId, newValue);
                }
                // Clear the editing state
                setEditingPackageNumbers(prev => {
                  const updated = { ...prev };
                  delete updated[record.sampleId];
                  return updated;
                });
              }}
              status={hasError ? 'error' : undefined}
              loading={isValidating}
              size="small"
              style={{ 
                width: '100%'
              }}
              placeholder="Enter package number"
              disabled={readOnly}
            />
            {hasError && (
              <div style={{ color: '#ff4d4f', fontSize: '12px', marginTop: '2px' }}>
                {hasError}
              </div>
            )}
          </div>
        );
      },
    },
    {
      title: 'Item Name',
      key: 'productName',
      width: 160,
      render: (_: any, record: ManifestSampleRs) => (
        <Input
          placeholder="Enter item name"
          value={record.productName || ''}
          onChange={(e) => updateProductName(record.sampleId, e.target.value)}
          size="small"
          style={{ width: '100%' }}
          disabled={readOnly}
        />
      ),
    },
    {
      title: 'Item Category',
      key: 'itemCategory',
      width: 160,
      render: (_: any, record: ManifestSampleRs) => {
        // If categories are still loading, show loading state
        if (itemCategoriesLoading) {
          return <div style={{ textAlign: 'center', padding: '4px' }}>Loading...</div>;
        }
        
        // If no categories loaded yet, show the current value temporarily
        if (itemCategories.length === 0) {
          return <div style={{ padding: '4px' }}>{record.itemCategory || '-'}</div>;
        }
        
        const fullCategoryName = record.itemCategory;
        
        return (
          <Tooltip title={fullCategoryName}>
            <Select
              value={record.itemCategory || undefined}
              placeholder="Select item category"
              onChange={(value) => {
                updateItemCategory(record.sampleId, value);
              }}
              size="small"
              style={{ width: '100%' }}
              allowClear
              disabled={readOnly}
              dropdownMatchSelectWidth={false}
              dropdownStyle={{ minWidth: 200 }}
              className="ellipsis-select"
            >
              {itemCategories.map(category => (
                <Select.Option 
                  key={category.id} 
                  value={category.name} 
                  title={category.name}
                >
                  {category.name}
                </Select.Option>
              ))}
            </Select>
          </Tooltip>
        );
      },
    },
    {
      title: 'Test Category',
      key: 'testCategory',
      width: 160,
      render: (_: any, record: ManifestSampleRs) => {
        // If categories are still loading, show loading state
        if (testCategoriesLoading) {
          return <div style={{ textAlign: 'center', padding: '4px' }}>Loading...</div>;
        }
        
        // If no categories loaded yet, show the ID temporarily
        if (testCategories.length === 0) {
          return <div style={{ padding: '4px' }}>{record.testCategoryId || '-'}</div>;
        }
        
        // Fix: test categories have 'testCategoryId' property, not 'id'
        const selectedCategory = testCategories.find(cat => cat.testCategoryId === record.testCategoryId || cat.id === record.testCategoryId);

        const fullCategoryName = record.testCategory;

        return (
          <Tooltip title={fullCategoryName}>
            <Select
              value={record.testCategoryId && testCategories.some(t => t.testCategoryId === record.testCategoryId || t.id === record.testCategoryId) ? record.testCategoryId : undefined}
              placeholder="Select test category"
              onChange={(value) => {
                updateTestCategory(record.sampleId, value);
              }}
              size="small"
              style={{ width: '100%' }}
              allowClear
              disabled={readOnly}
              dropdownMatchSelectWidth={false}
              dropdownStyle={{ minWidth: 200 }}
              className="ellipsis-select"
            >
              {testCategories.map(category => (
                <Select.Option
                  key={category.testCategoryId || category.id}
                  value={category.testCategoryId || category.id}
                  title={category.name}
                >
                  {category.name}
                </Select.Option>
              ))}
            </Select>
          </Tooltip>
        );
      },
    },
  ];

  // Show loading state
  if (loading) {
    return (
      <div 
        style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          height: '200px',
          flexDirection: 'column',
        }}
        className="samples-table-container"
      >
        <Spin size="large" />
        <div style={{ marginTop: 16 }}>Loading manifest samples...</div>
      </div>
    );
  }

  if (!data) {
    return <div>No data available</div>;
  }

  return (
    <div style={{ padding: '16px' }} className="samples-table-container">
      {/* Header */}
      <div style={{ marginBottom: '16px' }}>
        <h4>Configure Manifest Samples</h4>
        <p>
          <strong>Client:</strong> {data.clientName} ({data.clientLicenseNumber})
          {data.receivedDate && (
            <span style={{ marginLeft: '16px' }}>
              <strong>Received:</strong> {formatDate(data.receivedDate)}
            </span>
          )}
        </p>
      </div>

      {/* Samples Table */}
      <Table
        columns={columns}
        dataSource={editedSamples}
        rowKey="sampleId"
        loading={loading}
        pagination={false}
        scroll={{ x: 1000 }}
        size="small"
        bordered
        expandable={{
          expandedRowRender: (record) => renderAssaysTable(record),
          expandedRowKeys: Array.from(expandedSampleRows),
          onExpand: (expanded, record) => {
            const newExpandedRows = new Set(expandedSampleRows);
            if (expanded) {
              newExpandedRows.add(record.sampleId);
            } else {
              newExpandedRows.delete(record.sampleId);
            }
            setExpandedSampleRows(newExpandedRows);
          },
          expandRowByClick: false,
        }}
      />

      {/* Confident Cannabis ID Section */}
      <div style={{ marginTop: '24px', marginBottom: '16px' }}>
        <Card size="small" title="Confident Cannabis Integration">
          <Space.Compact style={{ width: '100%' }}>
            <Input
              placeholder="Enter CC ID"
              value={manifestCcId}
              onChange={(e) => setManifestCcId(e.target.value)}
              style={{ flex: 1 }}
              addonBefore="CC ID:"
              disabled={readOnly}
            />
            <Button
              type="primary"
              icon={<ExportOutlined />}
              onClick={showGenerateCcOrderConfirmation}
              loading={generatingCcOrder}
              disabled={saving || readOnly}
            >
              Generate order on Confident Cannabis
            </Button>
          </Space.Compact>
        </Card>
      </div>

      {/* Action Buttons - Hidden in read-only mode */}
      {!readOnly && (
        <div style={{ marginTop: '16px', textAlign: 'right' }}>
          <Space>
            <Button 
              onClick={onCancel}
              disabled={saving}
            >
              <CloseOutlined /> Cancel
            </Button>
            {onRefresh && (
              <Button 
                onClick={handleRefreshManifest}
                disabled={saving || loading}
                icon={<ReloadOutlined />}
              >
                Refresh Manifest
              </Button>
            )}
            <Button 
              type="primary"
              onClick={showReceiveManifestConfirmation}
              loading={saving}
              disabled={editedSamples.length === 0}
            >
              <SaveOutlined /> {isActiveManifest ? 'Update Manifest' : 'Receive Manifest'}
            </Button>
          </Space>
        </div>
      )}
      
      {/* Read-only mode: Show only Close button */}
      {readOnly && (
        <div style={{ marginTop: '16px', textAlign: 'right' }}>
          <Button onClick={onCancel}>
            <CloseOutlined /> Close
          </Button>
        </div>
      )}
    </div>
  );
};

export default SamplesTable;