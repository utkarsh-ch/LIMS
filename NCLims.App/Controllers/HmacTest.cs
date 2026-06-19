//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Ardalis.GuardClauses;
//using Microsoft.AspNetCore.Mvc;
//using NCLims.ConfidentCannabisApi;

//namespace NCLims.App.Controllers;

//[Route("api/hmactest")]
//public class HmacTest : Controller
//{
//    [HttpGet]
//    public OkObjectResult Ping()
//    {
//        return Ok("good hmac");
//    }
//}

//[Route("ccOld")]
//public class CcTest : Controller
//{
//    public ICcApiService CcApiService { get; }

//    public CcTest(ICcApiService apiService)
//    {
//        CcApiService = apiService;
//    }

//    [HttpGet("client/{clientId}")]
//    public async Task<IActionResult> Client(string clientId)
//    {
//        var result = await CcApiService.Client(clientId);
//        return Ok(result);
//    }

//    [HttpGet("clients/{start}/{limit}")]
//    public async Task<IActionResult> Clients(int? start, int? limit)
//    {
//        var result = await CcApiService.Clients(start, limit);

//        foreach (var item in result.ToList().OrderBy(o => o.Name))
//        {
//            Console.WriteLine($"{item.Id}\t{item.Name}");
//        }

//        var a = result.ToList().Where(x => x.Training);
//        return Ok(result);
//    }

//    [HttpGet("compounds")]
//    public async Task<IActionResult> Compounds()
//    {
//        var result = await CcApiService.Compounds();
//        return Ok(result);
//    }

//    [HttpGet("lab")]
//    public async Task<IActionResult> Lab()
//    {
//        var result = await CcApiService.Lab();
//        return Ok(result);
//    }

//    [HttpGet("c")]
//    public async Task<IActionResult> ManifestTestResults(int manifestId)
//    {
//        Guard.Against.NegativeOrZero(manifestId, nameof(manifestId));

//        manifestId = 2;
//        var result = await CcApiService.ManifestTestResults(manifestId);
//        return Ok(result);
//    }

//    [HttpGet("order/{orderId}")]
//    public async Task<IActionResult> Order(string orderId)
//    {
//        var result = await CcApiService.Order(orderId);
//        return Ok(result);
//    }

//    [HttpGet("orders/{start}/{limit}")]
//    public async Task<IActionResult> Orders(int? start, int? limit)
//    {
//        var result = await CcApiService.Orders(start, limit);
//        return Ok(result);
//    }

//    [HttpGet("orderstatuses")]
//    public async Task<IActionResult> OrderStatuses()
//    {
//        var result = await CcApiService.OrderStatuses();
//        return Ok(result);
//    }

//    [HttpGet("sample/{sampleId}")]
//    public async Task<IActionResult> Sample(string sampleId)
//    {
//        var result = await CcApiService.Sample(sampleId);
//        return Ok(result);
//    }

//    [HttpGet("samplecategories")]
//    public async Task<IActionResult> SampleCategories()
//    {
//        var result = await CcApiService.SampleCategories();
//        return Ok(result);
//    }

//    [HttpGet("sampleclassifications")]
//    public async Task<IActionResult> SampleClassifications()
//    {
//        var result = await CcApiService.SampleClassifications();
//        return Ok(result);
//    }

//    [HttpGet("sampleproductionmethods")]
//    public async Task<IActionResult> SampleProductionMethods()
//    {
//        var result = await CcApiService.SampleProductionMethods();
//        return Ok(result);
//    }

//    [HttpGet("sample/{sampleId}/test_results")]
//    public async Task<IActionResult> SampleTestResults(string sampleId, List<int>samplePanelIds)
//    {
//        var result = await CcApiService.SampleTestResults(sampleId, samplePanelIds);
//        return Ok(result);
//    }

//    [HttpGet("sampletypes")]
//    public async Task<IActionResult> SampleTypes()
//    {
//        var result = await CcApiService.SampleTypes();
//        return Ok(result);
//    }

//    [HttpGet("testpackages")]
//    public async Task<IActionResult> TestPackages()
//    {
//        var result = await CcApiService.TestPackages();
//        return Ok(result);
//    }

//    [HttpGet("testtypes")]
//    public async Task<IActionResult> TestTypes()
//    {
//        var result = await CcApiService.TestTypes();
//        return Ok(result);
//    }

//    [HttpGet()]
//    public async Task<IActionResult> Default()
//    {
//        //Post
//        //var result = await CcApiService.SampleImage(
//        //    "2007NCTO0014.0023",
//        //    @"C:\Users\ironm\OneDrive\Documents\Timesheets\Missing Package\20171214_195415.jpg",
//        //    false);

//        //var result = await CcApiService.SigningTest("Fred at work");
//        //var result = await CcApiService.OrderVerify(
//        //    "2008NCTO0016",
//        //    "Changed from API",
//        //    false);

//        //var result = await CcApiService.OrderUnVerify("2008NCTO0016");

//        var result = await CcApiService.Lab();
//        return Ok(result);
//    }
//}