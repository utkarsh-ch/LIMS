using System;
using System.Threading.Tasks;
using NCLims.Business;
using NCLims.Data;
using NCLims.Data.Utilities;
using Xunit;

namespace NCLims.NewBatchTests;

//public class NavMenuTests
//{
//    private const string connectionString = @"Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;";
//    private INCLimsContextFactory _contextFactory;
//    private IPrepBatchService _prepBatchService;
//    private ILabCounterService _labCounterService;
//    private IUserDetailService _userDetailService;
//    private ISelectorService _selectorService;
//    private IAnalyticalBatchService _analyticalBatchService;

//    public NavMenuTests()
//    {
//        var userResolverService = new DummyUserResolverService();
//        _contextFactory = new NCLimsContextFactory(userResolverService, connectionString);
//        _labCounterService = new LabCounterService(_contextFactory as NCLimsContextFactory);
//        _selectorService = new SelectorService(_contextFactory);
//        _userDetailService = new UserDetailServiceMock(_contextFactory as NCLimsContextFactory)
//        {
//            Lab = new LabBrief()
//            {
//                Id = 1001
//            }
//        };
//        _prepBatchService =
//            new PrepBatchService(_contextFactory, _labCounterService, _userDetailService);
//        _analyticalBatchService =
//            new AnalyticalBatchService(_prepBatchService, _contextFactory, _userDetailService, _labCounterService,
//                new SampleSpecification());
//    }

//    [Fact]
//    [Trait("Category", "Integration")]
//    public async Task FetchMainNavMenuTest()
//    {
//        try
//        {
//            var userService = new UserDetailServiceMock(_contextFactory as NCLimsContextFactory)
//            {
//                Lab = new LabBrief
//                {
//                    Id = 1001
//                }
//            };

//            var sut = new NavMenuService(userService, _contextFactory, _prepBatchService, _analyticalBatchService);

//            var result = await sut.GetNavMenu(NavMenuKey.MainNavMenu);
//        }
//        catch (Exception ex)
//        {

//            throw;
//        }

//    }
//}