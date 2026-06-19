//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business.Analyzers;
//using NCLims.Business.FileStorage;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.ResultsRegression;

//namespace NCLims.Business;

//public class ResultsRegressionService
//{
//    private readonly NCLimsContextFactory _ctxFactory;
//    private readonly IFileStorageService _fileStorageService;

//    public ResultsRegressionService(NCLimsContextFactory ctxFactory, IFileStorageService fileStorageService)
//    {
//        _ctxFactory = ctxFactory;
//        _fileStorageService = fileStorageService;
//    }

//    public async Task<List<int>> FindGoldSamplePanels(int casesPerGroup, string labSlug, DateTime startDate)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var goldSamplePanels = await ctx.SamplePanels.AsNoTracking()
//            .Include(sp => sp.SamplePanelAnalytes)
//            .Include(sp => sp.Sample.Manifest.ClientStateLicense)
//            .Where(sp =>
//                !sp.Deleted
//                && sp.SamplePanelAnalytes.Select(spa => spa.AverageResult != null).Any()
//                && sp.SamplePanelAnalytes.Select(spa => spa.AverageResult > 0).Any()
//                && sp.Sample.Lab.Slug == labSlug
//                && sp.AcquiredOn >= startDate
//            )
//            .ToListAsync();

//        var samplePanelGroups = goldSamplePanels.GroupBy(sp =>
//            new
//            {
//                sp.Sample.LabId,
//                sp.Sample.ItemCategoryId,
//                sp.TestCategoryId,
//                sp.Sample.PotencyCategoryId,
//                sp.Sample.ServingUnit,
//                sp.Sample.Manifest.ClientStateLicense.ClientLicenseTypeId,
//                sp.Sample.Solvent,
//                sp.Sample.Inhaled,
//                sp.PanelId
//            }).ToList();

//        var samplePanels = new List<SamplePanel>();
//        foreach (var spGroup in samplePanelGroups)
//        {
//            var selectedSamplePanels = spGroup
//                .OrderByDescending(spg => spg.SamplePanelAnalytes.Sum(spa => spa.AverageResult))
//                .Take(casesPerGroup);
//            samplePanels.AddRange(selectedSamplePanels);
//        }

//        var goldSamplePanelIds = samplePanels.Select(sp => sp.Id).ToList();

//        var blackWhiteList = await ctx.RegressionSamplePanelBlackWhiteList.AsNoTracking().ToListAsync();

//        var includeIds = blackWhiteList
//            .Where(bwl => 
//                !bwl.Exclude
//                && bwl.LabSlug == labSlug)
//            .Select(bwl => bwl.SamplePanelId).ToList();

//        goldSamplePanelIds.AddRange(includeIds);

//        var excludeIds = blackWhiteList
//            .Where(bwl => 
//                bwl.Exclude
//                && bwl.LabSlug == labSlug)
//            .Select(bwl => bwl.SamplePanelId).ToList();

//        goldSamplePanelIds = goldSamplePanelIds.Except(excludeIds).Distinct().ToList();

//        return goldSamplePanelIds;
//    }

//    public async Task CreateRegressionSamplePanels(List<int> samplePanelIds)
//    {
//        await using var ctx = _ctxFactory.Create;

//        await ctx.Database.ExecuteSqlRawAsync("delete from [test].[RegressionSamplePanelAnalytePropertyFailure]");
//        await ctx.Database.ExecuteSqlRawAsync("delete from [test].[RegressionSamplePanelAnalyte]");
//        await ctx.Database.ExecuteSqlRawAsync("delete from [test].[RegressionSamplePanel]");

//        await ctx.Database.ExecuteSqlRawAsync("delete from [test].[RegressionSampleMetrcCsvLineFailure]");
//        await ctx.Database.ExecuteSqlRawAsync("delete from [test].[RegressionSampleMetrcCsv]");
//        await ctx.Database.ExecuteSqlRawAsync("delete from [test].[RegressionSample");

//        var regressionSamplePanelsToBeAdded = samplePanelIds
//            .Select(spid => new RegressionSamplePanel
//            {
//                Active = true,
//                SamplePanelId = spid,
//            });

//        var sampleIdPairs = ctx.SamplePanels
//            .Where(sp => samplePanelIds.Contains(sp.Id))
//            .Select(sp => new {SamplePanelId = sp.Id, sp.SampleId })
//            .ToList();

//        foreach (var pairId in sampleIdPairs)
//        {
//            var regSamplePanel = regressionSamplePanelsToBeAdded
//                .Single(sp => sp.SamplePanelId == pairId.SamplePanelId);
//            regSamplePanel.SampleId = pairId.SampleId;
//        }

//        await ctx.RegressionTestSamplePanels.AddRangeAsync(regressionSamplePanelsToBeAdded);

//        var sampleIds = ctx.SamplePanels.AsNoTracking()
//            .Select(sp => sp.SampleId).Distinct().ToList();

//        var regressionSamples = sampleIds.Select(s => new RegressionSample
//        {
//            Active = true,
//            SampleId = s
//        });

//        await ctx.RegressionSamples.AddRangeAsync(regressionSamples);

//        await ctx.SaveChangesAsync();
//    }

//    public async Task ArchiveTestPanels(bool reArchiveAll = false)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var whereClause = (reArchiveAll)
//            ? string.Empty
//            : "p.ReArchive = 1";

//        await ctx.Database.ExecuteSqlRawAsync(
//            @$"
//                    delete pf 
//                    from [test].[RegressionSamplePanelAnalytePropertyFailure] pf
//                    join [test].[RegressionSamplePanelAnalyte] spa on pf.RegressionSamplePanelAnalyteId = spa.Id
//                    join [test].[RegressionSamplePanel] p on spa.RegressionSamplePanelId = p.Id
//                    {whereClause}
//                    ");
//        await ctx.Database.ExecuteSqlRawAsync(
//            @$"
//                    delete spa 
//                    from [test].[RegressionSamplePanelAnalyte] spa
//                    join [test].[RegressionSamplePanel] p on spa.RegressionSamplePanelId = p.Id
//                    {whereClause}
//                    ");


//        var reArchiveTestPanels = await ctx.RegressionTestSamplePanels
//            .Where(sp =>
//                reArchiveAll || sp.ReArchive)
//            .ToListAsync();

//        var liveSamplePanelIds = reArchiveTestPanels.Select(rsp => rsp.SamplePanelId).ToList();
//        var liveSamplePanels = await ctx.SamplePanels
//            .Include(sp => sp.SamplePanelAnalytes)
//            .Where(sp =>
//                liveSamplePanelIds.Contains(sp.Id))
//            .ToListAsync();


//        var samplePanelPairs =
//            (from testPanel in reArchiveTestPanels
//                join livePanel in liveSamplePanels on testPanel.SamplePanelId equals livePanel.Id
//                select new {testPanel, livePanel})
//            .ToList();

//        foreach (var spPair in samplePanelPairs)
//        {
//            foreach (var spa in spPair.livePanel.SamplePanelAnalytes)
//            {
//                var testAnalyte = new RegressionSamplePanelAnalyte(spa);
//                spPair.testPanel.RegressionSamplePanelAnalytes.Add(testAnalyte);
//            }
//        }

//        await ctx.SaveChangesAsync();
//    }


//    public async Task<int> ReAnalyzeSamplePanels(bool reAnalyzeAll = false)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var testSamplePanels = await ctx.RegressionTestSamplePanels
//            .Where(sp =>
//                reAnalyzeAll || sp.ReAnalyze)
//            .ToListAsync();

//   //     var analysisService = new AnalysisService(null, null);

//        var analyzedRows = 0;
//        foreach (var testSamplePanel in testSamplePanels)
//        {
//            await using var ctx1 = _ctxFactory.Create;
//            try
//            {
//              //  await analysisService.UpdatePanels(null, ctx1, testSamplePanel.SamplePanelId);
//                testSamplePanel.Fault = false;
//                testSamplePanel.Exception = null;
//            }
//            catch (Exception ex)
//            {
//                testSamplePanel.Fault = true;
//                testSamplePanel.Exception = ex.ToString();
//                continue;
//            }

//            await ctx1.SaveChangesAsync();
//            analyzedRows++;
//        }

//        await ctx.SaveChangesAsync();

//        return analyzedRows;
//    }

//    public async Task EvaluateTestSamples(bool reCompareAll = false)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var testSamplePanels = await ctx.RegressionTestSamplePanels
//            .Include(sp => sp.RegressionSamplePanelAnalytes)
//            .ThenInclude(spa => spa.RegressionSamplePanelAnalytePropertyFailures)
//            .Where(sp => 
//                reCompareAll || sp.ReCompare)
//            .ToListAsync();

//        var spIds = testSamplePanels.Select(sp => sp.SamplePanelId);

//        var liveSamplePanels = await ctx.SamplePanels.AsNoTracking()
//            .Include(sp => sp.SamplePanelAnalytes)
//            .Where(sp => spIds.Contains(sp.Id))
//            .ToListAsync();

//        var testSamplePanelAnalytes = testSamplePanels.SelectMany(sp => sp.RegressionSamplePanelAnalytes).ToList();
//        var liveSamplePanelAnalytes = liveSamplePanels.SelectMany(sp => sp.SamplePanelAnalytes).ToList();

//        var analytePairs =
//            (from testAnalyte in testSamplePanelAnalytes
//                join liveAnalyte in liveSamplePanelAnalytes on testAnalyte.SamplePanelAnalyteId equals liveAnalyte
//                    .Id
//                select new { testAnalyte, liveAnalyte })
//            .ToList();

//        foreach (var pair in analytePairs)
//            ctx.RegressionSamplePanelAnalytePropertyFailures.RemoveRange(
//                pair.testAnalyte.RegressionSamplePanelAnalytePropertyFailures);

//        await ctx.SaveChangesAsync();
            
//        foreach (var pair in analytePairs)
//            pair.testAnalyte.CompareLiveSamplePanelAnalyteToArchive(pair.liveAnalyte);
            
//        await ctx.SaveChangesAsync();
//    }

//    #region MetrcCsv Regression

//    public async Task ArchiveCsvFiles(bool reArchiveAll = false)
//    {
//        await using var ctx = _ctxFactory.Create;

//        var whereClause = (reArchiveAll)
//            ? string.Empty
//            : "s.ReArchive = 1";

//        await ctx.Database.ExecuteSqlRawAsync(
//            @$"
//                    delete pf 
//                    from [test].[RegressionSampleMetrcCsvLineFailure] lf
//                    join [test].[RegressionSampleMetrcCsv] rsm on lf.RegressionSampleMetrcCsvId = rsm.Id
//                    join [test].[RegressionSample] s on rsm.RegressionSamplePanelId = s.Id
//                    {whereClause}
//                    ");

//        await ctx.Database.ExecuteSqlRawAsync(
//            @$"
//                    delete spa 
//                    from [test].[RegressionSampleMetrcCsv] rsm 
//                    join [test].[RegressionSample] s on rsm.RegressionSamplePanelId = s.Id
//                    {whereClause}
//                    ");

//        var reArchiveTestPanels = await ctx.RegressionTestSamplePanels
//            .Where(sp =>
//                reArchiveAll || sp.ReArchive)
//            .ToListAsync();

//        var sampleIds = reArchiveTestPanels.Select(tp => tp.SampleId).Distinct().ToList();

//        var csvReportsToArchive = await ctx.ReportFiles.AsNoTracking()
//            .Include(rp => rp.FileStorage)
//            .Where(rp => sampleIds.Contains(rp.SampleId.Value))
//            .ToListAsync();


//        foreach (var csv in csvReportsToArchive)
//        {
//            var file = _fileStorageService.GetFile(csv.FileStorage);
//            var newCsvArchive = new RegressionSampleMetrcCsv
//            {
//                Active = true,
//                ArchivedCsvFile = (file != null) ? RawDataFile.Decompress(file) : null,
//                RegressionSampleId = csv.SampleId.Value
//            };
//            ctx.Add(newCsvArchive);
//        }

//        await ctx.SaveChangesAsync();
//    }

//    public async Task EvaluateTestSampleCsvs(bool reCompareAll = false)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var testSamples = await ctx.RegressionSamples.AsNoTracking()
//            .Include(sp => sp.RegressionSampleMetrcCsvs)
//            .ThenInclude(rsm => rsm.RegressionSampleMetrcCsvLineFailures)
//            .Where(s =>
//                reCompareAll || s.ReCompare)
//            .ToListAsync();


//        foreach (var sample in testSamples)
//        {
//            foreach (var csv in sample.RegressionSampleMetrcCsvs)
//            {

//            }
//        }
            
//    }

//    #endregion
//}