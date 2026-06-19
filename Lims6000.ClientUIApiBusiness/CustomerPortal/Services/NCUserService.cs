using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NCLims.Data;
using NCLims.Models;
using NCLims.Utilities.Constants;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public class NCUserService : INCUserService
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly ILogger<NCUserService> _logger;
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 30;

        public NCUserService(NCLimsContextFactory ctxFactory, ILogger<NCUserService> logger)
        {
            _ctxFactory = ctxFactory;
            _logger = logger;
        }

        public async Task<ClientUser> ValidateUserAsync(string email, string password)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .Include(u => u.Client)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.ClientRole)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

            if (user == null)
            {
                _logger.LogWarning($"Login attempt for non-existent user: {email}");
                return null;
            }

            // Check if account is locked
            if (user.LockoutEndDate.HasValue && user.LockoutEndDate.Value > DateTime.UtcNow)
            {
                _logger.LogWarning($"Login attempt for locked account: {email}");
                return null;
            }

            // Check if account is active
            if (!user.IsActive)
            {
                _logger.LogWarning($"Login attempt for inactive account: {email}");
                return null;
            }

            // Verify password
            if (!VerifyPasswordHash(password, user.PasswordHash))
            {
                // Increment failed attempts
                user.FailedLoginAttempts++;
                
                // Lock account if max attempts exceeded
                if (user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.LockoutEndDate = DateTime.UtcNow.AddMinutes(LockoutMinutes);
                    _logger.LogWarning($"Account locked due to too many failed attempts: {email}");
                }
                
                await ctx.SaveChangesAsync();
                return null;
            }

            // Reset failed attempts on successful login
            user.FailedLoginAttempts = 0;
            user.LastLoginDate = DateTime.UtcNow;
            await ctx.SaveChangesAsync();

            return user;
        }

        public async Task<ClientUser> GetUserByIdAsync(int userId)
        {
            using var ctx = _ctxFactory.Create;
            
            return await ctx.ClientUsers
                .Include(u => u.Client)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.ClientRole)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<ClientUser> GetUserByEmailAsync(string email)
        {
            using var ctx = _ctxFactory.Create;
            
            return await ctx.ClientUsers
                .Include(u => u.Client)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.ClientRole)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<ClientUser> CreateUserAsync(ClientUser user, string password)
        {
            using var ctx = _ctxFactory.Create;
            
            // Hash the password
            user.PasswordHash = CreatePasswordHash(password);
            user.EmailVerificationToken = GenerateToken();
            user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddDays(7);
            
            ctx.ClientUsers.Add(user);
            await ctx.SaveChangesAsync();
            
            return user;
        }

        public async Task<bool> UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiry)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers.FindAsync(userId);
            if (user == null) return false;
            
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = expiry;
            
            await ctx.SaveChangesAsync();
            return true;
        }

        public async Task<ClientUser> ValidateRefreshTokenAsync(string refreshToken)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .Include(u => u.Client)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.ClientRole)
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
            
            if (user == null || !user.RefreshTokenExpiry.HasValue || 
                user.RefreshTokenExpiry.Value <= DateTime.UtcNow)
            {
                return null;
            }
            
            return user;
        }

        public async Task<bool> UpdatePasswordAsync(int userId, string newPassword)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers.FindAsync(userId);
            if (user == null) return false;
            
            user.PasswordHash = CreatePasswordHash(newPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;
            
            await ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && 
                                         u.PasswordResetToken == token);
            
            if (user == null || !user.PasswordResetTokenExpiry.HasValue || 
                user.PasswordResetTokenExpiry.Value <= DateTime.UtcNow)
            {
                return false;
            }
            
            user.PasswordHash = CreatePasswordHash(newPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;
            
            await ctx.SaveChangesAsync();
            return true;
        }

        public async Task<string> GeneratePasswordResetTokenAsync(string email)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            
            if (user == null) return null;
            
            var token = GenerateToken();
            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(24);
            
            await ctx.SaveChangesAsync();
            return token;
        }

        public async Task<bool> ConfirmEmailAsync(string email, string token)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && 
                                         u.EmailVerificationToken == token);
            
            if (user == null || !user.EmailVerificationTokenExpiry.HasValue || 
                user.EmailVerificationTokenExpiry.Value <= DateTime.UtcNow)
            {
                return false;
            }
            
            user.EmailConfirmed = true;
            user.EmailVerificationToken = null;
            user.EmailVerificationTokenExpiry = null;
            
            await ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeUserId = null)
        {
            using var ctx = _ctxFactory.Create;
            
            var query = ctx.ClientUsers.Where(u => u.Email.ToLower() == email.ToLower());
            
            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.Id != excludeUserId.Value);
            }
            
            return !await query.AnyAsync();
        }

        public async Task<bool> AddUserToRoleAsync(int userId, string roleName)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null) return false;
            
            var role = await ctx.ClientRoles
                .FirstOrDefaultAsync(r => r.Name == roleName);
            
            if (role == null) return false;
            
            // Check if user already has this role
            if (user.UserRoles.Any(ur => ur.ClientRoleId == role.Id))
                return true;
            
            user.UserRoles.Add(new ClientUserRole
            {
                ClientUserId = userId,
                ClientRoleId = role.Id
            });
            
            await ctx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveUserFromRoleAsync(int userId, string roleName)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null) return false;
            
            var role = await ctx.ClientRoles
                .FirstOrDefaultAsync(r => r.Name == roleName);
            
            if (role == null) return false;
            
            var userRole = user.UserRoles.FirstOrDefault(ur => ur.ClientRoleId == role.Id);
            if (userRole != null)
            {
                user.UserRoles.Remove(userRole);
                await ctx.SaveChangesAsync();
            }
            
            return true;
        }

        public async Task<bool> AdminResetPasswordAsync(int userId)
        {
            using var ctx = _ctxFactory.Create;
            
            var user = await ctx.ClientUsers.FindAsync(userId);
            if (user == null) return false;
            
            // Reset to default password
            var newPassword = AuthConstants.DefaultClientUserPassword;
            
            // Update password hash
            user.PasswordHash = CreatePasswordHash(newPassword);
            user.EmailConfirmed = false; // Require confirmation after admin reset
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;
            
            await ctx.SaveChangesAsync();
            
            _logger.LogInformation($"Admin reset password for user {user.Email} (ID: {userId})");
            
            return true;
        }

        // Helper methods
        private string CreatePasswordHash(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var salt = GenerateSalt();
                var combined = Encoding.UTF8.GetBytes(password + salt);
                var hash = sha256.ComputeHash(combined);
                return $"{salt}:{Convert.ToBase64String(hash)}";
            }
        }

        private bool VerifyPasswordHash(string password, string storedHash)
        {
            try
            {
                var parts = storedHash.Split(':');
                if (parts.Length != 2) return false;
                
                var salt = parts[0];
                var hash = parts[1];
                
                using (var sha256 = SHA256.Create())
                {
                    var combined = Encoding.UTF8.GetBytes(password + salt);
                    var computedHash = Convert.ToBase64String(sha256.ComputeHash(combined));
                    return hash == computedHash;
                }
            }
            catch
            {
                return false;
            }
        }

        private string GenerateSalt()
        {
            var bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        private string GenerateToken()
        {
            var bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_");
        }
    }
}