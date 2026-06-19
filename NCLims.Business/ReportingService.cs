//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Threading.Tasks;
//using Ardalis.GuardClauses;
//using DocumentFormat.OpenXml.Bibliography;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.JSInterop;
//using NCLims.Business.FileStorage;
//using NCLims.Business.Reporters;
//using NCLims.Business.Reporters.Coa;
//using NCLims.Business.Reporters.Coa.Michigan;
//using NCLims.Business.Reporters.Coa.Ohio;
//using NCLims.Business.Reporters.MetrcCsv;
//using NCLims.Business.Reporters.MetrcCsv.Michigan;
//using NCLims.Business.Reporters.MetrcCsv.Ohio;
//using NCLims.Data;
//using NCLims.Data.Migrations;
//using NCLims.Models;
//using Serilog;

//namespace NCLims.Business;

//public class ReportingService
//{
//    private readonly NCLimsContextFactory _ctxFactory;
//    private readonly IUserDetailService _userDetailService;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly AzureFileStorageFolder _azureFileStorageFolder;
//    private readonly IReportQueueIndicatorService _reportQueueIndicatorService;
//    private readonly SecondaryCoAReporter _secondaryCoAReporter;
//    private readonly IJSRuntime _jsRuntime;

//    public ReportingService(
//        NCLimsContextFactory ctxFactory,
//        IUserDetailService userDetailService,
//        IFileStorageService fileStorageService,
//        AzureFileStorageFolder azureFileStorageFolder,
//        IReportQueueIndicatorService reportQueueIndicatorService,
//        SecondaryCoAReporter secondaryCoAReporter,
//        IJSRuntime jsRuntime)
//    {
//        _ctxFactory = ctxFactory;
//        _userDetailService = userDetailService;
//        _fileStorageService = fileStorageService;
//        _azureFileStorageFolder = azureFileStorageFolder;
//        _reportQueueIndicatorService = reportQueueIndicatorService;
//        _secondaryCoAReporter = secondaryCoAReporter;
//        _jsRuntime = jsRuntime;
//    }

//    public async Task ReportOnSample(int sampleId, int userId, IEnumerable<int> selectedPanelIds, DateTime reportedOn)
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            var sampleGraph = new SampleGraph(_userDetailService);
//            await sampleGraph.GetSample(sampleId, ctx);
//            await sampleGraph.GetReportingBranch(ctx);
//            var sample = sampleGraph.Sample;
//            var stateAbbrev = sampleGraph.State.Abbreviation;

//            // Process CSV
//            CsvReporter csvReporter = stateAbbrev switch
//            {
//                "OH" => OHCsvReporter.Create(sampleGraph),
//                "MI" => MICsvReporter.Create(sampleGraph),
//                _ => throw new InvalidOperationException($"Unknown state: {stateAbbrev}")
//            };

//            var lab = await ctx.Samples.Where(x => x.Id == sampleId).Include(x => x.Lab).Select(x => x.Lab).SingleAsync();
//            string folderpath = Path.Combine(lab.Slug, _azureFileStorageFolder.SampleReportFolder);

//            var panelsToReportOn = csvReporter.PanelsToReportOn(ctx, sampleGraph, selectedPanelIds).ToList();
//            var csvContents = csvReporter.ProcessCsv(panelsToReportOn);
//            var csvReportFile = ToReportFile(sampleGraph, csvContents, ".csv", ReportType.MetrcCsv, FileContentType.CompressedText);
//            var fileStorage = _fileStorageService.SaveFile(folderpath, csvReportFile.FileName, csvContents);
//            csvReportFile.FileStorage = fileStorage;
//            await ctx.ReportFiles.AddAsync(csvReportFile);

//            panelsToReportOn = panelsToReportOn.Where(p => p.Id != 0).ToList(); // ignore invalid sample panels

//            var csvReportHistories = CreateReportHistories(
//                panelsToReportOn,
//                csvReportFile,
//                userId,
//                reportedOn);
//            await ctx.ReportHistory.AddRangeAsync(csvReportHistories);

//            // Process CoA
//            var coaContents = await ProcessCoa(sample, sampleGraph, panelsToReportOn);

//            var coAReportFile = ToReportFile(sampleGraph, coaContents, ".pdf", ReportType.CoA, FileContentType.Binary);
//            var coAFileStorage = _fileStorageService.SaveFile(folderpath, coAReportFile.FileName, coaContents);
//            coAReportFile.FileStorage = coAFileStorage;
//            await ctx.ReportFiles.AddAsync(coAReportFile);

//            _reportQueueIndicatorService.SetReportInQueue(lab.Id);

//            var coAReportHistories = CreateReportHistories(
//                panelsToReportOn,
//                coAReportFile,
//                userId,
//                reportedOn);
//            await ctx.ReportHistory.AddRangeAsync(coAReportHistories);
//            try
//            {
//                await ctx.SaveChangesAsync();
//                var uncompressedCsv = RawDataFile.Decompress(csvContents);
//                await _jsRuntime.InvokeVoidAsync("BlazorDownloadFile", csvReportFile.FileName, "application/octet-stream", uncompressedCsv);
//                await _jsRuntime.InvokeVoidAsync("BlazorDownloadFile", coAReportFile.FileName, "application/octet-stream", coaContents);
//            }
//            catch (Exception ex)
//            {
//                _fileStorageService.DeleteFile(fileStorage);
//                _fileStorageService.DeleteFile(coAFileStorage);
//            }
//        }
//        catch (Exception ex)
//        {
//            Log.Error(ex, "ReportOnSample");
//            throw;
//        }
//    }

//    public IEnumerable<ReportHistory> CreateReportHistories(
//        IEnumerable<SamplePanel> panelsToReportOn,
//        ReportFile reportFile,
//        int userId,
//        DateTime reportedOn)
//    {
//        var histories = panelsToReportOn
//            .Select(sp => new ReportHistory
//            {
//                ApplicationUserId = userId,
//                Active = true,
//                ReportFile = reportFile,
//                SamplePanel = sp,
//                ReportedOn = reportedOn,
//            });
//        return histories;
//    }

//    private async Task<byte[]> ProcessCoa(Sample sample, SampleGraph sampleGraph,
//        List<SamplePanel> panelsToReportOn)
//    {
//        try
//        {
//            byte[] contents;

//            var state = sampleGraph.State.Abbreviation;
//            var coaResourcePath =
//                $"NCLims.App.Resources.{sample.Manifest.ClientStateLicense.Client.Lab.MarijuanaCoAUnc}";
//            var isPlant = sampleGraph.ItemType.Name == "Plant";

//            var assembly = Assembly.GetEntryAssembly();
//            Guard.Against.Null(assembly, nameof(assembly));
//            await using var resourceStream =
//                assembly.GetManifestResourceStream(coaResourcePath);
//            Guard.Against.Null(resourceStream, nameof(resourceStream));

//            CoAReporter reporter = state switch
//            {
//                "OH" => OHCoAReporter.Create(_fileStorageService, isPlant),
//                "MI" => MICoAReporter.Create(_fileStorageService, isPlant),
//                _ => throw new InvalidOperationException($"Unknown state: {state}")
//            };

//            contents = reporter.ProcessCoA(
//                sampleGraph,
//                resourceStream,
//                panelsToReportOn);
//            return contents;
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    private static ReportFile ToReportFile(
//        ISampleGraph sampleGraph,
//        byte[] contents,
//        string extension,
//        ReportType reportType,
//        FileContentType fileContentType)
//    {
//        var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
//        var sample = sampleGraph.Sample;
//        var fileName = $"{sample.LabSampleNr}_{sampleGraph.Client.PreferredName}_{now}" + extension;
//        var reportFile = new ReportFile
//        {
//            Active = true,
//            DestinationFolder = sampleGraph.Lab.ReportUnc,
//            //FileContents = contents,
//            FileName = fileName,
//            SampleId = sample.Id,
//            FiledOn = DateTime.Now,
//            FileContentType = fileContentType,
//            ReportType = reportType
//        };
//        return reportFile;
//    }

//    public async Task ProcessSecondaryCoa(int sampleId, IEnumerable<int> selectedPanelIds)
//    {
//        await using var ctx = _ctxFactory.Create;
//        var sampleGraph = new SampleGraph(_userDetailService);
//        await sampleGraph.GetSample(sampleId, ctx);
//        await sampleGraph.GetReportingBranch(ctx);
//        var panelsToReportOn = sampleGraph.Sample.SamplePanels
//            .Where(sp => selectedPanelIds.Contains(sp.Id))
//            .ToList();
//        var bytes = _secondaryCoAReporter.ProcessCoa(sampleGraph, panelsToReportOn);
//        var extension = ".pdf";
//        var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
//        var fileName = $"{sampleGraph.Sample.LabSampleNr}_{sampleGraph.Client.PreferredName}_{now}_C15" + extension;
//        await _jsRuntime.InvokeVoidAsync("BlazorDownloadFile", fileName, "application/octet-stream", bytes);
//    }
//}

