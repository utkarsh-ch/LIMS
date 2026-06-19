using NCLims.Data;

namespace NCLims.NewBatchTests;

public class AnalyticalBatchImportDataTests
{
    private readonly INCLimsContextFactory _ctxFactory;
//    private readonly NewBatchTestHelper _newBatchTestHelper;
    private ResourceInstrumentTestFileService _testFileService;


    //public AnalyticalBatchImportDataTests()
    //{
    //    var cnxString =
    //        "Server=.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true";
    //    _ctxFactory = new NCLimsContextFactory(new DummyUserResolverService(), cnxString);

    //    _newBatchTestHelper = new NewBatchTestHelper(_ctxFactory);

    //    //var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;";
    //    //_ctxFactory = new NCLimsContextFactory(null, ctxString);

    //    _testFileService = new ResourceInstrumentTestFileService();


    //}

    //[Fact]
    //public async Task FindAnalyticalBatchForSampleTest()
    //{
    //    // Preconditions - Manual setup using UI:
    //    // Dump all newbatch configuration and reload it.
    //    // Create one flower prep batch and load it with a couple of samples,
    //    // with at least one having some replicates.
    //    // Then add the prepbatch to a new analytical batch.
    //    using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
    //    {
    //        try
    //        {
    //            var anBatchBenchsheetVm = await _newBatchTestHelper.GetFirstAnalyticalBatchBenchSheet();

    //            var firstManifestSampleNumber = string.Empty;
    //            var firstManifestSampleId = 0;
    //            var sampleSpec = new SampleSpecification();
    //            foreach (var sample in anBatchBenchsheetVm.AnalyticalBatchSamples)
    //            {
    //                sampleSpec.Clear();
    //                sampleSpec.SetRawSampleName(sample.BatchSampleNr);
    //                if (sampleSpec.ControlType is not null) continue;
    //                firstManifestSampleNumber = sampleSpec.LabSampleNr;
    //                firstManifestSampleId = sample.AnalyticalBatchSampleId;
    //            }


    //            var prepBatchService = new PrepBatchService(_ctxFactory, null, null, null);

    //            var anBatchService = new AnalyticalBatchService(
    //                prepBatchService,
    //                _ctxFactory,
    //                null,
    //                null,
    //                new SampleSpecification());


    //            var fileNames = _testFileService.ResourceDirectory()
    //                .Where(fn =>
    //                    fn.Contains("Ohio")
    //                    && fn.Contains("Cannabinoids"))
    //                .ToList();

    //            var fileName = fileNames.First();

    //            var dataParsingService = new DataFileParsingService(_ctxFactory);
    //            var file = _testFileService.ReadTextFileFromResource(fileName);

    //            file = _testFileService.EditInstrumentFileValue(file, "Sample Name", '\t',
    //                $"{firstManifestSampleNumber}");

    //            var fileStorageConfiguration = new FileStorageConfiguration
    //            {
    //                LocalFolderPath = "C:/NCLimsFileStorage",
    //                Azure = null
    //            };

    //            var importService = new InstrumentFileImportService(
    //                dataParsingService,
    //                anBatchService,
    //                _ctxFactory, new SampleSpecification(),
    //                new LocalFileStorageService(fileStorageConfiguration),
    //                new AzureFileStorageFolder { SampleFolder = "Raw Data Files" }
    //            );

    //            await using var ctx = _ctxFactory.Create;

    //            await importService.ImportInstrumentDataTextFile(file, $"{firstManifestSampleNumber}.txt", 1001, "NCTL",
    //                ctx);
    //            await ctx.SaveChangesAsync();


    //            var sodokuService = new SodokuService(_ctxFactory.Create);
    //            var userService = UserDetailServiceMock.Create("OH");
    //            userService.Lab.Id = 1001;
    //            var moistureContentService = new MoistureContentService();
    //            var analyticalBatchUtilities = new AnalyticalBatchUtilities();
    //            var aggregateRollupMethod = new AggregateRollupMethod(analyticalBatchUtilities);
    //            var manifestSampleAnalysisMethod = new ManifestSampleAnalysisMethod(analyticalBatchUtilities,
    //                _ctxFactory, new MoistureContentService());
    //            var passFailService = new PassFailCompleteService(analyticalBatchUtilities);

    //            var analsysService = new Business.NewBatch.Analysis.AnalysisService(
    //                _ctxFactory,
    //                sodokuService,
    //                userService,
    //                manifestSampleAnalysisMethod,
    //                aggregateRollupMethod,
    //                analyticalBatchUtilities,
    //                passFailService,
    //                moistureContentService);

    //            await analsysService.AnalyzeAnBatchSample()
    //            scope.Complete();

    //        }
    //        catch (Exception ex)
    //        {

    //            throw;
    //        }
    //    }

    //}
}