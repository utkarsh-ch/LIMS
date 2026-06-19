using Microsoft.AspNetCore.Mvc;
using NCLims.Data;
using NCLims.Models;
using System;
using System.Linq;
using System.Net;
using NCLims.Utilities;

// Documentation on Action Result responses
// https://docs.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting?view=aspnetcore-6.0

namespace NCLims.App.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class BaseController : Controller
{
    public readonly NCLimsContextFactory _ctxFactory;
    public BaseController(NCLimsContextFactory ctxFactory)
    {
        _ctxFactory = ctxFactory;
    }
    public Guid LabToken
    {
        get
        {
            var headerData = HttpContext.Request.Headers["Authorization"].ToString().Split(" ");
            var labToken = headerData[1].Split(":")[0];
            return Guid.Parse(labToken);
        }
    }

    public Lab Lab
    {
        get
        {
            using var ctx = _ctxFactory.Create;
            return ctx.Labs.Single(x => x.LabToken == LabToken);
        }
    }

    public ObjectResult ExceptionResponse(HttpStatusCode statusCode, Exception ex, int? errorCode = null)
    {
        errorCode ??= (int)statusCode;
        return BadRequest(new ErrorResponse
        {
            Message = ex.Message,
            ErrorCode = errorCode.Value,
            // Exception = // Don't send back the exception because it causes a JSON circular reference.
        });
    }

}