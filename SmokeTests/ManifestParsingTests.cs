//using System;
//using System.IO;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Internal;
//using Microsoft.Extensions.Configuration;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using NCLims.Business;
//using NCLims.Business.FileParsers;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using NSubstitute;

//namespace SmokeTests
//{
//    [TestClass]
//    public class ManifestParsingTests
//    {
//        private NCLimsContextFactory _ctxFactory;
//        private SelectorService _selectorService;
//        private StateBrief _state;
//        private IUserDetailService _userDetailService;
//        private LabCounterService _counterService;
//        private SampleService _sampleService;
//        private ILabTimeService _lbTimeService;

//        [TestInitialize]
//        public void Initialize()
//        {
//            var connectionString = string.Empty;

//            //connectionString = "Server=.;Database=NCLimsQALocal;Trusted_Connection=True;MultipleActiveResultSets=true";
//            connectionString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsQA;Persist Security Info = False;User ID=nclimsqauser;Password=mKjF710fZYxF;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

//            var configMoq = new Mock<IConfiguration>();
//            configMoq.SetupGet(x =>
//                    x[It.Is<string>(s => s == "ConnectionStrings:NCLimsConnection")])
//                .Returns(connectionString);
//            _ctxFactory = new NCLimsContextFactory(null, configMoq.Object);
//            _counterService = new LabCounterService(_ctxFactory);
//            _selectorService = new SelectorService(_ctxFactory);
//            _sampleService = new SampleService(_ctxFactory, _lbTimeService);
//        }

//        [TestMethod]
//        public async Task ReadMIManifest()
//        {
//            try
//            {
//                var filePath = @"C:\NCLims\Manifests\00 - Mich PP - TEST MANIFEST - 1A - AU Mix.xlsx";

//                var fileInfo = new FileInfo(filePath);
//                if (!fileInfo.Exists) throw new FileNotFoundException();


//                await using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
//                await using var stream = new MemoryStream();
//                await fs.CopyToAsync(stream);

//                var clientIdOh = 40;  //Tester Account Colorado
//                var clientIdMi = 103; //Tester Account Colorado

//                var clientId = clientIdMi;
//                var labId = 1003;
//                var manifestNr = "99999999AA";
//                var neededBy = DateTime.Now.AddDays(3);

//                //await using var stream = new FileStream(filePath, FileMode.Open);
//                //var manifestSvc = new ManifestService(_counterService, _ctxFactory, _selectorService, _sampleService);

//                //var errors = await manifestSvc.ImportMetrcExcelManifest(labId, manifestNr, neededBy, stream, 0);

//                //if (errors.Count > 0) throw new Exception($"{errors.Count} errors");

//                //var parser = new OHMetrcManifestExcelParser(fileStream);
//            }
//            catch (Exception e)
//            {
//                Console.WriteLine(e);
//                throw;
//            }
//        }

//        //[TestMethod]
//        //public async Task ReadOHManifest()
//        //{
//        //    var filePath =
//        //        @"c:\Northcoast\Metrc-Ohio-MMCPL00010-LicensedTransfers-Incoming_0000052755_Packages (2).xlsx";


//        //    try
//        //    {
//        //        //await using var fileStream = new FileStream(filePath, FileMode.Open) ;
//        //        //var parser = new OHMetrcManifestExcelParser(fileStream);
//        //    }
//        //    catch (Exception e)
//        //    {
//        //        Console.WriteLine(e);
//        //        throw;
//        //    }
//        //}

//    }
//}