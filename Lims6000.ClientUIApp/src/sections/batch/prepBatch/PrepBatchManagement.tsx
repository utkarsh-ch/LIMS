import React, { useState, useEffect } from 'react';
import { Button, Row, Col, message, Modal, Tag, Card, Space, Typography, Badge } from 'antd';
import { PlusOutlined, AppstoreAddOutlined, ArrowLeftOutlined, ExperimentOutlined, ClockCircleOutlined, CheckCircleOutlined, FileTextOutlined, RollbackOutlined } from '@ant-design/icons';
import { useParams, useNavigate } from 'react-router-dom';
import PageHeader from '../../shared/components/PageHeader';
import { AvailableSamples } from './AvailableSamples';
import { InPrepBatches } from './InPrepBatches';
import { PendingAnalysis } from './PendingAnalysis';
import { prepBatchService } from './prepBatchService';
import { PrepBatchDashboardVm, AvailableSample, PrepBatchState, getPrepBatchStateKeyName } from './types';

const { Text, Title } = Typography;

// Configuration for different assay types
const assayTypeConfig: Record<string, { displayName: string; description: string }> = {
  cannabinoids: { displayName: 'Cannabinoids', description: 'THC, CBD, and other cannabinoid compounds' },
  terpenes: { displayName: 'Terpenes', description: 'Aromatic compounds and flavor profiles' },
  pesticides: { displayName: 'Pesticides', description: 'Chemical residue analysis' },
  mycotoxins: { displayName: 'Mycotoxins', description: 'Fungal toxin contamination' },
  microbials: { displayName: 'Microbials', description: 'Bacterial and yeast contamination' },
  'heavy-metals': { displayName: 'Heavy Metals', description: 'Metal contamination analysis' },
  'residual-solvents': { displayName: 'Residual Solvents', description: 'Chemical solvent residues' },
};

export const PrepBatchManagement: React.FC = () => {
  const { assayType } = useParams<{ assayType: string }>();
  const navigate = useNavigate();
  
  const [inPrepBatches, setInPrepBatches] = useState<PrepBatchDashboardVm[]>([]);
  const [analysisBatches, setAnalysisBatches] = useState<PrepBatchDashboardVm[]>([]);
  const [availableSamples, setAvailableSamples] = useState<AvailableSample[]>([]);
  const [selectedSamples, setSelectedSamples] = useState<number[]>([]);
  const [loading, setLoading] = useState(false);
  const [effectiveSopIds, setEffectiveSopIds] = useState<number[]>([]);
  const [addToBatchModalVisible, setAddToBatchModalVisible] = useState(false);
  const [selectedBatchId, setSelectedBatchId] = useState<number | null>(null);

  // Get configuration for current assay type
  const currentConfig = assayType ? assayTypeConfig[assayType] : null;

  useEffect(() => {
    if (!assayType || !currentConfig) {
      message.error('Invalid assay type');
      navigate('/prep-batch');
      return;
    }
    loadData();
  }, [assayType, currentConfig, navigate]);

  // State to store dashboard data for batch creation
  const [dashboardData, setDashboardData] = useState<PrepBatchDashboardVm[]>([]);

  const loadData = async () => {
    if (!assayType) return;
    
    setLoading(true);
    try {
      // Load effective SOP IDs for this assay type
      const sopIds = await prepBatchService.getEffectivePrepBatchSopIds(assayType);
      
      // Remove duplicates
      const uniqueSopIds = [...new Set(sopIds)];
      setEffectiveSopIds(uniqueSopIds);
      
      if (uniqueSopIds.length === 0) {
        setInPrepBatches([]);
        setAvailableSamples([]);
        return;
      }
      // Get dashboard data for available samples AND in-process batches separately
      // Since FetchDashboard now accepts single SOP ID, we need to call it for each SOP or use the first one
      const dashboardDataResponse = uniqueSopIds.length > 0 
        ? await prepBatchService.fetchDashboard(uniqueSopIds[0], true)
        : await prepBatchService.fetchDashboard(undefined, true);
      
      setDashboardData(dashboardDataResponse);
      
      const inProcessBatchData = await prepBatchService.fetchInProcessOrReadyBatches(uniqueSopIds);
      
      // Filter both InProcess and ReadyForAnalysis batches for InPrep section
      const allInPrepBatches = inProcessBatchData
        .filter(batch => 
          batch.prepBatchState === PrepBatchState[PrepBatchState.InProcess] ||
          batch.prepBatchState === PrepBatchState[PrepBatchState.ReadyForAnalysis]
        )
        .map(batch => ({
          prepBatchId: batch.prepBatchId,
          prepBatchSopId: batch.prepBatchSopId,
          labBatchId: batch.labBatchId,
          sopName: batch.sopName,
          panelGroupName: batch.panelGroupName,
          prepBatchState: batch.prepBatchState,
          sampleCount: batch.samples?.length || 0,
          maxSamplesPerBatch: batch.maxSamplesPerBatch,
          createdOn: batch.createdOn || null, // Use actual date from backend or null
          samples: batch.samples
        }));
      
      const readyForAnalysisBatches = inProcessBatchData
        .filter(batch => batch.prepBatchState === PrepBatchState[PrepBatchState.ReadyForAnalysis])
        .map(batch => ({
          prepBatchId: batch.prepBatchId,
          prepBatchSopId: batch.prepBatchSopId,
          labBatchId: batch.labBatchId,
          sopName: batch.sopName,
          panelGroupName: batch.panelGroupName,
          prepBatchState: batch.prepBatchState,
          sampleCount: batch.samples?.length || 0,
          maxSamplesPerBatch: batch.maxSamplesPerBatch,
          createdOn: batch.createdOn || null,
          samples: batch.samples
        }));
      
      setInPrepBatches(allInPrepBatches);
      
      // Add sample data for Pending Analysis if no real batches exist
      const sampleAnalysisBatches: PrepBatchDashboardVm[] = readyForAnalysisBatches.length > 0 
        ? readyForAnalysisBatches 
        : [
            {
              prepBatchId: -1,
              prepBatchSopId: uniqueSopIds[0] || 1,
              labBatchId: `${assayType?.substring(0, 2).toUpperCase()}-AB-0001`,
              sopName: `${currentConfig?.displayName} Analysis SOP`,
              panelGroupName: currentConfig?.displayName || 'Analysis',
              prepBatchState: PrepBatchState.ReadyForAnalysis,
              sampleCount: 12,
              maxSamplesPerBatch: 20,
              createdDate: new Date(Date.now() - 2 * 24 * 60 * 60 * 1000).toISOString(), // 2 days ago
              samples: [
                {
                  assayRequestId: -1,
                  sampleId: -1,
                  labSampleNr: 'S001',
                  clientName: 'Demo Cannabis Co.',
                  sampleTypeName: 'Flower',
                  itemCategoryName: 'Plant Material',
                  itemTypeName: 'Dried Flower',
                  rush: false,
                  retest: false,
                  description: 'Sample analysis ready',
                  metrcPackageNr: 'PKG-001'
                },
                {
                  assayRequestId: -2,
                  sampleId: -2,
                  labSampleNr: 'S002',
                  clientName: 'Test Growers LLC',
                  sampleTypeName: 'Concentrate',
                  itemCategoryName: 'Extract',
                  itemTypeName: 'Shatter',
                  rush: true,
                  retest: false,
                  description: 'Rush sample for analysis',
                  metrcPackageNr: 'PKG-002'
                }
              ]
            },
            {
              prepBatchId: -2,
              prepBatchSopId: uniqueSopIds[0] || 1,
              labBatchId: `${assayType?.substring(0, 2).toUpperCase()}-AB-0002`,
              sopName: `${currentConfig?.displayName} Analysis SOP`,
              panelGroupName: currentConfig?.displayName || 'Analysis',
              prepBatchState: PrepBatchState.ReadyForAnalysis,
              sampleCount: 8,
              maxSamplesPerBatch: 20,
              createdDate: new Date(Date.now() - 1 * 24 * 60 * 60 * 1000).toISOString(), // 1 day ago
              samples: [
                {
                  assayRequestId: -3,
                  sampleId: -3,
                  labSampleNr: 'S003',
                  clientName: 'Quality Labs Inc.',
                  sampleTypeName: 'Edible',
                  itemCategoryName: 'Infused Product',
                  itemTypeName: 'Gummy',
                  rush: false,
                  retest: true,
                  description: 'Retest sample',
                  metrcPackageNr: 'PKG-003'
                }
              ]
            }
          ];
      
      setAnalysisBatches(sampleAnalysisBatches);
      
      // Wrap dashboard result in array to match expected structure for available samples
      const dashboardResults = [dashboardDataResponse];

      // Extract available samples from dashboard results (not batch results)
      const allSamples: AvailableSample[] = [];
      
      for (const dashboards of dashboardResults) {
        for (const dashboard of dashboards) {
          if (dashboard.samples) {
            // Convert PrepBatchSampleVm to AvailableSample
            const samples = dashboard.samples.map(sample => ({
              assayRequestId: sample.assayRequestId,
              sampleId: sample.sampleId,
              sampleName: `Sample ${sample.labSampleNr}`,
              clientName: sample.clientName,
              orderNumber: sample.metrcPackageNr || '',
              receivedDate: new Date().toISOString(), // This may need to be fetched differently
              dueDate: sample.panelNeededBy ? new Date(sample.panelNeededBy).toISOString() : new Date().toISOString(),
              isRush: sample.rush || false,
              testTypes: [dashboard.panelGroupName],
              sampleWeight: sample.sampleWeightG || 0,
              itemCategory: sample.itemCategoryName,
              itemType: sample.itemTypeName,
              labSampleNr: sample.labSampleNr,
              metrcPackageNr: sample.metrcPackageNr
            }));
            
            allSamples.push(...samples);
          }
        }
      }

      // Remove duplicates by sampleId and return sorted by due date
      const uniqueSamples = allSamples.reduce((acc, current) => {
        const existing = acc.find(item => item.sampleId === current.sampleId);
        if (!existing) {
          acc.push(current);
        } else {
          // Merge test types if sample already exists
          const combined = [...existing.testTypes, ...current.testTypes];
          existing.testTypes = combined.filter((value, index) => combined.indexOf(value) === index);
        }
        return acc;
      }, [] as AvailableSample[]);

      setAvailableSamples(uniqueSamples.sort((a, b) => new Date(a.dueDate).getTime() - new Date(b.dueDate).getTime()));

      // Reset selection when switching assay types
      setSelectedSamples([]);
    } catch (error) {
      console.error('Error loading prep batch data:', error);
      message.error('Failed to load prep batch data');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateNewBatch = async () => {
    if (selectedSamples.length === 0) {
      message.warning('Please select samples to create a new batch');
      return;
    }

    if (effectiveSopIds.length === 0) {
      message.error('No effective SOPs found for this assay type');
      return;
    }

    // Use the first effective SOP ID (you might want to let user choose if multiple)
    const prepBatchSopId = effectiveSopIds[0];

    try {
      setLoading(true);
      
      // Get the selected samples data from availableSamples
      const selectedAvailableSamples = availableSamples.filter(sample => 
        selectedSamples.includes(sample.sampleId)
      );

      // Convert AvailableSample[] to PrepBatchSampleVm[] using the service method
      const selectedSamplesData = prepBatchService.mapAvailableSamplesToSampleVm(
        selectedAvailableSamples,
        selectedSamples
      );

      // Get the dashboard entry for this SOP to get the correct values
      const currentDashboard = dashboardData.find(d => d.prepBatchSopId === prepBatchSopId);
      
      const batchId = await prepBatchService.createNewBatch(
        prepBatchSopId, 
        selectedSamplesData,
        currentDashboard?.sopName || `${currentConfig?.displayName} Prep SOP`, // sopName from dashboard or fallback
        currentDashboard?.panelGroupName || currentConfig?.displayName || 'Unknown', // panelGroupName from dashboard or fallback  
        currentDashboard?.maxSamplesPerBatch || 20 // maxSamplesPerBatch from dashboard or default
      );
      
      if (batchId) {
        message.success(`New prep batch created successfully with ${selectedSamplesData.length} samples`);
        setSelectedSamples([]);
        
        // Small delay to ensure backend has processed the new batch before refreshing
        setTimeout(async () => {
          await loadData(); // Refresh data to show new batch
        }, 100);
      } else {
        message.error('Failed to create new batch');
      }
    } catch (error) {
      console.error('Error creating new batch:', error);
      message.error('Failed to create new batch');
    } finally {
      setLoading(false);
    }
  };

  const handleAddToExistingBatch = async () => {
    if (selectedSamples.length === 0) {
      message.warning('Please select samples to add to an existing batch');
      return;
    }

    if (inPrepBatches.length === 0) {
      message.warning('No in-process batches available. Please create a new batch first.');
      return;
    }

    // Show modal to select batch
    setAddToBatchModalVisible(true);
  };

  const handleConfirmAddToBatch = async () => {
    if (!selectedBatchId) {
      message.warning('Please select a batch to add samples to');
      return;
    }

    try {
      setLoading(true);

      // Get the selected samples data from availableSamples
      const selectedAvailableSamples = availableSamples.filter(sample => 
        selectedSamples.includes(sample.sampleId)
      );

      // Convert AvailableSample[] to PrepBatchSampleVm[] using the service method
      const selectedSamplesData = prepBatchService.mapAvailableSamplesToSampleVm(
        selectedAvailableSamples,
        selectedSamples
      );

      const success = await prepBatchService.addSamplesToBatch(selectedBatchId, selectedSamplesData);
      
      if (success) {
        message.success(`Successfully added ${selectedSamples.length} sample(s) to batch`);
        setSelectedSamples([]);
        setAddToBatchModalVisible(false);
        setSelectedBatchId(null);
        
        // Small delay to ensure backend has processed the added samples before refreshing
        setTimeout(async () => {
          await loadData(); // Refresh data
        }, 100);
      } else {
        message.error('Failed to add samples to batch');
      }
    } catch (error) {
      console.error('Error adding samples to batch:', error);
      message.error('Failed to add samples to batch');
    } finally {
      setLoading(false);
    }
  };

  const handleCancelAddToBatch = () => {
    setAddToBatchModalVisible(false);
    setSelectedBatchId(null);
  };

  const handleSampleSelectionChange = (sampleIds: number[]) => {
    setSelectedSamples(sampleIds);
  };

  const handleBatchAction = async (action: 'returnSamples' | 'markReady', batchId: number, sampleIds?: number[]) => {
    try {
      setLoading(true);
      let success = false;

      switch (action) {
        case 'returnSamples':
          if (sampleIds && sampleIds.length > 0) {
            // Find the existing batch data to pass to the service
            const existingBatch = inPrepBatches.find(batch => batch.prepBatchId === batchId);
            if (existingBatch) {
              // Convert PrepBatchDashboardVm to PrepBatchVm format for the service
              const batchVm: any = {
                prepBatchId: existingBatch.prepBatchId,
                prepBatchSopId: existingBatch.prepBatchSopId,
                labBatchId: existingBatch.labBatchId,
                sopName: existingBatch.sopName,
                panelGroupName: existingBatch.panelGroupName,
                prepBatchState: existingBatch.prepBatchState,
                samples: existingBatch.samples || [],
                usedSlots: existingBatch.samples?.length || 0,
                maxSamplesPerBatch: existingBatch.maxSamplesPerBatch,
                availableSlots: (existingBatch.maxSamplesPerBatch || 20) - (existingBatch.samples?.length || 0),
                hasPendingChanges: false,
                isPrepBatchReady: existingBatch.prepBatchState === PrepBatchState.ReadyForAnalysis
              };
              
              success = await prepBatchService.returnSamples(batchId, sampleIds, batchVm);
              if (success) {
                message.success(`Successfully returned ${sampleIds.length} sample(s) from batch`);
              } else {
                message.error('Failed to return samples from batch');
              }
            } else {
              message.error('Could not find batch data for return operation');
            }
          }
          break;
        case 'markReady':
          // Find the existing batch data to pass to the service
          const existingBatchForReady = inPrepBatches.find(batch => batch.prepBatchId === batchId);
          if (existingBatchForReady) {
            // Convert PrepBatchDashboardVm to PrepBatchVm format for the service
            const batchVmForReady: any = {
              prepBatchId: existingBatchForReady.prepBatchId,
              prepBatchSopId: existingBatchForReady.prepBatchSopId,
              labBatchId: existingBatchForReady.labBatchId,
              labBatchIdDisplay: existingBatchForReady.labBatchId, // Add missing field
              sopName: existingBatchForReady.sopName,
              panelGroupName: existingBatchForReady.panelGroupName,
              prepBatchState: existingBatchForReady.prepBatchState, // Use current state from existing batch
              samples: existingBatchForReady.samples || [],
              usedSlots: existingBatchForReady.samples?.length || 0,
              maxSamplesPerBatch: existingBatchForReady.maxSamplesPerBatch,
              availableSlots: (existingBatchForReady.maxSamplesPerBatch || 20) - (existingBatchForReady.samples?.length || 0),
              hasPendingChanges: false,
              isPrepBatchReady: false // Will be updated to true in the service
            };
            
            success = await prepBatchService.markBatchReady(batchId, batchVmForReady);
            if (success) {
              message.success('Batch marked as ready for analysis');
            } else {
              message.error('Failed to mark batch as ready for analysis');
            }
          } else {
            message.error('Could not find batch data for mark ready operation');
          }
          break;
      }

      if (success) {
        await loadData(); // Refresh data
      } else {
        message.error(`Failed to ${action.replace(/([A-Z])/g, ' $1').toLowerCase()}`);
      }
    } catch (error) {
      console.error(`Error with ${action}:`, error);
      message.error(`Failed to ${action.replace(/([A-Z])/g, ' $1').toLowerCase()}`);
    } finally {
      setLoading(false);
    }
  };

  const handleBack = () => {
    navigate('/prep-batch');
  };

  if (!currentConfig) {
    return (
      <div style={{ padding: '24px', textAlign: 'center' }}>
        <h2>Invalid Assay Type</h2>
        <p>The specified assay type is not supported.</p>
        <Button type="primary" onClick={handleBack}>
          Go Back
        </Button>
      </div>
    );
  }

  return (
    <div style={{ padding: '24px' }}>
      <PageHeader
        title={
          <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
            {`${currentConfig.displayName} Batch Management`}
          </div>
        }
        subtitle={`Create and manage preparation batches for Analysis`}
        extra={
          <div style={{ display: 'flex', gap: '8px' }}>
            <Button
              key="create"
              type="primary"
              icon={<PlusOutlined />}
              onClick={handleCreateNewBatch}
              disabled={selectedSamples.length === 0}
              loading={loading}
            >
              Create New Batch
            </Button>
            <Button
              key="add"
              icon={<AppstoreAddOutlined />}
              onClick={handleAddToExistingBatch}
              disabled={selectedSamples.length === 0}
              loading={loading}
            >
              Add to Existing Batch
            </Button>
          </div>
        }
      />

      <Row gutter={24} style={{ marginTop: '24px' }}>
        <Col span={10}>
          <AvailableSamples
            samples={availableSamples}
            selectedSamples={selectedSamples}
            onSelectionChange={handleSampleSelectionChange}
            loading={loading}
            assayType={assayType}
          />
        </Col>
        <Col span={14}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
            <InPrepBatches
              batches={inPrepBatches}
              onBatchAction={handleBatchAction}
              loading={loading}
              assayType={assayType}
            />
            <PendingAnalysis
              analysisBatches={analysisBatches}
              onBatchAction={handleBatchAction}
              loading={loading}
              assayType={assayType}
            />
          </div>
        </Col>
      </Row>

      {/* Add to Existing Batch Modal */}
      <Modal
        title="Add Samples to Existing Batch"
        open={addToBatchModalVisible}
        onOk={handleConfirmAddToBatch}
        onCancel={handleCancelAddToBatch}
        confirmLoading={loading}
        width={600}
        okText={`Add ${selectedSamples.length} Sample(s)`}
        cancelText="Cancel"
        okButtonProps={{ disabled: !selectedBatchId }}
      >
        <div style={{ marginBottom: '16px' }}>
          <p>Select a batch to add the selected {selectedSamples.length} sample(s) to:</p>
        </div>

        <div style={{ maxHeight: '400px', overflowY: 'auto' }}>
          {inPrepBatches.map((batch) => (
            <div
              key={batch.prepBatchId || batch.labBatchId}
              style={{
                padding: '12px',
                border: selectedBatchId === batch.prepBatchId ? '2px solid #1890ff' : '1px solid #f0f0f0',
                borderRadius: '6px',
                marginBottom: '8px',
                cursor: 'pointer',
                backgroundColor: selectedBatchId === batch.prepBatchId ? '#e6f7ff' : 'white',
                transition: 'all 0.2s'
              }}
              onClick={() => setSelectedBatchId(batch.prepBatchId || 0)}
            >
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <div>
                  <div style={{ fontWeight: 600, fontSize: '14px', marginBottom: '4px' }}>
                    {batch.labBatchId}
                  </div>
                  
                  <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginBottom: '8px' }}>
                    {batch.prepBatchState === PrepBatchState.InProcess ? (
                      <Tag color="orange" icon={<ClockCircleOutlined />}>
                        In Progress
                      </Tag>
                    ) : (
                      <Tag color="green" icon={<CheckCircleOutlined />}>
                        Ready for Analysis
                      </Tag>
                    )}
                    
                    <span style={{ fontSize: '12px', color: '#666' }}>
                      {batch.sampleCount || 0} samples
                    </span>
                  </div>

                  {batch.sopName && (
                    <div style={{ fontSize: '11px', color: '#666' }}>
                      SOP: {batch.sopName}
                    </div>
                  )}

                  {batch.createdDate && (
                    <div style={{ fontSize: '11px', color: '#666' }}>
                      Created: {new Date(batch.createdDate).toLocaleDateString()}
                    </div>
                  )}
                </div>

                {batch.maxSamplesPerBatch && (
                  <div style={{ textAlign: 'right', fontSize: '11px', color: '#666' }}>
                    Capacity: {batch.sampleCount || 0}/{batch.maxSamplesPerBatch}
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>

        {inPrepBatches.length === 0 && (
          <div style={{ textAlign: 'center', padding: '40px', color: '#999' }}>
            <ExperimentOutlined style={{ fontSize: '48px', marginBottom: '16px' }} />
            <p>No in-process batches available</p>
            <p>Create a new batch first, then you can add samples to it.</p>
          </div>
        )}
      </Modal>
    </div>
  );
};