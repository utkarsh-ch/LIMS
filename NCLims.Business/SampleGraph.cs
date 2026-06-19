//using System;
//using System.Collections.Generic;
//using System.Diagnostics.CodeAnalysis;
//using System.Linq;
//using System.Threading.Tasks;
//using JetBrains.Annotations;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using NCLims.Models;

//namespace NCLims.Business;

//[Obsolete("This is Lims5000 Schema", true)]
//public interface ISampleGraph
//{
//    ItemCategory ItemCategory { get; }
//    ItemType ItemType { get; }
//    ClientLicenseType ClientLicenseType { get; }
//    PotencyCategory PotencyCategory { get; }
//    Client Client { get; }
//    State State { get; }
//    Sample Sample { get; set; }
//    Lab Lab { get; }
//    List<SampleGraph.AliquotInfo> AliquotInfos { get; set; }
//    List<SampleGraph.BatchInfo> AnalysisBatchInfos { get; set; }
//    List<Panel> AllPossiblePanels { get; set; }
//    bool IsMedicalSample { get; }
//    SamplePanel CannabinoidSamplePanel { get; }
//    List<SamplePanel> HasResults { get; }
//    Task GetSample(int? sampleId, NCLimsContext ctx, int? samplePanelId = null);
//    SampleGraph.AliquotInfo[] GetAliquotInfo(int samplePanelAnalyteId);
//    Task GetAnalysisBranch(NCLimsContext ctx);
//    Task GetReportingBranch(NCLimsContext ctx);
//    SampleGraph.BatchInfo GetAnalysisBatchInfo(int samplePanelId);
//    string GetAnalystFullName(int samplePanelId);
//    double? MoistureContent { get; }

//    ICollection<ReplicateResult> ReplicateResultsForAnalyte(Panel.PanelTypes panelType,
//        [NotNull] string cas);
//}

//[Obsolete("This is Lims5000 Schema", true)]
//public class SampleGraph : ISampleGraph
//{
//    private readonly IUserDetailService _userService;

//    public ItemCategory ItemCategory => Sample?.ItemCategory;
//    public ItemType ItemType => Sample?.ItemCategory.ItemType;
//    public ClientLicenseType ClientLicenseType => Sample?.Manifest.ClientStateLicense.ClientLicenseType;
//    public PotencyCategory PotencyCategory => Sample?.PotencyCategory;
//    public Client Client => Sample?.Manifest.ClientStateLicense.Client;
//    public State State => Client?.Lab?.State;
//    public Sample Sample { get; set; }
//    public Lab Lab => Sample?.Manifest.ClientStateLicense.Client.Lab;
//    public List<AliquotInfo> AliquotInfos { get; set; }
//    public List<BatchInfo> AnalysisBatchInfos { get; set; }
//    public List<Panel> AllPossiblePanels { get; set; }
//    public double? MoistureContent => Sample.FindSamplePanelAnalyte(Panel.PanelTypes.MoistureContent, "MOICON")?.AverageResult;

//    public bool IsMedicalSample =>
//        Sample.Manifest.ClientStateLicense.ClientLicenseType.ClientLicenseCategory.Name == "Medical";

//    public SamplePanel CannabinoidSamplePanel
//    {
//        get
//        {
//            var ret = HasResults.FirstOrDefault(op => op.Panel.PanelType == Panel.PanelTypes.Cannabinoid);
//            return ret;
//        }
//    }

//    public List<SamplePanel> HasResults =>
//        Sample.SamplePanels.Where(sp =>
//                !sp.Exclude
//                && sp.SamplePanelAnalytes.Any(spa => spa.AverageResult != null))
//            .ToList();

//    public SampleGraph(IUserDetailService userDetailService)
//    {
//        _userService = userDetailService;
//    }

//    public async Task GetSample(int? sampleId, NCLimsContext ctx, int? samplePanelId = null)
//    {
//        //if (sampleId is null && samplePanelId is null)
//        //    throw new ArgumentException("Both sampleId and samplePanelId are null");

//        //var sample = await ctx.Samples
//        //    .Include(s => s.ItemCategory.ItemType)
//        //    .Include(s => s.ItemCategory.PotencyTargetGroup)
//        //    .Include(s => s.Manifest.ClientStateLicense.ClientLicenseType.State)
//        //    .Include(s => s.Manifest.ClientStateLicense.ClientLicenseType.ClientLicenseCategory)
//        //    .Include(s => s.Manifest.ClientStateLicense.Client.Lab)
//        //    .Include(s => s.FileStorage)
//        //    .Include(s => s.Manifest.ClientStateLicense.Client.FileStorage)
//        //    .Include(s => s.FileStorage)

//        //    .Include(s => s.PotencyCategory)
//        //    .Where(s =>
//        //        (sampleId == null || s.Id == sampleId)
//        //        && (samplePanelId == null || s.SamplePanels.Any(sp => sp.Id == samplePanelId)))
//        //    .SingleOrDefaultAsync();

//        //var samplePanels = await ctx.SamplePanels
//        //    .Include(op => op.SamplePanelAnalytes)
//        //    .ThenInclude(spa => spa.Analyte)
//        //    .Include(op => op.Panel.InstrumentType)
//        //    .Include(tc => tc.TestCategory)
//        //    .Where(sp =>
//        //        !sp.Deleted
//        //        && !sp.Exclude
//        //        && (sampleId == null || sp.SampleId == sampleId)
//        //        && (samplePanelId == null || sp.Id == samplePanelId))
//        //    .ToListAsync();

//        //if (sample == null)
//        //{
//        //    Sample = null;
//        //    return;
//        //}

//        //Sample = sample;

//        //var dynamicRows = DynamicRows.DynamicRows.Create(ctx, State.Abbreviation);

//        //// To allow for unregulated state tests, therefore no limits
//        //var supressItemCategoryIds = ctx.ItemCategories.Where(ic => ic.Name == "Environmental" || ic.Name == "Other").Select(x => x.Id).ToArray();
            
//        //var limitQuery = ctx.AnalyteLimits.AsNoTracking()
//        //    .Where(al => al.StateId == State.Id);
//        //await dynamicRows.FetchAndAttachDynamicRows(limitQuery, sampleId, samplePanelId, supressItemCategoryIds.Contains(sample.ItemCategoryId));

//        //var loqs = ctx.InstrumentTypeAnalyteLoqs.AsNoTracking()
//        //    .Where(loq => loq.InstrumentType.LabId == Lab.Id);
//        //await dynamicRows.FetchAndAttachDynamicRows(loqs, sampleId, samplePanelId);

//        //var labId = sample.Manifest.LabId;

//        //var allPossiblePanels = await ctx.Panels.AsNoTracking()
//        //    .Where(p => p.LabId == labId).ToListAsync();
//        //AllPossiblePanels = allPossiblePanels;
//    }

//    public AliquotInfo[] GetAliquotInfo(int samplePanelAnalyteId)
//    {
//        var ai = AliquotInfos
//            .Where(ai => ai.ReplicateResult.SamplePanelAnalyteId == samplePanelAnalyteId)
//            .ToArray();
//        return ai;
//    }

//    public async Task GetAnalysisBranch(NCLimsContext ctx)
//    {
//        var samplePanelAnalyteIds = Sample.SamplePanels
//            .SelectMany(sp => sp.SamplePanelAnalytes)
//            .Select(spa => spa.Id)
//            .ToList();

//        var replicateResults = await ctx.ReplicateResults
//            .Include(rr => rr.RawResult.RawDataFile)
//            .Where(rep => samplePanelAnalyteIds.Contains(rep.SamplePanelAnalyteId))
//            .ToListAsync();

//        var newReplicates = CreateMissingComputedReplicates();
//        if (newReplicates) await ctx.SaveChangesAsync();

//        replicateResults = await ctx.ReplicateResults
//            .Include(rr => rr.RawResult)
//            .Where(rep => samplePanelAnalyteIds.Contains(rep.SamplePanelAnalyteId))
//            .ToListAsync();

//        // This should stay here.  It marries these records in the context.
//        var samplePanelAnalyteConstituents = await ctx.SamplePanelAnalyteConstituents
//            .Where(spac => samplePanelAnalyteIds.Contains(spac.ComputedSamplePanelAnalyteId))
//            .ToListAsync();

//        var aliquotInfos = await ctx.ReplicateResults
//            .Where(rep => samplePanelAnalyteIds.Contains(rep.SamplePanelAnalyteId))
//            .Select(rep => new AliquotInfo
//            {
//                SamplePanelAnalyteId = rep.SamplePanelAnalyteId,
//                ReplicateResultId = rep.Id,
//                RawDataFileId = rep.RawResult.RawDataFileId,
//                InjectionVolumeUl = rep.RawResult.RawDataFile.InjectionVolumeUl,
//                ExtractionVolumeL = rep.RawResult.RawDataFile.ExtractionVolumeL,
//                ProductVolumeUL = rep.RawResult.RawDataFile.ProductVolumeUl,
//                FinalDilutionFactor = rep.RawResult.RawDataFile.FinalDilutionFactor,
//                WetWeightG = rep.RawResult.RawDataFile.WetWeightG,
//                InstrumentTypeId = rep.RawResult.InstrumentTypeId,
//                IsPlantMaterial = ItemType.Name == "Plant",
//                ScaleFactor = rep.SamplePanelAnalyte.SamplePanel.ScaleFactor,
//                Exclude = rep.RawResult.RawDataFile.Exclude,
//                SampleNameSuffix = rep.RawResult.RawDataFile.SampleNameSuffix,
//                IsComputedAnalyte = rep.SamplePanelAnalyte.Computed,
//                ManifestReceivedDate = rep.SamplePanelAnalyte.SamplePanel.Sample.Manifest.ReceivedOn
//            }).ToListAsync();

//        foreach (var aliquotInfo in aliquotInfos)
//        {
//            var replicateRess = replicateResults
//                .Where(rep =>
//                    rep.SamplePanelAnalyteId == aliquotInfo.SamplePanelAnalyteId
//                    && rep.RawResult.RawDataFileId == aliquotInfo.RawDataFileId)
//                .ToList();

//            if (replicateRess.Count() > 1)
//            {
//                throw new InvalidOperationException("More than one replicate result for samplepanelanalyte");
//            }

//            var replicateResult = replicateRess.SingleOrDefault();
//            if (replicateResult is null)
//            {
//                var x = 5;
//            }
//            aliquotInfo.ReplicateResult = replicateResult;
//        }

//        AliquotInfos = aliquotInfos;

//        //MoistureContent = await ctx.SamplePanelAnalytes.AsNoTracking()
//        //    .Where(spa =>
//        //        spa.SamplePanel.SampleId == Sample.Id
//        //        && spa.Analyte.Cas == "MOICON"
//        //        && !spa.Deleted)
//        //    .Select(spa => spa.AverageResult)
//        //    .SingleOrDefaultAsync();

//        //var moistureSamplePanelAnalyte = Sample.FindSamplePanelAnalyte(Panel.PanelTypes.MoistureContent, "MOICON");
//        //MoistureContent = moistureSamplePanelAnalyte.AverageResult;
//    }

//    public async Task GetReportingBranch(NCLimsContext ctx)
//    {
//        //var dynamicRows = DynamicRows.DynamicRows.Create(ctx, State.Abbreviation);

//        //var stateFileFormats = ctx.AnalyteStateFileFormats.AsNoTracking()
//        //    .Where(sff => sff.StateId == Lab.StateId);
//        //await dynamicRows.FetchAndAttachDynamicRows(stateFileFormats, Sample.Id, null, false, Sample.Retest);

//        //var coaFormats = ctx.AnalyteCoAFormats.AsNoTracking()
//        //    .Where(coaf => coaf.LabId == Lab.Id);
//        //await dynamicRows.FetchAndAttachDynamicRows(coaFormats, Sample.Id);

//        //// These will be married to the sample in the EF context.
//        //var image = await ctx.Images
//        //    .Where(i => i.SampleId == Sample.Id)
//        //    .ToListAsync();

//        //var samplePanelids = Sample.SamplePanels
//        //    .Select(sp => sp.Id)
//        //    .ToList();

//        //AnalysisBatchInfos = await ctx.LabBatchSamplePanels
//        //    .Where(lbsp =>
//        //        samplePanelids.Contains(lbsp.SamplePanelId)
//        //        && lbsp.BatchType == LabBatch.LabBatchType.Analysis
//        //        && !lbsp.Deleted)
//        //    .Select(lbsp => new BatchInfo
//        //    {
//        //        AnalysisBatchSampleaPanelId = lbsp.Id,
//        //        SamplePanelId = lbsp.SamplePanelId,
//        //        UserFirstName = lbsp.ModifiedByUser != null
//        //            ? lbsp.ModifiedByUser.FirstName
//        //            : null,

//        //        UserLastName = lbsp.ModifiedByUser != null
//        //            ? lbsp.ModifiedByUser.LastName
//        //            : null
//        //    }).ToListAsync();
//    }

//    public BatchInfo GetAnalysisBatchInfo(int samplePanelId)
//    {
//        var ret = AnalysisBatchInfos.SingleOrDefault(abi => abi.SamplePanelId == samplePanelId);
//        return ret;
//    }

//    public string GetAnalystFullName(int samplePanelId)
//    {
//        var batchInfo = GetAnalysisBatchInfo(samplePanelId);
//        return $"{batchInfo?.UserFirstName} {batchInfo?.UserLastName}";
//    }


//    public ICollection<ReplicateResult> ReplicateResultsForAnalyte(Panel.PanelTypes panelType,
//        [NotNull] string cas)
//    {
//        if (Sample == null) throw new InvalidOperationException("Sample cannot be null");
//        if (string.IsNullOrWhiteSpace(cas))
//            throw new ArgumentException("Value cannot be null or whitespace.", nameof(cas));

//        var samplePanel = Sample.SamplePanels.SingleOrDefault(sp => sp.Panel.PanelType == panelType);
//        if (samplePanel is null)
//            throw new InvalidOperationException($"Cannot find sample panel {panelType}");

//        var samplePanelAnalyte = samplePanel.SamplePanelAnalytes.SingleOrDefault(spa => spa.Analyte.Cas.Trim() == cas);

//        return samplePanelAnalyte?.ReplicateResults ?? new List<ReplicateResult>();
//    }


//    protected bool CreateMissingComputedReplicates()
//    {
//        var newReplicates = false;
//        foreach (var samplePanel in Sample.SamplePanels)
//        {
//            var x = samplePanel.Panel.Name;
//            var firstNonComputedSpa = samplePanel.SamplePanelAnalytes
//                .FirstOrDefault(spa => !spa.Computed);

//            if (firstNonComputedSpa is null)
//                throw new InvalidOperationException($"Missing non-computed analytes in panel {samplePanel.Panel.Name}");

//            var allComputedSpas = samplePanel.SamplePanelAnalytes
//                .Where(spa => spa.Computed)
//                .ToList();

//            foreach (var computedSpa in allComputedSpas)
//            {
//                var newReps = CreateComputedReplicateResultsIfNotExists(firstNonComputedSpa, computedSpa);
//                if (newReps) newReplicates = true;
//            }
//        }
//        return newReplicates;
//    }

//    protected bool CreateComputedReplicateResultsIfNotExists(
//        SamplePanelAnalyte sourceSpa,
//        SamplePanelAnalyte computedSpa)
//    {
//        var newReplicates = false;
//        if (sourceSpa == null) throw new ArgumentNullException(nameof(sourceSpa));
//        if (computedSpa == null) throw new ArgumentNullException(nameof(computedSpa));

//        var sourceReplicateResults = sourceSpa.ReplicateResults;
//        var computedReplicateResults = computedSpa.ReplicateResults;
//        if (sourceReplicateResults.Count == computedReplicateResults.Count) return newReplicates;

//        var sourceFileIds = sourceReplicateResults.Select(srr => srr.RawResult.RawDataFileId).ToList();
//        var computedFileIds = computedReplicateResults.Select(srr => srr.RawResult.RawDataFileId).ToList();

//        var missingFileIds = sourceFileIds.Except(computedFileIds).ToList();
//        if (missingFileIds.Any()) newReplicates = true;

//        foreach (var missingFileId in missingFileIds)
//        {
//            var sourceReplicateResult =
//                sourceReplicateResults.Single(srr => srr.RawResult.RawDataFileId == missingFileId);
//            var newReplicateResults = CloneReplicateResultForComputedAnalyte(sourceReplicateResult, computedSpa);
//            computedSpa.ReplicateResults.Add(newReplicateResults);
//        }

//        return newReplicates;
//    }

//    protected ReplicateResult CloneReplicateResultForComputedAnalyte(ReplicateResult sourceReplicateResult, SamplePanelAnalyte computedSamplePanelAnalyte)
//    {
//        var newReplicateResult = new ReplicateResult
//        {
//            AcquiredOn = sourceReplicateResult.AcquiredOn,
//            Active = sourceReplicateResult.Active,
//            AnalyzedOn = sourceReplicateResult.AnalyzedOn,
//            SamplePanelAnalyteId = computedSamplePanelAnalyte.Id,
//            InstrumentTypeId = sourceReplicateResult.InstrumentTypeId,
//            AnalyteId = computedSamplePanelAnalyte.AnalyteId,
//            InstrumentFileType = sourceReplicateResult.InstrumentFileType,
//            InstrumentLLoq = 0D
//        };

//        var sourceRawResult = sourceReplicateResult.RawResult;
//        var newRawResult = new RawResult
//        {
//            RawAnalyteName = computedSamplePanelAnalyte.Analyte.Name,
//            AnalyteId = computedSamplePanelAnalyte.AnalyteId,
//            RawDataFileId = sourceRawResult.RawDataFileId,
//            ParsedOn = sourceRawResult.ParsedOn,
//            SampleId = sourceRawResult.SampleId,
//            InstrumentTypeId = sourceRawResult.InstrumentTypeId,
//            AcquiredOn = sourceRawResult.AcquiredOn,
//            Processed = true,
//            RawValue = "Computed"
//        };

//        newReplicateResult.RawResult = newRawResult;
//        return newReplicateResult;
//    }

//    public class BatchInfo
//    {
//        public int SamplePanelId { get; set; }
//        public int? AnalysisBatchSampleaPanelId { get; set; }
//        public string UserFirstName { get; set; }
//        public string UserLastName { get; set; }
//    }

//    public class AliquotInfo
//    {
//        public int SamplePanelAnalyteId { get; set; }
//        public int ReplicateResultId { get; set; }
//        public ReplicateResult ReplicateResult { get; set; }
//        public int RawDataFileId { get; set; }
//        public string SampleNameSuffix { get; set; }
//        public double? InjectionVolumeUl { get; set; }
//        public double? ExtractionVolumeL { get; set; }
//        public double? ProductVolumeUL { get; set; }
//        public double? FinalDilutionFactor { get; set; }
//        public double? WetWeightG { get; set; }
//        public bool IsPlantMaterial { get; set; }
//        public bool RequiresMoistureContentCorrection { get; set; }
//        public double? MoistureContentPc { get; set; }
//        public double ScaleFactor { get; set; }

//        public int InstrumentTypeId { get; set; }
//        public bool Exclude { get; set; }
//        public bool HasAliquotValues()
//        {
//            return ExtractionVolumeL.HasValue
//                   && FinalDilutionFactor.HasValue
//                   && WetWeightG.HasValue;
//        }
//        public bool IsComputedAnalyte { get; set; }
//        public DateTime ManifestReceivedDate { get; set; }
//    }
//}