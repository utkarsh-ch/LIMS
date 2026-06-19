using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Data;
using NCLims.Models.Lims6000;
using Z.EntityFramework.Plus;

namespace NCLims.Business.Lims6000;

public class PrepBatchDashboardVm
{
    public int BatchSopId { get; set; }
    public string BatchSopName { get; set; }
    public string BatchSopVersion { get; set; }
    public string BatchSopFullName { get; set; }
    public bool ContainsRushed { get; set; }
    public DateTime? EarliestNeededBy { get; set; }
    public int NumberOfBatchesInProcess => InProcessBatchIds.Count();
    public int PotentialSampleCount { get; set; }
    public int NumberOfBatchesReadyForAnalysis => ReadyForAnalysisBatchIds.Count();
    public string AssayName { get; set; }
    public string SampleTypeNames { get; set; }
    public List<int> InProcessBatchIds { get; set; }
    public List<int> ReadyForAnalysisBatchIds { get; set; }
    public List<PrepBatchSampleVm> Samples { get; set; }
    public int NumberOfSamples => PotentialSampleCount;
    public static List<PrepBatchDashboardVm> FetchBatchDashboardVms(
        NCLimsContext ctx,
        int? prepBatchSopId = null,
        bool includeSamples = false
        )
    {

        var x =
            (from ar in ctx.AssayRequests
             let sample = ar.SampleAssay.Sample
             let clientLicense = sample.Manifest.ClientStateLicense
             where ar.Active
                   && ar.PrepBatchId == null
                   && includeSamples
             select new PrepBatchSampleVm
             {
                 AssayRequestId = ar.Id,
                 AssayRequestComments = ar.Comments,
                 ClientName = clientLicense.Client.Name,
                 //ClientLicense = clientLicense.LicenseNumber,
                 Dilution = ar.Dilution,
                 ExtractionVolumeMl = ar.ExtractionVolumeMl,
                 ItemCategoryName = sample.ItemCategory.Name,
                 ItemTypeName = sample.ItemCategory.ItemType.Name,
                 LabSampleNr = sample.LabSampleNr.ToString(),
                 MetrcPackageNr = sample.MetrcPackageNr,
                 NumberOfReplicates = ar.NumberOfReplicates,
                 PanelNeededBy = ar.NeededBy,
                 RepNumber = 1,
                 Rush = ar.Rush,
                 Retest = sample.Retest,
                 SampleId = sample.Id,
                 SampleNeededBy = sample.SampleAssays.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? sample.SampleAssays.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
                 SampleTypeName = sample.ManifestSampleType.Name,
                 SampleWeightG = ar.NominalWeightG
             }).ToList();

        var effectiveMtsbQuery =
                (from mstb in ctx.ManifestSampleTypesPrepBatchSops
                 where mstb.Active
                       && mstb.EffectiveOn <= DateTime.Today
                       && (prepBatchSopId == null || mstb.PrepBatchSopId == prepBatchSopId.Value)
                 select new
                 {
                     AssayId = mstb.AssayId,
                     AssayName = mstb.Assay.Name,
                     ManifestSampleTypeId = mstb.ManifestSampleTypeId,
                     PrepBatchFullName = mstb.PrepBatchSop.FullName,
                     PrepBatchSopId = mstb.PrepBatchSopId,
                     PrepBatchSop = mstb.PrepBatchSop.Sop,
                     PrepBatchSopVersion = mstb.PrepBatchSop.Version,
                     EffectiveOn = mstb.EffectiveOn,
                     SampleTypeName = mstb.ManifestSampleType.Name
                 }
                    into s
                 group s by new { s.AssayId, s.ManifestSampleTypeId }
                    into g
                 select g
                     .OrderBy(m => m.EffectiveOn)
                     .Last()).Future();

        var activeMstbsQuery = (
            from mstb in ctx.ManifestSampleTypesPrepBatchSops
            let prepBatches = mstb.PrepBatchSop.PrepBatches
            where (prepBatches.Any(pb => pb.PrepBatchState == PrepBatchState.InProcess)
                  || prepBatches.Any(pb => pb.PrepBatchState == PrepBatchState.ReadyForAnalysis))
               && (prepBatchSopId == null || mstb.PrepBatchSopId == prepBatchSopId)

            select new
            {
                AssayId = mstb.AssayId,
                AssayName = mstb.Assay.Name,
                ManifestSampleTypeId = mstb.ManifestSampleTypeId,
                PrepBatchFullName = mstb.PrepBatchSop.FullName,
                PrepBatchSopId = mstb.PrepBatchSopId,
                PrepBatchSop = mstb.PrepBatchSop.Sop,
                PrepBatchSopVersion = mstb.PrepBatchSop.Version,
                EffectiveOn = mstb.EffectiveOn,
                SampleTypeName = mstb.ManifestSampleType.Name
            }).Future();

        var unBatchedAssayRequestsQuery =
            (from ar in ctx.AssayRequests
             where ar.Active
                       && ar.PrepBatchId == null
             select new
             {
                 ar.Id,
                 AssayId = (int)ar.SampleAssay.AssayId,
                 ar.ManifestSampleTypeId,
                 Rush = ar.Rush,
                 NeededBy = ar.NeededBy
             }).Future();

        var samplesQuery =
            (from ar in ctx.AssayRequests
             let sample = ar.SampleAssay.Sample
             let clientLicense = sample.Manifest.ClientStateLicense
             where ar.Active
                   && ar.PrepBatchId == null
                   && includeSamples
             select new PrepBatchSampleVm
             {
                 AssayRequestId = ar.Id,
                 AssayRequestComments = ar.Comments,
                 ClientName = clientLicense.Client.Name,
                 //ClientLicense = clientLicense.LicenseNumber,
                 Dilution = ar.Dilution,
                 ExtractionVolumeMl = ar.ExtractionVolumeMl,
                 ItemCategoryName = sample.ItemCategory.Name,
                 ItemTypeName = sample.ItemCategory.ItemType.Name,
                 LabSampleNr = sample.LabSampleNr.ToString(),
                 MetrcPackageNr = sample.MetrcPackageNr,
                 NumberOfReplicates = ar.NumberOfReplicates,
                 PanelNeededBy = ar.NeededBy,
                 RepNumber = 1,
                 Rush = ar.Rush,
                 Retest = sample.Retest,
                 SampleId = sample.Id,
                 SampleNeededBy = sample.SampleAssays.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? sample.SampleAssays.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
                 SampleTypeName = ar.ManifestSampleType.Name,
                 SampleWeightG = ar.NominalWeightG
             }).Future();

        var activeBatchesQuery =
                (from batch in ctx.PrepBatches
                 where batch.Active
                           && (batch.PrepBatchState == PrepBatchState.InProcess
                               || batch.PrepBatchState == PrepBatchState.ReadyForAnalysis)
                 select new
                 {
                     batch.Id,
                     batch.PrepBatchSopId,
                     batch.PrepBatchState
                 }).Future();

        // UnFuture all the future queries
        var effectiveMtsb = effectiveMtsbQuery.ToList();
        var activeMstbs = activeMstbsQuery.ToList();
        var unBatchedAssayRequests = unBatchedAssayRequestsQuery.ToList();
        var activeBatches = activeBatchesQuery.ToList();
        var samples = samplesQuery.ToList();

        var allInterestingMstbs = effectiveMtsb
            .Concat(activeMstbs)
            .Distinct()
            .ToList();

        var unBatchedAssayRequestsBySopId =
            (from ar in unBatchedAssayRequests
             join mtsb in effectiveMtsb on
                     new { ar.AssayId, ar.ManifestSampleTypeId }
                     equals
                     new { mtsb.AssayId, mtsb.ManifestSampleTypeId }
             select new { ar, mtsb }
                into arMtsb
             group arMtsb by arMtsb.mtsb.PrepBatchSopId
                into g
             select new { PrepBathSopId = g.Key, UnBatchedAssayRequests = g }).ToList();

        var mtbssBySopId =
            (from mtbs in allInterestingMstbs
             group mtbs by mtbs.PrepBatchSopId
                into g
             select new { PrepBatchSopId = g.Key, Mtbss = g }).ToList();

        ////For debugging purposes.
        //var x = unBatchedAssayRequestsBySopId
        //    .Single(ar => ar.PrepBathSopId == prepBatchSopId)
        //    .UnBatchedAssayRequests
        //    .Select(ubar => ubar.ar).ToList();

        ////For debugging purposes.
        //foreach (var mBySop in mtbssBySopId)
        //{
        //    var assayRequestsForSop = unBatchedAssayRequestsBySopId
        //        .Single(ar => ar.PrepBathSopId == mBySop.PrepBatchSopId)
        //        .UnBatchedAssayRequests
        //        .Select(ubar => ubar.ar).ToList();

        //    var containsRush = assayRequestsForSop
        //        .Any(ar => ar.Rush);
        //}

        var prepBatchDashboardVms =
            (from mBySop in mtbssBySopId
             let firstSop = mBySop.Mtbss.First()

             let anyUnbatchedAssayRequests = unBatchedAssayRequestsBySopId
                 .SingleOrDefault(ar => ar.PrepBathSopId == mBySop.PrepBatchSopId) != null
             let assayRequestsForSop =
                  unBatchedAssayRequestsBySopId
                     .SingleOrDefault(ar => ar.PrepBathSopId == mBySop.PrepBatchSopId)
                     ?.UnBatchedAssayRequests
                     .Select(ubar => ubar.ar)
             let containsRush = anyUnbatchedAssayRequests && assayRequestsForSop
                 .Any(ar => ar.Rush)
             let earliestNeedeBy = assayRequestsForSop
                     ?.Select(ar => ar.NeededBy).Min()
             let potentialSampleCount = assayRequestsForSop?.Count() ?? 0
             let batchesForSop = activeBatches
                 .Where(b => b.PrepBatchSopId == mBySop.PrepBatchSopId)
             let inProcessBatchIds = batchesForSop
                 .Where(b => b.PrepBatchState == PrepBatchState.InProcess)
                 .Select(b => b.Id).ToList()
             let readyForAnalysisIds = batchesForSop
                 .Where(b => b.PrepBatchState == PrepBatchState.ReadyForAnalysis)
                 .Select(b => b.Id).ToList()
             let sampleTypeNames = mBySop.Mtbss.Select(m => m.SampleTypeName).OrderBy(x => x)
             let assayRequestIdsForSop = assayRequestsForSop?.Select(ar => ar.Id)?.ToList() ?? new List<int>()
             let samplesForSop = samples
                 .Where(s => assayRequestIdsForSop.Contains(s.AssayRequestId))
                 .ToList()

             select new PrepBatchDashboardVm
             {
                 BatchSopFullName =
                     firstSop
                         .PrepBatchFullName, //$"Template SOP {firstSop.PrepBatchSop} v{firstSop.PrepBatchSopVersion}",
                 BatchSopId = mBySop.PrepBatchSopId,
                 BatchSopName = $"Sop {firstSop.PrepBatchSop} v{firstSop.PrepBatchSopVersion}",
                 BatchSopVersion = firstSop.PrepBatchSopVersion,
                 ContainsRushed = containsRush,
                 EarliestNeededBy = earliestNeedeBy,
                 PotentialSampleCount = potentialSampleCount,
                 AssayName = firstSop.AssayName,
                 InProcessBatchIds = inProcessBatchIds,
                 ReadyForAnalysisBatchIds = readyForAnalysisIds,
                 SampleTypeNames = string.Join(", ", sampleTypeNames),
                 Samples = samplesForSop
             }).ToList();

        return prepBatchDashboardVms;
    }
}
