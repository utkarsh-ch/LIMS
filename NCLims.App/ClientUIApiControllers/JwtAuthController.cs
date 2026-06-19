// Add this controller to your ASP.NET Core backend
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using NCLims.Models; // Adjust namespace as needed
using Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;

namespace NCLims.App.ClientUIApiControllers
{
    [Route("api/auth")]
    [ApiController]
    public class JwtAuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IUserAuthorizationService _userAuthorizationService;

        public JwtAuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration configuration,
            IUserAuthorizationService userAuthorizationService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _userAuthorizationService = userAuthorizationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                // Find the user by username
                var user = await _userManager.FindByNameAsync(model.Username);
                if (user == null)
                {
                    return Unauthorized(new { message = "Invalid username or password" });
                }

                // Verify the password
                var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
                if (!result.Succeeded)
                {
                    return Unauthorized(new { message = "Invalid username or password" });
                }

                // Get authentication info using the new service
                var authInfo = await _userAuthorizationService.GetUserAuthenticationInfoAsync(user);

                // Get user claims for JWT token
                var userClaims = new List<Claim>();
                try
                {
                    userClaims = (await _userManager.GetClaimsAsync(user)).ToList();
                }
                catch (Exception ex)
                {
                    // Log the exception if needed - likely due to null claim values in database
                    userClaims = new List<Claim>();
                }

                // Collect all role claims for JWT token
                var allRoleClaims = new List<Claim>();
                foreach (var role in authInfo.GlobalRoles)
                {
                    foreach (var claim in role.RoleClaimRss)
                    {
                        allRoleClaims.Add(new Claim(claim.ClaimType, claim.ClaimValue));
                    }
                }

                // Generate JWT token
                var roleNames = authInfo.GlobalRoles.Select(r => r.Name).ToList();
                var token = await GenerateJwtToken(user, roleNames, userClaims, allRoleClaims);

                // Return token and user info using formal response classes
                return Ok(new
                {
                    token,
                    user = authInfo.User,
                    globalRoles = authInfo.GlobalRoles,
                    availableLabs = authInfo.AvailableLabs,
                    userClaims = authInfo.User.UserClaims, // Add user claims at root level for client compatibility
                    expires = DateTime.UtcNow.AddHours(24) // Assuming 24-hour expiration
                });
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            // Get authentication info using the new service
            var authInfo = await _userAuthorizationService.GetUserAuthenticationInfoAsync(user);

            return Ok(new
            {
                user = authInfo.User,
                globalRoles = authInfo.GlobalRoles,
                availableLabs = authInfo.AvailableLabs
            });
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("validate-token")]
        public IActionResult ValidateToken()
        {
            // If we get here, the token is valid (because of [Authorize] attribute)
            return Ok(new { valid = true });
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("lab-permissions/{labId}")]
        public async Task<IActionResult> GetLabPermissions(int labId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var userIdInt))
                {
                    return Unauthorized();
                }

                var labAuth = await _userAuthorizationService.GetUserLabAuthorizationAsync(userIdInt, labId);
                return Ok(labAuth);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching lab permissions" });
            }
        }

        private async Task<string> GenerateJwtToken(ApplicationUser user, IList<string> roles, IList<Claim> userClaims, IList<Claim> roleClaims)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            // Add role claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Add user-specific claims
            claims.AddRange(userClaims);

            // Add role-based claims (permissions)
            claims.AddRange(roleClaims);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddHours(24);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}