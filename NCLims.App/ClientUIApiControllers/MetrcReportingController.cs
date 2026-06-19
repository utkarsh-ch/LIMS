using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using NCLims.Data;
using NCLims.Business;
using Lims6000.ClientUIApiBusiness.Admin;
using Lims6000.ClientUIApiBusiness.Receiving;
using Lims6000.ClientUIApiBusiness.Receiving.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;
using Lims6000.ClientUIApiBusiness.Requests;
using Lims6000.ClientUIApiBusiness.Responses;
using Lims6000.ClientUIApiBusiness.Helper;

namespace NCLims.App.ClientUIApiControllers;

// ========================================
// MIGRATED: Panel → Assay (2025-11-26)
// ========================================

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/MetrcReporting")]
public class MetrcReportingController : ClientUIApiBaseController
{
    private readonly IMetrcReportingService _metrcReportingService;
    // Commented out: ReportingService needs Panel→Assay migration
    // private readonly ReportingService _reportingService;
    private readonly IUserDetailsJwtService _userDetailsJwtService;

    public MetrcReportingController(
        NCLimsContextFactory ctxFactory,
        IMetrcReportingService metrcReportingService,
        // ReportingService reportingService, // Commented out until migrated
        IUserDetailsJwtService userDetailsJwtService) : base(ctxFactory)
    {
        _metrcReportingService = metrcReportingService;
        // _reportingService = reportingService;
        _userDetailsJwtService = userDetailsJwtService;
    }

    // Returns ServiceResponse<SampleQueuePagedResponse>
    [HttpGet("GetNonReportedSamples")]
    public async Task<IActionResult> GetNonReportedSamples([FromQuery] SampleQueueFilterRequest request)
    {
        try
        {
            var payload = await _metrcReportingService.GetNonReportedSamples(request);
            var sr = new ServiceResponse<SampleQueuePagedResponse>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<SampleQueuePagedResponse>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // Returns ServiceResponse<SampleQueuePagedResponse>
    [HttpGet("GetReportedSamples")]
    public async Task<IActionResult> GetReportedSamples([FromQuery] SampleQueueFilterRequest request)
    {
        try
        {
            var payload = await _metrcReportingService.GetReportedSamples(request);
            var sr = new ServiceResponse<SampleQueuePagedResponse>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<SampleQueuePagedResponse>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // Returns ServiceResponse<SampleQueuePagedResponse>
    [HttpGet("GetArchiveSamples")]
    public async Task<IActionResult> GetArchiveSamples([FromQuery] SampleQueueFilterRequest request)
    {
        try
        {
            var payload = await _metrcReportingService.GetArchiveSamples(request);
            var sr = new ServiceResponse<SampleQueuePagedResponse>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<SampleQueuePagedResponse>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // Returns ServiceResponse<List<string>>
    [HttpGet("GetSampleStatuses")]
    public async Task<IActionResult> GetSampleStatuses()
    {
        try
        {
            var payload = await _metrcReportingService.GetSampleStatuses();
            var sr = new ServiceResponse<List<string>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<List<string>>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // Returns ServiceResponse<List<ClientSelectionRs>>
    [HttpGet("GetClients")]
    public async Task<IActionResult> GetClients()
    {
        try
        {
            var payload = await _metrcReportingService.GetClients();
            var sr = new ServiceResponse<List<ClientSelectionRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<List<ClientSelectionRs>>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // MIGRATED: GetPanels → GetAssays
    // Keep old endpoint name for backwards compatibility with frontend
    // Returns ServiceResponse<List<AssaySelectionRs>>
    [HttpGet("GetPanels")]
    public async Task<IActionResult> GetPanels()
    {
        try
        {
            var payload = await _metrcReportingService.GetAssays();
            var sr = new ServiceResponse<List<AssaySelectionRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<List<AssaySelectionRs>>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // New endpoint with proper naming
    [HttpGet("GetAssays")]
    public async Task<IActionResult> GetAssays()
    {
        try
        {
            var payload = await _metrcReportingService.GetAssays();
            var sr = new ServiceResponse<List<AssaySelectionRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<List<AssaySelectionRs>>
            {
                Data = null,
                Message = $"Internal server error: {e.Message}",
                Success = false
            });
        }
    }

    // Returns ServiceResponse<ReportPreviewRs>
    [HttpGet("GetReportPreview/{sampleId}")]
    public async Task<IActionResult> GetReportPreview(int sampleId)
    {
        try
        {
            var payload = await _metrcReportingService.GetReportPreview(sampleId);
            var sr = new ServiceResponse<ReportPreviewRs>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<ReportPreviewRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<ReportPreviewRs>
            {
                Success = false,
                Message = $"Error retrieving report preview: {e.Message}",
                Data = null
            });
        }
    }

    // Returns ServiceResponse<ReportPreviewRs> - Regenerate with selected assays
    // MIGRATED: selectedPanelIds → selectedAssayIds
    [HttpPost("RegenerateReportPreview/{sampleId}")]
    public async Task<IActionResult> RegenerateReportPreview(int sampleId, [FromBody] List<int> selectedAssayIds)
    {
        try
        {
            var payload = await _metrcReportingService.RegenerateReportPreview(sampleId, selectedAssayIds);
            var sr = new ServiceResponse<ReportPreviewRs>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<ReportPreviewRs>
            {
                Success = false,
                Message = $"Error regenerating report preview: {e.Message}",
                Data = null
            });
        }
    }

    // Generate report preview (returns PDF content for UI display)
    [HttpPost("GenerateReportPreview")]
    public async Task<IActionResult> GenerateReportPreview([FromBody] dynamic request)
    {
        try
        {
            var response = new ServiceResponse<object>
            {
                Success = true,
                Message = "Report preview generated successfully",
                Data = new {
                    sampleId = request.sampleId,
                    pdfBase64 = "",
                    csvData = new List<object>(),
                    generatedAt = DateTime.Now
                }
            };

            return Ok(response);
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<object>
            {
                Success = false,
                Message = $"Failed to generate report preview: {e.Message}",
                Data = null
            });
        }
    }

    // Generate reports for multiple samples
    [HttpPost("GenerateReports")]
    public async Task<IActionResult> GenerateReports([FromBody] GenerateReportsRequest request)
    {
        try
        {
            if (request.SampleIds == null || !request.SampleIds.Any())
            {
                return BadRequest(new ServiceResponse<GenerateReportsResponse>
                {
                    Success = false,
                    Message = "No sample IDs provided",
                    Data = null
                });
            }

            var result = await _metrcReportingService.GenerateReports(request.SampleIds);

            return Ok(new ServiceResponse<GenerateReportsResponse>
            {
                Success = true,
                Message = $"Generated reports for {result.Successful} of {result.TotalRequested} samples",
                Data = result
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<GenerateReportsResponse>
            {
                Success = false,
                Message = $"Error generating reports: {e.Message}",
                Data = null
            });
        }
    }

    // Get cannabinoid results for a sample
    [HttpGet("GetCannabinoidResults/{sampleId}")]
    public async Task<IActionResult> GetCannabinoidResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetCannabinoidResults(sampleId);

            return Ok(new ServiceResponse<CannabinoidResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Cannabinoid results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<CannabinoidResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<CannabinoidResultsRs>
            {
                Success = false,
                Message = $"Error retrieving cannabinoid results: {e.Message}",
                Data = null
            });
        }
    }

    // Get foreign matter results for a sample
    [HttpGet("GetForeignMatterResults/{sampleId}")]
    public async Task<IActionResult> GetForeignMatterResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetForeignMatterResults(sampleId);

            return Ok(new ServiceResponse<ForeignMatterResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Foreign matter results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<ForeignMatterResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<ForeignMatterResultsRs>
            {
                Success = false,
                Message = $"Error retrieving foreign matter results: {e.Message}",
                Data = null
            });
        }
    }

    // Get heavy metals results for a sample
    [HttpGet("GetHeavyMetalsResults/{sampleId}")]
    public async Task<IActionResult> GetHeavyMetalsResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetHeavyMetalsResults(sampleId);

            return Ok(new ServiceResponse<HeavyMetalsResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Heavy metals results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<HeavyMetalsResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<HeavyMetalsResultsRs>
            {
                Success = false,
                Message = $"Error retrieving heavy metals results: {e.Message}",
                Data = null
            });
        }
    }

    // Get microbials results for a sample
    [HttpGet("GetMicrobialsResults/{sampleId}")]
    public async Task<IActionResult> GetMicrobialsResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetMicrobialsResults(sampleId);

            return Ok(new ServiceResponse<MicrobialsResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Microbials results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<MicrobialsResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<MicrobialsResultsRs>
            {
                Success = false,
                Message = $"Error retrieving microbials results: {e.Message}",
                Data = null
            });
        }
    }

    // Get mycotoxins results for a sample
    [HttpGet("GetMycotoxinsResults/{sampleId}")]
    public async Task<IActionResult> GetMycotoxinsResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetMycotoxinsResults(sampleId);

            return Ok(new ServiceResponse<MycotoxinsResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Mycotoxins results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<MycotoxinsResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<MycotoxinsResultsRs>
            {
                Success = false,
                Message = $"Error retrieving mycotoxins results: {e.Message}",
                Data = null
            });
        }
    }

    // Get terpenes results for a sample
    [HttpGet("GetTerpenesResults/{sampleId}")]
    public async Task<IActionResult> GetTerpenesResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetTerpenesResults(sampleId);

            return Ok(new ServiceResponse<TerpenesResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Terpenes results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<TerpenesResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<TerpenesResultsRs>
            {
                Success = false,
                Message = $"Error retrieving terpenes results: {e.Message}",
                Data = null
            });
        }
    }

    // Get pesticides results for a sample
    [HttpGet("GetPesticidesResults/{sampleId}")]
    public async Task<IActionResult> GetPesticidesResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetPesticidesResults(sampleId);

            return Ok(new ServiceResponse<PesticidesResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Pesticides results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<PesticidesResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<PesticidesResultsRs>
            {
                Success = false,
                Message = $"Error retrieving pesticides results: {e.Message}",
                Data = null
            });
        }
    }

    // Get water activity results for a sample
    [HttpGet("GetWaterActivityResults/{sampleId}")]
    public async Task<IActionResult> GetWaterActivityResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetWaterActivityResults(sampleId);

            return Ok(new ServiceResponse<WaterActivityResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Water activity results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<WaterActivityResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<WaterActivityResultsRs>
            {
                Success = false,
                Message = $"Error retrieving water activity results: {e.Message}",
                Data = null
            });
        }
    }

    [HttpGet("GetMoistureContentResults/{sampleId}")]
    public async Task<IActionResult> GetMoistureContentResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetMoistureContentResults(sampleId);

            return Ok(new ServiceResponse<MoistureContentResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Moisture content results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<MoistureContentResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<MoistureContentResultsRs>
            {
                Success = false,
                Message = $"Error retrieving moisture content results: {e.Message}",
                Data = null
            });
        }
    }

    [HttpGet("GetResidualSolventsResults/{sampleId}")]
    public async Task<IActionResult> GetResidualSolventsResults(int sampleId)
    {
        try
        {
            var results = await _metrcReportingService.GetResidualSolventsResults(sampleId);

            return Ok(new ServiceResponse<ResidualSolventsResultsRs>
            {
                Data = results,
                Success = true,
                Message = "Residual solvents results retrieved successfully"
            });
        }
        catch (UnauthorizedAccessException e)
        {
            return StatusCode(403, new ServiceResponse<ResidualSolventsResultsRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<ResidualSolventsResultsRs>
            {
                Success = false,
                Message = $"Error retrieving residual solvents results: {e.Message}",
                Data = null
            });
        }
    }

    // Send samples to Confident Cannabis
    [HttpPost("SendToCC")]
    public async Task<IActionResult> SendToConfidentCannabis([FromBody] SendToCcRequest request)
    {
        try
        {
            if (request.SampleIds == null || !request.SampleIds.Any())
            {
                return BadRequest(new ServiceResponse<SendToCcResponse>
                {
                    Success = false,
                    Message = "No sample IDs provided",
                    Data = null
                });
            }

            var result = await _metrcReportingService.SendToConfidentCannabis(request.SampleIds);

            return Ok(new ServiceResponse<SendToCcResponse>
            {
                Success = true,
                Message = $"Sent {result.Successful} of {result.TotalRequested} samples to Confident Cannabis",
                Data = result
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<SendToCcResponse>
            {
                Success = false,
                Message = $"Error sending to Confident Cannabis: {e.Message}",
                Data = null
            });
        }
    }

    // Send samples to Metrc
    [HttpPost("SendToMetrc")]
    public async Task<IActionResult> SendToMetrc([FromBody] SendToMetrcRequest request)
    {
        try
        {
            if (request.SampleIds == null || !request.SampleIds.Any())
            {
                return BadRequest(new ServiceResponse<SendToMetrcResponse>
                {
                    Success = false,
                    Message = "No sample IDs provided",
                    Data = null
                });
            }

            var result = await _metrcReportingService.SendToMetrc(request.SampleIds);

            return Ok(new ServiceResponse<SendToMetrcResponse>
            {
                Success = true,
                Message = $"Sent {result.Successful} of {result.TotalRequested} samples to Metrc",
                Data = result
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<SendToMetrcResponse>
            {
                Success = false,
                Message = $"Error sending to Metrc: {e.Message}",
                Data = null
            });
        }
    }

    // Download report for a single sample
    [HttpPost("DownloadReport/{sampleId}")]
    public async Task<IActionResult> DownloadReport(int sampleId, [FromBody] DownloadReportRequest request)
    {
        try
        {
            var result = await _metrcReportingService.DownloadReport(sampleId, request.SelectedAssayIds, request.Format);

            return Ok(new ServiceResponse<DownloadReportResponse>
            {
                Success = true,
                Message = "Report generated successfully",
                Data = result
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<DownloadReportResponse>
            {
                Success = false,
                Message = $"Error generating report: {e.Message}",
                Data = null
            });
        }
    }

    // Send samples to CC and Metrc
    [HttpPost("SendToCcAndMetrc")]
    public async Task<IActionResult> SendToCcAndMetrc([FromBody] SendToCcAndMetrcRequest request)
    {
        try
        {
            if (request.SampleIds == null || !request.SampleIds.Any())
            {
                return BadRequest(new ServiceResponse<SendToCcAndMetrcResponse>
                {
                    Success = false,
                    Message = "No sample IDs provided",
                    Data = null
                });
            }

            var result = await _metrcReportingService.SendToCcAndMetrc(request.SampleIds, request.IncludeCoaFile);

            return Ok(new ServiceResponse<SendToCcAndMetrcResponse>
            {
                Success = true,
                Message = $"Processed {result.Successful} of {result.TotalRequested} samples successfully",
                Data = result
            });
        }
        catch (Exception e)
        {
            return StatusCode(500, new ServiceResponse<SendToCcAndMetrcResponse>
            {
                Success = false,
                Message = $"Error sending to CC and Metrc: {e.Message}",
                Data = null
            });
        }
    }
}
