//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business;
//using NCLims.Business.Lims6000;
//using NCLims.Business.Lims6000.Analysis;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using NCLims.Models.Lims6000;
//using NCLims.Models.Lims6000.Analytical;

//namespace NCLims.NewBatchTests
//{
//    public class NewBatchTestHelper
//    {
//        private readonly INCLimsContextFactory _ctxFactory;
//        private readonly ResourceInstrumentTestFileService _testFileService;
//        private readonly IAnalyticalBatchService _analyticalBatchService;

//        public NewBatchTestHelper(
//            INCLimsContextFactory ctxFactory)
//        {
//            _ctxFactory = ctxFactory;
//            _testFileService = new ResourceInstrumentTestFileService();
//        }

//        public async Task<AnalyticalBatchBenchSheetVm> GetFirstAnalyticalBatchBenchSheet()
//        {
//            var moistureContentService = new MoistureContentService();
//            var labCounterService = new LabCounterService(_ctxFactory as NCLimsContextFactory);
//            var selectorService = new SelectorService(_ctxFactory);
//            var prepBatchService = new PrepBatchService(
//                _ctxFactory,
//                labCounterService,
//                null,
//                null);

//            var analyticalBatchService = new AnalyticalBatchService(
//                prepBatchService,
//                _ctxFactory,
//                null,
//                labCounterService,
//                null);

//            var firstAnBatch = GetFirstAnalyticalBatch();
//            var anBenchSheetService =
//                new AnalyticalBatchBenchSheetService(_ctxFactory, new SelectorService(_ctxFactory), moistureContentService, analyticalBatchService);
//            return await anBenchSheetService.FetchAnalyticalBatchBenchSheetVm(firstAnBatch.Id);
//        }

//        public string GetFirstInstrumentResourceTextFile(string contains1, string contains2)
//        {
//            var resourceFilenames = GetResourceTestFileNames(contains1, contains2);
//            var firstName = resourceFilenames.First();

//            return ReadTextFileFromResource(firstName);
//        }

//        public byte[] GetFirstSampleImageResourceFile(string contains1, string contains2)
//        {
//            var resourceFilenames = GetResourceTestFileNames(contains1, contains2);
//            var firstName = resourceFilenames.First();

//            return ReadByteFileFromResource(firstName);
//        }

//        public AnalyticalBatch GetFirstAnalyticalBatch()
//        {
//            using var ctx = _ctxFactory.Create;
//            return ctx.AnalyticalBatches.AsNoTracking()
//                .First();
//        }

//        public List<AnalyticalBatchPrepManifestSample> GetAnalyticalPrepBatchSamples(int analyticalBatchId)
//        {
//            using var ctx = _ctxFactory.Create;
//            var anBatchSamples = ctx.AnalyticalBatchPrepManifestSamples.AsNoTracking()
//                .Include(s => s.PrepBatchSample)
//                .Where(abs => abs.AnalyticalBatchId == analyticalBatchId)
//                .ToList();

//            return anBatchSamples;
//        }

//        public List<string> GetResourceTestFileNames(string contains1, string contains2)
//        {
//            return _testFileService.ResourceDirectory()
//                .Where(fn =>
//                    fn.Contains(contains1)
//                    && fn.Contains(contains2))
//                .ToList();
//        }

//        public string ReadTextFileFromResource(string fileName)
//        {
//            return _testFileService.ReadTextFileFromResource(fileName);
//        }

//        public byte[] ReadByteFileFromResource(string fileName)
//        {
//            return _testFileService.ReadBytesFileFromResource(fileName);
//        }

//        public string EditInstrumentFileValue(string fileText, string key, char delimiter, string newValue)
//        {
//            return _testFileService.EditInstrumentFileValue(fileText, key, delimiter, newValue);
//        }

//        public async Task DeleteAnalysisResultsIncludingInstrumentData(int analyticalBatchId)
//        {
//            await using var ctx = _ctxFactory.Create;

//            var analyticalBatch = await ctx.AnalyticalBatches
//                .Include(ab => ab.AnalyticalBatchSamples)
//                .ThenInclude(abs => abs.SampleAnalyteResults)
//                .Where(ab => ab.Id == analyticalBatchId)
//                .SingleOrDefaultAsync();

//            if (analyticalBatch is null) return;
//            foreach (var sample in analyticalBatch.AnalyticalBatchSamples)
//                foreach (var result in sample.SampleAnalyteResults)
//                    ctx.AnalyticalBatchSampleAnalyteResults.Remove(result);

//            await ctx.SaveChangesAsync();
//        }
//    }
//}
