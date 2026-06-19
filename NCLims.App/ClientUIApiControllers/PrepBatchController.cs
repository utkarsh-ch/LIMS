//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using NCLims.Data;
//using NCLims.Business.Lims6000;
//using Lims6000.ClientUIApiBusiness.Admin;
//using System.Linq;
//using NCLims.Business;

//namespace NCLims.App.ClientUIApiControllers;

//[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
//[Route("api/PrepBatch")]
//public class PrepBatchController : ClientUIApiBaseController
//{
//    private readonly IPrepBatchService _prepBatchService;
//    private readonly IPrepBatchBenchSheetService _benchSheetService;
//    private readonly IUserDetailService _userDetailService;

//    public PrepBatchController(
//        NCLimsContextFactory ctxFactory,
//        IPrepBatchService prepBatchService,
//        IPrepBatchBenchSheetService benchSheetService,
//        IUserDetailService userDetailService) : base(ctxFactory)
//    {
//        _prepBatchService = prepBatchService;
//        _benchSheetService = benchSheetService;
//        _userDetailService = userDetailService;
//    }

//    /// <summary>
//    /// Fetch prep batch dashboard data for a specific SOP or all SOPs
//    /// </summary>
//    [HttpGet("FetchDashboard")]
//    public async Task<IActionResult> FetchDashboard([FromQuery] int? prepBatchSopId = null, bool includeSamples = false)
//    {
//        try
//        {
//            var dashboardVms = await _prepBatchService.FetchPrepBatchDashboardVms(prepBatchSopId, includeSamples);
            
//            return Ok(new ServiceResponse<List<PrepBatchDashboardVm>>
//            {
//                Data = dashboardVms,
//                Message = "Success",
//                Success = true
//            });
//        }
//        catch (Exception ex)
//        {
//            return BadRequest(new ServiceResponse<List<PrepBatchDashboardVm>>
//            {
//                Data = null,
//                Message = ex.Message,
//                Success = false
//            });
//        }
//    }

//    /// <summary>
//    /// Create or update a prep batch
//    /// </summary>
//    [HttpPut("UpsertPrepBatch")]
//    public async Task<IActionResult> UpsertPrepBatch([FromBody] PrepBatchVm prepBatchVm)
//    {
//        try
//        {
//            var prepBatch = await _prepBatchService.UpsertPrepBatch(prepBatchVm);
            
//            return Ok(new ServiceResponse<int>
//            {
//                Data = prepBatch.Id,
//                Message = "Prep batch saved successfully",
//                Success = true
//            });
//        }
//        catch (Exception ex)
//        {
//            return BadRequest(new ServiceResponse<int>
//            {
//                Data = 0,
//                Message = ex.Message,
//                Success = false
//            });
//        }
//    }


    ///// <summary>
    ///// Get effective prep batch SOP IDs for a SOP group
    ///// </summary>
    //[HttpGet("EffectivePrepBatchSopIds")]
    //public async Task<IActionResult> EffectivePrepBatchSopIds(string sopGroup)
    //{
    //    try
    //    {
    //        var sopIds = await _prepBatchService.EffectivePrepBatchSopIds(sopGroup);
            
    //        return Ok(new ServiceResponse<List<int>>
    //        {
    //            Data = sopIds,
    //            Message = "Success",
    //            Success = true
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ServiceResponse<List<int>>
    //        {
    //            Data = null,
    //            Message = ex.Message,
    //            Success = false
    //        });
    //    }
    //}


    ///// <summary>
    ///// Fetch prep batches that are in process or ready for analysis for specific SOPs
    ///// </summary>
    //[HttpGet("InProcessOrReadyBatches")]
    //public async Task<IActionResult> InProcessOrReadyBatches([FromQuery] string prepBatchSopIds)
    //{
    //    try
    //    {
    //        var allBatches = new List<PrepBatchVm>();
            
    //        if (!string.IsNullOrEmpty(prepBatchSopIds))
    //        {
    //            var sopIds = prepBatchSopIds.Split(',')
    //                .Where(x => int.TryParse(x.Trim(), out _))
    //                .Select(x => int.Parse(x.Trim()))
    //                .ToList();
                
    //            foreach (var sopId in sopIds)
    //            {
    //                var batches = await _prepBatchService.FetchInProcessOrReadyForAnalysisPrepBatchVms(sopId);
    //                allBatches.AddRange(batches);
    //            }
    //        }
            
    //        return Ok(new ServiceResponse<List<PrepBatchVm>>
    //        {
    //            Data = allBatches,
    //            Message = "Success",
    //            Success = true
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ServiceResponse<List<PrepBatchVm>>
    //        {
    //            Data = new List<PrepBatchVm>(),
    //            Message = ex.Message,
    //            Success = false
    //        });
    //    }
    //}

    ///// <summary>
    ///// Get PrepBatch bench sheet data with SOP-driven BatchObjects
    ///// </summary>
    //[HttpGet("{id}/benchsheet")]
    //public async Task<IActionResult> GetBenchsheet(int id)
    //{
    //    try
    //    {
    //        var benchsheet = await _benchSheetService.GetPrepBatchBenchSheet(id);
            
    //        if (benchsheet == null)
    //        {
    //            return NotFound(new ServiceResponse<PrepBatchBenchSheetVm>
    //            {
    //                Data = null,
    //                Message = "Prep batch not found",
    //                Success = false
    //            });
    //        }
            
    //        return Ok(new ServiceResponse<PrepBatchBenchSheetVm>
    //        { 
    //            Data = benchsheet,
    //            Message = "Success",
    //            Success = true
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ServiceResponse<PrepBatchBenchSheetVm>
    //        {
    //            Data = null,
    //            Message = ex.Message,
    //            Success = false
    //        });
    //    }
    //}

    ///// <summary>
    ///// Save PrepBatch bench sheet data
    ///// </summary>
    //[HttpPut("{id}/benchsheet")]
    //public async Task<IActionResult> SaveBenchsheet(int id, [FromBody] PrepBatchBenchSheetVm benchsheetVm)
    //{
    //    try
    //    {
    //        // Ensure the ID from the route matches the VM
    //        if (benchsheetVm.PrepBatchId != id)
    //        {
    //            return BadRequest(new ServiceResponse<bool>
    //            {
    //                Data = false,
    //                Message = "PrepBatch ID mismatch between route and request body",
    //                Success = false
    //            });
    //        }

    //        await _benchSheetService.UpsertPrepBatchBenchSheet(benchsheetVm);
            
//            return Ok(new ServiceResponse<bool>
//            {
//                Data = true,
//                Message = "Bench sheet saved successfully",
//                Success = true
//            });
//        }
//        catch (Exception ex)
//        {
//            return BadRequest(new ServiceResponse<bool>
//            {
//                Data = false,
//                Message = ex.Message,
//                Success = false
//            });
//        }
//    }

//    /// <summary>
//    /// Get users qualified for a specific role and permission
//    /// </summary>
//    [HttpGet("GetQualifiedUsers")]
//    public async Task<IActionResult> GetQualifiedUsers([FromQuery] string role, [FromQuery] string permission = null)
//    {
//        try
//        {
//            var labId = _userDetailService.Lab?.Id;
//            var qualifiedUsers = await _userDetailService.GetUsersWithRoleAndPermission(labId.Value, role, permission);
            
//            var result = qualifiedUsers.Select(user => new
//            {
//                id = user.Id,
//                firstName = user.FirstName,
//                lastName = user.LastName,
//                userInitials = user.UserInitials
//            }).ToList();
            
//            return Ok(new ServiceResponse<List<object>>
//            {
//                Data = result.Cast<object>().ToList(),
//                Message = "Success",
//                Success = true
//            });
//        }
//        catch (Exception ex)
//        {
//            return BadRequest(new ServiceResponse<List<object>>
//            {
//                Data = new List<object>(),
//                Message = ex.Message,
//                Success = false
//            });
//        }
//    }

//}