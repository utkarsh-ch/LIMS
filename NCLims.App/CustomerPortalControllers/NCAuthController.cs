using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Services;
using NCLims.Models;

namespace NCLims.App.CustomerPortalControllers
{
    [Route("api/client-auth")]
    [ApiController]
    public class NCAuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly INCUserService _ncUserService;
        private readonly ILogger<NCAuthController> _logger;

        public NCAuthController(
            IConfiguration configuration,
            INCUserService ncUserService,
            ILogger<NCAuthController> logger)
        {
            _configuration = configuration;
            _ncUserService = ncUserService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] NCLoginRequest model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Invalid request data" });
                }

                var user = await _ncUserService.ValidateUserAsync(model.Email, model.Password);
                if (user == null)
                {
                    _logger.LogWarning($"Failed login attempt for email: {model.Email}");
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                // Check if email is confirmed (optional - you can remove this if not needed)
                if (!user.EmailConfirmed)
                {
                    return Unauthorized(new { message = "Please confirm your email address before logging in" });
                }

                var token = GenerateJwtToken(user);
                var refreshToken = GenerateRefreshToken();
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                await _ncUserService.UpdateRefreshTokenAsync(user.Id, refreshToken, refreshTokenExpiry);

                _logger.LogInformation($"Successful login for user: {user.Email}");

                return Ok(new NCAuthRs
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    User = MapToUserDto(user),
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.RefreshToken))
                {
                    return BadRequest(new { message = "Refresh token is required" });
                }

                var user = await _ncUserService.ValidateRefreshTokenAsync(model.RefreshToken);
                if (user == null)
                {
                    return Unauthorized(new { message = "Invalid or expired refresh token" });
                }

                var newToken = GenerateJwtToken(user);
                var newRefreshToken = GenerateRefreshToken();
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                await _ncUserService.UpdateRefreshTokenAsync(user.Id, newRefreshToken, refreshTokenExpiry);

                return Ok(new TokenRefreshRs
                {
                    Token = newToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return StatusCode(500, new { message = "An error occurred during token refresh" });
            }
        }

        [Authorize(AuthenticationSchemes = "ClientJwtBearer")]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst("ClientUserId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var user = await _ncUserService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                return Ok(MapToUserDto(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user");
                return StatusCode(500, new { message = "An error occurred while fetching user data" });
            }
        }

        [Authorize(AuthenticationSchemes = "ClientJwtBearer")]
        [HttpPost("validate-token")]
        public IActionResult ValidateToken()
        {
            // If we get here, the token is valid (because of [Authorize] attribute)
            return Ok(new { valid = true });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] NCRegisterRequest model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if email is already in use
                if (!await _ncUserService.IsEmailUniqueAsync(model.Email))
                {
                    return BadRequest(new { message = "Email is already registered" });
                }

                var user = new ClientUser
                {
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    ClientId = model.ClientId,
                    IsActive = true,
                    EmailConfirmed = false // Will be confirmed via email
                };

                var createdUser = await _ncUserService.CreateUserAsync(user, model.Password);

                // Add default role
                await _ncUserService.AddUserToRoleAsync(createdUser.Id, ClientRole.User);

                // TODO: Send confirmation email with createdUser.EmailVerificationToken

                _logger.LogInformation($"New user registered: {createdUser.Email}");

                return Ok(new { 
                    message = "Registration successful. Please check your email to confirm your account.",
                    userId = createdUser.Id 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest model)
        {
            try
            {
                var success = await _ncUserService.ConfirmEmailAsync(model.Email, model.Token);
                
                if (success)
                {
                    return Ok(new { message = "Email confirmed successfully. You can now log in." });
                }
                
                return BadRequest(new { message = "Invalid or expired confirmation token" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during email confirmation");
                return StatusCode(500, new { message = "An error occurred during email confirmation" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest model)
        {
            try
            {
                var token = await _ncUserService.GeneratePasswordResetTokenAsync(model.Email);
                
                if (token != null)
                {
                    // TODO: Send password reset email with token
                    _logger.LogInformation($"Password reset requested for: {model.Email}");
                }
                
                // Always return success to prevent email enumeration
                return Ok(new { message = "If the email exists, a password reset link has been sent." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password reset request");
                return StatusCode(500, new { message = "An error occurred processing your request" });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest model)
        {
            try
            {
                var success = await _ncUserService.ResetPasswordAsync(
                    model.Email, 
                    model.Token, 
                    model.NewPassword);
                
                if (success)
                {
                    return Ok(new { message = "Password reset successfully" });
                }
                
                return BadRequest(new { message = "Invalid or expired reset token" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password reset");
                return StatusCode(500, new { message = "An error occurred during password reset" });
            }
        }

        [Authorize(AuthenticationSchemes = "ClientJwtBearer")]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest model)
        {
            try
            {
                var userIdClaim = User.FindFirst("ClientUserId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized();
                }

                // Validate current password
                var user = await _ncUserService.GetUserByIdAsync(userId);
                var validUser = await _ncUserService.ValidateUserAsync(user.Email, model.CurrentPassword);
                
                if (validUser == null)
                {
                    return BadRequest(new { message = "Current password is incorrect" });
                }

                var success = await _ncUserService.UpdatePasswordAsync(userId, model.NewPassword);
                
                if (success)
                {
                    return Ok(new { message = "Password changed successfully" });
                }
                
                return BadRequest(new { message = "Failed to change password" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password change");
                return StatusCode(500, new { message = "An error occurred while changing password" });
            }
        }

        private string GenerateJwtToken(ClientUser user)
        {
            var claims = new List<Claim>
            {
                new Claim("ClientUserId", user.Id.ToString()),
                new Claim("ClientId", user.ClientId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Add role claims
            foreach (var userRole in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.ClientRole.Name));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["ClientJwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["ClientJwt:Issuer"],
                audience: _configuration["ClientJwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        [HttpPost("admin-reset-password/{userId}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> AdminResetPassword(int userId)
        {
            try
            {
                // Note: This endpoint should be restricted to admin users only
                // You may want to add role-based authorization here
                
                var success = await _ncUserService.AdminResetPasswordAsync(userId);
                if (!success)
                {
                    return NotFound(new { message = "User not found" });
                }

                _logger.LogInformation($"Admin reset password for user ID: {userId}");

                return Ok(new 
                { 
                    success = true,
                    message = "Password reset successfully to default password"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error resetting password for user ID: {userId}");
                return StatusCode(500, new { message = "An error occurred while resetting the password" });
            }
        }

        private NCUserRs MapToUserDto(ClientUser user)
        {
            return new NCUserRs
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ClientId = user.ClientId,
                ClientName = user.Client?.PreferredName ?? user.Client?.Name,
                Roles = user.UserRoles?.Select(ur => ur.ClientRole.Name).ToList() ?? new List<string>(),
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailConfirmed,
                LastLoginDate = user.LastLoginDate
            };
        }
    }
}