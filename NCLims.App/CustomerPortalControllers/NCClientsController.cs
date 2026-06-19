using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Services;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.Admin;
using NCLims.Data;
using System.Collections.Generic;

namespace NCLims.App.CustomerPortalControllers
{
    [Route("api/client-portal/clients")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "ClientJwtBearer")]
    public class NCClientsController : ControllerBase
    {
        private readonly INCClientService _ncClientService;
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly ILogger<NCClientsController> _logger;

        public NCClientsController(
            INCClientService ncClientService,
            NCLimsContextFactory ctxFactory,
            ILogger<NCClientsController> logger)
        {
            _ncClientService = ncClientService;
            _ctxFactory = ctxFactory;
            _logger = logger;
        }

        /// <summary>
        /// Gets clients list for sidebar with optional search filtering
        /// </summary>
        /// <param name="search">Optional search term for client name/DBA</param>
        /// <returns>List of client summaries</returns>
        [HttpGet]
        public async Task<IActionResult> GetClientsAsync([FromQuery] string? search = null)
        {
            try
            {
                // Get client ID directly from JWT claims instead of converting to labId
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                // Pass clientId directly to service - user should only see their own client
                var clients = await _ncClientService.GetClientsListAsync(clientId, search);

                return Ok(new ServiceResponse<List<NCClientSummaryRs>>
                {
                    Success = true,
                    Data = clients,
                    Message = "Clients retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving clients list");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving clients"
                });
            }
        }

        /// <summary>
        /// Gets detailed client information by ID
        /// </summary>
        /// <param name="id">Client ID</param>
        /// <returns>Complete client details</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientByIdAsync(int id)
        {
            try
            {
                var labId = await GetLabIdForClientAsync();
                if (labId == null)
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var client = await _ncClientService.GetClientByIdAsync(id, labId.Value);
                
                if (client == null)
                {
                    return NotFound(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "Client not found"
                    });
                }

                return Ok(new ServiceResponse<NCClientDetailRs>
                {
                    Success = true,
                    Data = client,
                    Message = "Client details retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving client details for ID {ClientId}", id);
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving client details"
                });
            }
        }

        /// <summary>
        /// Gets statistics for a specific client
        /// </summary>
        /// <param name="id">Client ID</param>
        /// <returns>Client statistics</returns>
        [HttpGet("{id}/stats")]
        public async Task<IActionResult> GetClientStatsAsync(int id)
        {
            try
            {
                var labId = await GetLabIdForClientAsync();
                if (labId == null)
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var stats = await _ncClientService.GetClientStatsAsync(id, labId.Value);

                return Ok(new ServiceResponse<NCClientStatsRs>
                {
                    Success = true,
                    Data = stats,
                    Message = "Client statistics retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving client statistics for ID {ClientId}", id);
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving client statistics"
                });
            }
        }

        /// <summary>
        /// Gets overall clients statistics for header display
        /// </summary>
        /// <returns>Overall client statistics</returns>
        [HttpGet("stats")]
        public async Task<IActionResult> GetClientsStatsAsync()
        {
            try
            {
                var labId = await GetLabIdForClientAsync();
                if (labId == null)
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var stats = await _ncClientService.GetClientsStatsAsync(labId.Value);

                return Ok(new ServiceResponse<NCClientsStatsRs>
                {
                    Success = true,
                    Data = stats,
                    Message = "Clients statistics retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving clients statistics");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving clients statistics"
                });
            }
        }

        /// <summary>
        /// Gets team members for a specific client
        /// </summary>
        /// <param name="id">Client ID</param>
        /// <returns>List of team members</returns>
        [HttpGet("{id}/team")]
        public async Task<IActionResult> GetClientTeamAsync(int id)
        {
            try
            {
                var labId = await GetLabIdForClientAsync();
                if (labId == null)
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var teamMembers = await _ncClientService.GetClientTeamAsync(id, labId.Value);

                return Ok(new ServiceResponse<List<NCClientTeamMemberRs>>
                {
                    Success = true,
                    Data = teamMembers,
                    Message = "Client team members retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving client team for ID {ClientId}", id);
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving client team"
                });
            }
        }

        /// <summary>
        /// Helper method to get lab ID from the authenticated client
        /// </summary>
        /// <returns>Lab ID if found, null otherwise</returns>
        private async Task<int?> GetLabIdForClientAsync()
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return null;
                }

                // Get the lab ID for this client
                using var ctx = _ctxFactory.Create;
                var labId = await ctx.Clients
                    .Where(c => c.Id == clientId && c.Active && !c.Deleted)
                    .Select(c => (int?)c.LabId)
                    .FirstOrDefaultAsync();

                return labId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving lab ID for client");
                return null;
            }
        }
    }
}