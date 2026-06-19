//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NCLims.ClientApiBusiness.ResponseModels;
//using NCLims.ClientApiBusiness.RequestModels;
//using NCLims.ClientApiBusiness.Services;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using System;
//using System.Linq;
//using Swashbuckle.AspNetCore.Annotations;
//using System.Globalization;
//using static NCLims.App.ClientControllers.FilterExamples;
//using Swashbuckle.AspNetCore.Filters;
//using NCLims.Models.DTOs;
//using NCLims.Business.Identity;
//using Microsoft.AspNetCore.Http.Json;
//using System.Text.Json.Serialization;
//using System.Text.Json;
//using NCLims.Models.Enums;

//namespace NCLims.App.ClientControllers
//{
//    [Route("api/v1")]
//    [ApiController]
//    public class PotencyReviewApiController : ApiBaseController
//    {
//        private IPotencyReviewService _potencyReviewService { get; set; }
//        private readonly JsonSerializerOptions _jsonOptions;

//        /// <summary>
//        /// kjlkj
//        /// </summary>
//        /// <param name="analytesExportService"></param>
//        /// <param name="clientAuthenticationService"></param>
//        public PotencyReviewApiController(
//            IPotencyReviewService potencyReviewService,
//            IClientAuthenticationService clientAuthenticationService,
//            IIdentityService identityService) : base(clientAuthenticationService, identityService)
//        {
//            _potencyReviewService = potencyReviewService;

//            _jsonOptions = new JsonSerializerOptions
//            {
//                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
//            };
//            _jsonOptions.Converters.Add(new JsonStringEnumConverter());
//        }

//        [HttpPost("cannabinoids-potency-review-queue")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<PotencyTargetReviewQueueResponse>), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(List<PotencyTargetReviewQueueResponse>), "Returns a list of cannabinoid samples that need potency review")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid request parameters or date format")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while processing the request")]
//        [SwaggerRequestExample(typeof(PotencyTargetReviewQueueRequest), typeof(PotencyTargetReviewQueueRequestExample))]
//        public async Task<IActionResult> GetPotencyTargetReviewQueue([FromBody] PotencyTargetReviewQueueRequest searchCriteria)
//        {
//            try
//            {
//                if ((!string.IsNullOrEmpty(searchCriteria.ReceivedStartDate) && !IsDateValid(searchCriteria.ReceivedStartDate, "MM-dd-yyyy")) ||
//                    (!string.IsNullOrEmpty(searchCriteria.ReceivedEndDate) && !IsDateValid(searchCriteria.ReceivedEndDate, "MM-dd-yyyy")))
//                {
//                    return BadRequest("Invalid date format. Dates must be in MM-dd-yyyy format.");
//                }

//                var referer = Request.Headers["Referer"].ToString();

//                bool isFromSwagger = referer.Contains("/swagger-ui", StringComparison.OrdinalIgnoreCase);


//                var result = await _potencyReviewService.GetPotencyTargetReviewQueue(searchCriteria, LabId);

//                if (isFromSwagger)
//                {
//                    result = result.Take(20).ToList();
//                }

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("cannabinoids-historical-data")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<SampleAnalyteHistoricalResultResponse>), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(List<SampleAnalyteHistoricalResultResponse>), "Returns historical cannabinoid sample data based on search criteria")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid request parameters")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while processing the request")]
//        [SwaggerRequestExample(typeof(HistoricalSampleRequest), typeof(HistoricalSamplesRequestExample))]
//        public async Task<IActionResult> GetHistoricalDataBySample([FromBody] HistoricalSampleRequest searchCriteria)
//        {
//            try
//            {
//                var referer = Request.Headers["Referer"].ToString();

//                bool isFromSwagger = referer.Contains("/swagger-ui", StringComparison.OrdinalIgnoreCase);


//                var result = await _potencyReviewService.GetHistoricalData(searchCriteria, LabId);

//                if (isFromSwagger)
//                {
//                    result = result.Take(20).ToList();
//                }

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("create-replicate-request")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(ReplicateRequestResponse), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(ReplicateRequestResponse), "Returns the created replicate request details")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid request model or missing required fields")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while creating the replicate request")]
//        [SwaggerRequestExample(typeof(CreateReplicateRequest), typeof(CreateReplicateRequestExample))]
//        public async Task<IActionResult> CreateReplicateRequest([FromBody] CreateReplicateRequest model)
//        {
//            try
//            {
//                var referer = Request.Headers["Referer"].ToString();

//                bool isFromSwagger = referer.Contains("/swagger-ui", StringComparison.OrdinalIgnoreCase);


//                var result = await _potencyReviewService.CreateReplicateRequest(model, UserId);

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }


//        [HttpPost("update-replicate-request-status")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(ReplicateRequestStatusRequest), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(ReplicateRequestStatusRequest), "Returns the updated replicate request status information")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid request model or status value")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while updating the replicate request status")]
//        [SwaggerRequestExample(typeof(ReplicateRequestStatusRequest), typeof(ReplicateRequestStatusRequest))]
//        public async Task<IActionResult> UpdateReplicateRequest([FromBody] ReplicateRequestStatusRequest model)
//        {
//            try
//            {
//                var result = await _potencyReviewService.UpdateReplicateRequestStatus(model, UserId);

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("no-further-action")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(SuccessResponse), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(SuccessResponse), "Returns success status after marking the sample panel as no further action required")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid sample panel ID")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while processing the no further action request")]
//        public async Task<IActionResult> UpdateReplicateRequestStatusAsNFA([FromQuery] int samplePanelId)
//        {
//            if (samplePanelId <= 0)
//            {
//                return BadRequest("Invalid sample panel ID.");
//            }

//            try
//            {
//                var result = await _potencyReviewService.UpdateReplicateRequestStatusAsNFA(samplePanelId, UserId);

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("replicate-requests")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<ReplicateRequestListResponse>), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(List<ReplicateRequestListResponse>), "Returns a list of replicate requests based on the search criteria")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid search parameters or date format")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while retrieving replicate requests")]
//        [SwaggerRequestExample(typeof(ReplicateRequestRequest), typeof(ReplicateRequestRequest))]
//        public async Task<IActionResult> GetReplicateRequests([FromBody] ReplicateRequestRequest searchCriteria)
//        {
//            try
//            {
//                if ((!string.IsNullOrEmpty(searchCriteria.ReceivedStartDate) && !IsDateValid(searchCriteria.ReceivedStartDate, "MM-dd-yyyy")) ||
//                   (!string.IsNullOrEmpty(searchCriteria.ReceivedEndDate) && !IsDateValid(searchCriteria.ReceivedEndDate, "MM-dd-yyyy")))
//                {
//                    return BadRequest("Invalid date format. Dates must be in MM-dd-yyyy format.");
//                }

//                var result = await _potencyReviewService.GetReplicateRequests(searchCriteria, LabId);

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpGet("replicate-statuses")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<(int Id, string Text)>), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(List<object>), "Returns a list of all possible replicate request statuses")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Request validation failed")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while retrieving statuses")]
//        public async Task<IActionResult> GetReplicateStatuses()
//        {
//            try
//            {
//                var result = Enum.GetValues(typeof(ReplicateRequestStatus))
//                .Cast<ReplicateRequestStatus>()
//                .Select(e => new { Text = e.ToString(), Value = (int)e })
//                .ToList();

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("replicate-request-details")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<ReplicateResultResponse>), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(List<ReplicateResultResponse>), "Returns detailed results for the requested replicate sample panel")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid search model parameters")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while retrieving replicate details")]
//        [SwaggerRequestExample(typeof(ReplicateResultRequest), typeof(ReplicateResultRequest))]
//        public async Task<IActionResult> GetReplicateResultsBySamplePanel([FromBody] ReplicateResultRequest model)
//        {
//            try
//            {
//                var result = await _potencyReviewService.GetReplicateResultsBySamplePanel(model, LabId);

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("potency-and-replicate-data")]
//        [SwaggerOperation(Tags = new[] { "Potency Review" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<AliquotBulkExportResponse>), StatusCodes.Status200OK)]
//        [ResponseDescription(StatusCodes.Status200OK, typeof(List<AliquotBulkExportResponse>), "Returns combined potency targets and replicate results for the specified aliquots")]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ResponseDescription(StatusCodes.Status400BadRequest, "Invalid search parameters or date format")]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [ResponseDescription(StatusCodes.Status500InternalServerError, "An unexpected server error occurred while retrieving potency and replicate data")]
//        [SwaggerRequestExample(typeof(AliquotRequest), typeof(AliquotRequestExample))]
//        public async Task<IActionResult> GetAnalytePotencyTargetsAndReplicateResults([FromBody] AliquotRequest searchModel)
//        {
//            try
//            {
//                if ((!string.IsNullOrEmpty(searchModel.ReceivedStartDate) && !IsDateValid(searchModel.ReceivedStartDate, "MM-dd-yyyy")) ||
//                    (!string.IsNullOrEmpty(searchModel.ReceivedEndDate) && !IsDateValid(searchModel.ReceivedEndDate, "MM-dd-yyyy")))
//                {
//                    return BadRequest("Invalid date format. Dates must be in MM-dd-yyyy format.");
//                }

//                var referer = Request.Headers["Referer"].ToString();
//                bool isFromSwagger = referer.Contains("/swagger-ui", StringComparison.OrdinalIgnoreCase);

//                var result = await _potencyReviewService.GetAliquotDataJson(searchModel, LabId);

//                if (isFromSwagger)
//                {
//                    result.Samples = result.Samples.Take(100).ToList();
//                }

//                var serializedResult = JsonSerializer.Serialize(result, _jsonOptions);
//                return Content(serializedResult, "application/json");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        private bool IsDateValid(string date, string format)
//        {
//            return DateTime.TryParseExact(date, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
//        }

//    }
//}