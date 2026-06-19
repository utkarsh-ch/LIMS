//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Diagnostics;
//using System.Diagnostics.CodeAnalysis;
//using JetBrains.Annotations;
//using Microsoft.EntityFrameworkCore;
////using NCLims.Business.Analyzers;
//using NCLims.Business.FileParsers;
//using NCLims.Business.FileStorage;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Enums;
//using Serilog;

//namespace NCLims.Business;

//public class RawDataService
//{
//    private readonly NCLimsContextFactory _ctxFactory;
//    private CancellationToken _stopToken;
//    private readonly IUserDetailService _userDetailService;
//    private readonly IFileStorageService _fileStorageService;

//    public RawDataService(NCLimsContextFactory ctxFactory, IUserDetailService userDetailService, IFileStorageService fileStorageService)
//    {
//        _ctxFactory = ctxFactory;
//        _userDetailService = userDetailService;
//        _fileStorageService = fileStorageService;
//    }

//    private static long _processRawDataFilesExecutionCount;
//    public async Task ProcessRawDataFiles(CancellationToken stopToken)
//    {
//        _stopToken = stopToken;

//        if (Interlocked.Read(ref _processRawDataFilesExecutionCount) > 0)
//            return;

//        try
//        {
//            Interlocked.Increment(ref _processRawDataFilesExecutionCount);

//            await using var ctx = _ctxFactory.Create;
//            var fileIds = await GetUnprocessedRawDataQCFiles(ctx);

//            foreach (var fileId in fileIds)
//            {
//                var rawDataFileId = 0;
//                var fileName = string.Empty;

//                var file = await ctx.RawDataFiles
//                    .Include(f => f.InstrumentType)
//                    .Include(f => f.FileStorage)
//                    .Include(f => f.Sample)
//                    .ThenInclude(s => s.Manifest)
//                    .ThenInclude(m => m.ClientStateLicense)
//                    .ThenInclude(cl => cl.Client)
//                    .Where(f => f.Id == fileId && !f.Processed)
//                    .SingleOrDefaultAsync(cancellationToken: stopToken);

//                if (file == null) continue;
//                var azureFile = _fileStorageService.GetFile(file.FileStorage);

//                try
//                {
//                    if (azureFile == null)
//                        throw new RawDataFileException("No file found", fileId, file.FullFilePath);

//                    fileName = file.FullFilePath;
//                    rawDataFileId = file.Id;

//                    var instrumentTypeAnalytes = await ctx.InstrumentTypeAnalytes.AsNoTracking()
//                        .Where(ita => ita.InstrumentTypeId == file.InstrumentTypeId)
//                        .OrderBy(ita => ita.AnalyteAlias)
//                        .Select(ita => new { ita.AnalyteId, ita.AnalyteAlias })
//                        .ToListAsync(stopToken);


//                    if (!instrumentTypeAnalytes.Any())
//                        throw new RawDataFileException("No instrument type analytes for this instrument type.");

//                    //var fileText = RawDataFile.Decompress(file.ZippedFile);
//                    //var fileText = RawDataFile.Decompress(azureFile);
//                    var fileText = System.Text.Encoding.UTF8.GetString(azureFile);
//                    var fileExtension = Path.GetExtension(fileName);
//                    var instrumentFileParser = (fileExtension.Equals(".csv"))
//                        ? InstrumentFileParserType.GroupFile
//                        : file.InstrumentType.InstrumentFileParser;
//                    var replicateFileInfo = RawDataFileParser.Parse(fileText, instrumentFileParser);
//                    var values = replicateFileInfo.AnalyteValues;
//                    if (values == null || !values.Any())
//                        throw new RawDataFileException("No analyte values for this datafile.");

//                    var now = DateTime.Now;
//                    foreach (var value in values)
//                    {
//                        //Debug.WriteLine(value.Name);
//                        var instrumentAnalyte = instrumentTypeAnalytes
//                            .SingleOrDefault(ita =>
//                                ita.AnalyteAlias.Trim().Equals(value.Name.Trim(), StringComparison.InvariantCultureIgnoreCase));

//                        if (instrumentAnalyte == null) continue;

//                        var rawResult = new RawResult
//                        {
//                            Active = true,
//                            AnalyteId = instrumentAnalyte.AnalyteId,
//                            RawDataFileId = file.Id,
//                            ParsedOn = now,
//                            RawAnalyteName = value.Name,
//                            RawValue = value.Value,
//                            SampleId = file.SampleId.Value,
//                            InstrumentTypeId = file.InstrumentTypeId,
//                            AcquiredOn = file.AcquiredOn,
//                        };
//                        ctx.RawResults.Add(rawResult);
//                    }

//                    file.Processed = true;
//                    await ctx.SaveChangesAsync(_stopToken);
//                }
//                catch (RawDataFileException rex)
//                {
//                    rex.FileName = fileName;
//                    rex.RawDataFileId = rawDataFileId;
//                    file.Processed = true;
//                    file.Error = true;
//                    file.Errors.Add(new RawDataFileError
//                    {
//                        Active = true,
//                        ErrorText = rex.Message
//                    });
//                    await ctx.SaveChangesAsync(stopToken);
//                    Log.Warning(rex, $"RawDataService Problem: {rex.Message} for rawdatafile: {rex.FileName}, Id: {rex.RawDataFileId}");
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            Log.Error(ex, "RawDataService Exception");
//            throw;
//        }
//        finally
//        {
//            Interlocked.Decrement(ref _processRawDataFilesExecutionCount);
//        }
//    }

//    public async Task ProcessRawCSVDataFiles(CancellationToken stopToken, int labSampleNr)
//    {
//        _stopToken = stopToken;

//        if (Interlocked.Read(ref _processRawDataFilesExecutionCount) > 0)
//            return;

//        try
//        {
//            Interlocked.Increment(ref _processRawDataFilesExecutionCount);

//            await using var ctx = _ctxFactory.Create;
//            var fileIds = await GetUnprocessedRawDataQCFiles(ctx);

//            foreach (var fileId in fileIds)
//            {
//                var rawDataFileId = 0;
//                var fileName = string.Empty;

//                var file = await ctx.RawDataFiles
//                    .Include(f => f.InstrumentType)
//                    .Include(f => f.FileStorage)
//                    .Include(f => f.Sample)
//                    .ThenInclude(s => s.Manifest)
//                    .ThenInclude(m => m.ClientStateLicense)
//                    .ThenInclude(cl => cl.Client)
//                    .Where(f => f.Id == fileId && !f.Processed)
//                    .SingleOrDefaultAsync(cancellationToken: stopToken);

//                if (file == null) continue;
//                var azureFile = _fileStorageService.GetFile(file.FileStorage);

//                try
//                {
//                    if (azureFile == null)
//                        throw new RawDataFileException("No file found", fileId, file.FullFilePath);

//                    fileName = file.FullFilePath;
//                    rawDataFileId = file.Id;

//                    var instrumentTypeAnalytes = await ctx.InstrumentTypeAnalytes.AsNoTracking()
//                        .Where(ita => ita.InstrumentTypeId == file.InstrumentTypeId)
//                        .OrderBy(ita => ita.AnalyteAlias)
//                        .Select(ita => new { ita.AnalyteId, ita.AnalyteAlias })
//                        .ToListAsync(stopToken);


//                    if (!instrumentTypeAnalytes.Any())
//                        throw new RawDataFileException("No instrument type analytes for this instrument type.");

//                    var fileText = System.Text.Encoding.UTF8.GetString(azureFile);
//                    var fileExtension = Path.GetExtension(fileName);
//                    var instrumentFileParser = file.InstrumentType.InstrumentFileParser;
//                    var replicateFileInfo = RawDataFileParser.Parse(fileText, instrumentFileParser);
//                    var samples = replicateFileInfo.CSVRecords;
//                    var correctSampleToProcess = samples.Where(s => s.SampleNr == labSampleNr).SingleOrDefault();

//                    if (correctSampleToProcess == null)
//                        throw new RawDataFileException("No sample found.");

//                    var values = correctSampleToProcess.Analytes;
//                    if (values == null || !values.Any())
//                        throw new RawDataFileException("No analyte values for this datafile.");

//                    var now = DateTime.Now;
//                    foreach (var value in values)
//                    {
//                        //Debug.WriteLine(value.Name);
//                        var instrumentAnalyte = instrumentTypeAnalytes
//                            .SingleOrDefault(ita =>
//                                ita.AnalyteAlias.Trim().Equals(value.Key.Trim(), StringComparison.InvariantCultureIgnoreCase));

//                        if (instrumentAnalyte == null) continue;

//                        var rawResult = new RawResult
//                        {
//                            Active = true,
//                            AnalyteId = instrumentAnalyte.AnalyteId,
//                            RawDataFileId = file.Id,
//                            ParsedOn = now,
//                            RawAnalyteName = value.Key,
//                            RawValue = value.Value.ToString(),
//                            SampleId = file.SampleId.Value,
//                            InstrumentTypeId = file.InstrumentTypeId,
//                            AcquiredOn = file.AcquiredOn,
//                        };
//                        ctx.RawResults.Add(rawResult);
//                    }

//                    file.Processed = true;
//                    await ctx.SaveChangesAsync(_stopToken);
//                }
//                catch (RawDataFileException rex)
//                {
//                    rex.FileName = fileName;
//                    rex.RawDataFileId = rawDataFileId;
//                    file.Processed = true;
//                    file.Error = true;
//                    file.Errors.Add(new RawDataFileError
//                    {
//                        Active = true,
//                        ErrorText = rex.Message
//                    });
//                    await ctx.SaveChangesAsync(stopToken);
//                    Log.Warning(rex, $"RawDataService Problem: {rex.Message} for rawdatafile: {rex.FileName}, Id: {rex.RawDataFileId}");
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            Log.Error(ex, "RawDataService Exception");
//            throw;
//        }
//        finally
//        {
//            Interlocked.Decrement(ref _processRawDataFilesExecutionCount);
//        }
//    }

//    private static long _processRawResultsFiles;
//    public async Task ProcessRawResultsFiles([NotNull] List<int> sampleIds, CancellationToken stopToken)
//    {
//        if (sampleIds == null) throw new ArgumentNullException(nameof(sampleIds));
//        if (sampleIds.Count == 0) return;

//        if (Interlocked.Read(ref _processRawResultsFiles) > 0)
//            return;
//        var now = DateTime.Now;

//        try
//        {
//            Interlocked.Increment(ref _processRawResultsFiles);
//            {
//                var unprocessedRawResultSampleIds = new List<int>();
//                await using (var ctx = _ctxFactory.Create)
//                {
//                    //   Get all sampleIds that have not been processed and are for samples that are not complete.
//                    unprocessedRawResultSampleIds = await ctx.RawResults
//                        .Where(rr =>
//                            !rr.Processed
//                            && sampleIds.Contains(rr.SampleId))
//                        .Select(rr => rr.SampleId)
//                        .Distinct()
//                        .ToListAsync(stopToken);
//                }

//                // The context should marry the sample info with the raw results fetched above.
//                //var sampleIds = unprocessedRawResults.Select(rr => rr.SampleId).Distinct().ToList();

//                foreach (var sampleId in unprocessedRawResultSampleIds)
//                {
//                    await using var ctxForCurrentSample = _ctxFactory.Create;
//                    var sampleGraph = new SampleGraph(_userDetailService);
//                    await sampleGraph.GetSample(sampleId, ctxForCurrentSample);
//                    await sampleGraph.GetAnalysisBranch(ctxForCurrentSample);

//                    var sample = sampleGraph.Sample;

//                    var unprocessedRawResults = await ctxForCurrentSample.RawResults
//                        .Where(rr =>
//                            rr.SampleId == sampleId
//                            && !rr.Processed)
//                        .ToListAsync(cancellationToken: stopToken);

//                    foreach (var samplePanel in sample.SamplePanels)
//                    {
//                        foreach (var samplePanelAnalyte in samplePanel.SamplePanelAnalytes)
//                        {
//                            // More than one because there might be multiple replicate data files.
//                            var resultsForThisSamplePanelAnalyte = unprocessedRawResults
//                                .Where(rr =>
//                                    rr.AnalyteId == samplePanelAnalyte.AnalyteId
//                                    && rr.SampleId == samplePanelAnalyte.SamplePanel.SampleId)
//                                .ToArray();

//                            if (!resultsForThisSamplePanelAnalyte.Any()) continue;

//                            var instrumentTypeId = resultsForThisSamplePanelAnalyte.FirstOrDefault().InstrumentTypeId;

//                            //var loqs = samplePanelAnalyte.Analyte.InstrumentTypeAnalyteLoqs.ToList();
//                            //if (!loqs.Any() || loqs.Count > 1)
//                            //{
//                            //    var x = 5;
//                            //}

//                            var instrumentTypeAnalyteLoq = samplePanelAnalyte.Analyte.InstrumentTypeAnalyteLoqs
//                                .SingleOrDefault(loq => loq.InstrumentTypeId == instrumentTypeId);

//                            if (instrumentTypeAnalyteLoq is null)
//                                Log.Warning($"Analyte {samplePanelAnalyte.Analyte.Name} has no LOQ for instrument id: {instrumentTypeId}");

//                            foreach (var result in resultsForThisSamplePanelAnalyte)
//                            {
//                                if (samplePanel.Panel.InstrumentTypeId != result.InstrumentTypeId) continue;

//                                var replicate = new ReplicateResult
//                                {
//                                    Active = true,
//                                    AcquiredOn = result.AcquiredOn,
//                                    AnalyteId = result.AnalyteId,
//                                    AnalyzedOn = now,
//                                    InstrumentLLoq = instrumentTypeAnalyteLoq?.InstrumentLLoq ?? 0D,
//                                    InstrumentULoq = instrumentTypeAnalyteLoq?.InstrumentULoq,
//                                    InstrumentTypeId = result.InstrumentTypeId,
//                                    //MeasuredResult = Analyzer.ZeroIfWords(result.RawValue),
//                                    RawResultId = result.Id,
//                                    SamplePanelAnalyteId = samplePanelAnalyte.Id,
//                                    InstrumentFileType = RawDataFile.InstrumentFileTypes.Replicate
//                                };
//                                await ctxForCurrentSample.ReplicateResults.AddAsync(replicate, stopToken);
//                                result.Processed = true;
//                            }
//                        }
//                    }
//                    await ctxForCurrentSample.SaveChangesAsync(stopToken);
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            Log.Error(ex, "ProcessRawResultsFiles:");
//            throw;
//        }
//        finally
//        {
//            Interlocked.Decrement(ref _processRawResultsFiles);
//        }
//    }

//    private async Task<List<int>> GetUnprocessedRawDataQCFiles(NCLimsContext ctx)
//    {
//        try
//        {
//            _stopToken.ThrowIfCancellationRequested();
//            var fileNames = await ctx.RawDataFiles
//                .Where(f =>
//                    !f.Processed && !f.Error && f.InstrumentFileType == RawDataFile.InstrumentFileTypes.Replicate)
//                .Select(f => new { f.Id, f.FullFilePath })
//                .ToListAsync(_stopToken);

//            var fileIds = fileNames
//                .Select(fn => fn.Id)
//                .ToList();

//            return fileIds;
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }
//}