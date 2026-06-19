import React, { useState, useEffect, useRef } from 'react';
import { 
  Button, 
  Table, 
  Input, 
  Select, 
  DatePicker, 
  Row, 
  Col, 
  Typography, 
  message,
  Spin
} from 'antd';
import dayjs from 'dayjs';
import { 
  ArrowLeftOutlined, 
  SaveOutlined,
  CheckCircleOutlined,
  InfoCircleOutlined
} from '@ant-design/icons';
import { useParams, useNavigate, useLocation } from 'react-router-dom';
import { prepBatchService } from './prepBatchService';
import { 
  PrepBatchBenchSheetVm, 
  SingleValueBatchObjectVm,
  PrepBatchBenchSheetSampleVm,
  PrepBatchState 
} from './types';
import { useAuth } from '../../admin/auth/AuthContext';
import { BatchObjectsPanel } from '../shared/benchsheet/BatchObjectsPanel';
import { BatchObjectRenderer } from '../shared/benchsheet/BatchObjectsPanel/BatchObjectRenderer';

const { Text, Title } = Typography;
const { TextArea } = Input;
const { Option } = Select;



export const PrepBatchBenchSheet: React.FC = () => {
  const { batchId } = useParams<{ batchId: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const { currentLab } = useAuth();
  
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [benchSheetVm, setBenchSheetVm] = useState<PrepBatchBenchSheetVm | null>(null);
  const [batchObjectValues, setBatchObjectValues] = useState<Map<string, any>>(new Map());

  // Ref to store weight input elements for keyboard navigation
  const weightInputRefs = useRef<Map<number, HTMLInputElement>>(new Map());

  useEffect(() => {
    if (batchId && currentLab) {
      loadBenchSheetData();
    }
  }, [batchId, currentLab]);

  const loadBenchSheetData = async () => {
    if (!batchId || !currentLab) return;
    
    setLoading(true);
    try {
      const prepBatchId = parseInt(batchId);
      
      const benchSheetData = await prepBatchService.fetchPrepBatchBenchSheet(prepBatchId);
      
      if (!benchSheetData) {
        message.error('Unable to load bench sheet data. PrepBatch may not be properly initialized.');
        navigate(-1);
        return;
      }
      
      if (!benchSheetData.singleValuedBatchObjects) {
        message.error('Bench sheet data is incomplete - no BatchObjects found.');
        navigate(-1);
        return;
      }
      
      setBenchSheetVm(benchSheetData);
      
      // Initialize BatchObject values from polymorphic properties like Blazor
      const initialValues = new Map<string, any>();
      if (benchSheetData.singleValuedBatchObjects) {
        benchSheetData.singleValuedBatchObjects.forEach(bo => {
          switch (bo.$type) {
            case 'TextBatchObjectVm':
              const textBo = bo as any;
              initialValues.set(bo.name, textBo.textValue || '');
              break;
              
            case 'DateTimeBatchObjectVm':
              const dateBo = bo as any;
              initialValues.set(bo.name, dateBo.dateTimeValue || null);
              break;
              
            case 'DoubleBatchObjectVm':
              const doubleBo = bo as any;
              initialValues.set(bo.name, doubleBo.doubleValue || 0);
              break;
              
            case 'LabAssetBatchObjectVm':
            case 'UserBatchObjectVm':
            case 'SopEnumSelectionBatchObjectVm':
            case 'InstrumentBatchObjectVm':
            case 'InstrumentPeripheralBatchObjectVm':
              // IdSelectionBatchObjectVm - exactly like Blazor architecture
              const idBo = bo as any;
              const selectedId = idBo.selectedId;
              initialValues.set(bo.name, selectedId || null);
              break;
              
            default:
              initialValues.set(bo.name, null);
              break;
          }
        });
      }
      
      setBatchObjectValues(initialValues);
      
      // Process and bind samples data
      if (benchSheetData.prepBatchSamples && Array.isArray(benchSheetData.prepBatchSamples)) {
        const processedSamples = benchSheetData.prepBatchSamples.map((sample: any) => ({
          ...sample,
          // Ensure all required sample properties are available with proper binding
          prepBatchSampleId: sample.prepBatchSampleId || sample.id,
          sampleId: sample.sampleId,
          batchPosition: sample.batchPosition,
          batchSampleNr: sample.batchSampleNr,
          manifestPackageNr: sample.manifestPackageNr,
          sampleType: sample.sampleType || sample.sampleTypeName,
          itemCategory: sample.itemCategory || sample.itemCategoryName,
          sampleWeightG: sample.sampleWeightG,
          extractionVolumeMl: sample.extractionVolumeMl,
          extractionVolumeUnit: sample.extractionVolumeUnit,
          dilution: sample.dilution,
          comments: sample.comments,
          // Add any additional sample fields that need binding
          panTareG: sample.panTareG,
          grossWetWeightG: sample.grossWetWeightG,
          grossDryWeightG: sample.grossDryWeightG,
          percentLossOnDrying: sample.percentLossOnDrying,
          vessel: sample.vessel,
          prepMethod: sample.prepMethod
        }));
        
        // Update the benchSheetVm with processed samples
        setBenchSheetVm(prev => prev ? {
          ...prev,
          prepBatchSamples: processedSamples
        } : prev);
      }
      
    } catch (error) {
      message.error('Failed to load bench sheet data');
      navigate(-1);
    } finally {
      setLoading(false);
    }
  };

  const handleBack = async () => {
    // Try to determine the assay type from navigation state first
    const navigationState = location.state as any;
    
    if (navigationState?.assayType) {
      // Navigate back to the specific assay type that was passed in navigation state
      navigate(`/client/prep-batch/${navigationState.assayType}`);
      return;
    }

    // Fallback: Try to infer from batch data if we have batchId
    if (batchId && benchSheetVm?.panelGroupName) {
      // Create reverse mapping from display names to assay types
      const assayTypeMapping: Record<string, string> = {
        'Cannabinoids': 'cannabinoids',
        'Terpenes': 'terpenes',
        'Pesticides': 'pesticides',
        'Mycotoxins': 'mycotoxins',
        'Microbials': 'microbials',
        'Heavy Metals': 'heavy-metals',
        'Residual Solvents': 'residual-solvents'
      };
      
      const inferredAssayType = assayTypeMapping[benchSheetVm.panelGroupName];
      if (inferredAssayType) {
        navigate(`/client/prep-batch/${inferredAssayType}`);
        return;
      }
    }

    // Additional fallback: fetch batch data if we don't have it loaded yet
    if (batchId) {
      try {
        const prepBatchId = parseInt(batchId);
        const existingBatch = await prepBatchService.fetchPrepBatchById(prepBatchId);
        
        if (existingBatch?.panelGroupName) {
          // Create reverse mapping from display names to assay types
          const assayTypeMapping: Record<string, string> = {
            'Cannabinoids': 'cannabinoids',
            'Terpenes': 'terpenes',
            'Pesticides': 'pesticides',
            'Mycotoxins': 'mycotoxins',
            'Microbials': 'microbials',
            'Heavy Metals': 'heavy-metals',
            'Residual Solvents': 'residual-solvents'
          };
          
          const inferredAssayType = assayTypeMapping[existingBatch.panelGroupName];
          if (inferredAssayType) {
            navigate(`/client/prep-batch/${inferredAssayType}`);
            return;
          }
        }
      } catch (error) {
        console.warn('Could not infer assay type from batch data:', error);
      }
    }

    // Last resort fallback
    navigate('/client/prep-batch/terpenes');
  };

  const updateBatchObjectValue = (name: string, value: any) => {
    setBatchObjectValues(prev => new Map(prev).set(name, value));
  };

  const handleBatchObjectChange = (batchObjectId: string, value: any) => {
    // Find the BatchObject by ID and update its value
    const batchObject = benchSheetVm?.singleValuedBatchObjects?.find(bo => bo.batchObjectId === batchObjectId);
    if (batchObject) {
      updateBatchObjectValue(batchObject.name, value);
    }
  };

  const findAndRenderBatchObject = (keyword: string, expectedType?: string, placeholder: string = '') => {
    if (!benchSheetVm || !benchSheetVm.singleValuedBatchObjects) {
      return <Input placeholder={placeholder} disabled size="small" />;
    }

    // Try to find by exact name match first
    let batchObject = benchSheetVm.singleValuedBatchObjects.find(bo => 
      bo.name.toLowerCase() === keyword.toLowerCase()
    );
    
    // Then try partial name match
    if (!batchObject) {
      batchObject = benchSheetVm.singleValuedBatchObjects.find(bo => 
        bo.name.toLowerCase().includes(keyword.toLowerCase())
      );
    }
    
    // Then try display name match
    if (!batchObject) {
      batchObject = benchSheetVm.singleValuedBatchObjects.find(bo => 
        bo.displayName.toLowerCase().includes(keyword.toLowerCase())
      );
    }
    
    // Finally try by expected type
    if (!batchObject && expectedType) {
      batchObject = benchSheetVm.singleValuedBatchObjects.find(bo => 
        bo.$type === expectedType
      );
    }

    if (!batchObject) {
      return <Input placeholder={placeholder || `${keyword} not found`} disabled size="small" />;
    }

    const value = batchObjectValues.get(batchObject.name);
    
    return (
      <BatchObjectRenderer
        batchObject={batchObject}
        value={value}
        onChange={(newValue) => updateBatchObjectValue(batchObject.name, newValue)}
      />
    );
  };

  const updateSampleData = (prepBatchSampleId: number, field: keyof PrepBatchBenchSheetSampleVm, value: any) => {
    if (!benchSheetVm) return;

    const updatedSamples = benchSheetVm.prepBatchSamples.map(sample =>
      sample.prepBatchSampleId === prepBatchSampleId ? { ...sample, [field]: value } : sample
    );

    setBenchSheetVm({
      ...benchSheetVm,
      prepBatchSamples: updatedSamples
    });
  };

  // Navigate to next weight input (DOWN, not right)
  const focusNextWeightInput = (currentRowIndex: number) => {
    if (!benchSheetVm) return;

    const nextRowIndex = currentRowIndex + 1;
    if (nextRowIndex < benchSheetVm.prepBatchSamples.length) {
      const nextSampleId = benchSheetVm.prepBatchSamples[nextRowIndex].prepBatchSampleId;
      const nextInput = weightInputRefs.current.get(nextSampleId);

      if (nextInput) {
        nextInput.focus();
        nextInput.select(); // Auto-select all text
      }
    }
  };

  const handleSaveDraft = async () => {
    if (!benchSheetVm) {
      message.error('No bench sheet data available');
      return;
    }

    setSaving(true);
    try {
      // Apply BatchObject values from UI just like handleFinalizeSubmit does
      const updatedVm = {
        ...benchSheetVm,
        singleValuedBatchObjects: benchSheetVm.singleValuedBatchObjects.map(bo => {
          const value = batchObjectValues.get(bo.name);
          
          switch (bo.$type) {
            case 'TextBatchObjectVm':
              return { ...bo, textValue: value || '' };
              
            case 'DateTimeBatchObjectVm':
              return { ...bo, dateTimeValue: value };
              
            case 'DoubleBatchObjectVm':
              return { ...bo, doubleValue: value || 0 };
              
            case 'LabAssetBatchObjectVm':
            case 'UserBatchObjectVm':
            case 'SopEnumSelectionBatchObjectVm':
            case 'InstrumentBatchObjectVm':
            case 'InstrumentPeripheralBatchObjectVm':
              const raw = batchObjectValues.get(bo.name);
              const selected = (raw === undefined || raw === null || raw === '') ? (bo as any).selectedId : raw;
              return {
                ...bo,
                selectedId: selected == null ? null : Number(selected),
                $type: bo.$type
              };
              
            default:
              return bo;
          }
        })
      };

      await prepBatchService.savePrepBatchBenchSheet(parseInt(batchId!), updatedVm);
      message.success('Draft saved successfully');
      
      // Reload data to get any server-side updates
      await loadBenchSheetData();
    } catch (error) {
      message.error('Failed to save draft');
    } finally {
      setSaving(false);
    }
  };

  const handleFinalizeSubmit = async () => {
    if (!benchSheetVm) {
      message.error('No bench sheet data available');
      return;
    }

    setSaving(true);
    try {
      // Validate required BatchObjects
      const requiredFields = benchSheetVm.singleValuedBatchObjects.filter(bo => bo.required && !bo.readOnly);
      const missingFields = requiredFields.filter(bo => {
        const value = batchObjectValues.get(bo.name);
        return value === null || value === undefined || value === '';
      });

      if (missingFields.length > 0) {
        const fieldNames = missingFields.map(f => f.displayName).join(', ');
        message.error(`Required fields missing: ${fieldNames}`);
        setSaving(false);
        return;
      }


      // Update the VM and finalize using polymorphic properties
      const finalizedVm = {
        ...benchSheetVm,
        prepBatchState: PrepBatchState.ReadyForAnalysis,
        // Clean prepBatchSamples to remove any computed properties that can't be deserialized
        prepBatchSamples: benchSheetVm.prepBatchSamples.map(sample => ({
          prepBatchId: sample.prepBatchId,
          prepBatchSampleId: sample.prepBatchSampleId,
          batchPosition: sample.batchPosition,
          batchSampleNr: sample.batchSampleNr,
          repNumber: sample.repNumber,
          manifestPackageNr: sample.manifestPackageNr,
          manifestPackageNrLastFour: sample.manifestPackageNrLastFour,
          itemCategory: sample.itemCategory,
          description: sample.description,
          sampleType: sample.sampleType,
          significantDigits: sample.significantDigits,
          decimalFormatType: sample.decimalFormatType,
          sampleWeightGRequired: sample.sampleWeightGRequired,
          sampleWeightG: sample.sampleWeightG,
          dilutionRequired: sample.dilutionRequired,
          dilution: sample.dilution,
          extractionVolumeMlRequired: sample.extractionVolumeMlRequired,
          extractionVolumeMl: sample.extractionVolumeMl,
          extractionVolumeUnit: sample.extractionVolumeUnit,
          injectionVolumeRequired: sample.injectionVolumeRequired,
          injectionVolumeUl: sample.injectionVolumeUl,
          vessel: sample.vessel,
          panTareG: sample.panTareG,
          grossWetWeightG: sample.grossWetWeightG,
          wetWeightG: sample.wetWeightG,
          wetWeightFormatted: sample.wetWeightFormatted,
          waterActivityAw: sample.waterActivityAw,
          rpd: sample.rpd,
          prepMethod: sample.prepMethod,
          extractionSolution: sample.extractionSolution,
          comments: sample.comments,
          row: sample.row
        })),
        singleValuedBatchObjects: benchSheetVm.singleValuedBatchObjects.map(bo => {
          const value = batchObjectValues.get(bo.name);
          
          
          // No longer need to fix discriminators - backend now sends correct types
          
          switch (bo.$type) {
            case 'TextBatchObjectVm':
              return { ...bo, textValue: value || '' };
              
            case 'DateTimeBatchObjectVm':
              return { ...bo, dateTimeValue: value };
              
            case 'DoubleBatchObjectVm':
              return { ...bo, doubleValue: value || 0 };
              
            case 'LabAssetBatchObjectVm':
            case 'UserBatchObjectVm':
            case 'SopEnumSelectionBatchObjectVm':
            case 'InstrumentBatchObjectVm':
            case 'InstrumentPeripheralBatchObjectVm':
               // Check both the Map value and the original selectedId
               const mapValue = batchObjectValues.get(bo.name);
               const originalValue = bo.selectedId;
               
               // Use Map value if it exists and is not null/undefined, otherwise fallback to original
               let finalValue;
               if (mapValue !== undefined && mapValue !== null && mapValue !== '') {
                 finalValue = Number(mapValue);
               } else if (originalValue !== undefined && originalValue !== null) {
                 finalValue = Number(originalValue);
               } else {
                 finalValue = null;
               }
               
               
               // Ensure we preserve all necessary properties for the backend
               const result = { 
                 ...bo, 
                 selectedId: finalValue, 
                 $type: bo.$type,
                 // Preserve these properties that might be needed by the backend
                 batchObjectId: bo.batchObjectId,
                 selectionTypeId: (bo as any).selectionTypeId ?? 0, // Use nullish coalescing to ensure it's never undefined
                 selector: (bo as any).selector
               };
               
               return result;
              
            default:
              return bo;
          }
        })
      };


      // Apply UI changes to batchObjects array as well (since computed property uses this)
      const updatedBatchObjects = benchSheetVm.batchObjects?.map(bo => {
        const boAny = bo as any;
        const value = batchObjectValues.get(boAny.name);
        
        if (['LabAssetBatchObjectVm', 'UserBatchObjectVm', 'SopEnumSelectionBatchObjectVm', 'InstrumentBatchObjectVm', 'InstrumentPeripheralBatchObjectVm'].includes(boAny.$type)) {
          // Apply the same selectedId logic
          const mapValue = value;
          const originalValue = boAny.selectedId;
          
          let finalValue;
          if (mapValue !== undefined && mapValue !== null && mapValue !== '') {
            finalValue = Number(mapValue);
          } else if (originalValue !== undefined && originalValue !== null) {
            finalValue = Number(originalValue);
          } else {
            finalValue = null;
          }
          
          return {
            ...bo,
            selectedId: finalValue,
            selectionTypeId: boAny.selectionTypeId ?? 0
          };
        } else if (boAny.$type === 'DateTimeBatchObjectVm') {
          // Apply dateTime value updates
          const mapValue = value;
          const finalValue = mapValue !== undefined ? mapValue : boAny.dateTimeValue;
          
          return {
            ...bo,
            dateTimeValue: finalValue
          };
        } else if (boAny.$type === 'TextBatchObjectVm') {
          // Apply text value updates
          const mapValue = value;
          const finalValue = mapValue !== undefined ? mapValue : boAny.textValue;
          
          return {
            ...bo,
            textValue: finalValue
          };
        } else if (boAny.$type === 'DoubleBatchObjectVm') {
          // Apply double value updates
          const mapValue = value;
          const finalValue = mapValue !== undefined ? mapValue : boAny.doubleValue;
          
          return {
            ...bo,
            doubleValue: finalValue
          };
        }
        
        return bo;
      }) || [];

      // Send the original VM structure with updated selectedId values
      const { meOHLot, fred, ...cleanVm } = finalizedVm as any;
      
      // Use updated batchObjects instead of original
      cleanVm.batchObjects = updatedBatchObjects;
      
      
      await prepBatchService.savePrepBatchBenchSheet(parseInt(batchId!), cleanVm);
      message.success('Bench sheet finalized and submitted successfully');
      
      navigate(-1);
    } catch (error) {
      message.error('Failed to finalize bench sheet');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div style={{ padding: '48px', textAlign: 'center' }}>
        <div style={{ marginBottom: '16px' }}>
          <InfoCircleOutlined style={{ fontSize: '24px', color: '#1890ff' }} />
        </div>
        <div style={{ fontSize: '16px', marginBottom: '8px' }}>Loading Bench Sheet</div>
        <div style={{ color: '#666', fontSize: '14px' }}>Validating PrepBatch and loading SOP-driven form data...</div>
      </div>
    );
  }

  if (!benchSheetVm) {
    return (
      <div style={{ padding: '48px', textAlign: 'center' }}>
        <div style={{ marginBottom: '16px' }}>
          <InfoCircleOutlined style={{ fontSize: '24px', color: '#f5222d' }} />
        </div>
        <div style={{ fontSize: '16px', marginBottom: '8px' }}>Bench Sheet Unavailable</div>
        <div style={{ color: '#666', fontSize: '14px' }}>Unable to load bench sheet data from the backend.</div>
      </div>
    );
  }

  return (
    <div style={{ padding: '24px', background: '#f5f5f5', minHeight: '100vh' }}>
      <Spin spinning={loading}>
        <div style={{ maxWidth: '1200px', margin: '0 auto' }}>
          {/* Header - matches screenshot exactly */}
          <div style={{ 
            display: 'flex', 
            justifyContent: 'space-between', 
            alignItems: 'center', 
            marginBottom: '24px',
            background: 'white',
            padding: '16px 24px',
            borderRadius: '8px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.1)'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
              <Button 
                icon={<ArrowLeftOutlined />} 
                onClick={handleBack}
                type="text"
                size="large"
              />
              <div>
                <Title level={3} style={{ margin: 0, fontSize: '18px', fontWeight: 600 }}>
                  Bench Sheet Creation
                </Title>
                <Text type="secondary" style={{ fontSize: '14px' }}>
                  Prep Batch: {benchSheetVm?.labBatchId || 'PB-CAN-2025-0001'} (Draft)
                </Text>
              </div>
            </div>
            <Button 
              icon={<SaveOutlined />} 
              onClick={handleSaveDraft}
              loading={saving}
              style={{
                backgroundColor: '#6c757d',
                borderColor: '#6c757d',
                color: 'white'
              }}
            >
              Save Draft
            </Button>
          </div>

          {/* All BatchObjects rendered dynamically using shared components */}
          {benchSheetVm?.singleValuedBatchObjects && (
            <BatchObjectsPanel
              batchObjects={benchSheetVm.singleValuedBatchObjects}
              batchId={benchSheetVm.batchId}
              disabled={false}
              benchSheetVm={benchSheetVm}
              values={(() => {
                // Convert Map<string, any> to Record<number, any> for the shared component
                const valueRecord: Record<number, any> = {};
                benchSheetVm.singleValuedBatchObjects.forEach(bo => {
                  if (bo.batchObjectId) {
                    valueRecord[bo.batchObjectId] = batchObjectValues.get(bo.name);
                  }
                });
                return valueRecord;
              })()}
              onChange={(batchObjectId, value) => {
                const batchObject = benchSheetVm.singleValuedBatchObjects.find(bo => bo.batchObjectId === batchObjectId);
                if (batchObject) {
                  updateBatchObjectValue(batchObject.name, value);
                }
              }}
            />
          )}

          {/* Procedures Section */}
          {benchSheetVm?.benchSheetSopProcedures && benchSheetVm.benchSheetSopProcedures.length > 0 && (
            <div style={{ 
              background: 'white',
              padding: '24px',
              borderRadius: '8px',
              marginBottom: '24px',
              boxShadow: '0 2px 8px rgba(0,0,0,0.1)'
            }}>
              <Title level={4} style={{ margin: '0 0 16px 0', fontSize: '16px', fontWeight: 600 }}>
                SOP Procedures
              </Title>
              
              {benchSheetVm.benchSheetSopProcedures.map((procedure, procedureIndex) => (
                <div key={procedureIndex} style={{ marginBottom: '16px' }}>
                  <div style={{ 
                    fontSize: '14px', 
                    fontWeight: 600, 
                    color: '#262626', 
                    marginBottom: '8px',
                    textTransform: 'uppercase'
                  }}>
                    {procedure.section} - {procedure.procedureName}
                  </div>
                  
                  {procedure.items?.map((item, itemIndex) => (
                    <div 
                      key={itemIndex} 
                      style={{ 
                        marginLeft: `${item.indentLevel * 20}px`,
                        marginBottom: '4px',
                        fontSize: '13px',
                        color: '#595959',
                        lineHeight: '1.4'
                      }}
                    >
                      <span style={{ fontWeight: 500, marginRight: '8px' }}>
                        {item.itemNumber}
                      </span>
                      {item.text}
                    </div>
                  ))}
                </div>
              ))}
            </div>
          )}

          {/* Sample Preparation Data - Exactly matching screenshot with real data */}
          <div style={{ 
            background: 'white',
            padding: '24px',
            borderRadius: '8px',
            marginBottom: '24px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.1)'
          }}>
            <div style={{ 
              display: 'flex', 
              justifyContent: 'space-between', 
              alignItems: 'center',
              marginBottom: '16px'
            }}>
              <Title level={4} style={{ margin: 0, fontSize: '16px', fontWeight: 600 }}>
                Sample Preparation Data
              </Title>
              <Button 
                type="link"
                style={{ color: '#666', fontSize: '12px' }}
                icon={<CheckCircleOutlined />}
              >
                Fill Empty with N/A
              </Button>
            </div>
            
            <Table
              columns={[
                {
                  title: '#',
                  dataIndex: 'batchPosition',
                  key: 'batchPosition',
                  width: 50,
                  render: (text: number, record: PrepBatchBenchSheetSampleVm) => (
                    <Text style={{ fontSize: '12px', fontWeight: 500 }}>{record.batchPosition || text || ''}</Text>
                  )
                },                
                {
                  title: 'SAMPLE ID',
                  dataIndex: 'batchSampleNr',
                  key: 'sampleId',
                  width: 80,
                  render: (text: string, record: PrepBatchBenchSheetSampleVm) => (
                    <Text style={{ fontSize: '12px', fontWeight: 500 }}>{record.batchSampleNr || text || ''}</Text>
                  )
                },
                {
                  title: 'SAMPLE TYPE',
                  dataIndex: 'sampleType',
                  key: 'sampleType',
                  width: 100,
                  render: (text: string, record: PrepBatchBenchSheetSampleVm) => (
                    <Text style={{ fontSize: '12px' }}>
                      {record.sampleType || text || ''}
                    </Text>
                  )
                },
                {
                  title: 'METRC (Last 4)',
                  dataIndex: 'manifestPackageNrLastFour',
                  key: 'metrcLast4',
                  width: 100,
                  render: (text: string, record: PrepBatchBenchSheetSampleVm) => (
                    <Text style={{ fontSize: '12px' }}>{record.manifestPackageNrLastFour || ''}</Text>
                  )
                },
                {
                  title: 'WEIGHT (G)',
                  key: 'weight',
                  width: 80,
                  render: (record: PrepBatchBenchSheetSampleVm, _, rowIndex: number) => (
                    <Input
                      ref={(el) => {
                        if (el) {
                          weightInputRefs.current.set(record.prepBatchSampleId, el.input!);
                        }
                      }}
                      type="text"
                      placeholder={record.sampleTypeName === 'Sample' ?
                        (benchSheetVm?.nominalWeightG ? benchSheetVm.nominalWeightG.toFixed(4) : '0.0000') : 'N/A'}
                      value={record.sampleWeightG !== null && record.sampleWeightG !== undefined ? record.sampleWeightG.toFixed(4) : ''}
                      onKeyDown={(e) => {
                        // Enter or Tab: Move DOWN to next weight cell
                        if (e.key === 'Enter' || e.key === 'Tab') {
                          e.preventDefault();
                          focusNextWeightInput(rowIndex);
                        }
                      }}
                      onFocus={(e) => {
                        // Auto-select all text when focused
                        e.target.select();
                      }}
                      onChange={(e) => {
                        const inputValue = e.target.value;

                        // Allow only valid number characters (digits, decimal point, leading zeros)
                        if (inputValue !== '' && !/^\d*\.?\d*$/.test(inputValue)) {
                          return; // Block invalid characters
                        }

                        // Parse to number for validation and storage
                        const numValue = inputValue === '' ? null : parseFloat(inputValue);

                        // Client-side validation with SOP limits
                        if (numValue !== null && !isNaN(numValue)) {
                          const minWeight = benchSheetVm?.minWeightG || 0;
                          const maxWeight = benchSheetVm?.maxWeightG || 100;

                          if (numValue < minWeight || numValue > maxWeight) {
                            return; // Block invalid values
                          }
                        }

                        updateSampleData(record.prepBatchSampleId, 'sampleWeightG', numValue);
                      }}
                      onBlur={(e) => {
                        const value = parseFloat(e.target.value);
                        const isEmpty = e.target.value === '' || isNaN(value);

                        // Required field validation
                        if (record.sampleWeightGRequired && isEmpty) {
                          e.target.style.borderColor = '#ff4d4f';
                          e.target.title = 'Sample weight is required';
                          return;
                        }

                        if (!isEmpty) {
                          const minWeight = benchSheetVm?.minWeightG || 0;
                          const maxWeight = benchSheetVm?.maxWeightG || 100;

                          if (value < minWeight || value > maxWeight) {
                            e.target.style.borderColor = '#ff4d4f';
                            e.target.title = `Weight must be between ${minWeight} and ${maxWeight} grams`;
                          } else if (benchSheetVm?.nominalWeightG && benchSheetVm?.weightToleranceG) {
                            // Check weight tolerance
                            const nominal = benchSheetVm.nominalWeightG;
                            const tolerance = benchSheetVm.weightToleranceG;
                            const minAllowed = nominal - tolerance;
                            const maxAllowed = nominal + tolerance;

                            if (value < minAllowed || value > maxAllowed) {
                              e.target.style.borderColor = '#faad14';
                              e.target.title = `Warning: Weight outside tolerance range (${minAllowed.toFixed(4)} - ${maxAllowed.toFixed(4)}g)`;
                            } else {
                              e.target.style.borderColor = '#d9d9d9';
                              e.target.title = '';
                            }
                          } else {
                            e.target.style.borderColor = '#d9d9d9';
                            e.target.title = '';
                          }
                        } else {
                          e.target.style.borderColor = '#d9d9d9';
                          e.target.title = '';
                        }
                      }}
                      style={{
                        width: '70px',
                        height: '28px',
                        fontSize: '12px',
                        fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
                        border: '1px solid #d9d9d9',
                        borderRadius: '4px',
                        padding: '2px 8px'
                      }}
                    />
                  )
                },
                {
                  title: 'DILUTION',
                  key: 'dilution',
                  width: 80,
                  render: (record: PrepBatchBenchSheetSampleVm) => (
                    <Input 
                      type="number"
                      step="0.01"
                      min="0.01"
                      max="1000"
                      placeholder={benchSheetVm?.defaultDilution ? benchSheetVm.defaultDilution.toString() : "1"}
                      value={record.dilution || ''}
                      onChange={(e) => {
                        const value = e.target.value === '' ? (record.dilutionRequired ? null : 1) : parseFloat(e.target.value);
                        
                        // Client-side validation
                        if (value !== null && (value < 0.01 || value > 1000)) {
                          return; // Block invalid values
                        }
                        
                        updateSampleData(record.prepBatchSampleId, 'dilution', value);
                      }}
                      onBlur={(e) => {
                        const value = parseFloat(e.target.value);
                        const isEmpty = e.target.value === '' || isNaN(value);
                        
                        // Required field validation
                        if (record.dilutionRequired && isEmpty) {
                          e.target.style.borderColor = '#ff4d4f';
                          e.target.title = 'Dilution is required';
                          return;
                        }
                        
                        if (!isEmpty) {
                          if (value < 0.01 || value > 1000) {
                            e.target.style.borderColor = '#ff4d4f';
                            e.target.title = 'Dilution must be between 0.01 and 1000';
                          } else {
                            e.target.style.borderColor = '#d9d9d9';
                            e.target.title = '';
                          }
                        } else {
                          e.target.style.borderColor = '#d9d9d9';
                          e.target.title = '';
                        }
                      }}
                      style={{ 
                        width: '60px', 
                        height: '28px',
                        fontSize: '12px',
                        fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
                        border: '1px solid #d9d9d9',
                        borderRadius: '4px',
                        padding: '2px 8px'
                      }}
                    />
                  )
                },
                {
                  title: 'EXTRACTION VOL',
                  key: 'extractionVol',
                  width: 120,
                  render: (record: PrepBatchBenchSheetSampleVm) => (
                    <div style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
                      <Input 
                        type="number"
                        step="0.1"
                        min="0.1"
                        max="1000"
                        placeholder="40.0"
                        value={record.extractionVolumeMl || ''}
                        onChange={(e) => {
                          const value = e.target.value === '' ? null : parseFloat(e.target.value);
                          
                          // Client-side validation
                          if (value !== null) {
                            if (value < 0.1) {
                              // Could add visual feedback here
                              return;
                            }
                            if (value > 1000) {
                              // Could add visual feedback here  
                              return;
                            }
                          }
                          
                          updateSampleData(record.prepBatchSampleId, 'extractionVolumeMl', value);
                        }}
                        onBlur={(e) => {
                          const value = parseFloat(e.target.value);
                          const isEmpty = e.target.value === '' || isNaN(value);
                          
                          // Required field validation
                          if (record.extractionVolumeMlRequired && isEmpty) {
                            e.target.style.borderColor = '#ff4d4f';
                            e.target.title = 'Extraction volume is required';
                            return;
                          }
                          
                          if (!isEmpty) {
                            if (value < 0.1 || value > 1000) {
                              e.target.style.borderColor = '#ff4d4f';
                              e.target.title = 'Extraction volume must be between 0.1 and 1000 mL';
                            } else {
                              e.target.style.borderColor = '#d9d9d9';
                              e.target.title = '';
                            }
                          } else {
                            e.target.style.borderColor = '#d9d9d9';
                            e.target.title = '';
                          }
                        }}
                        style={{ 
                          width: '60px', 
                          height: '28px',
                          fontSize: '12px',
                          fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
                          border: '1px solid #d9d9d9',
                          borderRadius: '4px',
                          padding: '2px 8px'
                        }}
                      />
                      <Select 
                        size="small"
                        value={record.extractionVolumeUnit || "mL"}
                        onChange={(value) => updateSampleData(record.prepBatchSampleId, 'extractionVolumeUnit', value)}
                        style={{ width: '50px' }}
                      >
                        <Option value="mL">mL</Option>
                        <Option value="μL">μL</Option>
                      </Select>
                    </div>
                  )
                },
                {
                  title: 'COMMENTS',
                  key: 'comments',
                  width: 200,
                  render: (record: PrepBatchBenchSheetSampleVm) => (
                    <Input 
                      placeholder="Comments..."
                      value={record.comments || ''}
                      onChange={(e) => updateSampleData(record.prepBatchSampleId, 'comments', e.target.value)}
                      style={{ 
                        width: '100%',
                        height: '28px',
                        fontSize: '12px',
                        fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
                        border: '1px solid #d9d9d9',
                        borderRadius: '4px',
                        padding: '2px 8px'
                      }}
                    />
                  )
                }
              ]}
              dataSource={benchSheetVm?.prepBatchSamples || []}
              rowKey="prepBatchSampleId"
              pagination={false}
              size="small"
              bordered
              scroll={{ x: 'max-content' }}
              style={{ fontSize: '12px' }}
            />
          </div>

          {/* Additional Comments */}
          <div style={{ 
            background: 'white',
            padding: '24px',
            borderRadius: '8px',
            marginBottom: '24px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.1)'
          }}>
            <Title level={4} style={{ margin: '0 0 16px 0', fontSize: '16px', fontWeight: 600 }}>
              Additional Comments
            </Title>
            <TextArea
              rows={4}
              placeholder="Enter any additional observations, sample appearance notes, or preparation comments..."
              value={benchSheetVm?.analystNotes || ''}
              onChange={(e) => setBenchSheetVm({ ...benchSheetVm!, analystNotes: e.target.value })}
              style={{ fontSize: '14px' }}
            />
          </div>

          {/* Submit Button - matching screenshot */}
          <div style={{ textAlign: 'right', marginBottom: '24px' }}>
            <Button 
              type="primary" 
              size="large"
              onClick={handleFinalizeSubmit}
              loading={saving}
              style={{ 
                backgroundColor: '#1890ff',
                borderColor: '#1890ff',
                height: '40px',
                paddingLeft: '24px',
                paddingRight: '24px',
                fontSize: '14px',
                fontWeight: 500
              }}
            >
              ✓ Finalize & Submit
            </Button>
          </div>
        </div>
      </Spin>
    </div>
  );
};