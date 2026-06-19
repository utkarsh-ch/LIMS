using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NCLims.Business.Identity;
using NCLims.Models;

namespace NCLims.App.Controllers
{
    /// <summary>
    /// Bridges JWT authentication from React to Cookie authentication for Blazor
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthBridgeController : ControllerBase
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthBridgeController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        /// <summary>
        /// Creates a cookie authentication session from a JWT token
        /// </summary>
        [HttpPost("establish-session")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> EstablishSession()
        {
            try
            {
                // Log all claims for debugging
                var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                Console.WriteLine($"JWT Claims: {System.Text.Json.JsonSerializer.Serialize(claims)}");

                // Get the user ID from JWT claims
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? 
                                  User.FindFirst("sub") ?? 
                                  User.FindFirst("nameid");
                                  
                if (userIdClaim == null)
                {
                    return Unauthorized(new { 
                        error = "No user ID in token", 
                        claims = claims 
                    });
                }

                Console.WriteLine($"Found user ID: {userIdClaim.Value}");

                // Find the user
                var user = await _userManager.FindByIdAsync(userIdClaim.Value);
                if (user == null)
                {
                    // Try by name if ID fails
                    var nameClaim = User.FindFirst(ClaimTypes.Name) ?? User.FindFirst("unique_name");
                    if (nameClaim != null)
                    {
                        user = await _userManager.FindByNameAsync(nameClaim.Value);
                    }
                    
                    if (user == null)
                    {
                        return Unauthorized(new { 
                            error = "User not found", 
                            userId = userIdClaim.Value,
                            claims = claims 
                        });
                    }
                }

                Console.WriteLine($"Found user: {user.UserName}");

                // Sign in the user with cookie authentication
                await _signInManager.SignInAsync(user, isPersistent: false);
                
                // Verify the cookie was set
                var isSignedIn = _signInManager.IsSignedIn(HttpContext.User);
                Console.WriteLine($"User signed in with cookie: {isSignedIn}");

                return Ok(new { 
                    success = true, 
                    message = "Session established",
                    userName = user.UserName,
                    cookieSet = Response.Headers.ContainsKey("Set-Cookie")
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EstablishSession error: {ex}");
                return StatusCode(500, new { 
                    error = "Failed to establish session", 
                    details = ex.Message,
                    stackTrace = ex.StackTrace 
                });
            }
        }

        /// <summary>
        /// Checks if the current request has a valid cookie session
        /// </summary>
        [HttpGet("check-session")]
        public IActionResult CheckSession()
        {
            // Log request headers for debugging
            var cookies = Request.Cookies.Select(c => c.Key).ToList();
            Console.WriteLine($"Check-session cookies: {System.Text.Json.JsonSerializer.Serialize(cookies)}");
            Console.WriteLine($"Is authenticated: {User.Identity.IsAuthenticated}");
            Console.WriteLine($"Auth type: {User.Identity.AuthenticationType}");
            
            if (User.Identity.IsAuthenticated)
            {
                return Ok(new { 
                    authenticated = true, 
                    authType = User.Identity.AuthenticationType,
                    userName = User.Identity.Name,
                    cookies = cookies
                });
            }

            return Ok(new { 
                authenticated = false,
                cookies = cookies,
                headers = Request.Headers.Select(h => h.Key).ToList()
            });
        }
    }
}