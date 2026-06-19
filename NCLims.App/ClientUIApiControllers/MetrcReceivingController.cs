using Lims6000.ClientUIApiBusiness.Receiving;
using Lims6000.ClientUIApiBusiness.Receiving.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;
using Lims6000.ClientUIApiBusiness.Admin;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using NCLims.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NCLims.App.ClientUIApiControllers
{
    [ApiController]
    [Route("api/metrc-receiving")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class MetrcReceivingController : ClientUIApiBaseController
    {
        private readonly IMetrcReceivingService _metrcReceivingService;

        public MetrcReceivingController(
            NCLimsContextFactory ctxFactory,
            IMetrcReceivingService metrcReceivingService) : base(ctxFactory)
        {
            _metrcReceivingService = metrcReceivingService;
        }

        /// <summary>
        /// Gets the list of pending METRC manifests for the specified lab
        /// </summary>
        /// <param name="page">Page number (defaults to 1)</param>
        /// <param name="pageSize">Page size (defaults to 100)</param>
        /// <returns>List of pending METRC manifests (always paged)</returns>
        [HttpGet("pending-manifests")]
        public async Task<ActionResult> GetPendingMetrcManifests([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            try
            {
                var pagedManifests = await _metrcReceivingService.GetPendingMetrcManifestsPaged(LabId, page, pageSize);
                return Ok(new ServiceResponse<PagedResult<MetrcManifestListRs>>
                {
                    Success = true,
                    Data = pagedManifests,
                    Message = "Success"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// <summary>
        /// Refreshes METRC manifests from the METRC API
        /// </summary>
        /// <returns>Refresh result with success status and message</returns>
            [HttpPost("refresh")]
            public async Task<ActionResult> RefreshMetrcManifests()
        {
            try
            {
                var result = await _metrcReceivingService.RefreshMetrcManifests(LabId);

                return Ok(new ServiceResponse<MetrcManifestRefreshResult>
                {
                    Success = result.Success,
                    Data = result,
                    Message = result.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("metrc-manifest/{transferMetrcId}/samples")]
        public async Task<ActionResult> GetMetrcManifestSamples(int transferMetrcId)
        {
            try
            {
                var samples = await _metrcReceivingService.GetMetrcManifestSamples(transferMetrcId);

                if (samples == null)
                {
                    return NotFound(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "METRC manifest not found"
                    });
                }

                return Ok(new ServiceResponse<ManifestSamplesRs>
                {
                    Success = true,
                    Data = samples,
                    Message = "Success"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("save-metrc-manifest")]
        public async Task<ActionResult> SaveMetrcManifest([FromBody] SaveManifestRq request)
        {
            try
            {

                var result = await _metrcReceivingService.SaveMetrcManifest(request);

                if (result.Success)
                {
                    return Ok(new ServiceResponse<SaveManifestRs>
                    {
                        Success = true,
                        Data = result,
                        Message = result.Message
                    });
                }
                else
                {
                    return BadRequest(new ServiceResponse<SaveManifestRs>
                    {
                        Success = false,
                        Data = result,
                        Message = result.Message,
                        ValidationErrors = result.ValidationErrors?.Select(e => new ValidationError { ErrorMessage = e }).ToList()
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// <summary>
        /// Refreshes a specific METRC manifest from the METRC API
        /// </summary>
        /// <param name="transferMetrcId">The ID of the transfer to refresh</param>
        /// <returns>Refresh result with success status and message</returns>
        [HttpPost("refresh-manifest/{transferMetrcId}")]
        public async Task<ActionResult> RefreshMetrcManifest(int transferMetrcId)
        {
            try
            {
                var result = await _metrcReceivingService.RefreshMetrcManifest(transferMetrcId);

                return Ok(new ServiceResponse<ManifestSamplesRs>
                {
                    Success = true,
                    Data = result,
                    Message = "Manifest refreshed successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ServiceResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("generateccorder/{id}")]
        public async Task<ActionResult> GenerateCcOrder(int id)
        {
            try
            {
                var result = await _metrcReceivingService.ProcessCcOrder(id);

                return Ok(new ServiceResponse<string>
                {
                    Success = true,
                    Data = result,
                    Message = "CC order generated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}
