using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Z.EntityFramework.Plus;

namespace NCLims.Business.Lims6000;

public class AnalyticalBatchDashboardVm
{
    public int BatchSopId { get; set; }
    public string BatchSopName { get; set; }
    public string BatchSopVersion { get; set; }
    public string BatchSopFullName { get; set; }
    public bool ContainsBatchedRushSamples { get; set; }
    public DateTime? EarliestBatchedNeededBy { get; set; }
    public int NumberOfBatchesInProcess { get; set; }
    public int BatchedSampleCount { get; set; }

    public int PotentialPrepBatchCount { get; set; }
    public int PotentialSampleCount { get; set; }
    public bool PotentialRushSamples { get; set; }
    public DateTime? PotentialEarliestNeededBy { get; set; }
    public string InstrumentTypeName { get; set; }
    public bool Deprecated { get; set; }

    public List<string> AssayNames { get; set; }
    public string SampleTypeNames { get; set; }

    public List<AnalyticalBatchPrepBatchVm> PotentialPrepBatches { get; set; }
    public List<AnalyticalBatchPrepBatchVm> BatchedPrepBatches { get; set; }

    public static List<AnalyticalBatchDashboardVm> FetchAnalyticalBatchDashboardVms(
        NCLimsContext ctx,
        int? anBatchSopId = null,
        bool includePrepBatches = false)
    {
        try
        {

            //var x =
            //    (from pbSopAnSop in ctx.PrepBatchSopAnalyticalBatchSops
            //        where pbSopAnSop.Active
            //              && pbSopAnSop.EffectiveOn <= DateTime.Today
            //              && (anBatchSopId == null || pbSopAnSop.AnalyticalBatchSopId == anBatchSopId)
            //              select pbSopAnSop
            //              ).ToList();

            var xx =
                (from pbSopAnSop in ctx.PrepBatchSopAnalyticalBatchSops
                    where pbSopAnSop.Active
                          && pbSopAnSop.EffectiveOn <= DateTime.Today
                          && (anBatchSopId == null || pbSopAnSop.AnalyticalBatchSopId == anBatchSopId)
                    select new
                    {
                        AnalyticalBatchFullName = pbSopAnSop.AnalyticalBatchSop.FullName,
                        AnalyticalBatchSopId = pbSopAnSop.AnalyticalBatchSopId,
                        AnalyticalBatchSop = pbSopAnSop.AnalyticalBatchSop.Sop,
                        AnalyticalBatchSopVersion = pbSopAnSop.AnalyticalBatchSop.Version,
                        PrepBatchSopId = pbSopAnSop.PrepBatchSopId,
                        SampleTypeNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                            .Select(mtsb => mtsb.ManifestSampleType.Name)
                            .ToList(),
                        AssayNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                            .Select(mtsb => mtsb.Assay.Name)
                            .Distinct()
                            .ToList(),
                        EffectiveOn = pbSopAnSop.EffectiveOn,
                        InstrumentTypeName = (pbSopAnSop.AnalyticalBatchSop.InstrumentType == null)
                            ? null
                            : pbSopAnSop.AnalyticalBatchSop.InstrumentType.Name
                    }).ToList();


            var effectiveAnSopQuery =
                (from pbSopAnSop in ctx.PrepBatchSopAnalyticalBatchSops
                    where pbSopAnSop.Active
                          && pbSopAnSop.EffectiveOn <= DateTime.Today
                          && (anBatchSopId == null || pbSopAnSop.AnalyticalBatchSopId == anBatchSopId)
                    select new
                    {
                        AnalyticalBatchFullName = pbSopAnSop.AnalyticalBatchSop.FullName,
                        AnalyticalBatchSopId = pbSopAnSop.AnalyticalBatchSopId,
                        AnalyticalBatchSop = pbSopAnSop.AnalyticalBatchSop.Sop,
                        AnalyticalBatchSopVersion = pbSopAnSop.AnalyticalBatchSop.Version,
                        PrepBatchSopId = pbSopAnSop.PrepBatchSopId,
                        SampleTypeNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                            .Select(mtsb => mtsb.ManifestSampleType.Name)
                            .ToList(),
                        AssayNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                            .Select(mtsb => mtsb.Assay.Name)
                            .Distinct()
                            .ToList(),
                        EffectiveOn = pbSopAnSop.EffectiveOn,
                        InstrumentTypeName = (pbSopAnSop.AnalyticalBatchSop.InstrumentType == null)
                            ? null
                            : pbSopAnSop.AnalyticalBatchSop.InstrumentType.Name
                    }
                    into s
                    group s by new { s.PrepBatchSopId, s.AnalyticalBatchSopId }
                    into g
                    select g
                        .OrderBy(p => p.EffectiveOn)
                        .LastOrDefault()
                ).ToList();//.Future();

            var effectiveAnSopQueryStr =
                (from pbSopAnSop in ctx.PrepBatchSopAnalyticalBatchSops
                    where pbSopAnSop.Active
                          && pbSopAnSop.EffectiveOn <= DateTime.Today
                          && (anBatchSopId == null || pbSopAnSop.AnalyticalBatchSopId == anBatchSopId)
                    select new
                    {
                        AnalyticalBatchFullName = pbSopAnSop.AnalyticalBatchSop.FullName,
                        AnalyticalBatchSopId = pbSopAnSop.AnalyticalBatchSopId,
                        AnalyticalBatchSop = pbSopAnSop.AnalyticalBatchSop.Sop,
                        AnalyticalBatchSopVersion = pbSopAnSop.AnalyticalBatchSop.Version,
                        PrepBatchSopId = pbSopAnSop.PrepBatchSopId,
                        SampleTypeNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                            .Select(mtsb => mtsb.ManifestSampleType.Name)
                            .ToList(),
                        AssayNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                            .Select(mtsb => mtsb.Assay.Name)
                            .Distinct()
                            .ToList(),
                        EffectiveOn = pbSopAnSop.EffectiveOn,
                        InstrumentTypeName = pbSopAnSop.AnalyticalBatchSop.InstrumentType.Name
                    }
                    into s
                    group s by new { s.PrepBatchSopId, s.AnalyticalBatchSopId }
                    into g
                    select g
                        .OrderBy(p => p.EffectiveOn)
                        .Last()
                ).ToQueryString();

            var activeAnSopQuery =
                (from pbSopAnSop in ctx.PrepBatchSopAnalyticalBatchSops
                 let anBatches = pbSopAnSop.AnalyticalBatchSop.AnalyticalBatches
                 where (anBatches.Any(ab => ab.AnalyticalBatchState == AnalyticalBatchState.Ready
                                        || anBatches.Any(ab =>
                                            ab.AnalyticalBatchState == AnalyticalBatchState.Ready))
                 && anBatchSopId == null || pbSopAnSop.AnalyticalBatchSopId == anBatchSopId)
                 select new
                 {
                     AnalyticalBatchFullName = pbSopAnSop.AnalyticalBatchSop.FullName,
                     AnalyticalBatchSopId = pbSopAnSop.AnalyticalBatchSopId,
                     AnalyticalBatchSop = pbSopAnSop.AnalyticalBatchSop.Sop,
                     AnalyticalBatchSopVersion = pbSopAnSop.AnalyticalBatchSop.Version,
                     PrepBatchSopId = pbSopAnSop.PrepBatchSopId,
                     SampleTypeNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                     .Select(mtsb => mtsb.ManifestSampleType.Name)
                     .ToList(),
                     AssayNames = pbSopAnSop.PrepBatchSop.ManifestSampleTypePrepBatchSop
                     .Select(mtsb => mtsb.Assay.Name)
                     .Distinct()
                     .ToList(),
                     EffectiveOn = pbSopAnSop.EffectiveOn,
                     InstrumentTypeName = (pbSopAnSop.AnalyticalBatchSop.InstrumentType == null)
                         ? null
                         : pbSopAnSop.AnalyticalBatchSop.InstrumentType.Name
                 }).Future();

            var prepBatchQuery =
                (from pb in ctx.PrepBatches
                 where pb.Active
                   && (pb.PrepBatchState == PrepBatchState.ReadyForAnalysis
                     || pb.PrepBatchState == PrepBatchState.SentToAnalysis)
                 select new AnalyticalBatchPrepBatchVm
                 {
                     AnalyticalBatchId = pb.AnalyticalBatchId,
                     AnalyticalBatchSopId = pb.AnalyticalBatch.AnalyticalBatchSopId,
                     PrepBatchId = pb.Id,
                     ContainsRush = pb.AssayRequests.Any(ar => ar.Rush),
                     ControlSampleCount = pb.PrepBatchSamples.OfType<PrepBatchControlSample>().Count(),
                     LabBatchNr = pb.LabBatchId,
                     MinimumNeededBy = pb.AssayRequests.Min(ar => ar.NeededBy),
                     PrepBatchSopId = pb.PrepBatchSopId,
                     PrepBatchState = pb.PrepBatchState.Value,
                     SampleTypes = pb.PrepBatchSamples.Any()
                         ? pb.PrepBatchManifestSamples.Select(ps => ps.AssayRequest.SampleAssay.Sample.ManifestSampleType.Name)
                         .Distinct()
                         .OrderBy(n => n)
                         .ToList() : new List<string>(),

                     ManifestSampleCount = pb.PrepBatchSamples.OfType<PrepBatchManifestSample>().Count(),
                     PreparedBy = pb.StartedBy.FirstName + " " + pb.StartedBy.LastName,
                     PreparedOn = pb.StartedOn,
                     PrepBatchComments = pb.AnalystNotes 
                 }).Future();

            // Unfuture all futured Queries
            var effectiveAnSops = effectiveAnSopQuery.ToList();
            var activeAnSops = activeAnSopQuery.ToList();
            activeAnSops = activeAnSops.Except(effectiveAnSops).ToList();
            var prepBatches = prepBatchQuery.ToList();

            var allAnBatchSops = effectiveAnSops.Concat(activeAnSops).ToList();

            var groupedAnBatchSopsBySopId =
                (from anSop in allAnBatchSops
                 group anSop by anSop.AnalyticalBatchSopId
                    into anSopsBySopId
                 select anSopsBySopId).ToList();


            var anBatchDashboardVms =
                    (from anSop in groupedAnBatchSopsBySopId
                     let firstAnSop = anSop.First()
                     let allPanelGroupNames = anSop
                         .SelectMany(ansop => ansop.AssayNames).Distinct()
                         .OrderBy(n => n)
                         .ToList()
                     let allSampleTypeNames = anSop
                         .SelectMany(ansop => ansop.SampleTypeNames).Distinct()
                         .OrderBy(n => n)
                         .ToList()
                     let batchedPrepBatchSopIdsForThisAnSop = anSop
                         .Select(ansop => ansop.PrepBatchSopId)
                         .ToList()
                     let batchedPrepBatchesForThisAnSop = prepBatches
                         .Where(pb =>
                             batchedPrepBatchSopIdsForThisAnSop.Contains(pb.PrepBatchSopId)
                             && pb.PrepBatchState == PrepBatchState.SentToAnalysis)
                         .ToList()
                     let containsBatchedRushSamples = batchedPrepBatchesForThisAnSop.Any(b => b.ContainsRush)
                     let earliestBatchedPrepBatchNeededBy = batchedPrepBatchesForThisAnSop.Any() 
                         ? batchedPrepBatchesForThisAnSop?.Min(b => b.MinimumNeededBy) 
                         : null
                     let batchedSampleCount = batchedPrepBatchesForThisAnSop?.Sum(b => b.ManifestSampleCount) ?? 0

                     let potentialBatchedPrepBatchesForThisAnSop = prepBatches
                         .Where(pb =>
                             batchedPrepBatchSopIdsForThisAnSop.Contains(pb.PrepBatchSopId)
                             && pb.PrepBatchState == PrepBatchState.ReadyForAnalysis)
                         .ToList()
                     let potentialSampleCount = potentialBatchedPrepBatchesForThisAnSop.Any()
                         ? potentialBatchedPrepBatchesForThisAnSop.Sum(p => p.ManifestSampleCount)
                         : 0
                     let potentialRushSamples = potentialBatchedPrepBatchesForThisAnSop.Any(p => p.ContainsRush)
                     let potentialEarliestNeededBy = potentialBatchedPrepBatchesForThisAnSop.Any()
                         ? potentialBatchedPrepBatchesForThisAnSop?.Min(p => p.MinimumNeededBy)
                         : null

                     let deprecated = activeAnSops
                        .Select(asop => asop.AnalyticalBatchSopId)
                        .Contains(anSop.Key)


                     select new AnalyticalBatchDashboardVm
                     {
                         BatchSopId = anSop.Key,
                         BatchSopName = firstAnSop.AnalyticalBatchSop,
                         BatchSopFullName = firstAnSop.AnalyticalBatchFullName,
                         BatchSopVersion = firstAnSop.AnalyticalBatchSopVersion,
                         InstrumentTypeName = firstAnSop.InstrumentTypeName,
                         ContainsBatchedRushSamples = containsBatchedRushSamples,
                         EarliestBatchedNeededBy = earliestBatchedPrepBatchNeededBy,
                         NumberOfBatchesInProcess = batchedPrepBatchesForThisAnSop.Count,
                         BatchedSampleCount = batchedSampleCount,

                         PotentialPrepBatchCount = potentialBatchedPrepBatchesForThisAnSop.Count,
                         PotentialSampleCount = potentialSampleCount,
                         PotentialRushSamples = potentialRushSamples,
                         PotentialEarliestNeededBy = potentialEarliestNeededBy,

                         AssayNames = allPanelGroupNames,
                         SampleTypeNames = string.Join(", ", allSampleTypeNames),
                         Deprecated = deprecated,

                         PotentialPrepBatches = potentialBatchedPrepBatchesForThisAnSop,
                         BatchedPrepBatches = batchedPrepBatchesForThisAnSop,
                     }

                ).ToList();
            return anBatchDashboardVms;

        }
        catch (Exception ex)
        {

            throw;
        }
    }
}