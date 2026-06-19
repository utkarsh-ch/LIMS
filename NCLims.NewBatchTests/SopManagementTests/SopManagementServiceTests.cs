using System;
using System.Linq;
using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.Admin;
using NCLims.Data;
using NCLims.Data.Utilities;
using Xunit;

namespace NCLims.NewBatchTests.SopManagementTests;

//public class ConfigurationManagementServiceTests
//{
//    private readonly NCLimsContextFactory _ctxFactory;
//    private readonly SelectorService _selectorService;

//    public ConfigurationManagementServiceTests()
//    {
//        var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;";
//        //var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsFeature;Persist Security Info=False;User ID=nclimsfeatureuser;Password=Gx9nsk2Eecwj;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
//        _ctxFactory = new NCLimsContextFactory(null, ctxString);

//        _selectorService = new SelectorService(_ctxFactory);
//    }

//    [Fact]
//    public async Task ConfigurationManagement_FetchSelectors()
//    {
//        try
//        {
//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchSelectors(1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }


//    [Fact]
//    public async Task ConfigurationManagementManagement_FetchAnalyticalBatchSopSelectionResponse()
//    {
//        try
//        {
//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchAnalyticalBatchSopSelectionResponse(1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_FetchPrepBatchSopResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            var prepBatchSopId = ctx.PrepBatchSops
//                .Where(pb => pb.Name.Contains("Terpenes"))
//                .Select(pb => pb.Id)
//                .FirstOrDefault();
                
//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchPrepBatchSopRs(prepBatchSopId);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_FetchAnalyticalBatchSopResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            var anBatchSopId = ctx.AnalyticalBatchSops
//                .Where(ab => ab.Name.Contains("Terpenes"))
//                .Select(pb => pb.Id)
//                .FirstOrDefault();

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchAnalyticalBatchSopRs(anBatchSopId);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_FetchInstrumentTypeRsResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
            

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchInstrumentTypeRss(1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_UpsertInstrumentTypeRsResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchInstrumentTypeRss(1001);

//            var newRet = await sut.UpsertInstrumentTypeRss(ret, 1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_UpsertCompoundRsResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchCompoundRs();

//            var newRet = await sut.UpsertCompoundRss(ret);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_UpsertPanelResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchPanelRss(1001);

//            var newRet = await sut.UpsertPanelRss(ret, 1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_UpsertDBEnumResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchDBEnumRss(1001);

//            var newRet = await sut.UpsertDBEnumRss(ret, 1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }

//    [Fact]
//    public async Task ConfigurationManagementManagement_UpsertClientResponse()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;

//            var sut = new AdminService(_ctxFactory, _selectorService);
//            var ret = await sut.FetchClientRss(1001);

//            var newRet = await sut.UpsertClientRss(ret, 1001);
//        }
//        catch (Exception ex)
//        {
//            throw;
//        }
//    }
//}