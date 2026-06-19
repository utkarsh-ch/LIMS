using NCLims.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCLims.Business;
using NCLims.Business.Lims6000;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class PrepBatchServiceIntegrationTests
    {
        private readonly INCLimsContextFactory _ctxFactory;
        private readonly ILabCounterService _labCounterService;
        private readonly IUserDetailService _userService;

        public PrepBatchServiceIntegrationTests()
        {
            var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
            _ctxFactory = new NCLimsContextFactory(null, ctxString);

            _labCounterService = new LabCounterService(_ctxFactory as NCLimsContextFactory);
            _userService = new UserDetailServiceMock(_ctxFactory as NCLimsContextFactory, null)
            {
                Lab = new LabBrief { Id = 1001 }
            };

        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task UnbatchedAssayRequestCount()
        {
            try
            {
                var sut = new PrepBatchService(_ctxFactory, _labCounterService, _userService, null);
                var result = await sut.UnbatchedAssayRequestCount("PotInfusedProducts", 1001);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
