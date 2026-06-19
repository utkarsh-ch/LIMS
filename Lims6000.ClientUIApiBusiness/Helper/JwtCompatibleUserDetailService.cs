using NCLims.Business;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Helper
{
    public class JwtCompatibleUserDetailService : IUserDetailService
    {
        private readonly IUserDetailsJwtService _jwtService;
        
        public JwtCompatibleUserDetailService(IUserDetailsJwtService jwtService)
        {
            _jwtService = jwtService;
            
            // Set up user and lab context from JWT
            User = new UserBrief 
            { 
                Id = _jwtService.UserId.Value,
            };
            
            Lab = new LabBrief 
            { 
                Id = _jwtService.LabId.Value,
                Name = "Lab"
            };
            
            USState = new StateBrief 
            { 
                Id = _jwtService.StateId.Value,
                Abbreviation = "OH" // Default, will be overridden by actual sample data
            };
        }

        public UserBrief User { get; set; }
        public string UserFullName => $"{User?.FirstName} {User?.LastName}";
        public LabBrief Lab { get; set; }
        public StateBrief USState { get; set; }
        public USStateService StateService => USStateService.Create(USState.Abbreviation);
        public bool ManifestEditorTestCategoryRequired => USState.Abbreviation == "MI";

        // Implementation methods - return mock data to avoid external dependencies
        public UserBrief GetUserDetails() => User;
        
        public Task<string> GetUserFullNameFromInitials(string initials) => 
            Task.FromResult($"User {initials}");
        
        public Task<List<ApplicationRole>> GetRolesForUser(int userId) => 
            Task.FromResult(new List<ApplicationRole>());
        
        public Task<List<ApplicationRole>> GetRolesForUser(string initials) => 
            Task.FromResult(new List<ApplicationRole>());
        
        public Task<List<ApplicationUser>> GetUsersInRole(int roleId) => 
            Task.FromResult(new List<ApplicationUser>());
        
        public Task<List<ApplicationUser>> GetUsersInRole(string roleName) => 
            Task.FromResult(new List<ApplicationUser>());
        
        public Task<bool> IsUserInRole(int userId, string role) => 
            Task.FromResult(false);
        
        public Task<bool> IsUserInRole(string initials, string role) =>
            Task.FromResult(false);

        public Task<List<ApplicationUser>> GetUsersWithRoleAndPermission(int labId, string role, string permission = null) =>
            Task.FromResult(new List<ApplicationUser>());
    }
}