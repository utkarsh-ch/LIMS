using System;
using System.Threading.Tasks;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public interface INCUserService
    {
        Task<ClientUser> ValidateUserAsync(string email, string password);
        Task<ClientUser> GetUserByIdAsync(int userId);
        Task<ClientUser> GetUserByEmailAsync(string email);
        Task<ClientUser> CreateUserAsync(ClientUser user, string password);
        Task<bool> UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiry);
        Task<ClientUser> ValidateRefreshTokenAsync(string refreshToken);
        Task<bool> UpdatePasswordAsync(int userId, string newPassword);
        Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        Task<string> GeneratePasswordResetTokenAsync(string email);
        Task<bool> ConfirmEmailAsync(string email, string token);
        Task<bool> IsEmailUniqueAsync(string email, int? excludeUserId = null);
        Task<bool> AddUserToRoleAsync(int userId, string roleName);
        Task<bool> RemoveUserFromRoleAsync(int userId, string roleName);
        Task<bool> AdminResetPasswordAsync(int userId);
    }
}