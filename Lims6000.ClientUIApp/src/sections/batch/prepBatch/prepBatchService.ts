import { apiClient } from '../../../api/client';
import { ServiceResponse } from '../../shared/types/common';
import {
  PrepBatchVm,
  PrepBatchDashboardVm,
  PrepBatchBenchSheetVm,
  AvailableSample,
  PrepBatchSampleVm,
  PrepBatchState
} from './types';

class PrepBatchService {
    /**
     * Fetch prep batch dashboard data for a specific SOP or all SOPs
     */
    async fetchDashboard(prepBatchSopId?: number, includeSamples: boolean = false): Promise<PrepBatchDashboardVm[]> {
        const params = new URLSearchParams();

        if (prepBatchSopId !== undefined) {
            params.append('prepBatchSopId', prepBatchSopId.toString());
        }
        params.append('includeSamples', includeSamples.toString());

        const response = await apiClient.get<ServiceResponse<PrepBatchDashboardVm[]>>(
            `/PrepBatch/FetchDashboard?${params.toString()}`
        );
        return response.data.data || [];
    }

    /**
     * Create or update a prep batch
     */
    async upsertPrepBatch(prepBatchVm: PrepBatchVm): Promise<number> {
        const response = await apiClient.put<ServiceResponse<number>>(
            '/PrepBatch/UpsertPrepBatch',
            prepBatchVm
        );
        return response.data.data || 0;
    }


    /**
     * Get effective prep batch SOP IDs for a SOP group
     */
    async getEffectivePrepBatchSopIds(sopGroup: string): Promise<number[]> {
        const response = await apiClient.get<ServiceResponse<number[]>>(
            `/PrepBatch/EffectivePrepBatchSopIds?sopGroup=${encodeURIComponent(sopGroup)}`
        );
        return response.data.data || [];
    }


    /**
     * Get available samples for a SOP group 
     * Note: This method is no longer used as samples are extracted directly from dashboard results
     */
    async getAvailableSamples(sopGroup: string): Promise<AvailableSample[]> {
        return [];
    }

    /**
     * Helper method to convert AvailableSample objects to PrepBatchSampleVm format
     * Matches the Blazor DragDropArbitrator RefineInsertItems logic exactly
     */
    mapAvailableSamplesToSampleVm(availableSamples: AvailableSample[], selectedSampleIds: number[]): PrepBatchSampleVm[] {
        // Filter available samples to get only the selected ones
        const selectedSamples = availableSamples.filter(sample =>
            selectedSampleIds.includes(sample.sampleId)
        );

        // Validate that all requested samples were found
        if (selectedSamples.length !== selectedSampleIds.length) {
            const foundIds = selectedSamples.map(s => s.sampleId);
            const missingIds = selectedSampleIds.filter(id => !foundIds.includes(id));
            throw new Error(`Samples not found: ${missingIds.join(', ')}`);
        }

        const mappedSamples: PrepBatchSampleVm[] = [];

        // Grid1 => Grid2 logic from Blazor RefineInsertItems
        selectedSamples.forEach(availableSample => {
            // Set default values for missing properties
            const numberOfReplicates = (availableSample as any).numberOfReplicates || 1;
            const repNumber = (availableSample as any).repNumber || 1;

            // First replicate
            const firstBatchSampleNr = this.generateBatchSampleNr(availableSample.labSampleNr, repNumber, numberOfReplicates);
            mappedSamples.push(this.createPrepBatchSampleVm(availableSample, 1, firstBatchSampleNr));

            // Additional replicates
            for (let i = 1; i < numberOfReplicates; i++) {
                const replicateBatchSampleNr = this.generateBatchSampleNr(availableSample.labSampleNr, i + 1, numberOfReplicates);
                const replicateItem = this.createPrepBatchSampleVm(availableSample, i + 1, replicateBatchSampleNr);
                mappedSamples.push(replicateItem);
            }
        });

        return mappedSamples;
    }

    /**
     * Create PrepBatchSampleVm instance from AvailableSample (matches Blazor PrepBatchSampleVm.CreateInstance)
     */
    private createPrepBatchSampleVm(availableSample: AvailableSample, repNumber: number, batchSampleNr: string): PrepBatchSampleVm {
        const numberOfReplicates = (availableSample as any).numberOfReplicates || 1;

        return {
            assayRequestId: availableSample.assayRequestId,
            sampleId: availableSample.sampleId,
            labSampleNr: availableSample.labSampleNr,
            clientName: availableSample.clientName,
            description: availableSample.sampleName,
            itemCategoryName: availableSample.itemCategory,
            itemTypeName: availableSample.itemType,
            metrcPackageNr: availableSample.metrcPackageNr,
            rush: availableSample.isRush,
            retest: false,
            sampleTypeName: availableSample.sampleName,

            // Critical fields that match Blazor logic:
            repNumber: repNumber,
            numberOfReplicates: numberOfReplicates,
            batchSampleNr: batchSampleNr,

            // Initialize other fields with defaults
            batchId: undefined,
            batchPosition: undefined,
            comments: undefined,
            significantFigures: undefined,
            decimalFormatType: undefined,
            dilution: undefined,
            extractionVolumeMl: undefined,
            panelNeededBy: undefined,
            sampleNeededBy: undefined,
            sampleWeightG: undefined,
            panTareG: undefined,
            grossWetWeightG: undefined
        };
    }

    /**
     * Generate BatchSampleNr like the Blazor MassageBatchSampleNumber method
     * This matches the SampleSpecification.LabSampleNumberSampleName logic from the backend
     */
    private generateBatchSampleNr(labSampleNr: string, repNumber: number, numberOfReplicates: number): string {
        // Replicate SampleSpecification.LabSampleNumberSampleName() logic:
        let result = labSampleNr;

        // Add replicate letter if repNumber > 1 (matches C# logic: 'a' + (ReplicateIndex - 1))
        if (repNumber > 1) {
            const replicateLetter = String.fromCharCode(97 + (repNumber - 2)); // repNumber=2 -> 'a', repNumber=3 -> 'b', etc.
            result += replicateLetter;
        }

        // No control type for regular manifest samples, so just return the result
        return result;
    }

    /**
     * Add samples to an existing prep batch
     * Note: This method should receive properly mapped PrepBatchSampleVm objects with correct assayRequestIds
     */
    async addSamplesToBatch(prepBatchId: number, samples: PrepBatchSampleVm[]): Promise<boolean> {
        try {
            // Create minimal PrepBatchVm object for adding samples to existing batch
            // The backend will fetch the existing batch and merge these samples with it
            const addSamplesPrepBatch: PrepBatchVm = {
                prepBatchId: prepBatchId, // Existing batch ID - this tells the backend to update existing
                prepBatchSopId: 1, // Dummy value - will be ignored for existing batch
                availableSlots: 0, // Will be recalculated by backend
                hasPendingChanges: true,
                isPrepBatchReady: false, // Will be determined by backend based on existing batch state
                labBatchId: '', // Will be ignored for existing batch
                labBatchIdDisplay: '', // Will be ignored for existing batch
                maxSamplesPerBatch: undefined, // Will be ignored for existing batch
                panelGroupName: '', // Will be ignored for existing batch
                prepBatchState: 10, // Will be ignored for existing batch - backend uses existing state
                samples: samples, // Only the new samples to add
                sopName: '', // Will be ignored for existing batch
                usedSlots: samples.length // Will be recalculated by backend
            };

            // Call UpsertPrepBatch - backend handles merging with existing batch
            const response = await apiClient.put<ServiceResponse<number>>(
                '/PrepBatch/UpsertPrepBatch',
                addSamplesPrepBatch
            );

            return response.data.success;
        } catch (error) {
            console.error('Error adding samples to batch:', error);
            return false;
        }
    }

    /**
     * Create a new prep batch with selected samples - matches C# AddPrepBatch() logic exactly
     */
    async createNewBatch(
        prepBatchSopId: number,
        samples: PrepBatchSampleVm[],
        sopName: string,
        panelGroupName: string,
        maxSamplesPerBatch?: number
    ): Promise<number | null> {
        try {
            const newPrepBatch: PrepBatchVm = {
                labBatchId: '[new batch]', // IMPORTANT: Matches exact Blazor pattern - backend generates real ID
                maxSamplesPerBatch: maxSamplesPerBatch,
                panelGroupName: panelGroupName,
                prepBatchState: 10, // PrepBatchState.InProcess
                prepBatchSopId: prepBatchSopId,
                samples: samples, // Selected samples with correct assayRequestIds and BatchSampleNr
                sopName: sopName,

                // Additional properties that Blazor sets after CreateInstance:
                hasPendingChanges: true, // Critical: matches newPrepBatch.HasPendingChanges = true

                // Computed/derived properties:
                prepBatchId: undefined, // undefined for new batch
                labBatchIdDisplay: '[new batch]',
                isPrepBatchReady: false,
                availableSlots: maxSamplesPerBatch ? maxSamplesPerBatch - samples.length : 0,
                usedSlots: samples.length,
                createdOn: undefined // Will be set by backend
            };

            const response = await apiClient.put<ServiceResponse<number>>(
                '/PrepBatch/UpsertPrepBatch',
                newPrepBatch
            );
            return response.data.data || null;
        } catch (error) {
            console.error('Error creating new batch:', error);
            return null;
        }
    }

    /**
     * Return samples from a prep batch back to available samples
     * Follows Blazor DragDropArbitrator pattern for Grid2 → Grid1 operation
     * Uses existing batch data from dashboard instead of separate fetch
     */
    async returnSamples(prepBatchId: number, sampleIds: number[], existingBatchData?: PrepBatchVm): Promise<boolean> {
        try {
            // Use provided batch data or fetch from current batches
            let existingBatch = existingBatchData;
            if (!existingBatch) {
                console.error('Batch data not provided for return samples operation');
                return false;
            }

            // Get the samples to be returned (following Blazor Grid2 → Grid1 pattern)
            const samplesToReturn = existingBatch.samples.filter(sample =>
                sampleIds.includes(sample.sampleId)
            );

            // Apply Grid2 → Grid1 refinement logic (matches Blazor RefineInsertItems)
            const refinedReturnedSamples = this.refineReturnedSamples(samplesToReturn);

            // Filter out the samples being returned from the batch
            const remainingSamples = existingBatch.samples.filter(sample =>
                !sampleIds.includes(sample.sampleId)
            );

            // Create updated PrepBatchVm with remaining samples (matches DragDropArbitratorProcessor)
            const updatedBatch: PrepBatchVm = {
                ...existingBatch,
                samples: remainingSamples,
                usedSlots: remainingSamples.length
            };

            // Update the batch via UpsertPrepBatch (same as Blazor)
            const response = await apiClient.put<ServiceResponse<number>>(
                '/PrepBatch/UpsertPrepBatch',
                updatedBatch
            );

            return response.data.success;
        } catch (error) {
            console.error('Error returning samples:', error);
            return false;
        }
    }

    /**
     * Refine samples being returned from batch to available (Grid2 → Grid1 logic)
     * Matches Blazor RefineInsertItems logic for reverse operation
     */
    private refineReturnedSamples(samplesToReturn: PrepBatchSampleVm[]): PrepBatchSampleVm[] {
        const refinedSamples: PrepBatchSampleVm[] = [];

        // Grid2 → Grid1 logic from Blazor RefineInsertItems
        samplesToReturn.forEach(sample => {
            // Check if already refined (avoid duplicates from replicates)
            const alreadyRefined = refinedSamples.some(refined =>
                refined.assayRequestId === sample.assayRequestId && refined.sampleId === sample.sampleId
            );

            if (!alreadyRefined) {
                // Reset to original state when returning to available samples
                const returnedSample = {
                    ...sample,
                    repNumber: 1, // Reset replicate number
                    batchSampleNr: sample.labSampleNr, // Reset to original lab sample number
                    batchId: undefined, // Clear batch association
                    batchPosition: undefined // Clear batch position
                };
                refinedSamples.push(returnedSample);
            }
        });

        return refinedSamples;
    }


    /**
     * Mark a prep batch as ready for analysis
     * Changes PrepBatchState from InProcess to ReadyForAnalysis
     */
    async markBatchReady(prepBatchId: number, existingBatchData?: any): Promise<boolean> {
        try {
            // Use provided batch data or error if not available
            if (!existingBatchData) {
                console.error('Batch data not provided for mark ready operation');
                return false;
            }

            // Create updated PrepBatchVm with ReadyForAnalysis state
            const updatedBatch: PrepBatchVm = {
                ...existingBatchData,
                prepBatchState: PrepBatchState.ReadyForAnalysis, // Use enum value instead of number
                isPrepBatchReady: true
            };

            // Update the batch via UpsertPrepBatch
            const response = await apiClient.put<ServiceResponse<number>>(
                '/PrepBatch/UpsertPrepBatch',
                updatedBatch
            );

            return response.data.success;
        } catch (error) {
            console.error('Error marking batch ready:', error);
            return false;
        }
    }

    /**
     * Fetch prep batches that are in process or ready for analysis for specific SOPs
     */
    async fetchInProcessOrReadyBatches(prepBatchSopIds: number | number[]): Promise<PrepBatchVm[]> {
        const sopIds = Array.isArray(prepBatchSopIds) ? prepBatchSopIds : [prepBatchSopIds];
        const params = sopIds.join(',');

        const response = await apiClient.get<ServiceResponse<PrepBatchVm[]>>(
            `/PrepBatch/InProcessOrReadyBatches?prepBatchSopIds=${params}`
        );
        return response.data.data || [];
    }

    /**
     * Fetch a single prep batch by ID using the dashboard endpoint
     * This searches through all batches to find the one with matching ID
     */
    async fetchPrepBatchById(prepBatchId: number): Promise<PrepBatchVm | null> {
        try {
            // Try to get all dashboard data with samples included from all batches
            const dashboardData = await this.fetchDashboard(undefined, true);

            // Also try to get in-process batches which might not be in general dashboard
            const inProcessBatches = await this.fetchInProcessOrReadyBatches([]);
            const allBatches = [...dashboardData];

            // Add in-process batches that aren't already in dashboard data
            for (const batch of inProcessBatches) {
                if (!allBatches.find(b => b.prepBatchId === batch.prepBatchId)) {
                    // Convert PrepBatchVm to PrepBatchDashboardVm for consistent searching
                    allBatches.push({
                        prepBatchId: batch.prepBatchId,
                        prepBatchSopId: batch.prepBatchSopId,
                        labBatchId: batch.labBatchId,
                        sopName: batch.sopName,
                        panelGroupName: batch.panelGroupName,
                        prepBatchState: batch.prepBatchState,
                        sampleCount: batch.samples.length,
                        maxSamplesPerBatch: batch.maxSamplesPerBatch,
                        createdOn: batch.createdOn,
                        startedBy: batch.startedBy,
                        samples: batch.samples
                    });
                }
            }

            // Find the batch with the matching prepBatchId (handle both defined and undefined IDs)
            const matchingBatch = allBatches.find(batch =>
                batch.prepBatchId === prepBatchId ||
                (batch.prepBatchId === undefined && batch.labBatchId && batch.labBatchId.includes(prepBatchId.toString()))
            );

            if (!matchingBatch) {
                return null;
            }

            // If we found it in inProcessBatches, return it directly
            const existingBatch = inProcessBatches.find(b => b.prepBatchId === prepBatchId);
            if (existingBatch) {
                return existingBatch;
            }

            // Convert PrepBatchDashboardVm to PrepBatchVm format
            const prepBatchVm: PrepBatchVm = {
                prepBatchId: matchingBatch.prepBatchId || prepBatchId,
                prepBatchSopId: matchingBatch.prepBatchSopId,
                labBatchId: matchingBatch.labBatchId,
                labBatchIdDisplay: matchingBatch.labBatchId,
                sopName: matchingBatch.sopName,
                panelGroupName: matchingBatch.panelGroupName,
                prepBatchState: matchingBatch.prepBatchState,
                samples: matchingBatch.samples || [],
                maxSamplesPerBatch: matchingBatch.maxSamplesPerBatch,
                usedSlots: matchingBatch.sampleCount,
                availableSlots: (matchingBatch.maxSamplesPerBatch || 0) - matchingBatch.sampleCount,
                createdOn: matchingBatch.createdOn,
                startedBy: matchingBatch.startedBy || matchingBatch.preparedBy,
                hasPendingChanges: false,
                isPrepBatchReady: matchingBatch.prepBatchState === PrepBatchState.ReadyForAnalysis
            };

            return prepBatchVm;
        } catch (error) {
            console.error('Error fetching prep batch by ID:', error);
            return null;
        }
    }

    /**
     * Fetch prep batch bench sheet data with SOP-driven BatchObjects
     */
    // prepBatchService.ts
    // prepBatchService.ts
    async fetchPrepBatchBenchSheet(prepBatchId: number) {
        const response = await apiClient.get(`/PrepBatch/${prepBatchId}/benchsheet`);
        const vm = response.data.data;

        // Build a lookup from batchObjects (these DO have selector.keys)
        const selById = new Map<number, { items: { id: any; text: string }[] }>();
        (vm.batchObjects || []).forEach((bo: any) => {
            if (['LabAssetBatchObjectVm', 'UserBatchObjectVm', 'SopEnumSelectionBatchObjectVm', 'InstrumentBatchObjectVm', 'InstrumentPeripheralBatchObjectVm'].includes(bo.$type)) {
                const sel = bo.selector;
                // Handle both capitalized and lowercase versions of selectors property
                const selectorData = sel?.Selectors || sel?.selectors;
                if (selectorData && typeof selectorData === 'object') {
                    const items = Object.entries(selectorData).map(([key, value]) => ({
                        id: value,    // Dictionary Value = integer ID (matches Blazor ValueField)
                        text: key     // Dictionary Key = display text (matches Blazor TextField)
                    }));
                    selById.set(bo.batchObjectId, { items });
                }
                // Check if selectors are directly on the selector object (SelectorVm serialized as the dictionary itself)
                else if (sel && typeof sel === 'object' && !sel.selectors && !sel.Selectors && !sel.keys && !sel.items) {
                    const items = Object.entries(sel).map(([key, value]) => ({
                        id: value,    // Dictionary Value = integer ID (matches Blazor ValueField)
                        text: key     // Dictionary Key = display text (matches Blazor TextField)
                    }));
                    selById.set(bo.batchObjectId, { items });
                }
                // Fallback for other selector formats
                else if (sel?.keys) selById.set(bo.batchObjectId, { items: sel.keys.map((k: any) => ({ id: k, text: String(k) })) });
                else if (sel?.items) selById.set(bo.batchObjectId, { items: sel.items });
            }
        });

        // Build value lookup from main batchObjects for all field types
        const valueById = new Map<number, any>();
        (vm.batchObjects || []).forEach((bo: any) => {
            switch (bo.$type) {
                case 'TextBatchObjectVm':
                    if (bo.textValue !== undefined) {
                        valueById.set(bo.batchObjectId, { textValue: bo.textValue });
                    }
                    break;
                case 'DoubleBatchObjectVm':
                    if (bo.doubleValue !== undefined) {
                        valueById.set(bo.batchObjectId, {
                            doubleValue: bo.doubleValue,
                            minDoubleValue: bo.minDoubleValue,
                            maxDoubleValue: bo.maxDoubleValue,
                            precision: bo.precision
                        });
                    }
                    break;
                case 'DateTimeBatchObjectVm':
                    if (bo.dateTimeValue !== undefined) {
                        valueById.set(bo.batchObjectId, {
                            dateTimeValue: bo.dateTimeValue,
                            datePartOnly: bo.datePartOnly || false
                        });
                    }
                    break;
                case 'LabAssetBatchObjectVm':
                case 'UserBatchObjectVm':
                case 'SopEnumSelectionBatchObjectVm':
                case 'InstrumentBatchObjectVm':
                case 'InstrumentPeripheralBatchObjectVm':
                    // Add selectedId for selection types
                    if (bo.selectedId !== undefined) {
                        valueById.set(bo.batchObjectId, { selectedId: bo.selectedId });
                    }
                    break;
            }
        });

        // Build $type lookup from main batchObjects to ensure type discriminators are available
        const typeById = new Map<number, string>();
        (vm.batchObjects || []).forEach((bo: any) => {
            if (bo.batchObjectId && bo.$type) {
                typeById.set(bo.batchObjectId, bo.$type);
            }
        });

        // Inject values, selectors, and $type into the single-valued list your panel renders
        vm.singleValuedBatchObjects = (vm.singleValuedBatchObjects || []).map((bo: any) => {
            const values = valueById.get(bo.batchObjectId) || {};

            // Ensure $type discriminator is available first
            const $type = bo.$type || typeById.get(bo.batchObjectId);

            // Now use the $type to determine if selector is needed
            const selector = ['LabAssetBatchObjectVm', 'UserBatchObjectVm', 'SopEnumSelectionBatchObjectVm', 'InstrumentBatchObjectVm', 'InstrumentPeripheralBatchObjectVm'].includes($type)
                ? (bo.selector?.items ? bo.selector : (selById.get(bo.batchObjectId) ?? { items: [] }))
                : undefined;

            return { ...bo, ...values, ...(selector ? { selector } : {}), $type };
        });

        // Fix case mismatch: backend sends AnalystNotes (PascalCase) but frontend expects analystNotes (camelCase)
        if (vm.AnalystNotes !== undefined && vm.analystNotes === undefined) {
            vm.analystNotes = vm.AnalystNotes;
        }

        return vm;
    }


    /**
     * Save prep batch bench sheet data
     */
    async savePrepBatchBenchSheet(prepBatchId: number, benchSheetVm: PrepBatchBenchSheetVm): Promise<void> {
        const response = await apiClient.put<ServiceResponse<boolean>>(`/PrepBatch/${prepBatchId}/benchsheet`, benchSheetVm);
        if (!response.data.success) {
            throw new Error(response.data.message || 'Failed to save bench sheet');
        }
    }

    /**
     * Update prep batch state using the UpsertPrepBatch endpoint
     * This is used as part of the finalize process to work around backend limitations
     */
    async updatePrepBatchState(prepBatchUpdate: PrepBatchVm): Promise<void> {
        const response = await apiClient.put<ServiceResponse<number>>('/PrepBatch/UpsertPrepBatch', prepBatchUpdate);
        if (!response.data.success) {
            throw new Error(response.data.message || 'Failed to update prep batch state');
        }
    }

    /**
     * Get users qualified for a specific role and permission
     */
    async getQualifiedUsers(role: string, permission?: string): Promise<{ id: number; text: string; }[]> {
        const params = new URLSearchParams();
        params.append('role', role);
        if (permission) {
            params.append('permission', permission);
        }

        const response = await apiClient.get<ServiceResponse<{ id: number; firstName: string; lastName: string; userInitials: string; }[]>>(
            `/PrepBatch/GetQualifiedUsers?${params.toString()}`
        );

        const users = response.data.data || [];
        return users.map(user => ({
            id: user.id,
            text: `${user.firstName} ${user.lastName} (${user.userInitials})`
        }));
    }
}

export const prepBatchService = new PrepBatchService();