using System;
using AutoFixture;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Data;
using NCLims.Data.Utilities;
using NSubstitute;
using Xunit.Abstractions;

namespace NCLims.BusinessTests;

public class ManifestServiceTests
{
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly NCLimsContext _ctx;
    private readonly NCLimsContextFactory _ctxFactory;
    private readonly IFixture _fixture;
    //private LabBrief _lab;
    private SelectorService _selectorService;
    private StateBrief _state;
    private readonly ITestOutputHelper _testOutputHelper;
    private IUserDetailService _userDetailService;
    private LabCounterService _counterService;

    public ManifestServiceTests(ITestOutputHelper testOutputHelper)
    {
        var contextOptions = new DbContextOptionsBuilder<NCLimsContext>()
            .UseInMemoryDatabase(databaseName: $"NCLims-{Guid.NewGuid()}")
            .Options;

        var resolver = Substitute.For<IUserResolverService>();

        _authenticationStateProvider = Substitute.For<AuthenticationStateProvider>();
        _counterService = Substitute.For<ILabCounterService>() as LabCounterService;
        _ctxFactory = Substitute.For<INCLimsContextFactory>() as NCLimsContextFactory;
        _ctx = new NCLimsContext(contextOptions, resolver);
        _ctxFactory.Create.Returns(_ctx);
        _fixture = new Fixture();
        _selectorService = Substitute.For<ISelectorService>() as SelectorService;
        _testOutputHelper = testOutputHelper;
        _userDetailService = Substitute.For<IUserDetailService>();
    }

    #region [ManifestService Constructor Tests]

    //[Fact]
    //public void ManifestService_Initializes_Without_Errors()
    //{
    //    Action action = () =>
    //    {
    //        var service = new ManifestService(_counterService, _ctxFactory, _selectorService);
    //        service.Should().NotBeNull();
    //    };

    //    action.Should().NotThrow();
    //}

    //[Fact]
    //public void ManifestService_Guard_CounterService_Is_Not_Null()
    //{
    //    _counterService = null;
    //    Action action = () =>
    //    {
    //        var service = new ManifestService(_counterService, _ctxFactory, _selectorService);
    //        service.Should().NotBeNull();
    //    };

    //    action.Should().ThrowExactly<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'counterService')");
    //}
        
    //[Fact]
    //public void ManifestService_Guard_CtxFactory_Is_Not_Null()
    //{
    //    _ctxFactory = null;
    //    Action action = () =>
    //    {
    //        var service = new ManifestService(_counterService, _ctxFactory, _selectorService);
    //        service.Should().NotBeNull();
    //    };

    //    action.Should().ThrowExactly<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'ctxFactory')");
    //}
        
    //[Fact]
    //public void ManifestService_Guard_SelectorService_Is_Not_Null()
    //{
    //    _selectorService = null;
    //    Action action = () =>
    //    {
    //        var service = new ManifestService(_counterService, _ctxFactory, _selectorService);
    //        service.Should().NotBeNull();
    //    };

    //    action.Should().ThrowExactly<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'selectorService')");
    //}

    //[Fact]
    //public async Task ImportMetrcExcelManifest_Runs_Without_Errors()
    //{
    //    var metrcManifestNr = "1234567890";


    //    var clientId = _fixture.Create<int?>();
    //    var labId = _fixture.Create<int>();
    //    var neededBy = _fixture.Create<DateTime>();
    //    await using var stream = Substitute.For<Stream>();

    //    var parser = Substitute.For<MetrcManifestExcelParser>();

    //    var sutEx = Substitute.For<ManifestService>(_httpClient, _ctxFactory, _userDetailService);
    //    var result = await sutEx.ImportMetrcExcelManifest(clientId, labId, metrcManifestNr, neededBy, stream);

    //}


    #endregion
}