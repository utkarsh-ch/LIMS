using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NCLims.Data;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NCLims.App.ClientControllers
{
    [Route("api/v1")]
    [ApiController]
    public class LookupApiController : ControllerBase
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly ILogger<LookupApiController> _logger;

        public LookupApiController(
            NCLimsContextFactory ctxFactory,
            ILogger<LookupApiController> logger)
        {
            _ctxFactory = ctxFactory;
            _logger = logger;
        }

        [HttpGet("get-clients-license-types-and-categories")]
        [SwaggerOperation(Tags = new[] { "Lookups" })]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetClientLicenseTypesAndCategories()
        {
            try
            {
                using var ctx = _ctxFactory.Create;

                var licenseTypes = await ctx.ClientLicenseTypes
                    .Where(lt => lt.Active && !lt.Deleted)
                    .OrderBy(lt => lt.Name)
                    .Select(lt => new
                    {
                        id = lt.Id,
                        name = lt.Name,
                        stateId = lt.StateId
                    })
                    .ToListAsync();

                var licenseCategories = await ctx.ClientLicenseCategories
                    .Where(lc => lc.Active && !lc.Deleted)
                    .OrderBy(lc => lc.Name)
                    .Select(lc => new
                    {
                        id = lc.Id,
                        name = lc.Name
                    })
                    .ToListAsync();

                var response = new
                {
                    clientLicenseTypes = licenseTypes,
                    clientLicenseCategories = licenseCategories
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving client license types and categories");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving license types and categories" });
            }
        }
    }
}
