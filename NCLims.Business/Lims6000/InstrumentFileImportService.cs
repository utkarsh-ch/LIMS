//using System;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business.FileStorage;
//using NCLims.Business.Lims6000.Parsers;
//using NCLims.Data;
//using NCLims.Models.Lims6000;

//namespace NCLims.Business.Lims6000;

//public interface IInstrumentFileImportService
//{
//    Task<int> ImportInstrumentDataTextFile(
//        string fileText,
//        string fileName,
//        int labId,
//        string labSlug,
//        NCLimsContext ctx);

//    Task<int> ImportInstrumentDataImageFile(
//        byte[] fileContents,
//        string fileName,
//        int labId,
//        string labSlug,
//        NCLimsContext ctx);
//}

//public class InstrumentFileImportService : IInstrumentFileImportService
//{
//    private readonly IDataFileParsingService _parser;
//    private readonly IAnalyticalBatchService _anBatchService;
//    private readonly INCLimsContextFactory _ctxFactory;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly AzureFileStorageFolder _fileStorageFolder;

//    public InstrumentFileImportService(
//        IDataFileParsingService parser,
//        IAnalyticalBatchService anBatchService,
//        INCLimsContextFactory ctxFactory,
//        IFileStorageService fileStorageService,
//        AzureFileStorageFolder fileStorageFolder)
//    {
//        _parser = parser;
//        _anBatchService = anBatchService;
//        _ctxFactory = ctxFactory;
//        _fileStorageService = fileStorageService;
//        _fileStorageFolder = fileStorageFolder;
//    }

//    public async Task<int> ImportInstrumentDataTextFile(
//        string fileText,
//        string fileName,
//        int labId,
//        string labSlug,
//        NCLimsContext ctx)
//    {
//        var rawResults = await _parser.ParseAll(fileText, fileName, labId);

//        if (_parser.FileParser.SampleMultiplicity != DataFileSampleMultiplicity.SingleSample)
//            throw new NotImplementedException("Instrument files with multiple samples not implented yet.");

//        if (rawResults.InstrumentSampleRaws.Count() != 1)
//            throw new InvalidOperationException($"instrument file {fileName} should have one and only one sample.");

//        var sampleInfo = rawResults.InstrumentSampleRaws.Single();

//        var sampleSpec = new SampleSpecification(sampleInfo.RawSampleName);

//        var analyticalBatchId = await _anBatchService.FindAnalyticalBatchForSample(
//            sampleSpec,
//            rawResults.InstrumentTypeId,
//            labId,
//            rawResults,
//            ctx);

//        if (analyticalBatchId is default(int))
//            throw new InvalidOperationException($"No Analytical Batch found for sample {sampleSpec.FullSampleName}");

//        var fileStorage = StoreInstrumentDataFile(fileText, fileName, labSlug);

//        var analyticalSampleId = _anBatchService.FindAnalyticalBatchSampleId(
//            rawResults.InstrumentSampleRaws.First().RawSampleName,
//            analyticalBatchId,
//            ctx);

//        var sampleAlreadyExists = await ctx.InstrumentSamples
//            .AnyAsync(s => s.AnalyticalBatchSampleId == analyticalSampleId);

//        if (sampleAlreadyExists)
//            throw new InvalidOperationException($"Sample already has instrument data.");

//        var userId = ctx.UserLabs
//            .Where(u =>
//                u.LabId == labId
//                && u.User.UserInitials == "AS")
//            .Select(u => u.AspNetUserId)
//            .FirstOrDefault();

//        var instrumentFile = await _anBatchService.MapRawInstrumentDataToStorageEntities(
//            analyticalBatchId,
//            analyticalSampleId,
//            fileStorage,
//            rawResults,
//            userId,
//            labId,
//            ctx);

//        ctx.InstrumentFiles.Add(instrumentFile);

//        await _anBatchService.MapRawResultsToAnBatchSampleResults(analyticalSampleId,
//            instrumentFile.InstrumentSamples.First().InstrumentAnalytes, ctx);

//        return analyticalSampleId;
//    }


//    public async Task<int> ImportInstrumentDataImageFile(
//         byte[] fileContents,
//        string fileName,
//        int labId,
//        string labSlug,
//         NCLimsContext ctx)
//    {
//        if (fileContents == null) throw new ArgumentNullException(nameof(fileContents));
//        if (ctx == null) throw new ArgumentNullException(nameof(ctx));

//        var extension = Path.GetExtension(fileName);
//        if (!extension.Equals(".JPEG", StringComparison.InvariantCultureIgnoreCase)
//            && !extension.Equals(".JPG", StringComparison.InvariantCultureIgnoreCase))
//            throw new ArgumentException($"File {fileName} is not a jpeg.");

//        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);

//        var sampleSpecification = new SampleSpecification(fileNameWithoutExtension);
 
//        var intSampleName = int.Parse(sampleSpecification.LabSampleNr);

//        var sample = await ctx.Samples
//            .Where(s => s.LabSampleNr == intSampleName)
//            .Include(x => x.FileStorage)
//            .SingleOrDefaultAsync() ?? throw new InvalidOperationException($"Cannot find sample for image file: {fileName}");

//        var folderPath = Path.Combine(labSlug, _fileStorageFolder.SampleFolder);
//        var fileStorage = _fileStorageService.SaveFile(folderPath, fileName, fileContents);

//        if (sample.FileStorage != null)
//        {
//            sample.FileStorage = fileStorage;
//        }
//        else
//        {
//            _fileStorageService.DeleteFile(sample.FileStorage);
//            sample.FileStorage.FileName = fileStorage.FileName;
//            sample.FileStorage.NewFileName = fileStorage.NewFileName;
//            sample.FileStorage.FolderPath = fileStorage.FolderPath;
//            sample.FileStorage.FileModifiedOn = DateTime.UtcNow;
//        }

//        return 0;
//    }

//    protected Models.FileStorage StoreInstrumentDataFile(string fileContents, string fileName, string labSlug)
//    {
//        var fileBytes = Encoding.UTF8.GetBytes(fileContents);
//        var folderPath = Path.Combine(labSlug, _fileStorageFolder.SampleFolder);
//        var fileStorage = _fileStorageService.SaveFile(folderPath, fileName, fileBytes);
//        return fileStorage;
//    }
//}