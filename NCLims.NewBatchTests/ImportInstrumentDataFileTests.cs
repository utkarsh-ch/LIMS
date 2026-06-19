//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using NCLims.Business.FileStorage;
//using NCLims.Business.Lims6000;
//using NCLims.Business.Lims6000.Parsers;
//using NCLims.Models.Lims6000;
//using Xunit;

//namespace NCLims.NewBatchTests
//{

//    public class ImportInstrumentDataFileTests
//    {
//        private readonly INCLimsContextFactory _ctxFactory;
//        private readonly IFileStorageService _fileStorageService;
//        private readonly AzureFileStorageFolder _fileStorageFolder;
//        private readonly NewBatchTestHelper _newBatchTestHelper;

//        public ImportInstrumentDataFileTests()
//        {
//            var cnxString =
//                "Server=.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true";
//            _ctxFactory = new NCLimsContextFactory(new DummyUserResolverService(), cnxString);
//            _newBatchTestHelper = new NewBatchTestHelper(_ctxFactory);

//            var fileStorageConfiguration = new FileStorageConfiguration
//            {
//                LocalFolderPath = @"c:\NCLimsFileStorage",
//                Azure = null
//            };
//            _fileStorageService = new LocalFileStorageService(fileStorageConfiguration);

//            _fileStorageFolder = new AzureFileStorageFolder
//            {
//                SampleFolder = "Sample Images"
//            };
//        }

//        [Trait("Category", "Smoke")]
//        [Fact]
//        public async Task ImportAFileTest()
//        {
//            try
//            {

//                var firstCannabinoidFile = string.Empty;

//                var firstAnalyticalBenchSheetVm = await _newBatchTestHelper.GetFirstAnalyticalBatchBenchSheet();
//                var sampleNrs = firstAnalyticalBenchSheetVm.AnalyticalBatchSamples
//                    .Select(abs => abs.BatchSampleNr)
//                    .ToList();

//                foreach (var sampleSampleNr in sampleNrs)
//                {

//                    firstCannabinoidFile = _newBatchTestHelper.GetFirstInstrumentResourceTextFile("Ohio", "Cannabinoids");

//                    firstCannabinoidFile = _newBatchTestHelper.EditInstrumentFileValue(
//                        firstCannabinoidFile,
//                        "Sample Name",
//                        '\t',
//                        sampleSampleNr);

//                    var anBatchService = new AnalyticalBatchService(
//                        null,
//                        null,
//                        null,
//                        null,
//                        null);

//                    var importService = new InstrumentFileImportService(
//                        new DataFileParsingService(_ctxFactory),
//                        anBatchService,
//                        _ctxFactory,
//                        _fileStorageService,
//                        _fileStorageFolder);

//                    await using var newctx = _ctxFactory.Create;

//                    var analyticalBatchId = await importService.ImportInstrumentDataTextFile(
//                        firstCannabinoidFile,
//                        "FirstCannabinoidFile.txt",
//                        1001,
//                        "NCTL",
//                        newctx);

//                    await newctx.SaveChangesAsync();

//                    await _newBatchTestHelper.DeleteAnalysisResultsIncludingInstrumentData(analyticalBatchId);
//                }
//            }
//            catch (Exception ex)
//            {

//                throw;
//            }
//        }

//        [Trait("Category", "Unit")]
//        [Fact]
//        public async Task ImportSampleImageTest()
//        {
//            try
//            {
//                using var ctx = _ctxFactory.Create;
//                var latestSample = ctx.Samples.AsNoTracking()
//                    .Where(s => s.LabId == 1001)
//                    .OrderByDescending(s => s.ManifestSampleTypeId)
//                    .Last();

//                var firstImageFile = _newBatchTestHelper.GetFirstSampleImageResourceFile("SampleImageFiles", "SampleImageFiles");

//                var fileName = $"{latestSample.LabSampleNr}_IMG.jpg";

//                var sampleSpecification = new SampleSpecification($"{latestSample.LabSampleNr}_IMG");

//                var importService = new InstrumentFileImportService(
//                    new DataFileParsingService(_ctxFactory),
//                    null,
//                    _ctxFactory,
//                    _fileStorageService,
//                    _fileStorageFolder);

//                var result = await importService.ImportInstrumentDataImageFile(
//                    firstImageFile,
//                    fileName,
//                    1001,
//                    "NCTL",
//                    ctx);

//                await ctx.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {

//                throw;
//            }
//        }

//        [Trait("Category", "Unit")]
//        [Fact]
//        public void StoreInstrumentFileTest()
//        {
//            using var ctx = _ctxFactory.Create;

//            try
//            {
//                var analyticalBatch = ctx.AnalyticalBatches.AsNoTracking()
//                    .Include(ab => ab.AnalyticalBatchSamples)
//                    .FirstOrDefault();

//                var instrumentAnalyte = new InstrumentSampleAnalyte
//                {
//                    AnalyteId = 3
//                };

//                var instrumentSample = new InstrumentSample
//                {
//                    AnalyticalBatchSampleId = analyticalBatch.AnalyticalBatchSamples.First().Id
//                };

//                instrumentSample.InstrumentAnalytes.Add(instrumentAnalyte);

//                var instrumentFile = new InstrumentFile
//                {
//                    InstrumentTypeId = 9,
//                    InstrumentId = 2,
//                    LabId = 1001,
//                };

//                instrumentFile.InstrumentSamples.Add(instrumentSample);

//                ctx.InstrumentFiles.Add(instrumentFile);
//                ctx.SaveChanges();

//                ctx.InstrumentSampleAnalytes.Remove(instrumentAnalyte);
//                ctx.InstrumentSamples.Remove(instrumentSample);
//                ctx.InstrumentFiles.Remove(instrumentFile);
//                ctx.SaveChanges();
//            }
//            catch (Exception ex)
//            {

//                throw;
//            }
//        }
//    }
//}
