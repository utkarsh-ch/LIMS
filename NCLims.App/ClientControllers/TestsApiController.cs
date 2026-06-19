//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NCLims.ClientApiBusiness.ResponseModels;
//using NCLims.ClientApiBusiness.Services;
//using Swashbuckle.AspNetCore.Annotations;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace NCLims.App.ClientControllers
//{
//    [Route("api/v1")]
//    [ApiController]
//    public class TestsApiController : ApiBaseController
//    {
//        private readonly ITestsService _testsService;

//        public TestsApiController(ITestsService testsService, IClientAuthenticationService clientAuthenticationService) : base(clientAuthenticationService)
//        {
//            _testsService = testsService;
//        }

//        [HttpGet("tests")]
//        [SwaggerOperation(Tags = new[] { "Tests" })]
//        [ProducesResponseType(typeof(List<TestsResponse>), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<List<TestsResponse>>> GetTests()
//        {
//            try
//            {
//                var tests = await _testsService.GetPanels(ClientId.Value);

//                if (tests == null || tests.Count == 0)
//                {
//                    return NotFound($"No panels found.");
//                }

//                return Ok(tests);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }

//        [HttpGet("test-categories")]
//        [SwaggerOperation(Tags = new[] { "Tests" })]
//        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<List<string>>> GetTestCategories()
//        {
//            try
//            {
//                var testCategories = await _testsService.GetTestCategories();

//                if (testCategories == null || testCategories.Count == 0)
//                {
//                    return NotFound($"No Test Categories found.");
//                }

//                return Ok(testCategories);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred: {ex.Message}");
//            }
//        }
//    }
//}