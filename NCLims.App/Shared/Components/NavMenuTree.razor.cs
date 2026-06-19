using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using NCLims.Business.Lims6000;

namespace NCLims.App.Shared.Components;

public partial class NavMenuTree : ComponentBase
{
    [Parameter] public List<NavMenuItemVm> MenuItemVms { get; set; } = [];
    [Parameter] public NavMenuItemVm? ParentItem { get; set; }
    [Parameter] public string? BreadCrumb { get; set; }
}
