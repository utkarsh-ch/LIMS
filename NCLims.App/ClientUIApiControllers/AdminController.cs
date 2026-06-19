using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NCLims.Data;
using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.Admin;
using Lims6000.ClientUIApiBusiness.Admin.Responses;
using Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Clients;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;
using Lims6000.ClientUIApiBusiness.Admin.Responses.PrepBatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.ReagentPrepLogBatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Navigation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NCLims.App.Controllers;
using NCLims.Business.Lims6000;

namespace NCLims.App.ClientUIApiControllers;

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
[Route("api/Admin")]
public class AdminController : ClientUIApiBaseController
{
    private readonly IAdminService _adminService;

    public AdminController(
        NCLimsContextFactory ctxFactory,
        IAdminService adminService) : base(ctxFactory)
    {
        _adminService = adminService;

    }

    // Returns ServiceResponse<AdminSelectors>
    [HttpGet("FetchSelectors/{labId}")]
    public async Task<IActionResult> FetchSelectors(int labId)
    {
        try
        {
            var payload = await _adminService.FetchSelectors(labId);
            var sr = new ServiceResponse<AdminSelectors>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PrepBatchSopSelectionRs>>
    [HttpGet("FetchBatchSopSelections")]
    public async Task<IActionResult> FetchPrepBatchSopSelection()
    {
        try
        {
            var payload = await _adminService.FetchPrepBatchSopSelectionResponse(LabId);
            var sr = new ServiceResponse<List<PrepBatchSopSelectionRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PrepBatchSopRs>>
    [HttpGet("FetchPrepBatchSopRs/{prepBatchSopId}")]
    public async Task<IActionResult> FetchPrepBatchSopRs(int prepBatchSopId)
    {
        try
        {
            var payload = await _adminService.FetchPrepBatchSopRs(prepBatchSopId);
            var sr = new ServiceResponse<PrepBatchSopRs>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<FetchAnalyticalBatchSopSelectionRs>>
    [HttpGet("FetchAnalyticalBatchSopSelections")]
    public async Task<IActionResult> FetchAnalyticalBatchSopSelections()
    {
        try
        {
            var payload = await _adminService.FetchAnalyticalBatchSopSelectionResponse(LabId);
            var sr = new ServiceResponse<List<AnalyticalBatchSopSelectionRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<AnalyticalBatchSopRs>>
    [HttpGet("FetchAnalyticalBatchSopRs/{prepBatchSopId}")]
    public async Task<IActionResult> FetchAnalyticalBatchSopRs(int prepBatchSopId)
    {
        try
        {
            var payload = await _adminService.FetchAnalyticalBatchSopRs(prepBatchSopId);
            var sr = new ServiceResponse<AnalyticalBatchSopRs>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<CompoundRs>>

    [HttpGet("FetchCompoundRss")]
    public async Task<IActionResult> FetchCompoundRss()
    {
        try
        {
            var payload = await _adminService.FetchCompoundRs();
            var sr = new ServiceResponse<List<CompoundRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ItemTypeRs>>
    [HttpGet("FetchItemTypeRss")]
    public async Task<IActionResult> FetchItemTypeRss()
    {
        try
        {
            var payload = await _adminService.FetchItemTypeRss(StateId);
            var sr = new ServiceResponse<List<ItemTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<CompoundRs>>
    [HttpPut("UpsertCompoundRss")]
    public async Task<IActionResult> UpsertCompoundRsRss([FromBody] List<CompoundRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var x = CompoundRs.Validate(response, responses);
                if (!x.IsValid) throw new InvalidOperationException(x.Errors.First().ErrorMessage);
            }

            var payload = await _adminService.UpsertCompoundRss(responses);

            var sr = new ServiceResponse<List<CompoundRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<InstrumentTypeRs>>
    [HttpGet("FetchInstrumentTypeRss")]
    public async Task<IActionResult> FetchInstrumentTypeRss()
    {
        try
        {
            var payload = await _adminService.FetchInstrumentTypeRss(LabId);
            var sr = new ServiceResponse<List<InstrumentTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<InstrumentTypeRs>>
    [HttpPut("UpsertInstrumentTypeRss")]
    public async Task<IActionResult> UpsertInstrumentTypeRss([FromBody] List<InstrumentTypeRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var x = InstrumentTypeRs.Validate(response, responses, LabId);
                if (!x.IsValid) throw new InvalidOperationException(x.Errors.First().ErrorMessage);
            }

            var payload = await _adminService.UpsertInstrumentTypeRss(responses, LabId);

            var sr = new ServiceResponse<List<InstrumentTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<FileParserRs>>
    [HttpGet("FetchFileParserRss")]
    public async Task<IActionResult> FetchFileParserRss()
    {
        try
        {
            var payload = await _adminService.FetchFileParserRss();
            var sr = new ServiceResponse<List<FileParserRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<FileParserRs>>
    [HttpPut("UpsertFileParserRss")]
    public async Task<IActionResult> UpsertFileParserRss([FromBody] List<FileParserRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertFileParserRss(responses);
            var sr = new ServiceResponse<List<FileParserRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<DBEnumRs>>
    [HttpGet("FetchDBEnumRss")]
    public async Task<IActionResult> FetchDBEnumRss()
    {
        try
        {
            var payload = await _adminService.FetchDBEnumRss(LabId);
            var sr = new ServiceResponse<List<DBEnumRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<NeededByRs>>
    [HttpGet("FetchNeededByRss")]
    public async Task<IActionResult> FetchNeededByRss()
    {
        try
        {
            var payload = await _adminService.FetchNeededByRss(LabId);
            var sr = new ServiceResponse<List<NeededByRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<NeededByRs>>
    [HttpPut("UpsertNeededByRss")]
    public async Task<IActionResult> UpsertNeededByRs([FromBody] List<NeededByRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertNeededByRss(responses, LabId);
            var sr = new ServiceResponse<List<NeededByRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<NavMenuItemRs>>
    [HttpGet("FetchNavMenuItemRss")]
    public async Task<IActionResult> FetchNavMenuItemRss()
    {
        try
        {
            var payload = await _adminService.FetchNavMenuItemRss(LabId);
            var sr = new ServiceResponse<List<NavMenuItemRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns all navigation menu items in flat structure - for React hierarchy building
    [HttpGet("FetchMainNavMenuFlat")]
    public async Task<IActionResult> FetchMainNavMenuFlat()
    {
        try
        {
            // Get the flat structure that includes ALL items (parents and children)
            await using var ctx = _ctxFactory.Create;
            var query = ctx.NavMenuItem
                .Where(mi => mi.LabId == LabId && mi.MenuKey == NCLims.Models.Lims6000.NavMenuKey.MainNavMenu);
            
            var flatItems = await query
                .Select(q => new NavMenuItemRs()
                {
                    Name = q.Name,
                    Icon = q.Icon,
                    MenuKey = q.MenuKey.ToString(),
                    Order = q.Order,
                    SpecialProcessingMethod = q.SpecialProcessingMethod,
                    SpecialProcessingArgs = q.SpecialProcessingArgs,
                    Url = q.Url,
                    UrlArgs = q.UrlArgs,
                    PageTitle = q.PageTitle,
                    LabId = q.LabId,
                    Slug = q.Slug,
                    NavMenuItemId = q.Id,
                    ParentNavMenuItemId = q.ParentItemId
                })
                .ToListAsync();

            var sr = new ServiceResponse<List<NavMenuItemRs>>
            {
                Data = flatItems,  // Return ALL items, not just hierarchy roots
                Message = "Success", 
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ItemTypeRs>>
    [HttpPut("UpsertItemTypeRss")]
    public async Task<IActionResult> UpsertItemTypeRs([FromBody] List<ItemTypeRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertItemTypeRss(responses, StateId);
            var sr = new ServiceResponse<List<ItemTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Temporary test endpoint to debug JSON deserialization
    [HttpPut("TestNavMenuItemRss")]
    public async Task<IActionResult> TestNavMenuItemRs()
    {
        List<NavMenuItemRs> responses = null;
        string requestBody = null;
        
        try
        {
            Console.WriteLine("=== TestNavMenuItemRss: ENTRY ===");
            Console.WriteLine($"TestNavMenuItemRss: Raw request received");
            Console.WriteLine($"TestNavMenuItemRss: Request.ContentLength: {Request.ContentLength}");
            Console.WriteLine($"TestNavMenuItemRss: Request.ContentType: {Request.ContentType}");
            Console.WriteLine($"TestNavMenuItemRss: Request.Method: {Request.Method}");
            Console.WriteLine($"TestNavMenuItemRss: Request.Path: {Request.Path}");
            
            // Try to read the raw request body
            Request.EnableBuffering();
            Request.Body.Position = 0;
            using var reader = new StreamReader(Request.Body);
            requestBody = await reader.ReadToEndAsync();
            Request.Body.Position = 0;
            
            Console.WriteLine($"TestNavMenuItemRss: Raw request body length: {requestBody?.Length ?? 0}");
            Console.WriteLine($"TestNavMenuItemRss: Raw request body (first 500 chars): {(requestBody?.Length > 500 ? requestBody.Substring(0, 500) + "..." : requestBody ?? "NULL")}");
            
            if (string.IsNullOrEmpty(requestBody))
            {
                Console.WriteLine("TestNavMenuItemRss: Request body is null or empty!");
                return BadRequest("Request body is null or empty");
            }

            // Try manual JSON deserialization with custom options
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
                MaxDepth = 10, // Handle nested hierarchy
                AllowTrailingCommas = true
            };
            
            Console.WriteLine("TestNavMenuItemRss: Attempting manual JSON deserialization...");
            responses = JsonSerializer.Deserialize<List<NavMenuItemRs>>(requestBody, jsonOptions);
            
            if (responses == null)
            {
                Console.WriteLine("TestNavMenuItemRss: Manual deserialization returned NULL!");
                return BadRequest("Manual JSON deserialization returned null");
            }

            Console.WriteLine($"TestNavMenuItemRss: SUCCESS - Manually deserialized {responses.Count} responses");
            Console.WriteLine($"TestNavMenuItemRss: First item: {responses.FirstOrDefault()?.Name} (ID: {responses.FirstOrDefault()?.NavMenuItemId})");
            Console.WriteLine($"TestNavMenuItemRss: First item has {responses.FirstOrDefault()?.ChildItems?.Count ?? 0} children");
            
            // Count total children recursively
            int totalChildren = CountChildrenRecursively(responses);
            Console.WriteLine($"TestNavMenuItemRss: Total children in hierarchy: {totalChildren}");
            
            // Test that we can serialize it back out
            var serializedBack = JsonSerializer.Serialize(responses, jsonOptions);
            Console.WriteLine($"TestNavMenuItemRss: Re-serialization test successful, length: {serializedBack.Length}");
            
            var sr = new ServiceResponse<string>
            {
                Data = $"Successfully processed {responses.Count} items with {totalChildren} total children",
                Message = "Manual JSON Deserialization Test Success",
                Success = true
            };
            Console.WriteLine("=== TestNavMenuItemRss: SUCCESS EXIT ===");
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine($"=== TestNavMenuItemRss: ERROR EXIT ===");
            Console.WriteLine($"TestNavMenuItemRss ERROR: {e.Message}");
            Console.WriteLine($"TestNavMenuItemRss ERROR TYPE: {e.GetType().Name}");
            Console.WriteLine($"TestNavMenuItemRss INNER EXCEPTION: {e.InnerException?.Message ?? "None"}");
            Console.WriteLine($"TestNavMenuItemRss STACK: {e.StackTrace}");
            Console.WriteLine($"TestNavMenuItemRss Request Body Length: {requestBody?.Length ?? 0}");
            
            var errorResponse = new ServiceResponse<string>
            {
                Data = null,
                Message = $"Manual JSON Deserialization Test Failed: {e.Message}",
                Success = false
            };
            return BadRequest(errorResponse);
        }
    }
    
    private int CountChildrenRecursively(List<NavMenuItemRs> items)
    {
        int count = 0;
        foreach (var item in items)
        {
            if (item.ChildItems != null)
            {
                count += item.ChildItems.Count;
                count += CountChildrenRecursively(item.ChildItems);
            }
        }
        return count;
    }

    [HttpPut("UpsertNavMenuItemRss")]
    public async Task<IActionResult> UpsertNavMenuItemRs([FromBody] List<NavMenuItemRs> responses)
    {
        try
        {
            // Log the raw request first
            Console.WriteLine($"UpsertNavMenuItemRss: Raw request received");
            Console.WriteLine($"UpsertNavMenuItemRss: Request.ContentLength: {Request.ContentLength}");
            Console.WriteLine($"UpsertNavMenuItemRss: Request.ContentType: {Request.ContentType}");
            
            if (responses == null)
            {
                Console.WriteLine("UpsertNavMenuItemRss: responses parameter is NULL");
                throw new ArgumentNullException(nameof(responses), "UpsertNavMenuItemRss: Request body (responses) is null");
            }

            Console.WriteLine($"UpsertNavMenuItemRss: Received {responses.Count} responses for LabId {LabId}");
            
            var payload = await _adminService.UpsertNavMenuItemRss(responses, LabId);
            
            if (payload == null)
                throw new InvalidOperationException("UpsertNavMenuItemRss: Service returned null payload");

            Console.WriteLine($"UpsertNavMenuItemRss: Service returned {payload.Count} items");
            
            var sr = new ServiceResponse<List<NavMenuItemRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine($"UpsertNavMenuItemRss ERROR: {e.Message}");
            Console.WriteLine($"UpsertNavMenuItemRss STACK: {e.StackTrace}");
            throw;
        }
    }

    // Returns ServiceResponse<List<TestCategoryRs>>
    [HttpGet("FetchTestCategoryRss")]
    public async Task<IActionResult> FetchTestCategoryRss()
    {
        try
        {
            var payload = await _adminService.FetchTestCategoryRss(StateId);
            var sr = new ServiceResponse<List<TestCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<TestCategoryRs>>
    [HttpPut("UpsertTestCategoryRss")]
    public async Task<IActionResult> UpsertTestCategoryRs([FromBody] List<TestCategoryRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertTestCategoryRss(responses, LabId);
            var sr = new ServiceResponse<List<TestCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PotencyCategoryRs>>
    [HttpGet("FetchPotencyCategoryRss")]
    public async Task<IActionResult> FetchPotencyCategoryRss()
    {
        try
        {
            var payload = await _adminService.FetchPotencyCategoryRss(StateId);
            var sr = new ServiceResponse<List<PotencyCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PotencyCategoryRs>>
    [HttpPut("UpsertPotencyCategoryRss/{labId}")]
    public async Task<IActionResult> UpsertPotencyCategoryRs([FromBody] List<PotencyCategoryRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertPotencyCategoryRss(responses);
            var sr = new ServiceResponse<List<PotencyCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // Returns ServiceResponse<List<CcSampleCategoryRs>>
    [HttpGet("FetchCcSampleCategoryRss")]
    public async Task<IActionResult> FetchCCSampleCategoryRss()
    {
        try
        {
            var payload = await _adminService.FetchCCSampleCategoryRss();
            var sr = new ServiceResponse<List<CcSampleCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // Returns ServiceResponse<List<CcSampleCategoryRs>>
    [HttpPut("UpsertCcSampleCategoryRss/{labId}")]
    public async Task<IActionResult> UpsertCcSampleCategoryRss([FromBody] List<CcSampleCategoryRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertCcSampleCategoryRss(responses);
            var sr = new ServiceResponse<List<CcSampleCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ClientLicenseTypeRs>>
    [HttpGet("FetchClientLicenseTypeRss")]
    public async Task<IActionResult> FetchClientLicenseTypeRss()
    {
        try
        {
            var payload = await _adminService.FetchClientLicenseTypeRss(StateId);
            var sr = new ServiceResponse<List<ClientLicenseTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // Returns ServiceResponse<List<ClientLicenseTypeRs>>
    [HttpPut("UpsertClientLicenseTypeRss")]
    public async Task<IActionResult> UpsertClientLicenseTypeRss([FromBody] List<ClientLicenseTypeRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertClientLicenseTypeRss(responses, StateId);
            var sr = new ServiceResponse<List<ClientLicenseTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ClientLicenseCategoryRs>>
    [HttpGet("FetchClientLicenseCategoryRss")]
    public async Task<IActionResult> FetchClientLicenseCategoryRss()
    {
        try
        {
            var payload = await _adminService.FetchClientLicenseCategoryRss();
            var sr = new ServiceResponse<List<ClientLicenseCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // Returns ServiceResponse<List<ClientLicenseCategoryRs>>
    [HttpPut("UpsertClientLicenseCategoryRss")]
    public async Task<IActionResult> UpsertClientLicenseCategoryRss([FromBody] List<ClientLicenseCategoryRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertClientLicenseCategoryRss(responses);
            var sr = new ServiceResponse<List<ClientLicenseCategoryRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ClientRs>>
    [HttpGet("FetchClientRss")]
    public async Task<IActionResult> FetchClientRss()
    {
        try
        {
            var payload = await _adminService.FetchClientRss(LabId);
            var sr = new ServiceResponse<List<ClientRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // Returns ServiceResponse<List<ClientRs>>
    [HttpPut("UpsertClientRss")]
    public async Task<IActionResult> UpsertClientRss([FromBody] List<ClientRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertClientRss(responses, LabId);
            var sr = new ServiceResponse<List<ClientRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<UserLabRs>>
    [HttpGet("FetchUserLabRss")]
    public async Task<IActionResult> FetchUserLabRss()
    {
        try
        {
            var userId = GetUserId();
            var payload = await _adminService.FetchUserLabRss(userId);
            var sr = new ServiceResponse<List<UserLabRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            throw new InvalidOperationException("Cannot find user.");
        }

        return userId;
    }

    // Returns ServiceResponse<List<ControlSampleSpecificationRs>>
    [HttpGet("FetchControlSampleSpecificationRss")]
    public async Task<IActionResult> FetchControlSampleSpecificationRss()
    {
        try
        {
            var payload = await _adminService.FetchControlSampleSpecificationRss(LabId);
            var sr = new ServiceResponse<List<ControlSampleSpecificationRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ControlSampleSpecificationRs>>
    [HttpPut("UpsertControlSampleSpecificationRss")]
    public async Task<IActionResult> UpsertControlSampleSpecificationRss([FromBody] List<ControlSampleSpecificationRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var existingSpecs = await _adminService.FetchControlSampleSpecificationRss(LabId);
                var validationResult = ControlSampleSpecificationRs.Validate(response, existingSpecs, LabId);
                if (!validationResult.IsValid)
                    throw new InvalidOperationException(validationResult.Errors.First().ErrorMessage);
            }

            var payload = await _adminService.UpsertControlSampleSpecificationRss(responses, LabId);

            var sr = new ServiceResponse<List<ControlSampleSpecificationRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<LabAssetVendorRs>>
    [HttpGet("FetchLabAssetVendorRss")]
    public async Task<IActionResult> FetchLabAssetVendorRss()
    {
        try
        {
            var payload = await _adminService.FetchLabAssetVendorRss(LabId);
            var sr = new ServiceResponse<List<LabAssetVendorRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<LabAssetVendorRs>>
    [HttpPut("UpsertLabAssetVendorRss")]
    public async Task<IActionResult> UpsertLabAssetVendorRss([FromBody] List<LabAssetVendorRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var existingVendors = await _adminService.FetchLabAssetVendorRss(LabId);
                var validationResult = LabAssetVendorRs.Validate(response, existingVendors, LabId);
                if (!validationResult.IsValid)
                    throw new InvalidOperationException(validationResult.Errors.First().ErrorMessage);
            }

            var payload = await _adminService.UpsertLabAssetVendorRss(responses, LabId);

            var sr = new ServiceResponse<List<LabAssetVendorRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<LabAssetTypeRs>>
    [HttpGet("FetchLabAssetTypeRss")]
    public async Task<IActionResult> FetchLabAssetTypeRss()
    {
        try
        {
            var payload = await _adminService.FetchLabAssetTypeRss(LabId);
            var x = payload.Where(lat => lat.SubSubCategory == "MegaMix #1");
            var sr = new ServiceResponse<List<LabAssetTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<LabAssetTypeRs>>
    [HttpPut("UpsertLabAssetTypeRss")]
    public async Task<IActionResult> UpsertLabAssetTypeRss([FromBody] List<LabAssetTypeRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var existingTypes = await _adminService.FetchLabAssetTypeRss(LabId);
                var validationResult = LabAssetTypeRs.Validate(response, existingTypes, LabId);
                if (!validationResult.IsValid)
                    throw new InvalidOperationException(validationResult.Errors.First().ErrorMessage);
            }

            var payload = await _adminService.UpsertLabAssetTypeRss(responses, LabId);

            var sr = new ServiceResponse<List<LabAssetTypeRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PurchasedReagentLabAssetRs>>
    [HttpGet("FetchPurchasedReagentLabAssetRss")]
    public async Task<IActionResult> FetchPurchasedReagentLabAssetRss()
    {
        try
        {
            var payload = await _adminService.FetchPurchasedReagentLabAssetRss(LabId);
            var sr = new ServiceResponse<List<PurchasedReagentLabAssetRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PurchasedReagentLabAssetRs>>
    [HttpPut("UpsertPurchasedReagentLabAssetRss")]
    public async Task<IActionResult> UpsertPurchasedReagentLabAssetRss([FromBody] List<PurchasedReagentLabAssetRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var existingAssets = await _adminService.FetchPurchasedReagentLabAssetRss(LabId);
                var validationResult = PurchasedReagentLabAssetRs.Validate(response, existingAssets, LabId);
                if (!validationResult.IsValid)
                    throw new InvalidOperationException(validationResult.Errors.First().ErrorMessage);
            }

            var payload = await _adminService.UpsertPurchasedReagentLabAssetRss(responses, LabId);

            var sr = new ServiceResponse<List<PurchasedReagentLabAssetRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PreparedReagentLabAssetRs>>
    [HttpGet("FetchPreparedReagentLabAssetRss")]
    public async Task<IActionResult> FetchPreparedReagentLabAssetRss()
    {
        try
        {
            var payload = await _adminService.FetchPreparedReagentLabAssetRss(LabId);
            var sr = new ServiceResponse<List<PreparedReagentLabAssetRs>>
            {
                Success = true,
                Data = payload,
                Message = "PreparedReagentLabAssets fetched successfully"
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<PreparedReagentLabAssetRs>>
    [HttpPut("UpsertPreparedReagentLabAssetRss")]
    public async Task<IActionResult> UpsertPreparedReagentLabAssetRss([FromBody] List<PreparedReagentLabAssetRs> responses)
    {
        try
        {
            // Validate each response individually
            foreach (var response in responses)
            {
                var existingAssets = await _adminService.FetchPreparedReagentLabAssetRss(LabId);
                var validationResult = PreparedReagentLabAssetRs.Validate(response, existingAssets, LabId);
                if (!validationResult.IsValid) return BadRequest(validationResult);
            }

            var payload = await _adminService.UpsertPreparedReagentLabAssetRss(responses, LabId);

            var sr = new ServiceResponse<List<PreparedReagentLabAssetRs>>
            {
                Success = true,
                Data = payload,
                Message = "PreparedReagentLabAssets upserted successfully"
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<LabDocumentRs>>
    [HttpGet("FetchLabDocuments")]
    public async Task<IActionResult> FetchLabDocuments(string entityType, int entityId)
    {
        try
        {
            var payload = await _adminService.FetchLabDocuments(entityType, entityId, LabId);
            var sr = new ServiceResponse<List<LabDocumentRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<LabDocumentRs>
    [HttpPost("CreateDocumentFolder")]
    public async Task<IActionResult> CreateDocumentFolder([FromBody] CreateFolderRequest request)
    {
        try
        {
            var payload = await _adminService.CreateDocumentFolder(request, LabId);
            var sr = new ServiceResponse<LabDocumentRs>
            {
                Data = payload,
                Message = "Folder created successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<LabDocumentRs>
    [HttpPost("UploadDocument")]
    public async Task<IActionResult> UploadDocument([FromBody] DocumentUploadRequest request)
    {
        try
        {
            var payload = await _adminService.UploadDocument(request, LabId);
            var sr = new ServiceResponse<LabDocumentRs>
            {
                Data = payload,
                Message = "Document uploaded successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns file download
    [HttpGet("DownloadDocument/{fileStorageId}")]
    public async Task<IActionResult> DownloadDocument(int fileStorageId)
    {
        try
        {
            var fileData = await _adminService.DownloadDocument(fileStorageId, LabId);
            if (fileData == null)
                return NotFound("Document not found");

            // Log for debugging
            Console.WriteLine($"Downloading file: {fileData.FileName}, ContentType: {fileData.ContentType}, Size: {fileData.Content?.Length ?? 0}");

            // Ensure we have content
            if (fileData.Content == null || fileData.Content.Length == 0)
                return NotFound("File content not found");

            // Set proper headers explicitly
            Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileData.FileName}\"");
            
            return File(fileData.Content, fileData.ContentType, fileData.FileName);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<bool>
    [HttpDelete("DeleteDocument/{labDocumentId}")]
    public async Task<IActionResult> DeleteDocument(int labDocumentId)
    {
        try
        {
            await _adminService.DeleteDocument(labDocumentId, LabId);
            var sr = new ServiceResponse<bool>
            {
                Data = true,
                Message = "Document deleted successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<LabDocumentVersionRs>
    [HttpPut("UpdateDocumentEffectiveDate")]
    public async Task<IActionResult> UpdateDocumentEffectiveDate([FromBody] UpdateEffectiveDateRequest request)
    {
        try
        {
            var payload = await _adminService.UpdateDocumentEffectiveDate(request, LabId);
            var sr = new ServiceResponse<LabDocumentVersionRs>
            {
                Data = payload,
                Message = "Effective date updated successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    // Returns ServiceResponse<List<DurableLabAssetRs>>
    [HttpGet("FetchDurableLabAssetRss/{labId}")]
    public async Task<IActionResult> FetchDurableLabAssetRss(int labId)
    {
        try
        {
            var payload = await _adminService.FetchDurableLabAssetRss(labId);
            var sr = new ServiceResponse<List<DurableLabAssetRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<DurableLabAssetRs>>
    [HttpPut("UpsertDurableLabAssetRss/{labId}")]
    public async Task<IActionResult> UpsertDurableLabAssetRss(int labId, [FromBody] List<DurableLabAssetRs> assets)
    {
        try
        {
            var payload = await _adminService.UpsertDurableLabAssetRss(assets, labId);
            var sr = new ServiceResponse<List<DurableLabAssetRs>>
            {
                Data = payload,
                Message = "Durable lab assets saved successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Navigation SOP endpoints for React navigation controller
    
    // Returns ServiceResponse<List<NavBatchSopDto>>
    [HttpGet("GetPrepSops")]
    public async Task<IActionResult> GetPrepSops([FromQuery] string sopGroup, [FromQuery] string appUrl)
    {
        try
        {
            var payload = await _adminService.GetPrepSops(sopGroup, appUrl, LabId);
            var sr = new ServiceResponse<List<NavBatchSopDto>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<NavBatchSopDto>>
    [HttpGet("GetAnalyticalSops")]
    public async Task<IActionResult> GetAnalyticalSops([FromQuery] string sopGroup, [FromQuery] string appUrl)
    {
        try
        {
            var payload = await _adminService.GetAnalyticalSops(sopGroup, appUrl, LabId);
            var sr = new ServiceResponse<List<NavBatchSopDto>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<NavMenuItemVm>>
    [HttpGet("FetchMainNavMenuProcessed")]
    public async Task<IActionResult> FetchMainNavMenuProcessed()
    {
        try
        {
            var payload = await _adminService.FetchMainNavMenuProcessed(LabId);
            var sr = new ServiceResponse<List<NavMenuItemVm>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<AnalyticalBatchSopRs>>
    [HttpGet("FetchAnalyticalBatchSopRss")]
    public async Task<IActionResult> FetchAnalyticalBatchSopRss()
    {
        try
        {
            var payload = await _adminService.FetchAnalyticalBatchSopRss(LabId);
            var sr = new ServiceResponse<List<AnalyticalBatchSopRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<AnalyticalBatchSopRs>>
    [HttpPut("UpsertAnalyticalBatchSopRss")]
    public async Task<IActionResult> UpsertAnalyticalBatchSopRss([FromBody] List<AnalyticalBatchSopRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertAnalyticalBatchSopRss(responses, LabId);
            var sr = new ServiceResponse<List<AnalyticalBatchSopRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ReagentPrepLogBatchSopRs>>
    [HttpGet("FetchReagentPrepLogBatchSopRss")]
    public async Task<IActionResult> FetchReagentPrepLogBatchSopRss()
    {
        try
        {
            var payload = await _adminService.FetchReagentPrepLogBatchSopRss(LabId);
            var sr = new ServiceResponse<List<ReagentPrepLogBatchSopRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<ReagentPrepLogBatchSopRs>>
    [HttpPut("UpsertReagentPrepLogBatchSopRss")]
    public async Task<IActionResult> UpsertReagentPrepLogBatchSopRss([FromBody] List<ReagentPrepLogBatchSopRs> responses)
    {
        try
        {
            var payload = await _adminService.UpsertReagentPrepLogBatchSopRss(responses, LabId);
            var sr = new ServiceResponse<List<ReagentPrepLogBatchSopRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<List<InstrumentCalibrationRs>>
    [HttpGet("FetchInstrumentCalibrationRss/{instrumentId}")]
    public async Task<IActionResult> FetchInstrumentCalibrationRss(int instrumentId)
    {
        try
        {
            var payload = await _adminService.FetchInstrumentCalibrationRss(instrumentId);
            var sr = new ServiceResponse<List<InstrumentCalibrationRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // Returns ServiceResponse<InstrumentCalibrationRs>
    [HttpPost("AddInstrumentCalibration")]
    public async Task<IActionResult> AddInstrumentCalibration([FromBody] Lims6000.ClientUIApiBusiness.Admin.Requests.AddInstrumentCalibrationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(new ServiceResponse<InstrumentCalibrationRs>
                {
                    Success = false,
                    Message = "Validation failed: " + string.Join(", ", errors),
                    Data = null
                });
            }

            var payload = await _adminService.AddInstrumentCalibration(request, UserId);
            var sr = new ServiceResponse<InstrumentCalibrationRs>
            {
                Data = payload,
                Message = "Calibration record created successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest(new ServiceResponse<InstrumentCalibrationRs>
            {
                Success = false,
                Message = e.Message,
                Data = null
            });
        }
    }

    #region Instrument Files (Method, Tuning, Calibration, etc.)

    // Returns ServiceResponse<List<InstrumentConfigurationFileRs>>
    [HttpGet("FetchInstrumentConfigurationFiles/{instrumentId}")]
    public async Task<IActionResult> FetchInstrumentConfigurationFiles(int instrumentId)
    {
        try
        {
            var payload = await _adminService.FetchInstrumentConfigurationFiles(instrumentId, LabId);
            var sr = new ServiceResponse<List<InstrumentConfigurationFileRs>>
            {
                Data = payload,
                Message = "Success",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest(new { Success = false, Message = e.Message });
        }
    }

    // Returns ServiceResponse<InstrumentConfigurationFileRs>
    [HttpPost("UploadInstrumentConfigurationFile")]
    public async Task<IActionResult> UploadInstrumentConfigurationFile([FromBody] UploadInstrumentFileRequest request)
    {
        try
        {
            var payload = await _adminService.UploadInstrumentConfigurationFile(request, UserId, LabId);
            var sr = new ServiceResponse<InstrumentConfigurationFileRs>
            {
                Data = payload,
                Message = "File uploaded successfully",
                Success = true
            };
            return Ok(sr);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest(new { Success = false, Message = e.Message });
        }
    }

    // Returns file content
    [HttpGet("DownloadInstrumentConfigurationFile/{fileStorageId}")]
    public async Task<IActionResult> DownloadInstrumentConfigurationFile(int fileStorageId)
    {
        try
        {
            var response = await _adminService.DownloadInstrumentConfigurationFile(fileStorageId, LabId);
            return File(response.Content, response.ContentType, response.FileName);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest(new { Success = false, Message = e.Message });
        }
    }

    #endregion

}