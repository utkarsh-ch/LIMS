using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Services;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;
using Lims6000.ClientUIApiBusiness.Admin;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;

namespace NCLims.App.CustomerPortalControllers
{
    [Route("api/client-portal/samples")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "ClientJwtBearer")]
    public class NCSamplesController : ControllerBase
    {
        private readonly INCSampleService _ncSampleService;
        private readonly ILogger<NCSamplesController> _logger;

        public NCSamplesController(
            INCSampleService ncSampleService,
            ILogger<NCSamplesController> logger)
        {
            _ncSampleService = ncSampleService;
            _logger = logger;
        }

        /// <summary>
        /// Gets available sample categories for the authenticated client's state
        /// </summary>
        /// <returns>List of item categories</returns>
        [HttpGet("categories")]
        public async Task<IActionResult> GetSampleCategories()
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var categories = await _ncSampleService.GetSampleCategoriesAsync(clientId);

                return Ok(new ServiceResponse<List<ItemCategoryRs>>
                {
                    Success = true,
                    Data = categories,
                    Message = "Categories retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sample categories");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving categories"
                });
            }
        }

        /// <summary>
        /// Gets samples with pagination, filtering, and sorting
        /// </summary>
        /// <param name="request">Grid filter request with pagination, filters, and sorting</param>
        /// <returns>Paginated list of samples</returns>
        [HttpPost("grid")]
        public async Task<IActionResult> GetSamplesGrid([FromBody] GridFilterRequest request)
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                // Validate request
                if (request == null)
                {
                    request = new GridFilterRequest { Page = 1, PageSize = 50 };
                }

                var result = await _ncSampleService.GetSamplesGridAsync(clientId, request);

                return Ok(new ServiceResponse<NCSamplesPagedResult>
                {
                    Success = true,
                    Data = result,
                    Message = "Samples retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving samples grid data");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving samples"
                });
            }
        }

        /// <summary>
        /// Gets a single sample by ID for the authenticated client
        /// </summary>
        /// <param name="sampleId">Sample ID</param>
        /// <returns>Sample details</returns>
        [HttpGet("{sampleId}")]
        public async Task<IActionResult> GetClientSample(int sampleId)
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var sample = await _ncSampleService.GetClientSampleByIdAsync(clientId, sampleId);
                
                if (sample == null)
                {
                    return NotFound(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "Sample not found or access denied"
                    });
                }

                return Ok(new ServiceResponse<NCSampleRs>
                {
                    Success = true,
                    Data = sample,
                    Message = "Sample retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving sample {sampleId}");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the sample"
                });
            }
        }
    }
}