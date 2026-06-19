using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NCLims.Data;
using NCLims.Business;
using Lims6000.ClientUIApiBusiness.Receiving;
using Lims6000.ClientUIApiBusiness.Receiving.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;
using Lims6000.ClientUIApiBusiness.Admin;
using System.Threading.Tasks;
using NCLims.ConfidentCannabisApi;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;
using Newtonsoft.Json;
using Serilog;

namespace NCLims.App.ClientUIApiControllers
{
    [ApiController]
    [Route("api/manifest-receiving")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ManifestReceivingController : ClientUIApiBaseController
    {
        private readonly IManifestReceivingService _manifestReceivingService;
        private readonly ManifestImportService _manifestImportService;

        public ManifestReceivingController(
            NCLimsContextFactory ctxFactory,
            IManifestReceivingService manifestReceivingService,
            ManifestImportService manifestImportService
            ) : base(ctxFactory)
        {
            _manifestReceivingService = manifestReceivingService;
            _manifestImportService = manifestImportService;
        }

        [HttpGet("active-manifests")]
        public async Task<ActionResult> GetActiveManifests([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            try
            {
                var pagedManifests = await _manifestReceivingService.GetActiveManifestsPaged(LabId, page, pageSize);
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

        [HttpGet("history-manifests")]
        public async Task<ActionResult> GetHistoryManifests([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            try
            {
                var pagedManifests = await _manifestReceivingService.GetHistoryManifestsPaged(LabId, page, pageSize);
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
        /// Gets the list of archived manifests (received more than 30 days ago) for the specified lab
        /// </summary>
        /// <param name="page">Page number (defaults to 1)</param>
        /// <param name="pageSize">Page size (defaults to 100)</param>
        /// <returns>List of archived manifests (always paged)</returns>
        [HttpGet("archive-manifests")]
        public async Task<ActionResult> GetArchiveManifests([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            try
            {
                var pagedManifests = await _manifestReceivingService.GetHistoryManifestsPaged(LabId, page, pageSize);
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

        [HttpGet("manifest/{manifestId}/samples")]
        public async Task<ActionResult> GetManifestSamples(int manifestId)
        {
            try
            {
                var samples = await _manifestReceivingService.GetManifestSamples(manifestId, LabId);
                return Ok(new ServiceResponse<ManifestSamplesRs>
                {
                    Success = true,
                    Data = samples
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
        [HttpPost("save-manifest")]
        public async Task<ActionResult> SaveManifest([FromBody] SaveManifestRq request)
        {
            try
            {

                var result = await _manifestReceivingService.SaveManifest(request);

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

        [HttpGet("assay/{assayId}/analytes")]
        public async Task<ActionResult> GetAssayAnalytes(int assayId)
        {
            try
            {
                var analytes = await _manifestReceivingService.GetAssayAnalytes(assayId);
                return Ok(new ServiceResponse<List<AssayAnalyteRs>>
                {
                    Success = true,
                    Data = analytes,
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

        [HttpGet("test-categories")]
        public async Task<ActionResult> GetTestCategories()
        {
            try
            {
                var testCategories = await _manifestReceivingService.GetTestCategories(LabId);
                return Ok(new ServiceResponse<List<TestCategoryRs>>
                {
                    Success = true,
                    Data = testCategories,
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

        [HttpGet("test-category/{testCategoryId}/assays")]
        public async Task<ActionResult> GetAssaysByTestCategory(int testCategoryId)
        {
            try
            {
                var assays = await _manifestReceivingService.GetAssaysByTestCategory(testCategoryId, LabId);
                return Ok(new ServiceResponse<List<AssayBasicRs>>
                {
                    Success = true,
                    Data = assays,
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

        [HttpGet("generateccorder/{id}")]
        public async Task<ActionResult> GenerateCcOrder(int id)
        {
            try
            {
                var result = await _manifestReceivingService.ProcessCcOrder(id);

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


        [HttpPost("validate-manifest-number")]
        public async Task<ActionResult> ValidateManifestNumber([FromBody] ValidateManifestNumberRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.MetrcManifestId))
                {
                    return BadRequest(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "MetrcManifestId is required"
                    });
                }

                var result = await _manifestReceivingService.ValidateManifestNumber(
                    request.ManifestId,
                    request.MetrcManifestId,
                    LabId);

                return Ok(new ServiceResponse<ManifestNumberValidationRs>
                {
                    Success = true,
                    Data = result,
                    Message = "Validation completed"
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

        [HttpPost("validate-package-number")]
        public async Task<ActionResult> ValidatePackageNumber([FromBody] ValidatePackageNumberRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.MetrcPackageNr))
                {
                    return BadRequest(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "MetrcPackageNr is required"
                    });
                }

                var result = await _manifestReceivingService.ValidatePackageNumber(
                    request.SampleId,
                    request.MetrcPackageNr,
                    LabId);

                return Ok(new ServiceResponse<PackageNumberValidationRs>
                {
                    Success = true,
                    Data = result,
                    Message = "Validation completed"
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

        [HttpGet("sample-types")]
        public async Task<ActionResult> GetSampleTypes()
        {
            try
            {
                var sampleTypes = await _manifestReceivingService.GetSampleTypes(LabId);
                return Ok(new ServiceResponse<List<SampleTypeRs>>
                {
                    Success = true,
                    Data = sampleTypes,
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

        [HttpPost("get-needed-by")]
        public async Task<ActionResult> GetNeededBy([FromBody] GetNeededByRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "Request body is required"
                    });
                }

                var calculatedDeadline = await _manifestReceivingService.CalculateDeadline(
                    request.TestCategoryId,
                    request.AssayIds,
                    LabId,
                    request.HasAdditionalTests);

                return Ok(new ServiceResponse<DateTime>
                {
                    Success = true,
                    Data = calculatedDeadline,
                    Message = "Deadline calculated successfully"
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

        [HttpGet("item-categories")]
        public async Task<ActionResult> GetItemCategories()
        {
            try
            {
                var itemCategories = await _manifestReceivingService.GetItemCategories(LabId);
                return Ok(new ServiceResponse<List<ItemCategoryRs>>
                {
                    Success = true,
                    Data = itemCategories,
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

        [HttpPost("import-manifest")]
        public async Task<ActionResult> ImportManifest(IFormFile file)
        {
            try
            {
                if (file == null)
                {
                    return BadRequest(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "File is required"
                    });
                }

                await using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Seek(0, SeekOrigin.Begin);

                _manifestImportService.LabId = LabId;
                var errors = await _manifestImportService.ImportMetrcExcelManifest(
                    LabId,
                    stream,
                    UserId);

                if (errors.Any())
                {
                    return BadRequest(new ServiceResponse<List<string>>
                    {
                        Success = false,
                        Data = errors,
                        Message = "Import validation failed",
                        ValidationErrors = errors.Select(e => new ValidationError { ErrorMessage = e }).ToList()
                    });
                }

                return Ok(new ServiceResponse<object>
                {
                    Success = true,
                    Message = "Manifest imported successfully"
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Import Manifest failed");
                var message = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = message
                });
            }
        }
    }
}