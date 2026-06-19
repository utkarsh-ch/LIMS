//using NCLims.Business.FileStorage;
//using NCLims.Business;
//using NCLims.Data;
//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using NCLims.Business.Lims6000;
//using NCLims.Business.Lims6000.LabAssets;
//using Xunit;
//using NCLims.Data.Utilities;
//using NCLims.Models.Lims6000.LabAssets;

//namespace NCLims.NewBatchTests;

//public class LabDocumentServiceTests
//{
//    private readonly INCLimsContextFactory _ctxFactory;
//    private readonly IUserDetailService _userService;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly AzureFileStorageFolder _fileStorageFolder;
//    private readonly InstrumentFileImportService _instrumentFileImportService;
//    private readonly ResourceInstrumentTestFileService _resourceInstrumentTestFileService;
//    private readonly ISelectorService _selectorService;
//    private readonly IUserDetailService _userDetailService;

//    public LabDocumentServiceTests()
//    {
//        var ctxString =
//            "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
//        //var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsFeature;Persist Security Info=False;User ID=nclimsfeatureuser;Password=Gx9nsk2Eecwj;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
//        _ctxFactory = new NCLimsContextFactory(null, ctxString);

//        var fileStorageConfiguration = new FileStorageConfiguration
//        {
//            LocalFolderPath = @"c:\NCLimsFileStorage",
//            Azure = null
//        };
//        _fileStorageService = new LocalFileStorageService(fileStorageConfiguration);

//        _fileStorageFolder = new AzureFileStorageFolder
//        {
//            SampleFolder = "Sample Images",
//            LabDocumentsFolder = "Lab Documents"
//        };

//        _userService = new UserDetailServiceMock(_ctxFactory as NCLimsContextFactory, null)
//        {
//            Lab = new LabBrief { Id = 1001, Slug = "NCTL" },
//            User = new UserBrief { Id = 148 },
//            USState = new StateBrief { Abbreviation = "OH", Id = 2, IncludeCoaFile = false }
//        };

//        _resourceInstrumentTestFileService = new ResourceInstrumentTestFileService();
//    }

//    [Fact]
//    public async Task AddDocumentToLabAssetTypeTest()
//    {
//        var assetTypeId = 0;
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            {
//                var anAssetType = ctx.LabAssetTypes
//                    .First(lat => lat.LabId == _userService.Lab.Id);

//                assetTypeId = anAssetType.Id;

//                var fileNames = _resourceInstrumentTestFileService.ResourceDirectory()
//                    .Where(fn =>
//                        fn.Contains("Ohio")
//                        && fn.Contains("Cannabinoids"))
//                    .ToList();

//                var docBytes = _resourceInstrumentTestFileService.ReadBytesFileFromResource(fileNames.First());

//                // The stuff above is all setup for the test.  You should already have an Id for the thing you will be 
//                // binding the doc to.

//                // Make a new document if this is the first version for a particular document.  Otherwise, use the existing
//                // LabDocumentVm.   
//                var labAssetTypeDoc = new LabAssetTypeLabDocumentVm
//                {
//                    DocFormatType = DocFormatType.Text,
//                    Folder = "Any Folder",
//                    Name = Guid.NewGuid()
//                        .ToString(), // The user should supply the name.  I use a Guid here for test purposes.
//                    BoundItemId = anAssetType.Id
//                };

//                var sut = new LabDocumentService(_userService, _ctxFactory, _fileStorageService, _fileStorageFolder, _selectorService,_userDetailService);

//                var labDocVersionVm = sut.AddDocument(1001, fileNames.First(), docBytes, "1", DateTime.Now);
//                labAssetTypeDoc.DocumentVersions.Add(labDocVersionVm);

//                await sut.UpsertLabAssetTypeLabDocuments(new[] { labAssetTypeDoc }.ToList());
//            }

//            // Retrieve the document using the service.
//            var sut1 = new LabDocumentService(_userService, _ctxFactory, _fileStorageService, _fileStorageFolder, _selectorService, _userDetailService);
//            var docVms = await sut1.GetLabAssetTypeLabDocumentVms(assetTypeId);

//            var docBytes1 = await sut1.FetchDocBytes(docVms.First().DocumentVersions.First().FileStorageId);

//        }
//        catch (Exception ex)
//        {

//            throw;
//        }

//    }
//}