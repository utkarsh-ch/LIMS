using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCLims.Business;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Data;
using NCLims.Data.Utilities;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class LabAssetsServiceTests
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly UserDetailServiceMock _userService;
        private readonly SelectorService _selectorService;

        public LabAssetsServiceTests()
        {
            var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
            //var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsFeature;Persist Security Info=False;User ID=nclimsfeatureuser;Password=Gx9nsk2Eecwj;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            _ctxFactory = new NCLimsContextFactory(null, ctxString);

            _userService = new UserDetailServiceMock(_ctxFactory as NCLimsContextFactory, null)
            {
                Lab = new LabBrief { Id = 1001 },
                User = new UserBrief { Id = 148 },
                USState = new StateBrief { Abbreviation = "OH", Id = 2, IncludeCoaFile = false }
            };

            _selectorService = new SelectorService(_ctxFactory);


        }

        [Fact]
        public async Task GetLabAssetTypesVmsTest()
        {
            try
            {
                var sut = new LabAssetsService(_ctxFactory, _selectorService, _userService);
                var result = await sut.GetLabAssetTypeVms();

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [Fact]
        public async Task GetLabAssetTypeCategoriesTest()
        {
            try
            {
                var sut = new LabAssetsService(_ctxFactory, _selectorService, _userService);
                var result = await sut.LabAssetTypeCategories();

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [Fact]
        public async Task GetPurchasedReagentLabAssetsTest()
        {
            try
            {
                var sut = new LabAssetsService(_ctxFactory, _selectorService, _userService);
                var result = await sut.GetPurchasedReagentLabAssets();

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [Fact]
        public async Task GetPreparedReagentLabAssetsTest()
        {
            try
            {
                var sut = new LabAssetsService(_ctxFactory, _selectorService, _userService);
                var result = await sut.GetPreparedReagentLabAssets();

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [Fact]
        public async Task GetDurableLabAssetsTest()
        {
            try
            {
                var x = new DurableLabAssetVm();
                var sut = new LabAssetsService(_ctxFactory, _selectorService, _userService);
                var result = await sut.GetDurableLabAssets();

            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
