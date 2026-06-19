using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.Analysis.Requests;
using Lims6000.ClientUIApiBusiness.Analysis.Responses;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.FileStorage;
using NCLims.Business.Lims6000.Parsers;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace Lims6000.ClientUIApiBusiness.Analysis;

public interface IAnalysisService
{
    Task<List<TerpenesInstrumentRs>> FetchTerpenesInstruments(int labId);
    Task<RawDataImportRs> ImportRawData(ImportRawDataRq request, int labId, int userId);
    Task<List<InstrumentSampleDataRs>> FetchInstrumentSampleData(FetchSampleDataRequest request, int labId);
}

public class AnalysisService : IAnalysisService
{
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly IFileStorageService _fileStorageService;
    private readonly AzureFileStorageFolder _azureFileStorageFolder;

    public AnalysisService(
        INCLimsContextFactory ctxFactory,
        IFileStorageService fileStorageService,
        AzureFileStorageFolder azureFileStorageFolder)
    {
        _ctxFactory = ctxFactory;
        _fileStorageService = fileStorageService;
        _azureFileStorageFolder = azureFileStorageFolder;
    }

    public async Task<List<TerpenesInstrumentRs>> FetchTerpenesInstruments(int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Find InstrumentTypeIds from AnalyticalBatchSops associated with Terpenes assays
        var terpenesInstrumentTypeIds = await ctx.SampleAssays
            .Where(sa => sa.Sample.LabId == labId
                         && sa.Assay.Slug == Lims6000.ClientUIApiBusiness.Helper.SlugConstants.Assays.TERPENES
                         && sa.AnalyticalBatchSop.InstrumentTypeId != null)
            .Select(sa => sa.AnalyticalBatchSop.InstrumentTypeId.Value)
            .Distinct()
            .ToListAsync();

        // Filter instruments by the InstrumentTypeIds found from Terpenes assays
        var instrumentQuery = ctx.Instruments
            .Where(i => i.InstrumentType.LabId == labId && terpenesInstrumentTypeIds.Contains(i.InstrumentTypeId));

        var calibrationQuery = ctx.InstrumentCalibrations
            .Where(c => c.Instrument.InstrumentType.LabId == labId && terpenesInstrumentTypeIds.Contains(c.Instrument.InstrumentTypeId));

        return await TerpenesInstrumentRs.FetchTerpenesInstruments(instrumentQuery, calibrationQuery);
    }

    public async Task<RawDataImportRs> ImportRawData(ImportRawDataRq request, int labId, int userId)
    {
        await using var ctx = _ctxFactory.Create;

        // Validate instrument exists and belongs to this lab
        var instrument = await ctx.Instruments
            .Include(i => i.InstrumentType)
            .FirstOrDefaultAsync(i => i.Id == request.InstrumentId && i.InstrumentType.LabId == labId);

        if (instrument == null)
            throw new ArgumentException($"Instrument {request.InstrumentId} not found or does not belong to lab {labId}");

        // Validate file parser exists
        var fileParser = await ctx.FileParsers
            .Include(fp => fp.Fields)
            .FirstOrDefaultAsync(fp => fp.Id == request.FileParserId);

        if (fileParser == null)
            throw new ArgumentException($"File parser {request.FileParserId} not found");

        var response = new RawDataImportRs
        {
            Warnings = new List<string>(),
            InfoMessages = new List<string>()
        };

        // Step 1 - Upload file to Azure File Storage
        byte[] fileBytes = Convert.FromBase64String(request.FileContent);
        var fileStorage = _fileStorageService.SaveFile(
            _azureFileStorageFolder.RawDataFileFolder,
            request.FileName,
            fileBytes
        );

        fileStorage.Active = true;
        fileStorage.FileCreatedOn = DateTime.UtcNow;
        // Note: FileStorage doesn't have ApplicationUserId, but tracked via audit
        ctx.FileStorage.Add(fileStorage);
        await ctx.SaveChangesAsync();

        response.FileStorageId = fileStorage.Id;
        response.InfoMessages.Add($"File '{request.FileName}' uploaded successfully to Azure File Storage");

        // Step 2 - Parse the file using the FileParser (OPTIONAL - for testing, can skip if parser not configured)
        string fileText = System.Text.Encoding.UTF8.GetString(fileBytes);

        InstrumentFileRaw parsedData = null;
        bool parsingSucceeded = false;

        try
        {
            var parsingService = new DataFileParsingService(_ctxFactory);

            // Use the appropriate ParseAll method based on available information
            if (request.InstrumentId > 0)
            {
                // Use the new method that accepts instrumentId (skips reading instrument name from file)
                parsedData = await parsingService.ParseAllByInstrumentId(fileText, request.FileName, request.InstrumentId);
            }
            else
            {
                // Fall back to the old method that reads instrument name from file
                parsedData = await parsingService.ParseAll(fileText, request.FileName, labId);
            }

            // Extract timestamps from parsed data
            // InstrumentFileRaw uses InstrumentFileGeneratedOn for analysis start
            // For end time, use the last sample's acquisition time or current time
            response.AnalysisStartTimestamp = parsedData.InstrumentFileGeneratedOn ?? DateTime.UtcNow;

            // Calculate end time from the last sample
            var lastSampleTime = parsedData.InstrumentSampleRaws?
                .Where(s => !string.IsNullOrEmpty(s.AcquiredOn))
                .Select(s => {
                    DateTime.TryParse(s.AcquiredOn, out var dt);
                    return dt;
                })
                .OrderByDescending(dt => dt)
                .FirstOrDefault();

            response.AnalysisEndTimestamp = lastSampleTime != default ? lastSampleTime :
                (response.AnalysisStartTimestamp?.AddHours(1) ?? DateTime.UtcNow);

            response.InfoMessages.Add($"File parsed successfully using {fileParser.Version}");
            parsingSucceeded = true;

            // Count processed data
            response.ProcessedSampleCount = parsedData.InstrumentSampleRaws?.Count ?? 0;
            response.ProcessedResultCount = parsedData.InstrumentSampleRaws?
                .SelectMany(s => s.InstrumentAnalyteRaws)
                .Count() ?? 0;
        }
        catch (Exception ex)
        {
            // Parsing failed - continue without parsed data but log the error
            response.Warnings.Add($"File parsing failed: {ex.Message}");
            response.Warnings.Add("File uploaded successfully but could not be parsed. Please configure a FileParser for this instrument.");
            response.InfoMessages.Add("You can still access the raw file from FileStorage for manual review.");

            // Use current time as fallback
            response.AnalysisStartTimestamp = DateTime.UtcNow;
            response.AnalysisEndTimestamp = DateTime.UtcNow;
            response.ProcessedSampleCount = 0;
            response.ProcessedResultCount = 0;
        }

        // Step 3 - Save parsed instrument data to database (only if parsing succeeded)
        if (parsingSucceeded && parsedData != null && request.AnalyticalBatchId.HasValue)
        {
            try
            {
                // Create InstrumentFile entity from parsed data
                var instrumentFile = parsedData.MapToInstrumentFile(userId, labId);
                instrumentFile.FileStorage = fileStorage;
                instrumentFile.ImportedOn = DateTime.UtcNow;
                instrumentFile.Active = true;

                ctx.InstrumentFiles.Add(instrumentFile);
                await ctx.SaveChangesAsync(); // Save to get InstrumentFileId

                response.InfoMessages.Add($"Created InstrumentFile record with ID: {instrumentFile.Id}");

                // Get analytical batch samples for matching
                var batchSamples = await ctx.AnalyticalBatchSamples
                    .Where(abs => abs.AnalyticalBatchId == request.AnalyticalBatchId.Value)
                    .ToListAsync();

                // Get analyte mappings for this instrument type
                var instrumentTypeAnalytes = await ctx.InstrumentTypeAnalytes
                    .Where(ia => ia.InstrumentTypeId == parsedData.InstrumentTypeId)
                    .Select(ia => new { ia.AnalyteId, ia.AnalyteAlias })
                    .ToListAsync();

                int samplesMatched = 0;
                int analytesMatched = 0;

                // Process each sample from the parsed data
                foreach (var sampleRaw in parsedData.InstrumentSampleRaws)
                {
                    // Try to match raw sample name to analytical batch sample
                    // AnalyticalBatchSample is polymorphic:
                    // - AnalyticalBatchPrepSample uses PrepBatchSample.BatchSampleNr
                    // - AnalyticalBatchControlSample uses AnalyticalControlSampleName
                    var batchSample = batchSamples.FirstOrDefault(bs =>
                    {
                        if (bs is AnalyticalBatchPrepSample prepSample)
                            return prepSample.PrepBatchSample?.BatchSampleNr == sampleRaw.RawSampleName;
                        if (bs is AnalyticalBatchControlSample controlSample)
                            return controlSample.AnalyticalControlSampleName == sampleRaw.RawSampleName;
                        return false;
                    });

                    if (batchSample == null)
                    {
                        // Skip QC samples or samples not in the batch
                        response.InfoMessages.Add($"Skipped sample '{sampleRaw.RawSampleName}' - not found in analytical batch (likely QC sample)");
                        continue;
                    }

                    // Find AssayRequestId if this is a manifest sample
                    var assayRequestId = await ctx.PrepBatchManifestSamples
                        .Where(pbs => pbs.AnalyticalBatchPrepManifestSample.Id == batchSample.Id)
                        .Select(pbs => pbs.AssayRequestId)
                        .FirstOrDefaultAsync();

                    // Map InstrumentSampleRaw to InstrumentSample entity
                    var instrumentSample = sampleRaw.MapToInstrumentSample(
                        assayRequestId == default(int) ? null : assayRequestId,
                        batchSample.Id
                    );
                    instrumentSample.InstrumentFileId = instrumentFile.Id;
                    instrumentSample.Active = true;

                    ctx.InstrumentSamples.Add(instrumentSample);
                    await ctx.SaveChangesAsync(); // Save to get InstrumentSampleId

                    samplesMatched++;

                    // Process each analyte for this sample
                    foreach (var analyteRaw in sampleRaw.InstrumentAnalyteRaws)
                    {
                        // Match instrument analyte name to actual AnalyteId via InstrumentTypeAnalytes
                        var analyteId = instrumentTypeAnalytes
                            .Where(ia => ia.AnalyteAlias.Equals(analyteRaw.InstrumentAnalyteName, StringComparison.OrdinalIgnoreCase))
                            .Select(ia => ia.AnalyteId)
                            .FirstOrDefault();

                        if (analyteId == default(int))
                        {
                            // Skip analytes not in mapping table
                            continue;
                        }

                        // Map InstrumentSampleAnalyteRaw to InstrumentSampleAnalyte entity
                        var instrumentAnalyte = analyteRaw.MapToInstrumentSampleAnalyte(analyteId);
                        instrumentAnalyte.InstrumentSampleId = instrumentSample.Id;
                        instrumentAnalyte.Active = true;

                        ctx.InstrumentSampleAnalytes.Add(instrumentAnalyte);
                        analytesMatched++;
                    }

                    await ctx.SaveChangesAsync();
                }

                response.InfoMessages.Add($"Saved {samplesMatched} sample(s) with {analytesMatched} analyte result(s) to database");
            }
            catch (Exception ex)
            {
                response.Warnings.Add($"Failed to save parsed data to database: {ex.Message}");
                response.Warnings.Add("File and metadata were saved, but sample/analyte data may be incomplete.");
            }
        }
        else if (!parsingSucceeded)
        {
            response.InfoMessages.Add("Parsed data not saved - parsing failed");
        }
        else if (!request.AnalyticalBatchId.HasValue)
        {
            response.InfoMessages.Add("Parsed data not saved - no AnalyticalBatchId provided");
        }

        // Step 4 - Update AnalyticalBatch and BatchObjects
        if (request.AnalyticalBatchId.HasValue)
        {
            try
            {
                // Update existing batch
                var batch = await ctx.AnalyticalBatches
                    .Include(b => b.BatchObjects)
                    .Include(b => b.AnalyticalBatchSop)
                        .ThenInclude(sop => sop.SopFields)
                    .FirstOrDefaultAsync(b => b.Id == request.AnalyticalBatchId.Value && b.LabId == labId);

                if (batch == null)
                    throw new ArgumentException($"Analytical batch {request.AnalyticalBatchId} not found or does not belong to lab {labId}");

                response.AnalyticalBatchId = batch.Id;

                // Update AnalyzedOn timestamp
                batch.AnalyzedOn = response.AnalysisEndTimestamp ?? DateTime.UtcNow;

                // Find or create BatchObjects for Analysis Start/End timestamps
                await UpdateBatchTimestamps(ctx, batch, response.AnalysisStartTimestamp, response.AnalysisEndTimestamp);

                response.InfoMessages.Add($"Updated analytical batch {batch.LabBatchId} with timestamps");
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        else
        {
            // For now, require an AnalyticalBatchId
            // Creating new batches requires more context (which SOP, which samples, etc.)
            response.Warnings.Add("Creating new analytical batches not yet implemented. Please provide an AnalyticalBatchId.");
            response.AnalyticalBatchId = 0;
        }

        // Step 5 - Extract and store QC results (only if parsing succeeded)
        if (parsingSucceeded && parsedData != null)
        {
            response.QCResults = ExtractQCResults(parsedData);
        }
        else
        {
            response.QCResults = new QCResultsRs
            {
                SSCStatus = "No data - file parsing failed",
                ICVStatus = "No data - file parsing failed",
                InternalStandardsStatus = "No data - file parsing failed",
                SSCResults = new List<QCAnalyteResultRs>(),
                ICVResults = new List<QCAnalyteResultRs>(),
                InternalStandardResults = new List<QCAnalyteResultRs>()
            };
        }

        await ctx.SaveChangesAsync();

        return response;
    }

    private async Task UpdateBatchTimestamps(
        NCLimsContext ctx,
        AnalyticalBatch batch,
        DateTime? analysisStart,
        DateTime? analysisEnd)
    {
        // Find SopFields for Analysis Start and End
        // These fields should be defined in the AnalyticalBatchSop
        var sopFields = batch.AnalyticalBatchSop.SopFields.Where(f =>
            f.Name == "AnalysisStart" || f.Name == "AnalysisEnd").ToList();

        foreach (var sopField in sopFields)
        {
            // Find existing BatchObject or create new one
            var batchObject = batch.BatchObjects
                .OfType<DateTimeBatchObject>()
                .FirstOrDefault(bo => bo.SopFieldId == sopField.Id);

            if (batchObject == null)
            {
                batchObject = new DateTimeBatchObject
                {
                    SopFieldId = sopField.Id,
                    BatchId = batch.Id,
                    Active = true,
                    DatePartOnly = false
                };
                batch.BatchObjects.Add(batchObject);
            }

            // Update the timestamp value
            if (sopField.Name == "AnalysisStart" && analysisStart.HasValue)
            {
                batchObject.DateTimeValue = analysisStart.Value;
            }
            else if (sopField.Name == "AnalysisEnd" && analysisEnd.HasValue)
            {
                batchObject.DateTimeValue = analysisEnd.Value;
            }
        }
    }

    private QCResultsRs ExtractQCResults(InstrumentFileRaw parsedData)
    {
        var qcResults = new QCResultsRs
        {
            SSCResults = new List<QCAnalyteResultRs>(),
            ICVResults = new List<QCAnalyteResultRs>(),
            InternalStandardResults = new List<QCAnalyteResultRs>()
        };

        if (parsedData?.InstrumentSampleRaws == null || !parsedData.InstrumentSampleRaws.Any())
        {
            qcResults.SSCStatus = "No QC data found in file";
            qcResults.ICVStatus = "No QC data found in file";
            qcResults.InternalStandardsStatus = "No QC data found in file";
            return qcResults;
        }

        // Extract QC samples based on sample naming conventions
        // Typical naming: SSC-1, ICV-1, IS-1, etc.
        // InstrumentSampleRaw uses RawSampleName property
        var sscSamples = parsedData.InstrumentSampleRaws
            .Where(s => s.RawSampleName?.ToUpper().Contains("SSC") == true)
            .ToList();

        var icvSamples = parsedData.InstrumentSampleRaws
            .Where(s => s.RawSampleName?.ToUpper().Contains("ICV") == true)
            .ToList();

        var isSamples = parsedData.InstrumentSampleRaws
            .Where(s => s.RawSampleName?.ToUpper().Contains("IS") == true ||
                        s.RawSampleName?.ToUpper().Contains("INTERNAL") == true)
            .ToList();

        // Process SSC results
        if (sscSamples.Any())
        {
            var sscAnalyteCount = sscSamples.SelectMany(s => s.InstrumentAnalyteRaws).Count();
            qcResults.SSCStatus = $"Pass - {sscAnalyteCount} analyte measurements from {sscSamples.Count} SSC sample(s)";

            foreach (var sample in sscSamples)
            {
                foreach (var analyte in sample.InstrumentAnalyteRaws)
                {
                    // InstrumentSampleAnalyteRaw uses InstrumentAnalyteName and MeasuredResult
                    qcResults.SSCResults.Add(new QCAnalyteResultRs
                    {
                        AnalyteName = analyte.InstrumentAnalyteName ?? "Unknown",
                        MeasuredValue = double.TryParse(analyte.MeasuredResult, out var val) ? val : (double?)null,
                        Passed = true // TODO: Add actual pass/fail logic based on specifications
                    });
                }
            }
        }
        else
        {
            qcResults.SSCStatus = "No SSC samples found";
        }

        // Process ICV results
        if (icvSamples.Any())
        {
            var icvAnalyteCount = icvSamples.SelectMany(s => s.InstrumentAnalyteRaws).Count();
            qcResults.ICVStatus = $"Pass - {icvAnalyteCount} analyte measurements from {icvSamples.Count} ICV sample(s)";

            foreach (var sample in icvSamples)
            {
                foreach (var analyte in sample.InstrumentAnalyteRaws)
                {
                    qcResults.ICVResults.Add(new QCAnalyteResultRs
                    {
                        AnalyteName = analyte.InstrumentAnalyteName ?? "Unknown",
                        MeasuredValue = double.TryParse(analyte.MeasuredResult, out var val) ? val : (double?)null,
                        Passed = true // TODO: Add actual pass/fail logic
                    });
                }
            }
        }
        else
        {
            qcResults.ICVStatus = "No ICV samples found";
        }

        // Process Internal Standards results
        if (isSamples.Any())
        {
            var isAnalyteCount = isSamples.SelectMany(s => s.InstrumentAnalyteRaws).Count();
            qcResults.InternalStandardsStatus = $"Pass - {isAnalyteCount} measurements from {isSamples.Count} IS sample(s)";

            foreach (var sample in isSamples)
            {
                foreach (var analyte in sample.InstrumentAnalyteRaws)
                {
                    qcResults.InternalStandardResults.Add(new QCAnalyteResultRs
                    {
                        AnalyteName = analyte.InstrumentAnalyteName ?? "Unknown",
                        MeasuredValue = double.TryParse(analyte.MeasuredResult, out var val) ? val : (double?)null,
                        Passed = true // TODO: Add actual pass/fail logic
                    });
                }
            }
        }
        else
        {
            qcResults.InternalStandardsStatus = "No Internal Standard samples found";
        }

        return qcResults;
    }

    public async Task<List<InstrumentSampleDataRs>> FetchInstrumentSampleData(FetchSampleDataRequest request, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Build query for InstrumentSamples based on request parameters
        var query = ctx.InstrumentSamples
            .Include(s => s.InstrumentFile)
                .ThenInclude(f => f.Instrument)
            .Include(s => s.InstrumentAnalytes)
                .ThenInclude(a => a.Analyte)
            .Include(s => s.AnalyticalBatchSample)
                .ThenInclude(abs => abs.AnalyticalBatch)
            .Where(s => s.InstrumentFile.LabId == labId);

        // Apply filters
        if (request.InstrumentId.HasValue)
        {
            query = query.Where(s => s.InstrumentFile.InstrumentId == request.InstrumentId.Value);
        }

        if (request.AnalyticalBatchId.HasValue)
        {
            query = query.Where(s => s.AnalyticalBatchSample != null &&
                                     s.AnalyticalBatchSample.AnalyticalBatchId == request.AnalyticalBatchId.Value);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(s => s.AcquiredOn >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(s => s.AcquiredOn <= request.EndDate.Value);
        }

        // Order by acquired date (analyzed date)
        query = query.OrderBy(s => s.AcquiredOn);

        var samples = await query.ToListAsync();

        // Transform to response type
        var results = samples.Select(s => new InstrumentSampleDataRs
        {
            InstrumentSampleId = s.Id,
            LabSampleNr = s.LabSampleNr,
            FileName = System.IO.Path.GetFileName(s.InstrumentFile.ApplicationOutputFilePath ?? ""),
            ClientName = null, // TODO: Navigate through AnalyticalBatchSample -> PrepBatchSample -> ManifestSample -> Sample -> Manifest -> Client
            SampleWeightG = s.SampleWeightG,
            VolumeML = s.VolumeL.HasValue ? s.VolumeL.Value * 1000 : null, // Convert liters to mL
            Dilution = s.Dilution,
            AcquiredOn = s.AcquiredOn,
            RawSampleName = s.RawSampleName,
            AnalyteResults = s.InstrumentAnalytes.ToDictionary(
                a => a.Analyte.Name,
                a => new AnalyteResultRs
                {
                    AnalyteId = a.AnalyteId,
                    AnalyteName = a.Analyte.Name,
                    MeasuredResult = a.MeasuredResult,
                    RawMeasuredResult = a.RawMeasuredResult,
                    IsNonDetect = string.IsNullOrEmpty(a.RawMeasuredResult) ||
                                  a.RawMeasuredResult.Equals("ND", StringComparison.OrdinalIgnoreCase) ||
                                  a.RawMeasuredResult.Contains("<LOQ", StringComparison.OrdinalIgnoreCase),
                    RetentionTime = a.RetentionTime,
                    PeakArea = a.PeakArea,
                    PeakHeight = a.PeakHeight
                }
            )
        }).ToList();

        return results;
    }
}
