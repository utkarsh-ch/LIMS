using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NCLims.Business.Identity;
using NCLims.ClientApiBusiness.Services;
using NCLims.Data.Migrations;
using NCLims.Utilities;
using System;
using System.Net;
using System.Text;

public abstract class ApiBaseController : Controller
{
    protected string Username { get; private set; }
    protected string Password { get; private set; }
    public int? ClientId { get; set; }
    public int LabId { get; set; }
    public int UserId { get; set; }
     private readonly IClientAuthenticationService _clientAuthenticationService;
    private readonly IIdentityService _identityService;

    public ApiBaseController(
        IClientAuthenticationService clientAuthenticationService,
        IIdentityService identityService = null)
    {
        _clientAuthenticationService = clientAuthenticationService ?? throw new ArgumentNullException(nameof(clientAuthenticationService));
        _identityService = identityService;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
        // Identify which controller is being accessed
        var controllerName = this.ControllerContext.RouteData.Values["controller"]?.ToString();
        try
        {
            var authHeader = HttpContext.Request.Headers["Authorization"].ToString();
            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                SetUnauthorizedResult(context, "Authorization header is missing or invalid.");
                return;
            }
            // Extract and decode the base64 credentials
            var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
            var decodedBytes = Convert.FromBase64String(encodedCredentials);
            var decodedCredentials = Encoding.UTF8.GetString(decodedBytes);
            // Split the decoded string into username and password
            var credentials = decodedCredentials.Split(':', 2);
            if (credentials.Length != 2)
            {
                SetUnauthorizedResult(context, "Invalid credentials format.");
                return;
            }
            Username = credentials[0];
            Password = credentials[1];

            if (controllerName == "PotencyReviewApi" || controllerName == "ClientsApi" || controllerName == "UsersApi")
            {
                var user = _identityService.AuthenticateUser(Username, Password).GetAwaiter().GetResult();
                if (user == null)
                {
                    SetUnauthorizedResult(context, "Unauthorized access.");
                    return;
                }
                // TODO: Gary - Fix reference to UserLab
                //LabId = user.LabId.Value;
                UserId = user.Id;
            }
            else
            {
                // Normal authentication logic for other controllers
                if (!IsValidUser(Username, Password))
                {
                    SetUnauthorizedResult(context, "Unauthorized access.");
                    return;
                }
            }
        }
        catch (FormatException ex)
        {
            SetUnauthorizedResult(context, "Error decoding credentials: " + ex.Message);
        }
        catch (Exception ex)
        {
            // Log the exception as needed
            SetUnauthorizedResult(context, "An unexpected error occurred: " + ex.Message);
        }
    }

    private bool IsValidUser(string username, string password)
    {
        ClientId = _clientAuthenticationService.AuthenticateClient(username, password);
        return ClientId.HasValue;
    }

    private void SetUnauthorizedResult(ActionExecutingContext context, string message)
    {
        context.Result = new ObjectResult(message)
        {
            StatusCode = (int)HttpStatusCode.Unauthorized
        };
    }
}
