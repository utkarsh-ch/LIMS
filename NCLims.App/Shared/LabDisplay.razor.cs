using System.Threading.Tasks;
using NCLims.Business;
using NCLims.Models;

namespace NCLims.App.Shared;

public class LabDisplayCb
{
    private ApplicationUser _user;
    private IUserDetailService _userService;

    public string LabName { get; set; } = string.Empty;

    public async Task Initialize(
        IUserDetailService userService)
    {
        _userService = userService;
        var user = _user;
        var lab = _userService.Lab;
        LabName = lab?.Name ?? string.Empty;
    }
}