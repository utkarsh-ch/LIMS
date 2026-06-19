//using System;
//using System.Collections.Generic;
//using System.Net.Http;
//using AutoFixture;
//using FluentAssertions;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using NSubstitute;
//using Xunit;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Components.Authorization;
//using NCLims.Business;
//using NCLims.Business.FileStorage;
//using NCLims.Models;
//using Xunit.Abstractions;


//namespace NCLims.ConfidentCannabisApi.Tests;

//public class CcApiServiceTests
//{
//    private readonly AuthenticationStateProvider _authenticationStateProvider;
//    private string _base64String;
//    private readonly NCLimsContext _ctx;
//    private INCLimsContextFactory _ctxFactory;
//    private readonly IFixture _fixture;
//    private HttpClient _httpClient;
//    private LabBrief _lab;
//    private StateBrief _state;
//    private readonly ITestOutputHelper _testOutputHelper;
//    private IUserDetailService _userDetailService;
//    private readonly IFileStorageService _fileStorageService;
//    private readonly AzureFileStorageFolder _azureFileStorageFolder;

//    public CcApiServiceTests(ITestOutputHelper testOutputHelper)
//    {
//        var contextOptions = new DbContextOptionsBuilder<NCLimsContext>()
//            .UseInMemoryDatabase(databaseName: $"NCLims-{Guid.NewGuid()}")
//            .Options;

//        var resolver = Substitute.For<IUserResolverService>();

//        _authenticationStateProvider = Substitute.For<AuthenticationStateProvider>();
//        Substitute.For<ICcSampleCsvParser>();
//        _ctxFactory = Substitute.For<INCLimsContextFactory>();
//        _ctx = new NCLimsContext(contextOptions, resolver);
//        _ctxFactory.Create.Returns(_ctx);
//        _fixture = new Fixture();
//        _httpClient = Substitute.For<HttpClient>();
//        _testOutputHelper = testOutputHelper;
//        _userDetailService = Substitute.For<IUserDetailService>();
//        _fileStorageService = Substitute.For<IFileStorageService>();
//        _azureFileStorageFolder = Substitute.For<AzureFileStorageFolder>();
//    }

//    #region [CcApiService Constructor Tests]
//    [Fact]
//    public void CcApiService_Initializes_Without_Errors()
//    {
//        ArrangeService();

//        Action action = () =>
//        {
//            var ccApiService = new CcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);
//            ccApiService.Should().NotBeNull();
//        };

//        action.Should().NotThrow();
//    }

//    [Fact]
//    public void CcApiService_Guard_HttpClient_Is_Null()
//    {
//        _httpClient = null;

//        Action action = () =>
//        {
//            var ccApiService = new CcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);
//        };

//        action.Should().ThrowExactly<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'httpClient')");
//    }

//    [Fact]
//    public void CcApiService_Guard_CtxFactory_Is_Null()
//    {
//        _ctxFactory = null;

//        Action action = () =>
//        {
//            var ccApiService = new CcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);
//        };

//        action.Should().ThrowExactly<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'ctxFactory')");
//    }

//    [Fact]
//    public void CcApiService_Guard_UserDetailService_Is_Null()
//    {
//        _userDetailService = null;

//        Action action = () =>
//        {
//            var ccApiService = new CcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);
//        };

//        action.Should().ThrowExactly<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'userDetailService')");
//    }

//    [Fact]
//    public void Setup_Prevents_Lab_Is_Null()
//    {
//        _userDetailService.Lab.Returns((LabBrief)null);

//        var sut = new ExposeCcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);

//        Func<Task> action = async () => await sut.SetupApiKeyAndSecrteKey();

//        action.Should().ThrowExactlyAsync<NullReferenceException>().WithMessage($"{nameof(Lab)} is not defined");
//    }

//    [Fact]
//    public void Setup_Prevents_ApiKey_As_Default()
//    {
//        var base64String = "9OTnLY8SXLQmrZegOs9b8Q=="; // Encrypted value of "Fred"

//        var state = _fixture.Build<StateBrief>()
//            .With(f => f.Abbreviation, "OH")
//            .Create();

//        var lab = _fixture.Build<LabBrief>()
//            .With(f => f.CcApiKey, (Guid?)null)
//            .With(f => f.CcSecretKey, base64String)
//            .With(f => f.USState, state)
//            .Without(f => f.LabLicenses)
//            .Create();

//        _userDetailService.Lab.Returns(lab);

//        var sut = new ExposeCcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);

//        Func<Task> action = async () => await sut.SetupApiKeyAndSecrteKey();

//        action.Should().ThrowExactlyAsync<ArgumentException>().Where(x => x.Message.Contains("Parameter [apiKey] is default value"));
//    }

//    [Fact]
//    public void Setup_Prevents_ApiKey_As_Empty_Guid()
//    {
//        var base64String = "9OTnLY8SXLQmrZegOs9b8Q=="; // Encrypted value of "Fred"

//        var state = _fixture.Build<StateBrief>()
//            .With(f => f.Abbreviation, "OH")
//            .Create();

//        var lab = _fixture.Build<LabBrief>()
//            .With(f => f.CcApiKey, Guid.Empty)
//            .With(f => f.CcSecretKey, base64String)
//            .With(f => f.USState, state)
//            .Without(f => f.LabLicenses)
//            .Create();

//        _userDetailService.Lab.Returns(lab);

//        var sut = new ExposeCcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);

//        Func<Task> action = async () => await sut.SetupApiKeyAndSecrteKey();

//        action.Should().ThrowExactlyAsync<ArgumentException>().WithMessage("Parameter [apiKey] is default value for type Guid (Parameter 'apiKey')");
//    }

//    [Fact]
//    public void Setup_Prevents_SecretKey_As_Null()
//    {
//        var state = _fixture.Build<StateBrief>()
//            .With(f => f.Abbreviation, "OH")
//            .Create();

//        var lab = _fixture.Build<LabBrief>()
//            .With(f => f.CcSecretKey, (string)null)
//            .With(f => f.USState, state)
//            .Without(f => f.LabLicenses)
//            .Create();

//        _userDetailService.Lab.Returns(lab);

//        var sut = new ExposeCcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);

//        Func<Task> action = async () => await sut.SetupApiKeyAndSecrteKey();

//        action.Should().ThrowExactlyAsync<ArgumentNullException>().WithMessage("Value cannot be null. (Parameter 'secretKey')");
//    }

//    [Fact]
//    public void Setup_Prevents_SecretKey_As_Empty()
//    {
//        var state = _fixture.Build<StateBrief>()
//            .With(f => f.Abbreviation, "OH")
//            .Create();

//        var lab = _fixture.Build<LabBrief>()
//            .With(f => f.CcSecretKey, string.Empty)
//            .With(f => f.USState, state)
//            .Without(f => f.LabLicenses)
//            .Create();

//        _userDetailService.Lab.Returns(lab);

//        var sut = new ExposeCcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);

//        Func<Task> action = async () => await sut.SetupApiKeyAndSecrteKey();

//        action.Should().ThrowExactlyAsync<ArgumentException>().Where(x => x.Message.Contains($"Required input secretKey was empty."));
//    }

//    [Fact]
//    public void Setup_Prevents_SecretKey_As_Not_Base64String()
//    {
//        var badBase64String = _fixture.Create<string>(); // Encrypted value of "Fred"

//        var state = _fixture.Build<StateBrief>()
//            .With(f => f.Abbreviation, "OH")
//            .Create();

//        var lab = _fixture.Build<LabBrief>()
//            .With(f => f.CcSecretKey, badBase64String)
//            .With(f => f.USState, state)
//            .Without(f => f.LabLicenses)
//            .Create();

//        _userDetailService.Lab.Returns(lab);

//        var sut = new ExposeCcApiService(_httpClient, _ctxFactory, _userDetailService, _fileStorageService, _azureFileStorageFolder);

//        Func<Task> action = async () => await sut.SetupApiKeyAndSecrteKey();

//        //action.Should().ThrowAsync<AggregateException>().WithInnerExceptionExactly<FormatException>()
//        //    .Where(x => x.Message.Contains("The input is not a valid Base-64 string"));

//        action.Should().ThrowAsync<AggregateException>().WithMessage("%The input is not a valid Base-64 string%");
//    }

//    #endregion

//    #region [ImportCcSamplesIds Tests]
//    [Fact]
//    public async Task ImportCcSamplesIds_Runs_Without_Errors()
//    {
//        var metrcManifestNr = "1234567890";

//        await using var stream = Substitute.For<Stream>();

//        var manifestRecord = _fixture.Build<Manifest>()
//            .With(x => x.MetrcManifestId, metrcManifestNr)
//            .Without(x => x.ClientStateLicense)
//            .Without(x => x.Lab)
//            .Without(x => x.Samples)
//            .Create();

//        var ccSamples = _fixture.Build<CcSampleImport>()
//            .With(x => x.ManifestId, metrcManifestNr)
//            .CreateMany(3)
//            .ToList();

//        var errors = new List<string>();

//        var sutEx = Substitute.For<ExposeCcApiService>(_httpClient, _ctxFactory, _userDetailService);

//        var ccSampleCsvParser = Substitute.For<ICcSampleCsvParser>();
//        ccSampleCsvParser.Samples.Returns(ccSamples);
//        ccSampleCsvParser.Errors.Returns(errors);

//        _ctx.Manifests.AsNoTracking();
//        _ctx.Samples.AsNoTracking();

//        await _ctx.Manifests.AddAsync(manifestRecord);

//        foreach (var ccSampleImport in ccSamples)
//        {
//            var sample = _fixture.Build<Sample>()
//                .With(x => x.ConfidentCannabisId, ccSampleImport.SampleId)
//                .With(x => x.ManifestId, manifestRecord.Id)
//                .With(x => x.MetrcPackageNr, ccSampleImport.RegulatorId)
//                .With(x => x.Notes, "For Testing")
//                .Without(x => x.Images)
//                .Without(x => x.ItemCategory)
//                .Without(x => x.Location)
//                .Without(x => x.Lab)
//                .Without(x => x.Manifest)
//                .Without(x => x.SamplePanels)
//                .Without(x => x.RawDataFiles)
//                .Create();

//            await _ctx.Samples.AddAsync(sample);
//        }

//        await _ctx.SaveChangesAsync();

//        var samples = await _ctx.Samples.AsNoTracking().ToListAsync();

//        var result = await sutEx.ImportCcSampleIds(metrcManifestNr, stream, ccSampleCsvParser);

//        sutEx.Received(2);

//        result.Should().HaveCount(0, "because there should be zero errors returned");

//        //foreach (var ccSampleImport in ccSamples)
//        //{
//        //    var cnt = _ctx.Samples.Count();
//        //    var savedSample = await _ctx.Samples.SingleOrDefaultAsync(x => x.ConfidentCannabisId == ccSampleImport.SampleId);
//        //    Assert.NotNull(savedSample);
//        //}
//    }

//    #endregion


//    #region [ProcessResponse Tests]

//    [Fact]
//    public async Task ProcessResponse_Guard_Against_Response_Is_Null()
//    {
//        ArrangeService();

//        var sut = Substitute.For<ExposeCcApiService>(_httpClient, _ctxFactory, _userDetailService);

//        Func<Task> action = async () => await sut.ProcessResponse(null);

//        await action.Should()
//            .ThrowExactlyAsync<ArgumentNullException>()
//            .WithMessage("Value cannot be null. (Parameter 'response')");
//    }

//    #endregion

//    private void ArrangeService()
//    {
//        _base64String = "9OTnLY8SXLQmrZegOs9b8Q=="; // Encrypted value of "Fred"

//        _state = _fixture.Build<StateBrief>()
//            .With(f => f.Abbreviation, "OH")
//            .Create();

//        _lab = _fixture.Build<LabBrief>()
//            .With(f => f.CcSecretKey, _base64String)
//            .With(f => f.USState, _state)
//            .Without(f => f.LabLicenses)
//            .Create();

//        _userDetailService.Lab.Returns(_lab);
//    }
//}

//public class ExposeCcApiService : CcApiService
//{
//    public ExposeCcApiService(HttpClient httpClient,
//        INCLimsContextFactory ctxFactory,
//        IUserDetailService userDetailService,
//        IFileStorageService fileStorageService,
//        AzureFileStorageFolder azureFileStorageFolder)
//        : base(httpClient, ctxFactory, userDetailService, fileStorageService, azureFileStorageFolder)
//    {
//    }

//    public new async Task SetupApiKeyAndSecrteKey() => await base.SetupApiKeyAndSecretKey();

//    public new async Task<CcResponse> ProcessResponse(HttpResponseMessage response) =>
//        await base.ProcessResponse(response);

//    //public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => await base.SendAsync(request, cancellationToken);
//    public virtual async Task<List<string>> ValidateImportCcSamples(string metrcManifestNr,
//        List<CcSampleImport> ccSamples,
//        List<Sample> samples,
//        NCLimsContext ctx)
//    {
//        return await base.ValidateImportCcSamples(metrcManifestNr, ccSamples, samples, ctx);
//    }
//}