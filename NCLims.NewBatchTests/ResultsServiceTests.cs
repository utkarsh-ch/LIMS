//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using NCLims.Business;
//using NCLims.Business.FileStorage;
//using NCLims.Business.Lims6000;
//using NCLims.Business.Lims6000.Analysis;
//using NCLims.Business.Lims6000.LabAssets;
//using NCLims.Business.Lims6000.Parsers;
//using NCLims.Business.Lims6000.Results;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using NCLims.Models;
//using NCLims.Models.Lims6000.Analytical;
//using Xunit;

//namespace NCLims.NewBatchTests;

//public class ResultsServiceTests
//{
//    private readonly INCLimsContextFactory _ctxFactory;
//    private readonly IUserDetailService _userService;
//    private readonly IPrepBatchService _prepBatchService;
//    private readonly IAnalyticalBatchService _analyticalBatchService;
//    private readonly INBAnalysisService _analysisService;
//    private readonly ILabCounterService _labCounterService;
//    private readonly LightweightReportingService _reportLeight;
//    private readonly IMoistureContentService _moistureContentService;
//    private readonly NewBatchTestHelper _newBatchTestHelper;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly AzureFileStorageFolder _fileStorageFolder;
//    private readonly InstrumentFileImportService _instrumentFileImportService;
//    private readonly QCValidationService _qcValidationService;
//    private readonly ILabAssetsService _labAssetService;
//    private readonly SelectorService _selectorService;

//    public ResultsServiceTests()
//    {
//        var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
//        //var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsFeature;Persist Security Info=False;User ID=nclimsfeatureuser;Password=Gx9nsk2Eecwj;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
//        _ctxFactory = new NCLimsContextFactory(null, ctxString);

//        _newBatchTestHelper = new NewBatchTestHelper(_ctxFactory);

//        var fileStorageConfiguration = new FileStorageConfiguration
//        {
//            LocalFolderPath = @"c:\NCLimsFileStorage",
//            Azure = null
//        };
//        _fileStorageService = new LocalFileStorageService(fileStorageConfiguration);

//        _fileStorageFolder = new AzureFileStorageFolder
//        {
//            SampleFolder = "Sample Images"
//        };

//        _labCounterService = new LabCounterService(_ctxFactory as NCLimsContextFactory);
//        _userService = new UserDetailServiceMock(_ctxFactory as NCLimsContextFactory, null)
//        {
//            Lab = new LabBrief { Id = 1001 },
//            User = new UserBrief { Id = 148 },
//            USState = new StateBrief { Abbreviation = "OH", Id = 2, IncludeCoaFile = false }
//        };

//        _selectorService = new SelectorService(_ctxFactory);

//        _labAssetService = new LabAssetsService(_ctxFactory, _selectorService, _userService);

//        _prepBatchService = new PrepBatchService(_ctxFactory, _labCounterService, _userService, _labAssetService);

//        _analyticalBatchService = new AnalyticalBatchService(_prepBatchService, _ctxFactory as NCLimsContextFactory,
//            _userService, _labCounterService, _labAssetService);

//        var anBatchUtilities = new AnalyticalBatchUtilities();
//        _moistureContentService = new MoistureContentService();

//        var analysisMethod =
//            new ManifestSampleAnalysisMethod(anBatchUtilities, _ctxFactory, _moistureContentService);

//        var aggregateRollupMethod = new AggregateRollupMethod(anBatchUtilities);

//        var sodokuService = new SodokuService(_ctxFactory.Create);

//        var qcValidationService = new QCValidationService(_ctxFactory);

//        var potencyTargetService = new PotencyTargetAnalysisService(_ctxFactory as NCLimsContextFactory);

//        _analysisService = new NBAnalysisService(
//            _ctxFactory,
//            sodokuService,
//            analysisMethod,
//            aggregateRollupMethod,
//            anBatchUtilities,
//            new PassFailCompleteService(anBatchUtilities),
//            _moistureContentService,
//            qcValidationService,
//            potencyTargetService);

//        _reportLeight = new LightweightReportingService(_ctxFactory, _analyticalBatchService, _prepBatchService);

//        _instrumentFileImportService = new InstrumentFileImportService(
//            new DataFileParsingService(_ctxFactory),
//            _analyticalBatchService as AnalyticalBatchService,
//            _ctxFactory,
//            _fileStorageService,
//            _fileStorageFolder);

//        _qcValidationService = new QCValidationService(_ctxFactory);

//    }

//    #region Generate Data ----------------------------------------------------------------------

//    /// <summary>   
//    /// Generates a prepbatch in an analysis batch by harvesting data from
//    /// a legacy sample.   This can be run repeatedly as it deletes any rows
//    /// in tables that it produced in a previous run.
//    ///
//    /// This data can be used for running the ResultService tests below that produce
//    /// results VMs.
//    /// </summary>
//    /// <returns></returns>
//    ///
//    /// This one is deprecated.  Use the TerpenesDataImportTest() below instead.
//    [Fact]
//    public async Task IntegratedAnalysisTest()
//    {
//        var labSampleNr = 120191;
//        try
//        {
//            var sut = new AnalysisTestService(
//                _userService,
//                _prepBatchService,
//                _analyticalBatchService,
//                _analysisService,
//                _moistureContentService,
//                _ctxFactory as NCLimsContextFactory,
//                _reportLeight
//            );

//            await sut.DeleteAllNewBatchStuff(labSampleNr);
//            await sut.GenerateNewBatchGraphs(labSampleNr);
//            await sut.AnalyzeManifestSample(labSampleNr);
//            var filespecs = await sut.GenerateLightweightReportFiles(labSampleNr);
//            await sut.WriteReportFilesToFileSystem(filespecs);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    /// <summary>
//    /// This test imports and analyzes a series of real instrument data files that are embedded
//    /// resources in the test DLL.   The files represent a number of manifest samples
//    /// and control samples.   It creates an AnalyticalBatch that includes two created
//    /// PrepBatches.
//    ///
//    /// This data can be used for running the ResultService tests below that produce
//    /// results VMs.  It is a much more comprehensive set of data than the IntegratedAnalysisTest
//    /// above.
//    /// </summary>
//    /// <returns></returns>

//    [Fact]
//    public async Task TerpenesDataImportTest()
//    {
//        try
//        {
//            //do
//            //{
//                var terpenesDataLoadService = new TerpeneDataLoadService(
//                  _ctxFactory,
//                  _prepBatchService,
//                  _analyticalBatchService,
//                  _newBatchTestHelper,
//                  _fileStorageService,
//                  _fileStorageFolder,
//                  _instrumentFileImportService,
//                  _analysisService,
//                  _labAssetService);

//                await terpenesDataLoadService.DoItAll();
////                Debug.WriteLine(".");
////            } while (true);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    #endregion

//    #region Produce ResultService View Models --------------------------------------------------------

    

//    [Fact]
//    public async Task ResultService_RawResultsTest()
//    {
//        var resultsService = new ResultService(_ctxFactory as NCLimsContextFactory, _qcValidationService);
//        try
//        {

//            await using var ctx = _ctxFactory.Create;

//            var prepBatchManifestSampleId = ctx.PrepBatchManifestSamples
//                .Where(pbs =>
//                    pbs.AssayRequest.SamplePanel.Panel.PanelType == Panel.PanelTypes.Terpenes
//                    && pbs.AssayRequest.SamplePanel.Sample.LabSampleNr == 123733)
//                .Select(pbs => pbs.Id)
//                .SingleOrDefault();

//            var analyticalBatchId = ctx.AnalyticalBatchPrepSamples
//                .Where(abs => abs.PrepBatchSample.Id == prepBatchManifestSampleId)
//                .Select(abs => abs.AnalyticalBatchId)
//                .SingleOrDefault();

//            var results = await resultsService.RawDataResults(analyticalBatchId);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    /// <summary>
//    ///  For data, run the unit test NCLims.NewBatchTests.AnalysisTestServiceTests.IntegratedAnalysisTest();
//    /// </summary>
//    /// <returns></returns>

//    [Fact]
//    public async Task ResultService_PrepBatchResultsTest1()
//    {
//        var resultsService = new ResultService(_ctxFactory as NCLimsContextFactory, _qcValidationService);
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var prepBatchId = ctx.PrepBatchManifestSamples
//                .Where(pbs =>
//                    pbs.AssayRequest.SamplePanel.Panel.PanelType == Panel.PanelTypes.Terpenes
//                    && pbs.AssayRequest.SamplePanel.Sample.LabSampleNr == 123733)
//                .Select(pbs => pbs.PrepBatchId)
//                .SingleOrDefault();

//            var results = await resultsService.GetPrepBatchResultsVm(prepBatchId);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    [Fact]
//    public async Task ResultsService_GetInternalStandardResultsVmTest()
//    {
//        var resultsService = new ResultService(_ctxFactory as NCLimsContextFactory, _qcValidationService);
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var analyticalBatchId = ctx.PrepBatchManifestSamples
//                .Where(pbs => 
//                    pbs.BatchSampleNr == "123733"
//                    && pbs.AssayRequest.SamplePanel.Panel.PanelType == Panel.PanelTypes.Terpenes)
//                .Select(pbs => pbs.PrepBatch.AnalyticalBatchId)
//                .SingleOrDefault();

//            var results = await resultsService.GetInternalStandardResultsVm(analyticalBatchId.Value);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    [Fact]
//    public async Task ResultsService_GetBlankStandardsResultsTest()
//    {
//        var resultsService = new ResultService(_ctxFactory as NCLimsContextFactory, _qcValidationService);
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var analyticalBatchId = ctx.PrepBatchManifestSamples
//                .Where(pbs =>
//                    pbs.BatchSampleNr == "123733"
//                    && pbs.AssayRequest.SamplePanel.Panel.PanelType == Panel.PanelTypes.Terpenes)
//                .Select(pbs => pbs.PrepBatch.AnalyticalBatchId)
//                .SingleOrDefault();

//            var results =
//                await resultsService.GetAnalyticalBlankStandardResultsVm(analyticalBatchId.Value,
//                    ControlSampleType.SBIS);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    [Fact]
//    public async Task GetRecoveryResultsTest()
//    {
//        var resultsService = new ResultService(_ctxFactory as NCLimsContextFactory, _qcValidationService);
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var analyticalBatchId = ctx.PrepBatchManifestSamples
//                .Where(pbs =>
//                    pbs.BatchSampleNr == "123733"
//                    && pbs.AssayRequest.SamplePanel.Panel.PanelType == Panel.PanelTypes.Terpenes)
//                .Select(pbs => pbs.PrepBatch.AnalyticalBatchId)
//                .SingleOrDefault();

//            var results =
//                await resultsService.GetRecoveryResults(analyticalBatchId.Value, ControlSampleType.ICV);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    [Fact]
//    public async Task TerpenesDataAnalysisTest()
//    {
//        try
//        {
//            var analysisTestService = new AnalysisTestService(
//                _userService,
//                _prepBatchService,
//                _analyticalBatchService,
//                _analysisService,
//                _moistureContentService,
//                _ctxFactory as NCLimsContextFactory, 
//                _reportLeight);
            
//            await analysisTestService.AnalyzeManifestSample(123733);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }
//    }

//    #endregion
//}