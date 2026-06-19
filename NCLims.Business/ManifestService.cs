//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.IO;
//using System.Linq;
//using System.Text.RegularExpressions;
//using System.Threading.Tasks;
//using System.Transactions;
//using Ardalis.GuardClauses;
//using Microsoft.EntityFrameworkCore;
////using NCLims.Business.Analyzers;
//using NCLims.Business.FileParsers;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using NCLims.Models;
//using FluentDateTime;
//using Serilog;
////using NCLims.Business.Analyzers;
//using NCLims.Business.Lims6000;
//using NCLims.Models.Enums;
//using NCLims.Models.Lims6000;

//namespace NCLims.Business;

//public class ManifestService
//{
//    private readonly ILabCounterService _counterService;
//    private readonly NCLimsContextFactory _ctxFactory;
//    private readonly List<string> _errors = new List<string>();
//    private readonly ISelectorService _selectorService;
//    private readonly SampleService _SampleService;
////    private readonly AnalysisService _analysisService;
////    private readonly IPotencyTargetAnalyzerService _potencyService;
//    private readonly ISodokuService _sodokuService;
//    private readonly string _foreignMatterSlug = "FM";
//    private readonly string _moistureContentSlug = "MC";
//    private readonly string _cannabinoidsSlug = "POT";

//    public int? LabId { get; set; }

//    public ManifestService(
//        LabCounterService counterService,
//        NCLimsContextFactory ctxFactory,
//        SelectorService selectorService,
//        SampleService sampleService,
//    //    AnalysisService analysisService,
//        IUserDetailService userDetailsService,
// //       IPotencyTargetAnalyzerService potencyService,
//        ISodokuService sodokuService)
//    {
//        Guard.Against.Null(counterService, nameof(counterService));
//        Guard.Against.Null(ctxFactory, nameof(ctxFactory));
//        Guard.Against.Null(selectorService, nameof(selectorService));

//        _counterService = counterService as LabCounterService;
//        _ctxFactory = ctxFactory as NCLimsContextFactory;
//        _selectorService = selectorService as SelectorService;
//        _SampleService = sampleService as SampleService;
////        _analysisService = analysisService;
//        LabId = userDetailsService.Lab.Id;
//    //    _potencyService = potencyService;
//        _sodokuService = sodokuService;
//    }

//    public ManifestService(
//        LabCounterService counterService,
//        NCLimsContextFactory ctxFactory,
//        SelectorService selectorService,
//        SampleService sampleService,
//    //    AnalysisService analysisService,
//    //    IPotencyTargetAnalyzerService potencyService,
//        ISodokuService sodokuService
//    )
//    {
//        Guard.Against.Null(counterService, nameof(counterService));
//        Guard.Against.Null(ctxFactory, nameof(ctxFactory));
//        Guard.Against.Null(selectorService, nameof(selectorService));

//        _counterService = counterService;
//        _ctxFactory = ctxFactory;
//        _selectorService = selectorService;
//        _SampleService = sampleService;
//      //  _analysisService = analysisService;
//      //  _potencyService = potencyService;
//        _sodokuService = sodokuService;
//    }

//    public async Task<List<string>> ImportMetrcExcelManifest(int labId, string metrcManifestNr, DateTime neededBy, Stream stream, int userId)
//    {
//        _errors.Clear();

//        Guard.Against.NullOrWhiteSpace(metrcManifestNr, $"Null or empty MetrcManifestNr");
//        Guard.Against.Null(stream, nameof(stream));

//        using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
//        {
//            await using var ctx = _ctxFactory.Create;
//            _errors.Clear();
//            try
//            {
//                var stateId = ctx.Labs.Where(x => x.Id == labId).Select(x => x.StateId).FirstOrDefault();

//                Guard.Against.Null(stateId, "Null or empty StateId");

//                // var manifestReason = await ctx.Reasons
//                //.SingleOrDefaultAsync(r => r.Name == "From Manifest" && r.LabId == labId && r.Active && !r.Deleted);

//                //Guard.Against.Null(manifestReason, "Null or empty Manifest Reason");

//                var state = ctx.States.Single(s => s.Id == stateId);
//                var isOhio = state.Abbreviation == "OH";
//                var isMichigan = state.Abbreviation == "MI";

//                var stateInfo = await ctx.Labs
//                    .Where(l => l.Id == labId)
//                    .Select(l => new { l.StateId, StateAbbreviation = l.State.Abbreviation })
//                    .SingleOrDefaultAsync();

//                if (stateInfo == null) throw new InvalidOperationException($"Unknown State information.");

//                var parser = MetrcManifestExcelParser.Create(_ctxFactory as NCLimsContextFactory,
//                    _selectorService as SelectorService, this, _sodokuService, stateInfo.StateId, stateInfo.StateAbbreviation, labId);
//                if (parser.Errors.Any()) return parser.Errors;

//                parser.GenerateFieldSpecs();
//                parser.ParseManifestSpreadsheet(stream);
//                if (parser.Errors.Any()) return parser.Errors;
//                if (!parser.Values.Any()) throw new ValidationException("Manifest is empty.");

//                parser.ValidateParsedValues();

//                _errors.AddRange(parser.Errors);
//                if (_errors.Any()) return _errors;

//                parser.ValidateParsedValuesAcrossColumns();

//                _errors.AddRange(parser.Errors);
//                if (_errors.Any()) return _errors;

//                // If we got this far, we have a parsed manifest.

//                var manifest = GenerateManifestSkeleton(parser, metrcManifestNr, labId, stateId);

//                await parser.MapValuesToModel(manifest);//, manifestReason);

//                _errors.AddRange(parser.Errors);
//                if (_errors.Any()) return _errors;

//                await ValidateManifestNumbersFormAndUnique(manifest, ctx, stateId);
//                if (_errors.Any()) return _errors;

//                if (isOhio)
//                {
//                    //await UpsertSamplePanelsForMoistureContent(ctx, manifest.Samples, labId, stateId); // Story #2406 - Not needed as requested in story
//                    await UpsertSamplePanelsForDPM(ctx, manifest.Samples, labId, stateId);
//                }

//                await ctx.Manifests.AddAsync(manifest);
//                await ctx.SaveChangesAsync();

//                // Old Lims
//                //if (isOhio)
//                //{
//                //    await using (var ctx1 = _ctxFactory.Create)
//                //    {
//                //        await CreateBatchAndSetToComplete(ctx1, manifest.Id, userId, labId, _foreignMatterSlug);
//                //        await CreateBatchAndSetToComplete(ctx1, manifest.Id, userId, labId, _moistureContentSlug);
//                //    }

//                //    var sampleIds = manifest.Samples.Select(s => s.Id).ToList();
//                //    foreach (var sampleId in sampleIds)
//                //    {
//                //        await using (var ctxNew = _ctxFactory.Create)
//                //        {
//                //            await _analysisService.UpdatePanels(sampleId, ctxNew);
//                //            await ctxNew.SaveChangesAsync();
//                //            await _SampleService.ManageEarlyStartStateFlags(sampleId);
//                //        }
//                //    }
//                //}
//                //else if (isMichigan)
//                //{
//                //    await using (var ctxNew = _ctxFactory.Create)
//                //    {
//                //        await SetDefaultManualPresenceForFM(ctxNew, manifest.Id, _foreignMatterSlug);
//                //        await ctxNew.SaveChangesAsync();
//                //    }
//                //}

//                // Safi call the potencyttargetanalyzer with the manifestid;
//                //await _potencyService.UpdatePotencyTargetByManifestId(manifest.Id, _ctxFactory);

//                scope.Complete();
//                return _errors;
//            }
//            catch (ValidationException vex)
//            {
//                _errors.Add(vex.Message);
//                return _errors;
//            }
//            catch (Exception ex)
//            {
//                Log.Error(ex, "ManifestService.ImportExcelManifest exception");
//                throw;
//            }
//        }
//    }

//    public async Task CreateBatchAndSetToComplete(NCLimsContext ctx, int manifestId, int userId, int labId, string panelSlug)
//    {
//        var manifest = await ctx.Manifests
//            .Include(m => m.Samples)
//            .ThenInclude(m => m.ItemCategory.ItemType)
//            .Include(m => m.Samples)
//            .ThenInclude(s => s.SamplePanels)
//            .ThenInclude(s => s.Panel)
//            .Include(m => m.Samples)
//            .ThenInclude(s => s.SamplePanels)
//            .ThenInclude(s => s.SamplePanelAnalytes)
//            .Where(l => l.Id == manifestId)
//            .SingleOrDefaultAsync();

//        var samples = manifest.Samples.Where(s => (panelSlug == _moistureContentSlug ? (s.ItemCategory.ItemType.Name == "Non-Plant" && s.ItemCategory.Name == "Bulk Kief") : s.SamplePanels.Any(sp => sp.Panel.Slug == panelSlug))).ToList();

//        if (samples.Count() > 0 && !(await IsAnalysisBatchAlreadyCreated(samples, panelSlug)))
//        {
//            foreach (var sample in samples)
//            {
//                var itemType = sample.ItemCategory.ItemType.Name;

//                foreach (var samplePanel in sample.SamplePanels.Where(sp => sp.Panel.Slug == panelSlug))
//                {
//                    samplePanel.AcquiredOn = manifest.ReceivedOn;

//                    samplePanel.SamplePanelAnalytes.ToList().ForEach(spa =>
//                    {
//                        spa.Failed = false;
//                        spa.ManualPresence = false;
//                        if (panelSlug == _moistureContentSlug)
//                            spa.ManualResult = 0;
//                    });
//                }
//            }

//            await CreateBatch(samples, labId, userId, LabBatch.LabBatchType.Prep, LabBatchSamplePanel.LabBatchSamplePanelStatus.Completed, ctx, panelSlug);

//            await CreateBatch(samples, labId, userId, LabBatch.LabBatchType.Analysis, LabBatchSamplePanel.LabBatchSamplePanelStatus.Completed, ctx, panelSlug);

//            await ctx.SaveChangesAsync();
//        }
//    }
//    async Task SetDefaultManualPresenceForFM(NCLimsContext ctx, int manifestId, string panelSlug)
//    {
//        var manifest = await ctx.Manifests
//            .Include(m => m.Samples)
//            .ThenInclude(m => m.ItemCategory.ItemType)
//            .Include(m => m.Samples)
//            .ThenInclude(s => s.SamplePanels)
//            .ThenInclude(s => s.Panel)
//            .Include(m => m.Samples)
//            .ThenInclude(s => s.SamplePanels)
//            .ThenInclude(s => s.SamplePanelAnalytes)
//            .Where(l => l.Id == manifestId)
//            .SingleOrDefaultAsync();

//        var samples = manifest.Samples.Where(s => s.SamplePanels.Any(sp => sp.Panel.Slug == panelSlug)).ToList();

//        foreach (var sample in samples)
//        {
//            foreach (var samplePanel in sample.SamplePanels.Where(sp => sp.Panel.Slug == panelSlug))
//            {
//                samplePanel.AcquiredOn = manifest.ReceivedOn;

//                samplePanel.SamplePanelAnalytes.ToList().ForEach(spa =>
//                {
//                    spa.ManualPresence = false;
//                });
//            }
//        }
//    }
//    private async Task CreateBatch(List<Sample> samples, int labId, int userId, LabBatch.LabBatchType desiredBatchType, LabBatchSamplePanel.LabBatchSamplePanelStatus labBatchPanelStatus, NCLimsContext ctx, string panelSlug)
//    {
//        var samplePanelIds = samples.SelectMany(s => s.SamplePanels).Where(sp => sp.Panel.Slug == panelSlug).Select(sp => sp.Id).ToList();

//        var existingLabBatchSamplePanels = ctx.LabBatchSamplePanels.Where(lbp => samplePanelIds.Contains(lbp.SamplePanelId) && lbp.Active == true && lbp.BatchType == desiredBatchType).ToList();

//        if (samplePanelIds.Count() != existingLabBatchSamplePanels.Count())
//        {
//            var labBatchNr =
//                _counterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.PrepBatchNr, 1);
//            var prefix = desiredBatchType.GetDescription().Substring(0, 2).ToUpper();
//            var labBatchId = $"{prefix}{labBatchNr}";
//            var labBatch = new LabBatch
//            {
//                Active = true,
//                AnalystId = userId,
//                BatchedOn = DateTime.Now,
//                BatchType = desiredBatchType,
//                LabBatchNr = labBatchId,
//                LabId = labId
//            };

//            await CreateLabBatchSamplePanels(desiredBatchType, ctx, labBatch, samples, userId, labBatchPanelStatus, panelSlug);

//            await ctx.LabBatches.AddAsync(labBatch);
//        }
//        else
//        {
//            existingLabBatchSamplePanels.ForEach(lbsp => lbsp.Status = labBatchPanelStatus);
//        }
//    }
//    private async Task CreateLabBatchSamplePanels(LabBatch.LabBatchType desiredBatchType, NCLimsContext ctx,
//      LabBatch labBatch, List<Sample> samples, int userId, LabBatchSamplePanel.LabBatchSamplePanelStatus labBatchPanelStatus, string panelSlug)
//    {
//        foreach (var sample in samples)
//        {
//            foreach (var samplePanelInfo in sample.SamplePanels.Where(sp => sp.Panel.Slug == panelSlug))
//            {
//                labBatch.LabBatchSamplePanels.Add(new LabBatchSamplePanel
//                {
//                    Active = true,
//                    BatchType = desiredBatchType,
//                    LabBatch = labBatch,
//                    SamplePanelId = samplePanelInfo.Id,
//                    Status = labBatchPanelStatus,
//                    StatusModifiedBy = userId,
//                    StatusModifiedOn = DateTime.Now
//                });
//            }
//        }
//    }

//    private async Task<bool> IsAnalysisBatchAlreadyCreated(List<Sample> samples, string panelSlug)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var samplePanelIds = samples.SelectMany(s => s.SamplePanels).Where(sp => sp.Panel.Slug == panelSlug).Select(sp => sp.Id).ToList();

//        var existingLabBatchSamplePanelsCount = await ctx.LabBatchSamplePanels.Where(lbp => samplePanelIds.Contains(lbp.SamplePanelId) && lbp.Status == LabBatchSamplePanel.LabBatchSamplePanelStatus.Completed && lbp.Active == true && lbp.BatchType == LabBatch.LabBatchType.Analysis).CountAsync();

//        return samplePanelIds.Count() == existingLabBatchSamplePanelsCount;
//    }
//    protected async Task ValidateManifestNumbersFormAndUnique(Manifest manifest, NCLimsContext ctx, int stateId)
//    {
//        Guard.Against.NullOrWhiteSpace(manifest.MetrcManifestId, $"Null or empty MetrcManifestNr");
//        Guard.Against.Null(ctx, nameof(ctx));
//        Guard.Against.Null(LabId);

//        var rgx = new Regex(Manifest.MetrcManifestIdRegex);
//        if (!rgx.IsMatch(manifest.MetrcManifestId)) throw new ValidationException("MetrcManifestId must be 10 numerical digits");

//        var manifestExists = await ctx.Manifests.AsNoTracking()
//            .AnyAsync(m =>
//                m.MetrcManifestId == manifest.MetrcManifestId
//                && m.StateId == stateId);

//        if (manifestExists) throw new ValidationException($"Manifest Number {manifest.MetrcManifestId} already exists");

//        var packageNumbers = manifest.Samples.Select(s => s.MetrcPackageNr).ToList();
//        if (packageNumbers.Distinct().Count() != packageNumbers.Count)
//            _errors.Add("Non-unique package numbers in ");


//        var alreadyUsedPackageNumbers = await ctx.Samples
//            .Where(s =>
//                packageNumbers.Contains(s.MetrcPackageNr)
//                && s.LabId == LabId)
//            .Select(s => s.MetrcPackageNr)
//            .ToListAsync();
//        if (alreadyUsedPackageNumbers.Any())
//            _errors.Add($"Package Numbers already used: {string.Join(',', alreadyUsedPackageNumbers)}");

//        var incomingCcIds = manifest.Samples.Select(s => s.ConfidentCannabisId)
//            .Where(ccid => ccid != null).ToList();

//        var alreadyUsedCCIds = await ctx.Samples
//            .Where(s =>
//                incomingCcIds.Contains(s.ConfidentCannabisId)
//                && s.LabId == LabId)
//            .Select(s => s.ConfidentCannabisId)
//            .ToListAsync();
//        if (alreadyUsedCCIds.Any())
//            _errors.Add($"Confident Cannabis Ids already used: {string.Join(',', alreadyUsedCCIds)}");
//    }

//    private Manifest GenerateManifestSkeleton(
//        ExcelTableParser parser,
//        string metrcManifestId,
//        int labId,
//        int stateId)
//    {
//        if (parser == null) throw new ArgumentNullException(nameof(parser));

//        var labManifestId =
//            _counterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.ManifestNr, 1);

//        var manifest = new Manifest
//        {
//            Active = true,
//            MetrcManifestId = metrcManifestId,
//            LabManifestNr = labManifestId,
//            LabId = labId,
//            StateId = stateId,
//            NeededBy = DateTime.Today.AddBusinessDays(3),
//            ReceivedOn = DateTime.Now,
//            NewBatch = true
//        };

//        var sampleCount = parser.Values.Count;
//        var highestLabSampleId =
//            _counterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.SampleNr, sampleCount);
//        var firstLabSampleId = highestLabSampleId - sampleCount;

//        var sampleNr = firstLabSampleId;
//        foreach (var sampleSpec in parser.Values)
//        {
//            var sample = new Sample
//            {
//                Active = true,
//                LabSampleNr = sampleNr++,
//                NeededBy = DateTime.Today.AddBusinessDays(3),
//                LabId = labId
//            };

//            manifest.Samples.Add(sample);
//        }
//        return manifest;
//    }
//    private async Task UpsertSamplePanelsForDPM(NCLimsContext ctx, ICollection<Sample> samples, int labId, int stateId)
//    {
//        var slug = "TERPS";
//        var terpenePanel = GetPanelBySlug(labId, slug);
//        var DPMTestCategory = ctx.TestCategory.Single(tc => tc.Name == "Dispensary Plant Material" && tc.StateId == stateId);

//        foreach (var sample in samples)
//        {
//            var hasTerpeneContentSelected = sample.SamplePanels.Any(sp => sp.PanelId == terpenePanel.Id);

//            var hasDPMTestCategorySelected = sample.SamplePanels.Any(p => p.TestCategoryId == DPMTestCategory.Id);

//            if (!hasTerpeneContentSelected && hasDPMTestCategorySelected)
//            {
//                var panel = await ctx.Panels.SingleAsync(p => p.LabId == labId && p.Slug == slug);

//                var latestNeededBy = sample.SamplePanels.Any() && sample.SamplePanels.SelectMany(m => m.AssayRequests).Any(ar => ar.FromManifest)
//                    ? sample.SamplePanels.SelectMany(m => m.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy)
//                    : DateTime.MinValue;

//                var samplePanel = new SamplePanel(panel)
//                {
//                    NeededBy = latestNeededBy
//                };

//                sample.SamplePanels.Add(samplePanel);

//                var samplePanelAnalytes = await CreateSamplePanelAnalytesAndConstituents(ctx, samplePanel);
//                samplePanel.SamplePanelAnalytes = samplePanelAnalytes;
//            }
//        }
//        ;
//    }
//    private async Task UpsertSamplePanelsForDPMNew(NCLimsContext ctx, ICollection<Sample> samples, int labId, int stateId)//, Reason manifestReason)
//    {
//        var slug = "TERPS";
//        var terpenePanel = GetPanelBySlug(labId, slug);
//        var DPMTestCategory = ctx.TestCategory.Single(tc => tc.Name == "Dispensary Plant Material" && tc.StateId == stateId);

//        foreach (var sample in samples)
//        {
//            var hasTerpeneContentSelected = sample.SamplePanels.Any(sp => sp.PanelId == terpenePanel.Id);
//            var hasDPMTestCategorySelected = sample.SamplePanels.Any(p => p.TestCategoryId == DPMTestCategory.Id);

//            if (!hasTerpeneContentSelected && hasDPMTestCategorySelected)
//            {
//                var panel = await ctx.Panels.SingleAsync(p => p.LabId == labId && p.Slug == slug);

//                var latestNeededBy = sample.SamplePanels.Any() && sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(m => m.NeededBy) : DateTime.MinValue;

//                var samplePanel = new SamplePanel(panel)
//                {
//                    NeededBy = latestNeededBy
//                };

//                sample.SamplePanels.Add(samplePanel);

//                var assayRequest = new AssayRequest
//                {
//                    SamplePanelId = samplePanel.Id,
//                    NeededBy = samplePanel.NeededBy,
//                    Rush = samplePanel.AssayRequests.Any(ar => ar.FromManifest && ar.Rush),
//                    //Reason = manifestReason,
//                    FromManifest = true,
//                    ManifestSampleTypeId = sample.ManifestSampleTypeId.Value
//                };

//                samplePanel.AssayRequests.Add(assayRequest);
//            }
//        }
//    }
//    private async Task UpsertSamplePanelsForMoistureContent(NCLimsContext ctx, ICollection<Sample> samples, int labId, int stateId)
//    {
//        var slug = "TERPS";
//        var slugPot = "POT";
//        var terpenePanel = GetPanelBySlug(labId, slug);
//        var moistureContentPanel = GetPanelBySlug(labId, _moistureContentSlug);
//        var potPanel = GetPanelBySlug(labId, slugPot);
//        var RAndDTestCategory = ctx.TestCategory.Single(tc => tc.Name == "Research/Development" && tc.StateId == stateId);

//        foreach (var sample in samples)
//        {
//            var hasMoistureContent = ctx.SamplePanels.Any(sp => sp.SampleId == sample.Id && sp.Panel.Slug == _moistureContentSlug) || sample.SamplePanels.Any(sp => sp.PanelId == moistureContentPanel.Id);

//            var itemCategory = ctx.ItemCategories.Include(i => i.ItemType).SingleOrDefault(i => i.Id == sample.ItemCategoryId);
//            var hasRAndDTestCategory = sample.SamplePanels.Any(p => p.TestCategoryId == RAndDTestCategory.Id);
//            var isTerpenesOrPotSelected = sample.SamplePanels.Any(p => p.PanelId == terpenePanel.Id || p.PanelId == potPanel.Id);

//            if (!hasMoistureContent && ((itemCategory.ItemType.Name == "Plant" && isTerpenesOrPotSelected && hasRAndDTestCategory) || (itemCategory.ItemType.Name == "Non-Plant" && itemCategory.Name == "Bulk Kief")))
//            {
//                var panel = await ctx.Panels.SingleAsync(p => p.LabId == labId && p.Slug == _moistureContentSlug);

//                var latestNeededBy = sample.SamplePanels.Any() && sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue;

//                var samplePanel = new SamplePanel(panel)
//                {
//                    NeededBy = latestNeededBy
//                };

//                sample.SamplePanels.Add(samplePanel);

//                var samplePanelAnalytes = await CreateSamplePanelAnalytesAndConstituents(ctx, samplePanel);

//                samplePanel.SamplePanelAnalytes = samplePanelAnalytes;
//            }
//        }
//        ;
//    }
//    private async Task UpsertSamplePanelsForMoistureContentNew(NCLimsContext ctx, ICollection<Sample> samples, int labId, int stateId)//, Reason manifestReason)
//    {
//        var slug = "TERPS";
//        var slugPot = "POT";
//        var terpenePanel = GetPanelBySlug(labId, slug);
//        var moistureContentPanel = GetPanelBySlug(labId, _moistureContentSlug);
//        var potPanel = GetPanelBySlug(labId, slugPot);
//        var RAndDTestCategory = ctx.TestCategory.Single(tc => tc.Name == "Research/Development" && tc.StateId == stateId);

//        foreach (var sample in samples)
//        {
//            var hasMoistureContent = ctx.SamplePanels.Any(sp => sp.SampleId == sample.Id && sp.Panel.Slug == _moistureContentSlug) || sample.SamplePanels.Any(sp => sp.PanelId == moistureContentPanel.Id);

//            var itemCategory = ctx.ItemCategories.Include(i => i.ItemType).SingleOrDefault(i => i.Id == sample.ItemCategoryId);
//            var hasRAndDTestCategory = sample.SamplePanels.Any(p => p.TestCategoryId == RAndDTestCategory.Id);
//            var isTerpenesOrPotSelected = sample.SamplePanels.Any(p => p.PanelId == terpenePanel.Id || p.PanelId == potPanel.Id);

//            if (!hasMoistureContent && ((itemCategory.ItemType.Name == "Plant" && isTerpenesOrPotSelected && hasRAndDTestCategory) || (itemCategory.ItemType.Name == "Non-Plant" && itemCategory.Name == "Bulk Kief")))
//            {
//                var panel = await ctx.Panels.SingleAsync(p => p.LabId == labId && p.Slug == _moistureContentSlug);

//                var latestNeededBy = sample.SamplePanels.Any() && sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? sample.SamplePanels.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(m => m.NeededBy) : DateTime.MinValue;

//                var samplePanel = new SamplePanel(panel)
//                {
//                    NeededBy = latestNeededBy,
//                };

//                sample.SamplePanels.Add(samplePanel);

//                var assayRequest = new AssayRequest
//                {
//                    SamplePanelId = samplePanel.Id,
//                    NeededBy = samplePanel.NeededBy,
//                    Rush = samplePanel.AssayRequests.Any(ar => ar.FromManifest && ar.Rush),
//                    //Reason = manifestReason,
//                    FromManifest = true,
//                    ManifestSampleTypeId = sample.ManifestSampleTypeId.Value
//                };

//                samplePanel.AssayRequests.Add(assayRequest);
//            }
//        }
//    }

//    public async Task<Panel> GetParentPanel(string? panelName, int labId)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var parentPanel = ctx.Panels.Where(p => p.Name == panelName && p.LabId == labId).SingleOrDefault();

//        return parentPanel;
//    }
//    public async Task<List<Panel>> GetChildPanels(int parentPanelId)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var childPanels = ctx.PanelPanels.Include(x => x.ChildPanel).Where(p => p.ParentPanelId == parentPanelId).Select(x => x.ChildPanel).ToList();

//        return childPanels;
//    }

//    public async Task<List<Panel>> GetPanels(int labId)
//    {
//        await using var ctx = _ctxFactory.Create;

//        return await ctx.Panels.AsNoTracking()
//             .Where(ic =>
//            ic.LabId == labId
//            && ic.PanelType != Panel.PanelTypes.Composite
//            && ic.Active)
//           .OrderBy(p => p.Name)
//           .ToListAsync();
//    }
//    public async Task<List<TestCategory>> GetTestCategories(int stateId)
//    {
//        await using var ctx = _ctxFactory.Create;

//        return await ctx.TestCategory.AsNoTracking()
//           .Where(ic =>
//            ic.StateId == stateId
//            && ic.Name != "Additional Tests"
//            && ic.Name != "<null>"
//            && ic.Active)
//           .OrderBy(p => p.Name).ToListAsync();
//    }
//    public IQueryable<Manifest> GetManifest(NCLimsContext ctx, int manifestId)
//    {
//        var manifest = ctx.Manifests
//            .Include(m => m.Samples)
//            .ThenInclude(m => m.SamplePanels)
//            .ThenInclude(m => m.AssayRequests)
//            .Where(m => m.Id == manifestId);

//        return manifest;
//    }

//    public async Task<TestCategory> GetTestCategoryByName(string name, int stateId)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var testCategory = await ctx.TestCategory.Where(p => p.Name == name && p.StateId == stateId).SingleOrDefaultAsync();

//        return testCategory;
//    }
//    public async Task UpdateManifestClientStateId(int manifestId, int? selectedLicenseId)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var manifest = GetManifest(ctx, manifestId).SingleOrDefault();
//        manifest.ClientStateLicenseId = selectedLicenseId;
//        ctx.SaveChanges();
//    }
//    public async Task<ClientStateLicense> GetLicense(string clientLicense)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var license = await ctx.ClientStateLicenses.Include(c => c.Client).ThenInclude(c => c.Lab).ThenInclude(c => c.LabLicenses).Include(c => c.ClientLicenseType).Where(c => c.LicenseNumber == clientLicense).FirstOrDefaultAsync();

//        return license;
//    }
//    public async Task<List<ItemCategory>> GetItemCategories(int stateId)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var itemCategories = await ctx.ItemCategories.Include(i => i.SampleType).ThenInclude(st => st.SampleCategory).Where(i => i.StateId == stateId).ToListAsync();

//        return itemCategories;
//    }

//    public async Task<List<string>> ValidateManifest(int stateId, string metrcManifestId, string confidentCannabisOrderId, int id)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var errors = new List<string>();

//        var duplicateMetrcManifestId = await ctx.Manifests
//            .SingleOrDefaultAsync(m =>
//                m.Id != id
//                && m.MetrcManifestId == metrcManifestId
//                && m.StateId == stateId);
//        if (duplicateMetrcManifestId != null)
//            errors.Add($"Metrc Manifest Id {metrcManifestId} already assigned to other manifest");

//        var duplicateManifest = await ctx.Manifests
//            .SingleOrDefaultAsync(m =>
//                m.Id != id
//                && (!string.IsNullOrEmpty(confidentCannabisOrderId)
//                    && m.ConfidentCannabisId == confidentCannabisOrderId));

//        if (duplicateManifest != null)
//            errors.Add($"Confident Cannabis Order Id {confidentCannabisOrderId} already exists in Metric Manifest #{duplicateManifest.MetrcManifestId}");

//        return errors;
//    }
//    public Panel GetPanelBySlug(int labId, string slug)
//    {
//        using var ctx = _ctxFactory.Create;
//        var existingMoisturePanel = ctx.Panels.First(p => p.Slug == slug && p.LabId == labId);
//        return existingMoisturePanel;
//    }

//    public string GetItemTypeByCategoryName(int stateId, string itemCategory)
//    {
//        using var ctx = _ctxFactory.Create;
//        var itemType = ctx.ItemCategories.Include(ic => ic.ItemType).SingleOrDefault(it => it.StateId == stateId && it.Name == itemCategory)?.ItemType?.Name;
//        return itemType;
//    }
//    public async Task<List<Sample>> GetExistingSamplesByMetrcPackageNr(string[] packageNumbersToBeCommitted)
//    {
//        Guard.Against.Null(LabId);
//        using var ctx = _ctxFactory.Create;
//        var samples = await ctx.Samples
//           .Where(s =>
//               packageNumbersToBeCommitted.Contains(s.MetrcPackageNr)
//               && s.LabId == LabId)
//           .ToListAsync();
//        return samples;
//    }
//    public async Task<List<ClientStateLicense>> GetStateLicenses(int labId)
//    {
//        using var ctx = _ctxFactory.Create;
//        var clientLicense = await ctx.ClientStateLicenses.Include(c => c.Client).Where(x => x.Client.LabId == labId).ToListAsync();
//        return clientLicense;
//    }

//    public async Task<List<SamplePanelAnalyte>> CreateSamplePanelAnalytesAndConstituents(NCLimsContext ctx, SamplePanel samplePanel)
//    {
//        var manifest = await ctx.Samples
//            .Where(s => s.Id == samplePanel.SampleId)
//            .Select(s => s.Manifest)
//            .SingleOrDefaultAsync();

//        var receivedOn = manifest?.ReceivedOn ?? DateTime.Today;

//        var panelAnalytesQuery = ctx.PanelAnalytes.AsNoTracking();
//        panelAnalytesQuery =
//            PanelAnalyte.EffectivePanelAnalyteWithConstituentsQuery(panelAnalytesQuery, receivedOn, samplePanel.PanelId);
//        var panelAnalytes = panelAnalytesQuery.ToList();
//        var samplePanelAnalytes =
//            PanelAnalyte.CreateSamplePanelAnalytesWithConstituents(panelAnalytes, samplePanel, null);

//        return samplePanelAnalytes;
//    }

//    public async Task<DateTime> GetNeededBy(int manifestId)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var assayRequests = ctx.Manifests.Where(m => m.Id == manifestId).SelectMany(m => m.Samples).SelectMany(s => s.SamplePanels)
//       .SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).ToList();

//        var neededBy = assayRequests.Any() ? assayRequests.Max(ar => ar.NeededBy) : DateTime.MinValue;
//        return neededBy;
//    }
//}