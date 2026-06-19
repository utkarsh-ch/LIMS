using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Lims6000.ClientUIApiBusiness.Helper;

public interface IUserDetailsJwtService
{
    int? UserId { get; }
    string? Username { get; }
    List<string> Roles { get; }
    int? LabId { get; }
    int? StateId { get; }
    int RequiredLabId { get; }
    int RequiredStateId { get; }
    bool IsAuthenticated { get; }
    bool HasRole(string roleName);
    bool HasPermission(string permission);
    List<string> Permissions { get; }
}

public class UserDetailsJwtService : IUserDetailsJwtService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserDetailsJwtService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;
    private HttpContext? HttpContext => _httpContextAccessor.HttpContext;

    public int? UserId
    {
        get
        {
            var userIdClaim = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return null;
            return userId;
        }
    }

    public string? Username => User?.FindFirstValue(ClaimTypes.Name);

    public List<string> Roles
    {
        get
        {
            if (User == null) return new List<string>();
            return User.FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .Where(role => !string.IsNullOrEmpty(role))
                .ToList();
        }
    }

    public int? LabId
    {
        get
        {
            if (HttpContext?.Request.Headers.TryGetValue("X-Lab-Id", out var labIdHeader) == true && 
                int.TryParse(labIdHeader, out var labId))
                return labId;
            return null;
        }
    }

    public int? StateId
    {
        get
        {
            if (HttpContext?.Request.Headers.TryGetValue("X-State-Id", out var stateIdHeader) == true && 
                int.TryParse(stateIdHeader, out var stateId))
                return stateId;
            return null;
        }
    }

    public int RequiredLabId
    {
        get
        {
            var labId = LabId;
            if (labId == null)
                throw new InvalidOperationException("Lab ID not found in request headers or invalid format");
            return labId.Value;
        }
    }

    public int RequiredStateId
    {
        get
        {
            var stateId = StateId;
            if (stateId == null)
                throw new InvalidOperationException("State ID not found in request headers or invalid format");
            return stateId.Value;
        }
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public List<string> Permissions
    {
        get
        {
            if (User == null) return new List<string>();

            var standardTypes = new HashSet<string>
            {
                ClaimTypes.NameIdentifier,
                ClaimTypes.Name,
                ClaimTypes.Role,
                "sub",
                "jti"
            };

            return User.Claims
                .Where(c => !standardTypes.Contains(c.Type))
                .Select(c => c.Value)
                .Where(v => !string.IsNullOrEmpty(v))
                .Distinct()
                .ToList();
        }
    }

    public bool HasRole(string roleName)
    {
        if (User == null || string.IsNullOrEmpty(roleName)) return false;
        return User.IsInRole(roleName);
    }

    public bool HasPermission(string permission)
    {
        if (User == null || string.IsNullOrEmpty(permission)) return false;
        return User.HasClaim(c => c.Value.Equals(permission, StringComparison.OrdinalIgnoreCase));
    }
}