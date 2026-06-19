//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Ardalis.GuardClauses;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NCLims.Business;
//using NCLims.Business.Lims6000;
//using NCLims.ConfidentCannabisApi;
//using NCLims.Data;
//using NCLims.Data.Utilities;
//using Serilog;

//namespace NCLims.App.Controllers;

//[Route("api/manifest")]
//public class ManifestController : Controller
//{
//    private readonly ICcApiService _ccApiService;
//    private readonly LabCounterService _counterService;
//    private readonly NCLimsContextFactory _ctxFactory;
//    private readonly IWebHostEnvironment _hostEnvironment;
//    private readonly SelectorService _selectorService;
//    private readonly SampleService _sampleService;
//  //  private readonly AnalysisService _analysisService;
//  //  private readonly IPotencyTargetAnalyzerService _potencyService;
//    private readonly ISodokuService _sdokuService;

//    public ManifestController(
//        ICcApiService ccApiService,
//        IWebHostEnvironment hostEnvironment,
//        NCLimsContextFactory ctxFactory,
//        SelectorService selectorService,
//        LabCounterService counterService,
//        SampleService sampleService,
//     //   AnalysisService analysisService,
//    //    IPotencyTargetAnalyzerService potencyService,
//        ISodokuService sdokuService
//    )
//    {
//        _ccApiService = ccApiService;
//        _hostEnvironment = hostEnvironment;
//        _ctxFactory = ctxFactory;
//        _selectorService = selectorService;
//        _counterService = counterService;
//        _sampleService = sampleService;
//     //   _analysisService = analysisService;
//        _sdokuService = sdokuService;
//    }

//    [HttpPost("ImportCcSampleIds/{manifestNr}")]
//    public async Task<IActionResult> ImportCcSampleIds(string manifestNr, IEnumerable<IFormFile> files)
//    {
//        try
//        {
//            Guard.Against.Null(files, $"Missing samples file for manifest '{manifestNr}'");
//            var file = files.FirstOrDefault();
//            Guard.Against.Null(file, $"Missing samples file for manifest '{manifestNr}'");

//            await using var stream = new MemoryStream();
//            await file.CopyToAsync(stream);
//            stream.Seek(0, 0); // Rewind to top-of-file

//            var ccSampleCsvParser = new CcSampleCsvParser();
//            var errors = await _ccApiService.ImportCcSampleIds(manifestNr, stream, ccSampleCsvParser);
//            if (errors.Any())
//            {
//                return NotFound(errors);
//            }

//            return Ok();
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex);
//            Log.Error(ex, $"Import Manifest '{manifestNr}'");
//            Response.StatusCode = 500;
//            await Response.WriteAsync(ex.Message);
//            throw;
//        }
//    }

//    [HttpPost("ImportMetrcManifest/{manifestNr}/{neededBy}/{clientId}/{labId}/{userId}")]
//    public async Task<IActionResult> ImportMetrcManifest(string manifestNr, DateTime neededBy, int labId, int userId, IEnumerable<IFormFile> files)
//    {
//        try
//        {
//            Guard.Against.Null(files, $"Missing manifest file for manifest '{manifestNr}'");
//            var file = files.FirstOrDefault();
//            Guard.Against.Null(file, $"Missing manifest file for manifest '{manifestNr}'");

//            await using var stream = new MemoryStream();
//            await file.CopyToAsync(stream);

//            var manifestSvc = new ManifestService(_counterService, _ctxFactory, _selectorService, _sampleService, _sdokuService)
//            {
//                LabId = labId
//            };
//            var errors = await manifestSvc.ImportMetrcExcelManifest(labId, manifestNr, neededBy, stream, userId);
//            if (errors.Any())
//            {
//                return NotFound(errors);
//            }

//            return Ok();
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex);
//            Log.Error(ex, $"Import Manifest '{manifestNr}'");
//            Response.StatusCode = 500;
//            await Response.WriteAsync(ex.Message);
//            throw;
//        }

//    }
//}