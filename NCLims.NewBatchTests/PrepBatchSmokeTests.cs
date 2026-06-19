using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCLims.Business;
using NCLims.Business.Lims6000;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Data;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class PrepBatchSmokeTests
    {
        private NCLimsContextFactory _ctxFactory;
        public PrepBatchSmokeTests()
        {
            var cnxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
            _ctxFactory = new NCLimsContextFactory(new DummyUserResolverService(), cnxString);
        }
        [Fact]
        public async Task GeneratePrepBatchBenchsheetVm()
        {
            try
            {
                var selectorService = new SelectorService(_ctxFactory);
                var moistureContentService = new MoistureContentService();

                var x = await selectorService.LabAssetsSelector(116, DateTime.Today, false, false);

                await using var ctx = _ctxFactory.Create;
                var result = await PrepBatchBenchSheetVm.FetchBatchBenchSheetVms(1, ctx, selectorService, moistureContentService);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
