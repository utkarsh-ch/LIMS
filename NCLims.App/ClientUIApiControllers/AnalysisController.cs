using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCLims.Data;
using Lims6000.ClientUIApiBusiness.Analysis;
using Lims6000.ClientUIApiBusiness.Analysis.Requests;
using Lims6000.ClientUIApiBusiness.Analysis.Responses;
using Lims6000.ClientUIApiBusiness.Admin.Responses;
using Lims6000.ClientUIApiBusiness.Admin;

namespace NCLims.App.ClientUIApiControllers;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/Analysis")]
public class AnalysisController : ClientUIApiBaseController
{
    private readonly IAnalysisService _analysisService;

    public AnalysisController(
        NCLimsContextFactory ctxFactory,
        IAnalysisService analysisService) : base(ctxFactory)
    {
        _analysisService = analysisService;
    }

    /// <summary>
    /// Fetch all instruments configured for terpenes analysis
    /// </summary>
    [HttpGet("FetchTerpenesInstruments")]
    public async Task<IActionResult> FetchTerpenesInstruments()
    {
        try
        {
            var payload = await _analysisService.FetchTerpenesInstruments(LabId);

            return Ok(new ServiceResponse<List<TerpenesInstrumentRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ServiceResponse<List<TerpenesInstrumentRs>>
            {
                Data = null,
                Message = ex.Message,
                Success = false
            });
        }
    }

    /// <summary>
    /// Import raw data from an instrument
    /// Accepts a file (as base64), parses it according to the specified FileParser,
    /// and stores the results in the analytical batch
    /// </summary>
    [HttpPost("ImportRawData")]
    public async Task<IActionResult> ImportRawData([FromBody] ImportRawDataRq request)
    {
        try
        {
            var payload = await _analysisService.ImportRawData(request, LabId, UserId);

            return Ok(new ServiceResponse<RawDataImportRs>
            {
                Data = payload,
                Message = "Raw data imported successfully",
                Success = true
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ServiceResponse<RawDataImportRs>
            {
                Data = null,
                Message = ex.Message,
                Success = false
            });
        }
    }

    /// <summary>
    /// Fetch instrument sample data for the raw data table
    /// </summary>
    [HttpPost("FetchInstrumentSampleData")]
    public async Task<IActionResult> FetchInstrumentSampleData([FromBody] FetchSampleDataRequest request)
    {
        try
        {
            Console.WriteLine($"FetchInstrumentSampleData called - LabId: {LabId}, InstrumentId: {request?.InstrumentId}, AnalyticalBatchId: {request?.AnalyticalBatchId}");

            var payload = await _analysisService.FetchInstrumentSampleData(request, LabId);

            Console.WriteLine($"FetchInstrumentSampleData returning {payload?.Count ?? 0} samples");

            return Ok(new ServiceResponse<List<InstrumentSampleDataRs>>
            {
                Data = payload,
                Message = $"Success - {payload?.Count ?? 0} samples found",
                Success = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FetchInstrumentSampleData ERROR: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");

            return BadRequest(new ServiceResponse<List<InstrumentSampleDataRs>>
            {
                Data = null,
                Message = ex.Message,
                Success = false
            });
        }
    }
}
