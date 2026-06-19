//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Transactions;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Business.Lims6000;
//using NCLims.Business.Lims6000.Analysis;
//using NCLims.Data;
//using NCLims.Utilities.HmacAuthentication;

//namespace NCLims.App.Controllers;
//[Route("api/nbfiler")]
//[Authorize(AuthenticationSchemes = HmacAuthenticationDefaults.AuthenticationScheme)]
//public class NbInstrumentFileUploadController : BaseController
//{
//    private readonly IInstrumentFileImportService _instrumentFileImportService;
//    private readonly INBAnalysisService _analysisService;
//    public readonly NCLimsContextFactory _ctxFactory;

//    public NbInstrumentFileUploadController(
//        NCLimsContextFactory ctxFactory,
//        IInstrumentFileImportService instrumentFileImportService,
//        INBAnalysisService analysisService
//        ) : base(ctxFactory)
//    {
//        _ctxFactory = ctxFactory;
//        _instrumentFileImportService = instrumentFileImportService;
//        _analysisService = analysisService;
//    }

//    [HttpPost("ImportSampleFile/{stateId}/{labId}/{userId}/{forAnalyticalBatchId}")]
//    public async Task<IActionResult> ImportInstrumentFile(
//        IEnumerable<IFormFile> files,
//        int stateId,
//        int labId,
//        int userId,
//        int? forAnalyticalBatchId = null
//        )
//    {
//        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
//        string fileName = null;
//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            foreach (var file in files)
//            {
//                await using var stream = new MemoryStream();
//                await file.CopyToAsync(stream);
//                stream.Position = 0;
//                using var reader = new StreamReader(stream, Encoding.UTF8);
//                var fileText = await reader.ReadToEndAsync();
//                var errors = new List<string>();
//                fileName = file.FileName;
//                var analyticalSampleId =
//                    await _instrumentFileImportService.ImportInstrumentDataTextFile(fileText, fileName, Lab.Id,
//                        Lab.Slug,
//                        ctx);
//                if (forAnalyticalBatchId is not null && forAnalyticalBatchId != 0)
//                {
//                    var isThisSampleForTheAnalyticalBatch = await ctx.AnalyticalBatchSamples
//                        .Where(abs =>
//                            abs.AnalyticalBatchId == forAnalyticalBatchId.Value
//                            && abs.Id == analyticalSampleId)
//                        .AnyAsync();
//                    if (!isThisSampleForTheAnalyticalBatch)
//                        throw new InvalidOperationException("Sample is not meant for this Analytical Batch");
//                }
//                await ctx.SaveChangesAsync();
//                await _analysisService.Analyze(analyticalSampleId, DateTime.Today, false);
//            }

//            scope.Complete();
//            return Ok();
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"FileName: {fileName}, {ex.Message}");
//        }
//    }
//}