using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Data;
using NCLims.Data.Utilities;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class ReagentPrepLogServiceTests
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly SelectorService _selectorService;
        private readonly UserDetailServiceMock _userService;
            

        public ReagentPrepLogServiceTests()
        {
            var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
            //var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsFeature;Persist Security Info=False;User ID=nclimsfeatureuser;Password=Gx9nsk2Eecwj;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            _ctxFactory = new NCLimsContextFactory(null, ctxString);

            _selectorService = new SelectorService(_ctxFactory);


            _userService = new UserDetailServiceMock(_ctxFactory as NCLimsContextFactory, null)
            {
                Lab = new LabBrief { Id = 1001 },
                User = new UserBrief { Id = 148 },
                USState = new StateBrief { Abbreviation = "OH", Id = 2, IncludeCoaFile = false }
            };
        }

        [Fact]
        public async void CreateOrGetReagentPrepLogBenchSheetTest()
        {
            //try
            //{
            //    var sut = new ReagentPrepLogService(_ctxFactory, _selectorService, _userService);
            //    using var ctx = _ctxFactory.Create;

            //    var labAssetTypeId = ctx.LabAssetTypes
            //        .Where(lat =>
            //            lat.Category == "Standard"
            //            && lat.SubCategory == "PDS 1"
            //            && lat.SubSubCategory == "Terpenes")
            //        .Select(lat => lat.Id)
            //        .ToList();
            //    var x = await sut.CreateOrGetReagentPrepLogBenchSheet(labAssetTypeId.First());
            //}
            //catch (Exception ex)
            //{

            //    throw;
            //}


        }
    }
}
