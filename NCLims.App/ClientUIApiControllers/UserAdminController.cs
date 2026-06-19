using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.Admin;
using Lims6000.ClientUIApiBusiness.Admin.Responses;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NCLims.Data;
using NCLims.Models;

namespace NCLims.App.ClientUIApiControllers;

// [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")] // Temporarily disabled for testing
[Route("api/UserAdmin")]
public class UserAdminController : ClientUIApiBaseController
{
    private readonly IUserAdminService _userAdminService;

    public UserAdminController(
        NCLimsContextFactory ctxFactory,
        IUserAdminService userAdminService,
        RoleManager<ApplicationRole> roleManager) : base(ctxFactory)
    {
        _userAdminService = userAdminService;
    }

    // Returns ServiceResponse<List<RoleRs>>
    [HttpGet("FetchRoleRss")]
    public async Task<IActionResult> FetchRoleRss()
    {
        try
        {
            var payload = await _userAdminService.FetchRoleRss();
            var sr = new ServiceResponse<List<RoleRs>>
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

    // Returns ServiceResponse<List<RoleRs>>
    [HttpPut("UpsertRoleRss")]
    public async Task<IActionResult> UpsertRoleRss([FromBody] List<RoleRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var existingRoles = await _userAdminService.FetchRoleRss();
                var validationResult = RoleRs.Validate(response, existingRoles);
                if (!validationResult.IsValid)
                    throw new InvalidOperationException(validationResult.Errors.First().ErrorMessage);
            }

            var payload = await _userAdminService.UpsertRoleRss(responses);

            var sr = new ServiceResponse<List<RoleRs>>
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

    [HttpDelete("DeleteRoleRss/{roleId}")]
    public async Task<IActionResult> DeleteRoleRss(int roleId)
    {
        try
        {
            var payload = await _userAdminService.DeleteRoleRss(roleId);
            var sr = new ServiceResponse<List<RoleRs>>
            {
                Data = payload,
                Message = "Role deleted successfully",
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

    // Returns ServiceResponse<List<UserRs>>
    [HttpGet("FetchUserRss/{labId}")]
    public async Task<IActionResult> FetchUserRss(int labId)
    {
        try
        {
            var payload = await _userAdminService.FetchUserRss(labId);
            var sr = new ServiceResponse<List<UserRs>>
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

    // Returns ServiceResponse<UserRs> - Save user + claims + roles using Identity
    [HttpPut("UpsertUserRss")]
    public async Task<IActionResult> UpsertUserRss([FromBody] UserRs response)
    {
        try
        {
            var payload = await _userAdminService.UpsertUserRss(response);

            var sr = new ServiceResponse<UserRs>
            {
                Data = payload,
                Message = "User saved successfully",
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

    // Returns ServiceResponse<UserRs> - Save lab-specific data
    [HttpPut("UpsertUserLabDetailsRss/{labId}")]
    public async Task<IActionResult> UpsertUserLabDetailsRss(int labId, [FromBody] UserRs response)
    {
        try
        {
            var payload = await _userAdminService.UpsertUserLabDetailsRss(response, labId);

            var sr = new ServiceResponse<UserRs>
            {
                Data = payload,
                Message = "User lab details saved successfully",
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

    [HttpGet("FetchUserLabPermissionRss/{labId}")]
    public async Task<IActionResult> FetchUserLabPermissionRss(int labId)
    {
        try
        {
            var payload = await _userAdminService.FetchUserLabPermissionRss(labId);
            var sr = new ServiceResponse<List<UserLabPermissionRs>>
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

    [HttpPut("UpsertUserLabPermissionRss/{labId}")]
    public async Task<IActionResult> UpsertUserLabPermissionRss(int labId, [FromBody] List<UserLabPermissionRs> responses)
    {
        try
        {
            foreach (var response in responses)
            {
                var existingPermissions = await _userAdminService.FetchUserLabPermissionRss(labId);
                var validationResult = UserLabPermissionRs.Validate(response, existingPermissions, labId);
                if (!validationResult.IsValid)
                    throw new InvalidOperationException(validationResult.Errors.First().ErrorMessage);
            }

            var payload = await _userAdminService.UpsertUserLabPermissionRss(responses, labId);

            var sr = new ServiceResponse<List<UserLabPermissionRs>>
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
}