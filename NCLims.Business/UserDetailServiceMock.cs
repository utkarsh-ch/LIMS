using System.Collections.Generic;
using System.Threading.Tasks;
using NCLims.Business.Identity;
using NCLims.Data;
using NCLims.Models;

namespace NCLims.Business
{
    public class UserDetailServiceMock : IUserDetailService
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly IUserDetailService _realUserDetailService;

        public UserBrief User { get; set; }
        public string UserFullName { get; set; }
        public LabBrief Lab { get; set; }
        public StateBrief USState { get; set; }
        public USStateService StateService { get; set; }
        public IIdentityService IdentityService { get; set; }

        public UserDetailServiceMock(NCLimsContextFactory ctxFactory, IIdentityService identityService)
        {
            _ctxFactory = ctxFactory;
            _realUserDetailService = new UserDetailService(null, ctxFactory, identityService);
        }

        public UserBrief GetUserDetails()
        {
            return User;
        }

        public async Task<string> GetUserFullNameFromInitials(string initials)
        {
            return UserFullName;
        }

        public async Task<List<ApplicationRole>> GetRolesForUser(int userId)
        {
            return await _realUserDetailService.GetRolesForUser(userId);
        }

        public async Task<List<ApplicationRole>> GetRolesForUser(string initials)
        {
            return await _realUserDetailService.GetRolesForUser(initials);
        }

        public async Task<List<ApplicationUser>> GetUsersInRole(int roleId)
        {
            return await _realUserDetailService.GetUsersInRole(roleId);
        }

        public async Task<List<ApplicationUser>> GetUsersInRole(string roleName)
        {
            return await _realUserDetailService.GetUsersInRole(roleName);
        }

        public async Task<bool> IsUserInRole(int userId, string role)
        {
            return await _realUserDetailService.IsUserInRole(userId, role);
        }

        public async Task<bool> IsUserInRole(string initials, string role)
        {
            return await IsUserInRole(initials, role);
        }

        public async Task<List<ApplicationUser>> GetUsersWithRoleAndPermission(int labId, string role, string permission = null)
    {
        return await _realUserDetailService.GetUsersWithRoleAndPermission(labId, role, permission);
    }

    public bool ManifestEditorTestCategoryRequired => User?.Lab?.USState.Abbreviation == "MI";

        public static IUserDetailService Create(string stateAbbreviation)
        {
            var state = new StateBrief
            {
                Abbreviation = stateAbbreviation
            };

            var lab = new LabBrief
            {
                Name = "Lab Mock",
                USState = state
            };

            var thisMock = new UserDetailServiceMock(null, null)
            {
                User = new UserBrief
                {
                    FirstName = "FirstNameMock",
                    Lab = lab,
                    LastName = "LastNameMock",
                    UserName = "FirstNameMock LastNameMock",
                    Initials = "MOQ"
                },
                UserFullName = "",
                Lab = lab,
                USState = state,
                StateService = USStateService.Create(stateAbbreviation)
            };

            return thisMock;
        }
    }
}
