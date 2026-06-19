using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using NCLims.App.Pages;
using NCLims.Business;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using NCLims.Business.Lims6000;
using Telerik.Blazor.Components;


namespace NCLims.App.Shared;

public partial class NavMenu2 : ComponentBase
{
    [Inject] private IWebHostEnvironment Env { get; set; }
    [Inject] private AuthenticationStateProvider StateProvider { get; set; }
    [Inject] private IUserDetailService UserDetailService { get; set; }
    [Inject] NavigationManager NavigationManager { get; set; }
    [Inject] private static ILayoutService LayoutService { get; set; }
    public TelerikTreeView Tree { get; set; }
    [CascadingParameter] public bool ArbitratorVisible { get; set; }
    [Parameter] public MainLayoutNCLims3? MainLayout { get; set; }
    [Parameter] public List<NavMenuItemVm> MenuItems { get; set; }

    private bool _isAdmin = false;
    private bool _collapseNavMenu = true;
    private string NavMenuCssClass => _collapseNavMenu ? "collapse" : null;

    private bool _expandSubNavAdmin;
    private bool _expandSubNavBatchSandbox;
    private bool _expandSubNavBatchQuickLink = true;

    private bool _isMichigan;

    protected override async Task OnInitializedAsync()
    {
        var authState = await StateProvider.GetAuthenticationStateAsync();
        if (authState.User != null && authState.User.Identity.IsAuthenticated)
        {
            _isAdmin = authState.User.IsInRole("Admin");

            _isMichigan = UserDetailService.USState?.Abbreviation == "MI";

        }
        else
            NavigationManager.NavigateTo("/Identity/Account/Login");

        await base.OnInitializedAsync();
    }
    private void ToggleNavMenu(MouseEventArgs obj)
    {
        _collapseNavMenu = !_collapseNavMenu;
    }
    private async Task HandleOnSelectedChange(TreeViewItemClickEventArgs args)
    {
        if (args.Item is not NavMenuItemVm navMenuVm || navMenuVm.HasChildren == true) return;

        //MainLayout?.UpdateLayoutBreadcrumb(navMenuVm.Breadcrumb ?? "Home", navMenuVm.Name);
        //MainLayout!.ArbitratorVisible = false;
        MainLayout?.MenuArbitrator.Arbitrate(navMenuVm);
        return;
    }

}
