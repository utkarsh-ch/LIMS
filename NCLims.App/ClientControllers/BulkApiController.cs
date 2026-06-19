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

//namespace NCLims.App.ClientControllers
//{
//    [Route("api/v1")]
//    [ApiController]
//    public class BulkApiController : ApiBaseController
//    {
//        private IAnalytesExportService _analytesExportService { get; set; }

//        /// <summary>
//        /// kjlkj
//        /// </summary>
//        /// <param name="analytesExportService"></param>
//        /// <param name="clientAuthenticationService"></param>
//        public BulkApiController(
//            IAnalytesExportService analytesExportService,
//            IClientAuthenticationService clientAuthenticationService) : base(clientAuthenticationService)
//        {
//            _analytesExportService = analytesExportService;
//        }

//        [HttpPost("export-analytes-excel")]
//        [Consumes("application/json")]
//        [SwaggerOperation(Tags = new[] { "Bulk Export" })]
//        [SwaggerResponse(StatusCodes.Status200OK, "Returns an Excel file.", typeof(FileContentResult))]
//        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid date format. Dates must be in MM-dd-yyyy format.")]
//        [SwaggerResponse(StatusCodes.Status500InternalServerError, "An error occurred while processing the request.")]
//        [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/json")] // Explicitly set MIME type to avoid 406 error
//        [SwaggerRequestExample(typeof(AnalytesBulkExportRequest), typeof(AnalytesBulkExportRequestExample))]
//        public async Task<IActionResult> ExportAnalytesAsExcel([FromBody] AnalytesBulkExportRequest searchCriteria)
//        {
//            try
//            {
//                if (!IsDateValid(searchCriteria.ReceivedStartDate, "MM-dd-yyyy") ||
//                    !IsDateValid(searchCriteria.ReceivedEndDate, "MM-dd-yyyy"))
//                {
//                    return BadRequest("Invalid date format. Dates must be in MM-dd-yyyy format.");
//                }

//                var bytes = new byte[0];

//                if (searchCriteria.OrderBy == "sample")
//                {
//                    bytes = await _analytesExportService.ExportWideSampleDataToExcel(searchCriteria, ClientId.Value);
//                }
//                else
//                {
//                    bytes = await _analytesExportService.ExportSampleDataToExcelForClient(searchCriteria, ClientId.Value);
//                }

//                // Return Excel file as a response
//                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AnalytesExport.xlsx");
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpPost("export-analytes-json")]
//        [SwaggerOperation(Tags = new[] { "Bulk Export" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<AnalytesBulkExportResponse>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(List<AnalytesBulkExportWideResponse>), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        [SwaggerRequestExample(typeof(AnalytesBulkExportRequest), typeof(AnalytesBulkExportRequestExample))]
//        public async Task<IActionResult> ExportAnalytesAsJson([FromBody] AnalytesBulkExportRequest searchCriteria)
//        {
//            try
//            {
//                if (!IsDateValid(searchCriteria.ReceivedStartDate, "MM-dd-yyyy") ||
//                    !IsDateValid(searchCriteria.ReceivedEndDate, "MM-dd-yyyy"))
//                {
//                    return BadRequest("Invalid date format. Dates must be in MM-dd-yyyy format.");
//                }

//                var referer = Request.Headers["Referer"].ToString();

//                bool isFromSwagger = referer.Contains("/swagger-ui", StringComparison.OrdinalIgnoreCase);

//                if (searchCriteria.OrderBy == "sample")
//                {
//                    var result = await _analytesExportService.ExportDataForWideExportAsJson(searchCriteria, ClientId.Value);

//                    if (isFromSwagger)
//                    {
//                        return Ok(result.Take(100)); // Return a smaller dataset for Swagger
//                    }

//                    return Ok(result);
//                }
//                else
//                {

//                    var result = await _analytesExportService.ExportSampleDataToJsonForClient(searchCriteria, ClientId.Value);

//                    if (isFromSwagger)
//                    {
//                        return Ok(result.Take(100)); // Return a smaller dataset for Swagger
//                    }

//                    return Ok(result);
//                }
//            }
//            catch (Exception ex)
//            {
//                // Return a 500 error with the exception message
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpGet("quick-analytes")]
//        [SwaggerOperation(Tags = new[] { "Analytes" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<AnalyteResponse>), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<IActionResult> GetQuickAnalyteList()
//        {
//            try
//            {
//                var analytes = await _analytesExportService.QuickAnalyteList();

//                return Ok(analytes);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpGet("full-analytes")]
//        [SwaggerOperation(Tags = new[] { "Analytes" })]
//        [Produces("application/json")]
//        [ProducesResponseType(typeof(List<AnalyteResponse>), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<IActionResult> GetAnalyteList()
//        {
//            try
//            {
//                var analytes = await _analytesExportService.AnalyteList();

//                return Ok(analytes);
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
