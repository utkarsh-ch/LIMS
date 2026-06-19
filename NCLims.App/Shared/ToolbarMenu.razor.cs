using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using NCLims.Data;
using Telerik.Blazor.Components;

namespace NCLims.App.Shared;

public partial class ToolbarMenu
{
    [Inject] public IWebHostEnvironment WebHostEnvironment { get; set; }
    [Inject] public NCLimsContextFactory LimsContextFactory { get; set; }
    
    [CascadingParameter] private Task<AuthenticationState> AuthenticationStateTask { get; set; }
    
    private string? _fullNameOfUser;
    private string? _currentEnv;
    private TelerikPopover PopoverRef;

    protected override void OnInitialized()
    {
        GetUserName();
        GetEnvironmentClass();
        
        base.OnInitialized();
    }

    private void GetUserName()
    {
        var authState = AuthenticationStateTask.Result;
        var user = authState.User;

        _fullNameOfUser = user.Identity?.Name;
    }

    private void GetEnvironmentClass()
    {
        if (WebHostEnvironment.EnvironmentName.Equals("Development", StringComparison.InvariantCultureIgnoreCase))
            _currentEnv = "Dev";
        else if (WebHostEnvironment.EnvironmentName.Equals("QA", StringComparison.InvariantCultureIgnoreCase))
            _currentEnv = "QA";
        else if (WebHostEnvironment.EnvironmentName.Equals("Feature", StringComparison.InvariantCultureIgnoreCase))
            _currentEnv = "Feature";
    }
    
    private void ClosePopover()
    {
        PopoverRef.Hide();
    }

    private void OpenPopover()
    {
        PopoverRef.Show();
    }
}