//using JetBrains.Annotations;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business;
//using NCLims.Business.FileParsers;
//using NCLims.Business.FileStorage;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.DTOs;
//using NCLims.Models.Enums;
//using NCLims.Utilities.HmacAuthentication;
//using Serilog;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics.CodeAnalysis;
//using System.Globalization;
//using System.IO;
//using System.Linq;
//using System.Net;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Transactions;

//namespace NCLims.App.Controllers;

//[Route("api/filer")]
//[Authorize(AuthenticationSchemes = HmacAuthenticationDefaults.AuthenticationScheme)]
//[Produces("application/json")]
//public class FilerController : BaseController
//{
//    private readonly AzureFileStorageFolder _azureFileStorageFolder;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly IReportQueueIndicatorService _reportQueueIndicatorService;
//    private readonly RawDataService _rawDataService;
// //   private readonly AnalysisService _analysisService;
//    private readonly SampleService _sampleService;

//    public FilerController(
//        NCLimsContextFactory ctxFactory,
//        AzureFileStorageFolder azureFileStorageFolder,
//        IFileStorageService fileStorageService,
//        RawDataService rawDataService,
//  //      AnalysisService analysisService,
//        IReportQueueIndicatorService reportQueueIndicatorService,
//        SampleService sampleService) : base(ctxFactory)
//    {
//        _azureFileStorageFolder = azureFileStorageFolder;
//        _fileStorageService = fileStorageService;
//        _rawDataService = rawDataService;
//   //     _analysisService = analysisService;
//        _reportQueueIndicatorService = reportQueueIndicatorService;
//        _sampleService = sampleService;
//    }

//    [HttpGet("GetInstrumentTypes")]
//    public async Task<IActionResult> GetInstrumentTypes()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            var instrumentTypes = await ctx.InstrumentTypes
//                .Where(inst =>
//                    inst.LabId == Lab.Id
//                    && inst.Lab.LabToken == LabToken).ToInstrumentTypeDTO().ToListAsync();
//            return Ok(instrumentTypes);
//        }
//        catch (Exception ex)
//        {
//            return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//        }
//    }

//    [HttpPost("SaveSampleImage")]
//    public async Task<IActionResult> SaveSampleImage([FromBody]
//        SampleFileStorageDto sampleFileStorage)
//    {
//        try
//        {
//            var fileNameOnly = Path.GetFileNameWithoutExtension(sampleFileStorage.FileName);
//            var extension = Path.GetExtension(sampleFileStorage.FileName);

//            if (string.IsNullOrWhiteSpace(extension))
//                throw new FileLoadException($"{sampleFileStorage.FileName} is not a Sample Image file.");

//            if (!extension.Equals(".jpg", StringComparison.InvariantCultureIgnoreCase))
//                throw new FileLoadException($"{sampleFileStorage.FileName} is not a Sample Image file.");

//            var sampleNameFields = fileNameOnly.Split('_', StringSplitOptions.RemoveEmptyEntries);
//            if (sampleNameFields.Length != 2)
//                throw new FileLoadException($"Malformed file name {fileNameOnly}");

//            if (!sampleNameFields[1].Equals("IMG"))
//                throw new FileLoadException($"Malformed file name {fileNameOnly}");

//            var sampleNameString = sampleNameFields[0];

//            if (!int.TryParse(sampleNameString, out var sampleNr))
//                throw new FileLoadException(
//                    $"Sample image filename {sampleFileStorage.FileName} has a non-numeric Sample Number.");

//            await using var ctx = _ctxFactory.Create;

//            var sample = await ctx.Samples
//                .Where(s =>
//                    s.LabSampleNr == sampleNr
//                    && s.LabId == Lab.Id)
//                .Include(x => x.FileStorage)
//                .SingleOrDefaultAsync();

//            if (sample is null)
//                throw new FileLoadException($"Sample with sample number {sampleNr} does not exist.");

//            var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.SampleFolder);
//            var fileStorage = _fileStorageService.SaveFile(folderpath, sampleFileStorage.FileName,
//                sampleFileStorage.FileContent);

//            try
//            {
//                if (sample.FileStorage == null)
//                {
//                    sample.FileStorage = fileStorage;
//                }
//                else
//                {
//                    _fileStorageService.DeleteFile(sample.FileStorage);
//                    sample.FileStorage.FileName = fileStorage.FileName;
//                    sample.FileStorage.NewFileName = fileStorage.NewFileName;
//                    sample.FileStorage.FolderPath = fileStorage.FolderPath;
//                    sample.FileStorage.FileModifiedOn = DateTime.UtcNow;
//                }
//                await ctx.SaveChangesAsync();
//                await SetReportQueueTaskFlagIfPendingReports(ctx);
//                return Ok(true);
//            }
//            catch (Exception ex)
//            {
//                try
//                {
//                    _fileStorageService.DeleteFile(fileStorage);
//                }
//                catch (Exception ex1)
//                {
//                    // Ignore
//                }
//                return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//            }
//        }
//        catch (Exception ex)
//        {
//            return ExceptionResponse(HttpStatusCode.BadRequest, ex);
//        }
//    }


//    [HttpGet("GetReportFile")]
//    public async Task<IActionResult> GetReportFile()
//    {
//        var filerIp = Request.HttpContext.Connection.RemoteIpAddress;

//        try
//        {
//            //            if (_reportQueueIndicatorService.AreReportsInQueue(Lab.Id))
//            if (true)
//            {
//                await using var ctx = _ctxFactory.Create;

//                var reportFiles = await ctx.ReportFiles
//                    .Where(rf =>
//                        rf.Sample.Manifest.ClientStateLicense.Client.LabId == Lab.Id
//                        && !rf.Downloaded)
//                    .OrderByDescending(rf => rf.Id).ToReportFileDTO()
//                    .ToListAsync();

//                if (!reportFiles.Any())
//                    return Ok();

//                //               if (reportFiles.Count() > 1) _reportQueueIndicatorService.SetReportInQueue(Lab.Id);

//                var fileNames = reportFiles.Any()
//                    ? reportFiles.Select(rf => rf.FileName + " " + rf.NewFileName)
//                                 .Aggregate((result, item) => $"{result}, {item}")
//                    : "No files";

//                var reportFile = reportFiles.FirstOrDefault();

//                if (reportFile == null) return Ok(reportFile);

//                reportFile.FileContents = _fileStorageService.GetFile(
//                    new FileStorage
//                    {
//                        FolderPath = reportFile.FolderPath,
//                        NewFileName = reportFile.NewFileName
//                    });

//                return Ok(reportFile);
//            }
//        }
//        catch (Exception ex)
//        {
//            Log.Logger.Error(ex, $"While polling report file queue, lab {Lab.Slug} from IP {filerIp}");
//            return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//        }
//    }

//    private bool LogFiler()
//    {
//        var filerEnv = Environment.GetEnvironmentVariable("LogFiler");
//        return (filerEnv != null && filerEnv.Equals("true", StringComparison.InvariantCultureIgnoreCase));
//    }

//    [HttpPost("FileDownloaded")]
//    public async Task<IActionResult> FileDownloaded([FromBody] int reportFileId)
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var reportFile = await ctx.ReportFiles
//                .Where(rf =>
//                    (rf.Sample.Manifest.ClientStateLicense.Client.LabId == Lab.Id || rf.Manifest.ClientStateLicense.Client.LabId == Lab.Id)
//                    && (rf.Sample.Manifest.ClientStateLicense.Client.Lab.LabToken == LabToken || rf.Manifest.ClientStateLicense.Client.Lab.LabToken == LabToken)
//                    && rf.Id == reportFileId)
//                .SingleAsync();
//            reportFile.Downloaded = true;
//            reportFile.DownloadedOn = DateTime.UtcNow;
//            await ctx.SaveChangesAsync();

//            //           await SetReportQueueTaskFlagIfPendingReports(ctx);

//            return Ok(true);
//        }
//        catch (Exception ex)
//        {
//            return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//        }
//    }

//    private async Task SetReportQueueTaskFlagIfPendingReports(NCLimsContext ctx)
//    {
//        var morePendingReports = await ctx.ReportFiles.AnyAsync(rf =>
//            rf.Sample.Manifest.ClientStateLicense.Client.LabId == Lab.Id
//            && !rf.Downloaded);

//        if (morePendingReports)
//            _reportQueueIndicatorService.SetReportInQueue(Lab.Id);
//    }

//    [HttpPost("ParseRawDataFile")]
//    public async Task<IActionResult> ParseRawDataFile(IFormCollection formdata)
//    {
//        using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
//        {
//            try
//            {
//                var formFile = formdata.Files.FirstOrDefault();
//                byte[] bytes = null;

//                if (formFile != null)
//                {
//                    await using var stream = new MemoryStream();
//                    await formFile.CopyToAsync(stream);
//                    bytes = stream.ToArray();
//                }

//                var ncFileInfo = new NcFileInfo(formdata);

//                await using var ctx = _ctxFactory.Create;

//                var instrumentFileParser = (ncFileInfo.FileExtension.Equals(".csv"))
//                    ? InstrumentFileParserType.GroupFile
//                    : ncFileInfo.InstrumentFileParser;

//                switch (ncFileInfo.InstrumentFileParser)
//                {
//                    case InstrumentFileParserType.ThreeMPetrifilm:
//                        instrumentFileParser = InstrumentFileParserType.ThreeMPetrifilm;
//                        break;

//                    case InstrumentFileParserType.Nitrogen:
//                        instrumentFileParser = InstrumentFileParserType.Nitrogen;
//                        break;

//                    case InstrumentFileParserType.Sulfur:
//                        instrumentFileParser = InstrumentFileParserType.Sulfur;
//                        break;

//                    case InstrumentFileParserType.Elemental:
//                        instrumentFileParser = InstrumentFileParserType.Elemental;
//                        break;
//                }

//                var fileParser = RawDataFileParser.Create(instrumentFileParser);

//                var replicateFileInfo = fileParser.ParseFileInfo(ncFileInfo.FileText);

//                var moveToQcFolder = false;

//                switch (instrumentFileParser)
//                {
//                    case InstrumentFileParserType.ThreeMPetrifilm:

//                        moveToQcFolder = await ProcessPetrifilmInstrumentType(replicateFileInfo.ReplicateRecords, ctx, ncFileInfo, bytes);

//                        scope.Complete();

//                        return Ok(moveToQcFolder);

//                    case InstrumentFileParserType.Sulfur:
//                    case InstrumentFileParserType.Nitrogen:
//                        try
//                        {
//                            foreach (var rec in replicateFileInfo.CSVRecords)
//                            {
//                                var sampleInfo = await ctx.Samples
//                                        .Where(s => s.LabId == Lab.Id
//                                                    && s.Lab.LabToken == LabToken
//                                                    && s.LabSampleNr == rec.SampleNr)
//                                        .Select(x => new { x.Id, x.ServingUnit })
//                                        .SingleOrDefaultAsync();

//                                ncFileInfo.SampleId = sampleInfo?.Id;

//                                if (ncFileInfo.SampleId is null || ncFileInfo.SampleId == 0)
//                                    throw new RawDataFileException(
//                                        $"No sample or batch found for file: {ncFileInfo.FileName} with Sample Name " +
//                                        $"'{replicateFileInfo.LabSampleNr}' " +
//                                        $"or Batch Number '{replicateFileInfo.LabBatchNr}'.");

//                                var rawFile = new RawDataFile
//                                {
//                                    Active = true,
//                                    FileCreatedOn = ncFileInfo.FileCreationTime ?? DateTime.Now,
//                                    FullFilePath = ncFileInfo.FilePath,
//                                    InstrumentTypeId = ncFileInfo.InstrumentTypeId,
//                                    SampleId = ncFileInfo.SampleId.Value,
//                                    ImportedOn = DateTime.Now,
//                                    AcquiredOn = rec.AcquiredOn,
//                                    WetWeightG = rec.SampleWeight,
//                                    LabSampleNr = rec.SampleNr,
//                                    InstrumentFileType = RawDataFile.InstrumentFileTypes.Replicate
//                                };

//                                FileStorage filestorage = null;
//                                try
//                                {
//                                    var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.RawDataFileFolder);
//                                    var fileText = ncFileInfo.FileText;
//                                    var fileBytes = System.Text.Encoding.UTF8.GetBytes(fileText);

//                                    filestorage = _fileStorageService.SaveFile(folderpath, ncFileInfo.FileName, fileBytes);
//                                    rawFile.FileStorage = filestorage;
//                                    await ctx.RawDataFiles.AddAsync(rawFile);
//                                    await ctx.SaveChangesAsync();

//                                    await _rawDataService.ProcessRawCSVDataFiles(new CancellationToken(), rec.SampleNr);

//                                    await _rawDataService.ProcessRawResultsFiles(new List<int> { ncFileInfo.SampleId.Value },
//                                        new CancellationToken());

//                                    using (var ctxNew = _ctxFactory.Create)
//                                    {
//                            //            await _analysisService.UpdatePanels(ncFileInfo.SampleId, ctxNew);
//                                        await ctxNew.SaveChangesAsync();                                       
//                                    }

//                                }
//                                catch (Exception ex)
//                                {
//                                    if (filestorage != null)
//                                        _fileStorageService.DeleteFile(filestorage);

//                                    return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//                                }
//                            }

//                            moveToQcFolder = false;
//                            scope.Complete();
//                            return Ok(moveToQcFolder);
//                        }
//                        catch(Exception ex)
//                        {
//                            return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//                        }
//                        // TODO: Remove - redundanct
//                    //case InstrumentFileParserType.Sulfur:
//                    //case InstrumentFileParserType.Nitrogen:
//                    //    try
//                    //    {
//                    //        foreach (var rec in replicateFileInfo.CSVRecords)
//                    //        {
//                    //            var sampleInfo = await ctx.Samples
//                    //                    .Where(s => s.LabId == Lab.Id
//                    //                                && s.Lab.LabToken == LabToken
//                    //                                && s.LabSampleNr == rec.SampleNr)
//                    //                    .Select(x => new { x.Id, x.ServingUnit })
//                    //                    .SingleOrDefaultAsync();

//                    //            ncFileInfo.SampleId = sampleInfo?.Id;

//                    //            if (ncFileInfo.SampleId is null || ncFileInfo.SampleId == 0)
//                    //                throw new RawDataFileException(
//                    //                    $"No sample or batch found for file: {ncFileInfo.FileName} with Sample Name " +
//                    //                    $"'{replicateFileInfo.LabSampleNr}' " +
//                    //                    $"or Batch Number '{replicateFileInfo.LabBatchNr}'.");

//                    //            var rawFile = new RawDataFile
//                    //            {
//                    //                Active = true,
//                    //                FileCreatedOn = ncFileInfo.FileCreationTime ?? DateTime.Now,
//                    //                FullFilePath = ncFileInfo.FilePath,
//                    //                InstrumentTypeId = ncFileInfo.InstrumentTypeId,
//                    //                SampleId = ncFileInfo.SampleId.Value,
//                    //                ImportedOn = DateTime.Now,
//                    //                AcquiredOn = rec.AcquiredOn,
//                    //                WetWeightG = rec.SampleWeight,
//                    //                LabSampleNr = rec.SampleNr,
//                    //                InstrumentFileType = RawDataFile.InstrumentFileTypes.Replicate
//                    //            };

//                    //            FileStorage filestorage = null;
//                    //            try
//                    //            {
//                    //                var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.RawDataFileFolder);
//                    //                var fileText = ncFileInfo.FileText;
//                    //                var fileBytes = System.Text.Encoding.UTF8.GetBytes(fileText);

//                    //                filestorage = _fileStorageService.SaveFile(folderpath, ncFileInfo.FileName, fileBytes);
//                    //                rawFile.FileStorage = filestorage;
//                    //                await ctx.RawDataFiles.AddAsync(rawFile);
//                    //                await ctx.SaveChangesAsync();

//                    //                await _rawDataService.ProcessRawCSVDataFiles(new CancellationToken(), rec.SampleNr);

//                    //                await _rawDataService.ProcessRawResultsFiles(new List<int> { ncFileInfo.SampleId.Value },
//                    //                    new CancellationToken());

//                    //                using (var ctxNew = _ctxFactory.Create)
//                    //                {
//                    //                    await _analysisService.UpdatePanels(ncFileInfo.SampleId, ctxNew);
//                    //                    await ctxNew.SaveChangesAsync();
//                    //                    await _sampleService.ManageEarlyStartStateFlags(ncFileInfo.SampleId.Value);
//                    //                }

//                    //            }
//                    //            catch (Exception ex)
//                    //            {
//                    //                if (filestorage != null)
//                    //                    _fileStorageService.DeleteFile(filestorage);

//                    //                return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//                    //            }
//                    //        }

//                        //    moveToQcFolder = false;
//                        //    scope.Complete();
//                        //    return Ok(moveToQcFolder);
//                        //}
//                        //catch(Exception ex)
//                        //{
//                        //    return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//                        //}

//                    default:

//                        if (replicateFileInfo.InstrumentFileType == RawDataFile.InstrumentFileTypes.Replicate)
//                        {
//                            var sampleInfo = await ctx.Samples
//                                .Where(s => s.LabId == Lab.Id
//                                            && s.Lab.LabToken == LabToken
//                                            && s.LabSampleNr == replicateFileInfo.LabSampleNr)
//                                .Select(x => new { x.Id, x.ServingUnit })
//                                .SingleOrDefaultAsync();

//                            ncFileInfo.SampleId = sampleInfo?.Id;

//                            if (ncFileInfo.SampleId is null || ncFileInfo.SampleId == 0)
//                                throw new RawDataFileException(
//                                    $"No sample or batch found for file: {ncFileInfo.FileName} with Sample Name " +
//                                    $"'{replicateFileInfo.LabSampleNr}' " +
//                                    $"or Batch Number '{replicateFileInfo.LabBatchNr}'.");


//                            var volumeRelatedSampleUnits = new[]
//                            {
//                                 SampleServingUnit.FlOz, SampleServingUnit.Liters, SampleServingUnit.Milliliters
//                            };

//                            if (volumeRelatedSampleUnits.Contains(sampleInfo.ServingUnit) &&
//                                replicateFileInfo.ProductVolumeUL is null)
//                                throw new RawDataFileException(
//                                    $"Sample {replicateFileInfo.LabSampleNr} has volume based ServingUnits but no ProductVolumeUl.");

//                        }

//                        var rawfile = new RawDataFile
//                        {
//                            Active = true,
//                            FileCreatedOn = ncFileInfo.FileCreationTime ?? DateTime.Now,
//                            FullFilePath = ncFileInfo.FilePath,
//                            InstrumentTypeId = ncFileInfo.InstrumentTypeId,
//                            //ZippedFile = RawDataFile.Compress(fileContent),
//                            SampleId = ncFileInfo.SampleId.Value,
//                            ImportedOn = DateTime.Now,
//                            AcquiredOn = replicateFileInfo.AcquiredOn,
//                            ExtractionVolumeL = replicateFileInfo.SampleVolumeL,
//                            InjectionVolumeUl = replicateFileInfo.InjectionVolumeUl,
//                            FinalDilutionFactor = replicateFileInfo.DilutionFactor,
//                            WetWeightG = replicateFileInfo.SampleWeightG,
//                            ProductVolumeUl = replicateFileInfo.ProductVolumeUL,
//                            ReplicateNumber = replicateFileInfo.ReplicateNumber,
//                            InstrumentFileType = replicateFileInfo.InstrumentFileType,
//                            LabSampleNr = replicateFileInfo.LabSampleNr.Value,
//                            SampleNameSuffix = replicateFileInfo.SampleSuffix
//                        };

//                        FileStorage fileStorage = null;
//                        try
//                        {
//                            var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.RawDataFileFolder);
//                            var fileText = ncFileInfo.FileText;
//                            var fileBytes = System.Text.Encoding.UTF8.GetBytes(fileText);

//                            fileStorage = _fileStorageService.SaveFile(folderpath, ncFileInfo.FileName, fileBytes);
//                            rawfile.FileStorage = fileStorage;
//                            await ctx.RawDataFiles.AddAsync(rawfile);
//                            await ctx.SaveChangesAsync();

//                            await _rawDataService.ProcessRawDataFiles(new CancellationToken());

//                            await _rawDataService.ProcessRawResultsFiles(new List<int> { ncFileInfo.SampleId.Value },
//                                new CancellationToken());

//                            using (var ctxNew = _ctxFactory.Create)
//                            {
//                             //   await _analysisService.UpdatePanels(ncFileInfo.SampleId, ctxNew);
//                                await ctxNew.SaveChangesAsync();
//                                await _sampleService.ManageEarlyStartStateFlags(ncFileInfo.SampleId.Value);
//                                await SetReportQueueTaskFlagIfPendingReports(ctx);
//                            }

//                            moveToQcFolder = false;
//                            scope.Complete();
//                            return Ok(moveToQcFolder);
//                        }
//                        catch (Exception ex)
//                        {
//                            if (fileStorage != null)
//                                _fileStorageService.DeleteFile(fileStorage);

//                            return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//                        }

//                        break;
//                }
//            }
//            catch (Exception ex)
//            {
//                return ExceptionResponse(HttpStatusCode.BadRequest, ex);
//            }
//        }
//    }

//    [HttpPost("ParseExcelDataFile")]
//    public async Task<IActionResult> ParseExcelDataFile(IFormCollection formdata)
//    {
//        try
//        {
//            var formFile = formdata.Files.FirstOrDefault();
//            byte[] bytes = null;

//            if (formFile != null)
//            {
//                await using var stream = new MemoryStream();
//                await formFile.CopyToAsync(stream);
//                bytes = stream.ToArray();
//            }

//            var ncFileInfo = new NcFileInfo(formdata);

//            await using var ctx = _ctxFactory.Create;

//            var instrumentFileParser = ncFileInfo.InstrumentFileParser;
//            var moistureOvenList = MoistureOvenParser.ParseFile(bytes);
//            var errors = ValidateMoistureData(moistureOvenList);

//            if (errors.Any())
//                throw new Exception(string.Join(", ", errors));

//            var sampleNrs = moistureOvenList.Select(m => m.SampleNr).ToList();

//            var samplePanelAnalytesToUpdate = ctx.SamplePanelAnalytes
//                .Include(s => s.SamplePanel)
//                .Include(s => s.Analyte)
//                .Where(spa =>
//                    spa.Analyte.Cas == "MOICON"
//                    && sampleNrs.Contains(spa.SamplePanel.Sample.LabSampleNr)
//                    && spa.SamplePanel.Sample.LabId == Lab.Id)
//                .Select(samplePanelAnalyte => new { samplePanelAnalyte, samplePanelAnalyte.SamplePanel, samplePanelAnalyte.SamplePanel.Sample.Id, samplePanelAnalyte.SamplePanel.Sample.LabSampleNr });

//            var sampleIds = samplePanelAnalytesToUpdate.Select(m => m.Id).ToList();

//            foreach (var sample in moistureOvenList)
//            {
//                var existingSampleAnalyte = samplePanelAnalytesToUpdate
//                    .Single(a =>
//                        a.LabSampleNr == sample.SampleNr
//                        && a.SamplePanel.Sample.LabId == Lab.Id);

//                if (existingSampleAnalyte == null) continue;
//                existingSampleAnalyte.samplePanelAnalyte.ManualResult = Convert.ToDouble(sample.MoisturePercent);
//                existingSampleAnalyte.SamplePanel.AcquiredOn = sample.TestDate;
//            }

//            FileStorage fileStorage = null;

//            try
//            {
//                var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.RawDataFileFolder);
//                fileStorage = _fileStorageService.SaveFile(folderpath, ncFileInfo.FileName, bytes);

//                var rawfile = new RawDataFile
//                {
//                    Active = true,
//                    FileCreatedOn = ncFileInfo.FileCreationTime ?? DateTime.Now,
//                    FullFilePath = ncFileInfo.FilePath,
//                    InstrumentTypeId = ncFileInfo.InstrumentTypeId,
//                    //ZippedFile = RawDataFile.Compress(fileContent),
//                    ImportedOn = DateTime.Now
//                };

//                rawfile.FileStorage = fileStorage;
//                await ctx.RawDataFiles.AddAsync(rawfile);

//                await ctx.SaveChangesAsync();

//                foreach (var id in sampleIds)
//                {
//                    using (var ctxNew = _ctxFactory.Create)
//                    {
//                     //   await _analysisService.UpdatePanels(id, ctxNew);
//                        await ctxNew.SaveChangesAsync();
//                        await _sampleService.ManageEarlyStartStateFlags(id);
//                    }
//                }

//                var moveToQcFolder = false;
//                return Ok(moveToQcFolder);
//            }
//            catch (Exception ex)
//            {
//                if (fileStorage != null)
//                    _fileStorageService.DeleteFile(fileStorage);

//                return ExceptionResponse(HttpStatusCode.InternalServerError, ex);
//            }
//        }
//        catch (Exception ex)
//        {
//            return ExceptionResponse(HttpStatusCode.BadRequest, ex);
//        }
//    }

//    protected async Task<bool> ProcessPetrifilmInstrumentType(List<ReplicateRecord> petrifilmList, NCLimsContext ctx, NcFileInfo ncFileInfo, byte[] bytes)
//    {
//        var sampleNrs = petrifilmList.Select(m => m.SampleNr).ToList();
//        var analytes = petrifilmList.Select(m => m.Analytes).First().Select(a => a.Key.ToLower()).ToList();

//        var samplePanelAnalytesToUpdate = ctx.SamplePanelAnalytes
//            .Include(s => s.SamplePanel)
//            .Include(s => s.Analyte)
//            .ThenInclude(s => s.InstrumentTypeAnalytes)
//            .Where(spa =>
//                spa.Analyte.InstrumentTypeAnalytes.Any(ita => analytes.Contains(ita.AnalyteAlias.ToLower()))
//                && sampleNrs.Contains(spa.SamplePanel.Sample.LabSampleNr)
//                && spa.SamplePanel.Sample.LabId == Lab.Id)
//            .Select(samplePanelAnalyte => new { samplePanelAnalyte, samplePanelAnalyte.SamplePanel, samplePanelAnalyte.SamplePanel.Sample.Id, samplePanelAnalyte.SamplePanel.Sample.LabSampleNr, samplePanelAnalyte.Analyte.Cas, samplePanelAnalyte.Analyte.InstrumentTypeAnalytes });

//        var sampleIds = samplePanelAnalytesToUpdate.Select(m => m.Id).ToList();

//        foreach (var sample in petrifilmList)
//        {
//            var existingSampleAnalytes = samplePanelAnalytesToUpdate
//                .Where(a =>
//                    a.LabSampleNr == sample.SampleNr
//                    && a.SamplePanel.Sample.LabId == Lab.Id).ToList();

//            if (!existingSampleAnalytes.Any()) continue;

//            foreach (var existingSampleAnalyte in existingSampleAnalytes)
//            {
//                var sampleAnalayte = sample.Analytes
//                    .SingleOrDefault(a => existingSampleAnalyte.InstrumentTypeAnalytes
//                        .Any(ita => ita.AnalyteAlias.Equals(a.Key, StringComparison.InvariantCultureIgnoreCase)));

//                if (sampleAnalayte != null)
//                {
//                    existingSampleAnalyte.samplePanelAnalyte.ManualResult = sampleAnalayte.Value;
//                }
//            }
//        }

//        FileStorage fileStorage = null;

//        try
//        {
//            var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.RawDataFileFolder);
//            fileStorage = _fileStorageService.SaveFile(folderpath, ncFileInfo.FileName, bytes);

//            var rawfile = new RawDataFile
//            {
//                Active = true,
//                FileCreatedOn = ncFileInfo.FileCreationTime ?? DateTime.Now,
//                FullFilePath = ncFileInfo.FilePath,
//                InstrumentTypeId = ncFileInfo.InstrumentTypeId,
//                //ZippedFile = RawDataFile.Compress(fileContent),
//                ImportedOn = DateTime.Now
//            };

//            rawfile.FileStorage = fileStorage;
//            await ctx.RawDataFiles.AddAsync(rawfile);

//            await ctx.SaveChangesAsync();

//            foreach (var id in sampleIds)
//            {
//                using (var ctxNew = _ctxFactory.Create)
//                {
//                 //   await _analysisService.UpdatePanels(id, ctxNew);
//                    await ctxNew.SaveChangesAsync();
//                    await _sampleService.ManageEarlyStartStateFlags(id);
//                }
//            }

//            var moveToQcFolder = false;
//            return moveToQcFolder;
//        }
//        catch (Exception ex)
//        {
//            if (fileStorage != null)
//                _fileStorageService.DeleteFile(fileStorage);

//            throw;
//        }
//    }
//    protected List<string> ValidateMoistureData(List<MoistureOvenModel> moistureList)
//    {
//        using var ctx = _ctxFactory.Create;
//        var sampleNrs = moistureList.Select(m => m.SampleNr).ToList();

//        var duplicateSampleErrorMessages =
//            moistureList.GroupBy(x => x.SampleNr)
//               .SelectMany(grp => grp.Skip(1)).Select(s => $"Sample {s.SampleNr} is duplicated in file.").ToList();

//        if (duplicateSampleErrorMessages.Any())
//            return duplicateSampleErrorMessages;

//        var samplPanelAnalytes = (from spa in ctx.SamplePanelAnalytes
//                                  join sp in ctx.SamplePanels on spa.SamplePanelId equals sp.Id
//                                  join s in ctx.Samples on sp.SampleId equals s.Id
//                                  join a in ctx.Analytes on spa.AnalyteId equals a.Id
//                                  where sampleNrs.Contains(s.LabSampleNr)
//                                        && a.Cas == "MOICON"
//                                        && s.LabId == Lab.Id
//                                  select new { spa.AnalyteId, spa.SamplePanelId, s.LabSampleNr });

//        var missingSamplePanelAnalyteErrorMessages = moistureList
//            .Where(m => !samplPanelAnalytes.Any(spa => spa.LabSampleNr == m.SampleNr))
//            .Select(s => $"Sample {s.SampleNr} is missing panel analyte")
//            .ToList();

//        return missingSamplePanelAnalyteErrorMessages;
//    }
//}

//public class NcFileInfo
//{
//    public NcFileInfo([NotNull] IFormCollection formdata)
//    {
//        if (formdata == null) throw new ArgumentNullException(nameof(formdata));

//        formdata.TryGetValue("FileText", out var fileText);
//        formdata.TryGetValue("FilePath", out var filePath);
//        formdata.TryGetValue("InstrumentTypeId", out var instrumentTypeId);
//        formdata.TryGetValue("FileExtension", out var fileExtension);
//        formdata.TryGetValue("InstrumentFileParser", out var instFileParser);
//        formdata.TryGetValue("FileName", out var fileName);
//        formdata.TryGetValue("FileCreationTime", out var creationTime);
//        Enum.TryParse(instFileParser, out InstrumentFileParserType iFileParser);

//        FileText = fileText;
//        FilePath = filePath;
//        InstrumentTypeId = Convert.ToInt32(instrumentTypeId);
//        FileExtension = fileExtension;
//        InstrumentFileParser = iFileParser;
//        FileName = fileName;
//        FileCreationTime = DateTime.ParseExact(creationTime, "yyyy-MM-dd HH:mm:ss",
//            CultureInfo.InvariantCulture);
//    }


//    public string FileText { get; set; }
//    public string FilePath { get; set; }
//    public int InstrumentTypeId { get; set; }
//    public string FileExtension { get; set; }
//    public InstrumentFileParserType InstrumentFileParser { get; set; }
//    public string FileName { get; set; }
//    public DateTime? FileCreationTime { get; set; }
//    public string LabSampleNr { get; set; }
//    public int? SampleId { get; set; }
//}