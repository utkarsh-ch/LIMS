//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business.Lims6000;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using NSubstitute;
//using Xunit;

//namespace NCLims.NewBatchTests;

//public class SodokuServiceTests
//{
//    private NCLimsContextFactory _ctxFactory;
//    public SodokuServiceTests()
//    {
//        var resolver = Substitute.For<IUserResolverService>();
//        var connx = "Server=.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;";
//        _ctxFactory = new NCLimsContextFactory(resolver, connx);
//    }

//    [Trait("Category", "Integ")]
//    [Fact]
//    public async Task AllAnalyteLimitTest()
//    {
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            var selectorService = new SelectorService(_ctxFactory);

//            var lab = await ctx.Labs
//                .Where(l => l.Slug == "NCTLM")
//                .SingleAsync();

//            var stateId = await ctx.States
//                .Where(s => s.Id == lab.StateId)
//                .Select(s => s.Id)
//                .SingleAsync();

//            var analyteIds = await ctx.PanelAnalytes
//                .Select(pa => pa.AnalyteId)
//                .ToListAsync();

//            var limits = await ctx.AnalyteLimits.AsNoTracking()
//                .Where(an => an.StateId == stateId)
//                .ToListAsync();

//            var limitsQueryable = limits.AsQueryable();

//            var sut = new SodokuService(ctx);
//            var dupes = await sut.DuplicateTest(limitsQueryable, analyteIds, stateId, ctx);

//            await sut.DisplayDuplicates(dupes, selectorService, stateId);

//        }
//        catch (Exception ex)
//        {

//            throw;
//        }

//    }
//}