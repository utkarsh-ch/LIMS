//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Threading.Tasks;
//using FluentDateTime;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Lims6000;
//using NCLims.Models.Lims6000.Analytical;
//using static NCLims.Models.Panel;

//namespace NCLims.Business.Lims6000.Analysis;

//public class AnalysisTestService(IUserDetailService userService,
//    IPrepBatchService prepBatchService,
//    IAnalyticalBatchService analyticalBatchService,
//    INBAnalysisService analysisService,
//    IMoistureContentService moistureContentService,
//    NCLimsContextFactory contextFactory,
//    LightweightReportingService lightweightReportingService)
//{
//    private readonly string _baseFilePath = @"C:\NewBatchReports\";
 
//    public async Task GenerateNewBatchGraphs(int legacyLabSampleNr)
//    {
//        var assayRequests = new List<AssayRequest>();

//        using (var ctx = contextFactory.Create)
//        {
//            var sample = await ctx.Samples.SingleOrDefaultAsync(s => s.LabSampleNr == legacyLabSampleNr)
//                         ?? throw new InvalidOperationException($"Manifest Sample {legacyLabSampleNr} not found.");

//            var legacySampleGraph = await FetchLegacySampleGraph(ctx, sample.Id);
//            var manifestSampleType = await AssignManifestSampleType(legacySampleGraph.Sample, ctx);

//            var nonSubordinateSamplePanels = legacySampleGraph.Sample.SamplePanels
//                .Where(sp => !sp.Panel.SubordinateToPanelGroup)
//                .ToList();

//            foreach (var sp in legacySampleGraph.Sample.SamplePanels)
//            {
//                var panelType = sp.Panel.PanelType;
//                if (!DoThisPanelType(sp.Panel.PanelType)) continue;
//                if (sp.Panel.SubordinateToPanelGroup) continue;

//                var assayRequest =
//                    await AssayRequests_GenerateForSamplePanel(sp, manifestSampleType.Id, ctx);
//                assayRequests.Add(assayRequest);
//            }

//            sample.ManifestSampleTypeId = manifestSampleType.Id;

//            foreach (var assayRequest in assayRequests)
//                ctx.AssayRequests.Add(assayRequest);
//            await ctx.SaveChangesAsync();
//        }

//        using (var ctx1 = contextFactory.Create)
//        {
//            foreach (var assayRequest in assayRequests)
//            {
//                var prepBatch = await PrepBatch_GeneratePrepBatchForAssayRequest(assayRequest);

//                var assayReq = await ctx1.AssayRequests
//                    .Include(ar => ar.SamplePanel)
//                    .SingleAsync(ar => ar.Id == assayRequest.Id);

//                var anbatch = await AnalysisBatch_GenerateAnalyticalBatchForPrepBatches(prepBatch, ctx1);
//                await TransferLegacyMeasuredResultsToNewBatch(assayReq.Id);
//                await ctx1.SaveChangesAsync();
//            }
//        }
//    }

//    public async Task AnalyzeManifestSample(int legacyLabSampleNr)
//    {
//        await using var ctx = contextFactory.Create;

//        var analyticalBatchIds = await ctx.AssayRequests
//            .Where(ar =>
//                ar.PrepBatchId != null
//                && ar.SamplePanel.Sample.LabSampleNr == legacyLabSampleNr)
//            .SelectMany(ar => ar.PrepBatch.AnalyticalBatch.AnalyticalBatchSamples)
//            .Select(abs => abs.AnalyticalBatchId)
//            .Distinct()
//            .ToListAsync();

//        var analyticalBatchSampleIds = await ctx.AnalyticalBatchSamples
//            .Where(abs => analyticalBatchIds.Contains(abs.AnalyticalBatchId))
//            .Select(abs => abs.Id)
//            .ToListAsync();

//        foreach (var id in analyticalBatchSampleIds)
//            await analysisService.Analyze(id, DateTime.Today, true);
//    }

//    public async Task DeleteAllNewBatchStuff(int legacyLabBatchSampleNr)
//    {
//        await using var ctx = contextFactory.Create;
//        await using var transaction = await ctx.Database.BeginTransactionAsync();

//        await ctx.Database.ExecuteSqlRawAsync(@$"
//                declare @legacyLabSampleNr int = {legacyLabBatchSampleNr}

//                declare @analyticalBatchIds table (abId int)
//                declare @prepBatchIds table (pbId int)

//                insert into @prepBatchIds
//                select pb.Id 
//                from Batch pb 
//                join AssayRequest ar on ar.PrepBatchId = pb.Id
//                join SamplePanel sp on ar.SamplePanelId = sp.Id
//                join Sample s on sp.SampleId = s.Id
//                where s.LabSampleNr = @legacyLabSampleNr

//                --select * from @prepBatchIds

//                insert into @analyticalBatchIds
//                select pb.AnalyticalBatchId
//                from Batch pb
//                join @prepBatchIds pbid on pbid = pb.Id

//                --select * from @analyticalBatchIds

//                delete from absa
//                --select absa.*
//                from AnalyticalBatchSampleAnalyteResult absa
//                join AnalyticalBatchSample abss on absa.AnalyticalBatchSampleId = abss.id
//                join @analyticalBatchIds abid on abss.AnalyticalBatchId = abid

//                delete from abss
//                --select abss.*
//                from AnalyticalBatchSample abss
//                join @analyticalBatchIds abids on abss.AnalyticalBatchId = abids.abId

//                delete from pbs
//                from PrepBatchSample pbs 
//                join @prepBatchIds pbids on pbs.PrepBatchId = pbids.pbId

//                delete from bo
//                from BatchObject bo
//                join @prepBatchIds pbids on bo.BatchId = pbids.pbId

//                delete ar
//                from AssayRequest ar
//                join @prepBatchIds pbids on ar.PrepBatchId = pbids.pbId

//                delete ar
//                from AssayRequest ar
//                join SamplePanel sp on ar.SamplePanelId = sp.Id
//                join Sample s on sp.SampleId = s.Id
//                where s.LabSampleNr = {legacyLabBatchSampleNr}

//                delete from pb
//                from Batch pb 
//                join @prepBatchIds pbids on pb.Id = pbids.PbId

//                delete from bo
//                from BatchObject bo 
//                join @analyticalBatchIds abids on bo.BatchId = abids.AbId

//                delete from ab
//                from Batch ab 
//                join @analyticalBatchIds abids on ab.Id = abids.abId

//                delete from sagr
//                from SampleAnalyteAggregateResult sagr
//                join SamplePanel sp on sagr.SamplePanelId = sp.Id
//                join Sample s on sp.SampleId = s.Id
//                where s.LabSampleNr = @legacyLabSampleNr

//                ");

//        await transaction.CommitAsync();
//    }

//    public async Task<List<(string FileName, string FileText)>> GenerateLightweightReportFiles(int legacyLabSampleNr)
//    {
//        var fileSpecs = await lightweightReportingService.GenerateReportFiles(legacyLabSampleNr);
//        return fileSpecs;

//    }

//    public async Task WriteReportFilesToFileSystem(List<(string FileName, string FileText)> files)
//    {
//        await lightweightReportingService.WriteReportFilesToFileSystem(_baseFilePath, files);
//    }

//    private async Task TransferLegacyMeasuredResultsToNewBatch(int assayRequestId)
//    {
//        await using var ctx = contextFactory.Create;
//        var assayRequest = await ctx.AssayRequests.AsNoTracking()
//            .Include(ar => ar.SamplePanel.Panel)
//            .Include(ar => ar.SamplePanel)
//            .SingleAsync(ar => ar.Id == assayRequestId);

//        var sampleId = assayRequest.SamplePanel.SampleId;

//        var legacySampleGraph = new SampleGraph(userService);
//        await legacySampleGraph.GetSample(sampleId, ctx);
//        await legacySampleGraph.GetAnalysisBranch(ctx);

//        var prepBatch = await prepBatchService.FetchPrepBatchGraph(assayRequest.PrepBatchId.Value, ctx);
//        var analyticalBatch =
//            await analyticalBatchService.FetchAnalyticalBatchGraph(prepBatch.AnalyticalBatchId, null, ctx);

//        var allManifestSamples = analyticalBatch.AnalyticalBatchSamples.OfType<AnalyticalBatchPrepSample>()
//            .ToList();

//        var dupManifestSamples = allManifestSamples
//            .OfType<AnalyticalBatchPrepDupControlSample>()
//            .ToList();

//        var anBatchSamplesForPrepBatchManifestSamplesNoDupes = allManifestSamples
//            .OfType<AnalyticalBatchPrepManifestSample>()
//            .ToList();


//        var panelType = assayRequest.SamplePanel.Panel.PanelType;

//        switch (panelType)
//        {
//            case PanelTypes.Cannabinoid:
//            case PanelTypes.Terpenes:
//            case PanelTypes.MoistureContent:
//            case PanelTypes.Mycotoxins:
//            case PanelTypes.Pesticides:
//            case PanelTypes.HeavyMetals:
//            case PanelTypes.ResidualSolvents:
//                StandardMeasuredReplicateResultsTransfer(legacySampleGraph, anBatchSamplesForPrepBatchManifestSamplesNoDupes);
//                StandardDuplicateResultsTransfer(dupManifestSamples);
//                break;
//            case PanelTypes.Microbial:
//            case PanelTypes.ForeignMatter:
//            case PanelTypes.WaterActivity:
//                NonReplicateResultTransfer(legacySampleGraph, anBatchSamplesForPrepBatchManifestSamplesNoDupes);
//                break;
//            case PanelTypes.ChemicalResidueLC:
//                break;
//            case PanelTypes.ChemicalResidueGC:
//                break;
//            case PanelTypes.VitaminEAcetate:
//                break;
//            case PanelTypes.Homogeneity:
//                break;
//            case PanelTypes.ChemicalResidueLC1:
//                break;
//            case PanelTypes.ChemicalResidueLC2:
//                break;
//            default:
//                throw new ArgumentOutOfRangeException();
//        }
//        await ctx.SaveChangesAsync();
//    }

//    private void StandardDuplicateResultsTransfer(List<AnalyticalBatchPrepDupControlSample> dupSamples)
//    {

//        if (!dupSamples.Any()) return;

//        foreach (var dupe in dupSamples)
//        {
//            if (dupe.HasManifest)
//            {
//                // The PrepBatchSample associated with this analyticalDupSample.
//                var prepBatchDupSample = dupe.PrepBatchSample as PrepBatchDupControlSample;
//                // The prepbatchsample partner of the prepBatchDupSample.
//                var dupePartner = dupe.PrepBatchDupControlSample.PartnerSample as PrepBatchManifestSample;

//                prepBatchDupSample.Dilution = dupePartner.Dilution;
//                prepBatchDupSample.ExtractionVolumeMl = dupePartner.ExtractionVolumeMl;
//                prepBatchDupSample.SampleWeightG = dupePartner.SampleWeightG;
//                prepBatchDupSample.InjectionVolumeUl = dupePartner.InjectionVolumeUl;
//                prepBatchDupSample.ProductVolumeUl = dupePartner.ProductVolumeUl;

//                // The analytical sample associated with the prepBatchSample dupe partner.
//                var analyticalSampleDupPartner = dupSamples.First().AnalyticalBatch.AnalyticalBatchSamples
//                    .OfType<AnalyticalBatchPrepManifestSample>()
//                    .Single(abSample => abSample.PrepBatchManifestSample.Id == dupePartner.Id);

//                dupe.PercentLossOnDrying = analyticalSampleDupPartner.PercentLossOnDrying;
//                dupe.DryWeightG = analyticalSampleDupPartner.DryWeightG;

//                 foreach (var dupeSampleAnalyteResult in dupe.SampleAnalyteResults)
//                {
//                    var partnerSampleAnalyteResult = analyticalSampleDupPartner.SampleAnalyteResults
//                        .Single(sar =>
//                            sar.AnalyticalBatchSopAnalyte.AnalyteId ==
//                            dupeSampleAnalyteResult.AnalyticalBatchSopAnalyte.AnalyteId);

//                    dupeSampleAnalyteResult.MeasuredResult = partnerSampleAnalyteResult.MeasuredResult;
//                }
//            }
//        }
//    }

//    private bool DoThisPanelType(PanelTypes panelType)
//    {
//        var doThese = new[]
//        {
////            PanelTypes.Cannabinoid,
//            PanelTypes.Terpenes,
//            //PanelTypes.ForeignMatter,
//            //PanelTypes.HeavyMetals,
//            //PanelTypes.Pesticides,
//            //PanelTypes.Mycotoxins,
//            //PanelTypes.WaterActivity,
//            //PanelTypes.Microbial,

//            //PanelTypes.ResidualSolvents,
//            //PanelTypes.ChemicalResidueLC,
//            //PanelTypes.ChemicalResidueGC,
//            //PanelTypes.ChemicalResidueLC1,
//            //PanelTypes.ChemicalResidueLC2,
//            //PanelTypes.Microbial,
//            //PanelTypes.MoistureContent,
//            //PanelTypes.VitaminEAcetate,
//            //PanelTypes.Homogeneity,
//            //PanelTypes.Composite,

//        };
//        var ret = doThese.Contains(panelType);
//        return ret;
//    }

//    private void StandardMeasuredReplicateResultsTransfer(
//        SampleGraph legacySampleGraph,
//        List<AnalyticalBatchPrepManifestSample> anBatchSamples)
//    {
//        foreach (var anBatchSample in anBatchSamples)
//        {
//            var legacyReplicateResults = FindLegacyReplicateResults(anBatchSample, legacySampleGraph);
//            Transfer_AliquotReplicateInformation(anBatchSample, legacyReplicateResults.First());
//            Transfer_StandardMeasuredReplicateResults(anBatchSample, legacyReplicateResults);
//        }
//    }

//    private void NonReplicateResultTransfer(
//        SampleGraph legacySampleGraph,
//        List<AnalyticalBatchPrepManifestSample> anBatchSamples)
//    {
//        foreach (var anBatchSample in anBatchSamples)
//        {
//            var legacySamplePanelAnalytes = FindLegacySamplePanelAnalyteResults(anBatchSample, legacySampleGraph);
//            Debug.WriteLine($"{legacySamplePanelAnalytes.First().SamplePanel.Panel.Name}");
//            Transfer_AliquotInformation(anBatchSample, legacySamplePanelAnalytes.First());
//            Transfer_StandardMeasuredSamplePanelAnalyteResults(anBatchSample, legacySamplePanelAnalytes);
//        }
//    }


//    private void Transfer_AliquotInformation(AnalyticalBatchPrepSample anBatchSample, SamplePanelAnalyte samplePanelAnalyte)
//    {
//        // No aliquot info for these assays.
//    }

//    private void Transfer_StandardMeasuredReplicateResults(AnalyticalBatchPrepManifestSample anBatchSample, List<ReplicateResult> legacyReplicateResults)
//    {
//        foreach (var sar in anBatchSample.SampleAnalyteResults)
//        {
//            var legacyReplicateResult = legacyReplicateResults
//                .SingleOrDefault(rr => rr.AnalyteId == sar.AnalyticalBatchSopAnalyte.AnalyteId);
//            sar.MeasuredResult = legacyReplicateResult?.MeasuredResult;
//        }
//    }

//    private static void Transfer_StandardMeasuredSamplePanelAnalyteResults(AnalyticalBatchPrepManifestSample anBatchSample, List<SamplePanelAnalyte> legacySamplePanelAnalytes)
//    {
//        foreach (var sar in anBatchSample.SampleAnalyteResults)
//        {
//            var samplePanelAnalyteResult = legacySamplePanelAnalytes
//                .SingleOrDefault(spa => spa.AnalyteId == sar.AnalyticalBatchSopAnalyte.AnalyteId);
//            sar.MeasuredResult = samplePanelAnalyteResult?.AverageResult;
//        }
//    }

//    private void Transfer_AliquotReplicateInformation(
//        AnalyticalBatchPrepManifestSample anBatchSample,
//        ReplicateResult replicateResult)
//    {
//        var prepBatchSample = anBatchSample.PrepBatchSample;
//        var manifestSample = replicateResult.SamplePanelAnalyte.SamplePanel.Sample;
//        var rawFile = replicateResult.RawResult.RawDataFile;
//        prepBatchSample.Dilution = rawFile.FinalDilutionFactor;
//        prepBatchSample.ExtractionVolumeMl = rawFile.ExtractionVolumeL * 1000D;  // 1000ml/Liter
//        prepBatchSample.SampleWeightG = rawFile.WetWeightG;
//        prepBatchSample.InjectionVolumeUl = rawFile.InjectionVolumeUl;
//        prepBatchSample.ProductVolumeUl = rawFile.ProductVolumeUl;
//        anBatchSample.PercentLossOnDrying = manifestSample.PercentMoisture;
//        anBatchSample.DryWeightG =
//            moistureContentService.DryWeightFromPcAndWetWeight(anBatchSample.PercentLossOnDrying,
//                prepBatchSample.SampleWeightG);
//    }

//    private List<ReplicateResult> FindLegacyReplicateResults(AnalyticalBatchPrepManifestSample anBatchSample, SampleGraph legacySampleGraph)
//    {
//        var prepBatchSample = anBatchSample.PrepBatchManifestSample;

//        var panelGroupId = prepBatchSample.AssayRequest.SamplePanel.Panel.PanelGroupId;
//        var samplePanelsInPanelGroup = legacySampleGraph.Sample.SamplePanels
//            .Where(sp => sp.Panel.PanelGroupId == panelGroupId)
//            .ToList();

//        var replicateResults = samplePanelsInPanelGroup
//            .SelectMany(sp => sp.SamplePanelAnalytes)
//            .SelectMany(spa => spa.ReplicateResults)
//            .ToList();

//        var replicateResultsGroupedByReplicateNumber = (
//            from repResults in replicateResults
//            group repResults by new { repResults.RawResult.RawDataFile.ReplicateNumber, repResults.RawResult.RawDataFile.FileCreatedOn }
//            into g
//            orderby g.Key
//            select g).ToArray();

//        var legacyReplicateResults = replicateResultsGroupedByReplicateNumber[anBatchSample.RepNumber - 1]
//            .Select(g => g)
//            .ToList();

//        if (!legacyReplicateResults.Any())
//        {
//            var x = 5;
//        }
//        return legacyReplicateResults;
//    }

//    private List<SamplePanelAnalyte> FindLegacySamplePanelAnalyteResults(
//        AnalyticalBatchPrepManifestSample anBatchSample,
//        SampleGraph legacySampleGraph)
//    {
//        var prepBatchSample = anBatchSample.PrepBatchManifestSample;
//        var panelGroupId = prepBatchSample.AssayRequest.SamplePanel.Panel.PanelGroupId;
//        var samplePanelsInPanelGroup = legacySampleGraph.Sample.SamplePanels
//            .Where(sp => sp.Panel.PanelGroupId == panelGroupId)
//            .ToList();

//        var samplePanelAnalytes = samplePanelsInPanelGroup
//            .SelectMany(sp => sp.SamplePanelAnalytes)
//            .ToList();

//        return samplePanelAnalytes;
//    }



//    private async Task<AnalyticalBatch> AnalysisBatch_GenerateAnalyticalBatchForPrepBatches(PrepBatch prepBatch, NCLimsContext ctx)
//    {
//        ArgumentNullException.ThrowIfNull(prepBatch);
//        ArgumentNullException.ThrowIfNull(ctx);

//        var analyticalBatchSopId = await analyticalBatchService.EffectiveAnalyticalBatchSopId(prepBatch.PrepBatchSopId, DateTime.Today);
//        var analyticalBatch =
//            await analyticalBatchService.UpsertAnalyticalBatch(analyticalBatchSopId, null,
//                new List<int> { prepBatch.Id });
//        return analyticalBatch;
//    }

//    private async Task<PrepBatch> PrepBatch_GeneratePrepBatchForAssayRequest(AssayRequest assayRequest)
//    {
//        var prepBatchSopId = await prepBatchService.FindEffectivePrepBatchSopId(assayRequest);

//        var prepBatchSampleVm = new PrepBatchSampleVm
//        {
//            AssayRequestId = assayRequest.Id,
//            SampleId = assayRequest.SamplePanel.SampleId,
//            NumberOfReplicates = assayRequest.NumberOfReplicates,
//            LabSampleNr = assayRequest.SamplePanel.Sample.LabSampleNr.ToString(),
//        };

//        var prepBatchVm = new PrepBatchVm
//        {
//            PrepBatchSopId = prepBatchSopId,
//            Samples = new List<PrepBatchSampleVm>
//                {
//                    prepBatchSampleVm
//                }
//        };

//        var replicates = await prepBatchService.GenerateManifestSampleNames(prepBatchVm);

//        var unrolledReplicates = replicates.Select(r => new PrepBatchSampleVm
//        {
//            AssayRequestId = prepBatchSampleVm.AssayRequestId,
//            SampleId = prepBatchSampleVm.SampleId,
//            NumberOfReplicates = prepBatchSampleVm.NumberOfReplicates,
//            BatchSampleNr = r.SampleReplicateName
//        }).ToList();

//        foreach (var unrolled in unrolledReplicates)
//        {
//            var sampleSpec = new SampleSpecification(unrolled.BatchSampleNr);
//            unrolled.RepNumber = sampleSpec.ReplicateIndex;
//        }

//        prepBatchVm.Samples = unrolledReplicates;

//        var prepBatch = await prepBatchService.UpsertPrepBatch(prepBatchVm);
//        return prepBatch;
//    }

//    private async Task<AssayRequest> AssayRequests_GenerateForSamplePanel(SamplePanel samplePanel, int manifestSampleTypeId, NCLimsContext ctx)
//    {
//        var x = samplePanel.Panel.Name;
//        // Reorder Legacy Replicates
//        var orderedRawDataFiles = samplePanel.SamplePanelAnalytes.First().ReplicateResults
//            .Select(rr => rr.RawResult.RawDataFile)
//            .OrderBy(rdf => rdf.ReplicateNumber)
//            .ToList();

//        var repNumber = 1;
//        foreach (var orderedRawDataFile in orderedRawDataFiles)
//            orderedRawDataFile.ReplicateNumber = repNumber++;

//        switch (samplePanel.Panel.PanelType)
//        {
//            case PanelTypes.Cannabinoid:
//            case PanelTypes.HeavyMetals:
//            case PanelTypes.Mycotoxins:
//            case PanelTypes.Pesticides:
//            case PanelTypes.ResidualSolvents:
//            case PanelTypes.Terpenes:
//            case PanelTypes.ChemicalResidueLC:
//            case PanelTypes.ChemicalResidueGC:
//            case PanelTypes.VitaminEAcetate:
//            case PanelTypes.Homogeneity:
//            case PanelTypes.ChemicalResidueLC1:
//            case PanelTypes.ChemicalResidueLC2:
//                return await AssayRequests_GenerateReplicateRequest(samplePanel, manifestSampleTypeId);
//            case PanelTypes.Microbial:
//            case PanelTypes.MoistureContent:
//            case PanelTypes.ForeignMatter:
//            case PanelTypes.WaterActivity:
//                return await AssayRequests_GenerateReplicateRequest(samplePanel, manifestSampleTypeId, true);

//            default:
//                throw new ArgumentOutOfRangeException();
//        }
//    }

//    private async Task<ManifestSampleType> AssignManifestSampleType(Sample sample, NCLimsContext ctx)
//    {
//        var manifestSampleTypes = await ctx.ManifestSampleTypes.AsNoTracking()
//            .Where(mst => mst.LabId == userService.Lab.Id)
//            .ToListAsync();
//        var itemCategory = sample.ItemCategory;

//        var flowerOrConcentrateManifestSampleTypeSlugs = new[] { "FLOWER", "CONC" };

//        var infusedProductSampleTypeSlugs = manifestSampleTypes.Select(mst => mst.Slug)
//            .Except(flowerOrConcentrateManifestSampleTypeSlugs)
//            .ToList();

//        ManifestSampleType manifestSampleType;
//        if (sample.ItemCategory.ItemType.Name.Equals("Plant"))
//            manifestSampleType = manifestSampleTypes.Single(mst => mst.Slug == "FLOWER");
//        else if (itemCategory.Name.Contains("Concentrate"))
//            manifestSampleType = manifestSampleTypes.Single(mst => mst.Slug == "CONC");
//        else
//        {
//            var random = new Random(sample.Id);
//            var randomIndex = random.Next(0, infusedProductSampleTypeSlugs.Count);
//            var randomInfusedProductSampleTypeSlug = infusedProductSampleTypeSlugs[randomIndex];
//            manifestSampleType =
//                manifestSampleTypes.Single(mst => mst.Slug.Equals(randomInfusedProductSampleTypeSlug));
//        }

//        return manifestSampleType;
//    }

//    private async Task<AssayRequest> AssayRequests_GenerateReplicateRequest(SamplePanel samplePanel, int manifestSampleTypeId, bool forceReplicateCountToOne = false)
//    {
//        await using var ctx = contextFactory.Create;

//        //var reason = await ctx.Reasons.SingleAsync(r =>
//        //    r.Name.Contains("Analyst")
//        //    && r.LabId == userService.Lab.Id);

//        var numberReplicates = forceReplicateCountToOne ? 1 : samplePanel.SamplePanelAnalytes.First().ReplicateResults.Count;
//        var labId = userService.Lab.Id;
//        var assayRequest = new AssayRequest
//        {
//            AnalystId = userService.User.Id,
//            //ReasonId = reason.Id,
//            NumberOfReplicates = numberReplicates,
//            NeededBy = DateTime.Today.AddBusinessDays(3),
//            SamplePanelId = samplePanel.Id,
//            RequestedOn = DateTime.Today,
//            ManifestSampleTypeId = manifestSampleTypeId
//        };
//        return assayRequest;
//    }

//    //public async Task<List<AnalyticalBatchPrepSample>> FetchAnalyticalBatchPrepSampleGraphs(
//    //    string LabBatchId,
//    //    NCLimsContext ctx)
//    //{
//    //    var anSamples = await ctx.AnalyticalBatchPrepManifestSamples
//    //        .Include(abs => abs.PrepBatchSample)
//    //        .ThenInclude(pbs => pbs.AssayRequest.SamplePanel.Sample)
//    //        .Include(ab => ab.SampleAnalyteResults)
//    //        .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte.Analyte)
//    //        .Include(ab => ab.SampleAnalyteResults)
//    //        .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte)
//    //        .ThenInclude(saraop => saraop.ComputedAnalyteConstituents)
//    //        .Include(ab => ab.SampleAnalyteResults)
//    //        .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte.AnalyticalBatchSop)
//    //        .Where(abs => abs.AnalyticalBatch.LabBatchId == LabBatchId)
//    //        .ToListAsync();

//    //    return anSamples;
//    //}

//    public async Task<SampleGraph> FetchLegacySampleGraph(NCLimsContext ctx, int sampleId)
//    {
//        var sampleGraph = new SampleGraph(userService);

//        await sampleGraph.GetSample(sampleId, ctx, null);
//        await sampleGraph.GetAnalysisBranch(ctx);

//        return sampleGraph;
//    }


//    //    public async Task<SampleGraph> FetchRawFiles(SampleGraph sampleGraph, NCLimsContext ctx)
//    //    {
//    //        // These will be married to the sample graph.
//    //        var rawFiles = await ctx.RawDataFiles
//    //            .Where(rf => rf.SampleId == sampleGraph.Sample.Id)
//    //            .ToListAsync();
//    //        return sampleGraph;
//    //    }
//}