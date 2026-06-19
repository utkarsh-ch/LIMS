using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000;

public class NavMenuItemVm
{
    public int Id { get; set; }
    public NavMenuKey MenuKey { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PageTitle { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? AppUrl { get; set; }
    public string? UrlArgs { get; set; }
    public string Icon { get; set; }
    public int Order { get; set; }
    public string? Value { get; set; }
    public string? Breadcrumb { get; set; }

    public string SpecialProcessingMethod { get; set; }
    public string SpecialProcessingArgs { get; set; }
    public int? ParentItemId { get; set; }
    public string NavigationUrl { get; set; }
    public bool ArbitratorVisible { get; set; }
    public List<NavBatchSopVm> Sops { get; set; }
    public NavMenuItemVm ParentNavMenuItem { get; set; }

    public List<NavMenuItemVm> ChildItems { get; set; } = new List<NavMenuItemVm>();

    public bool HasChildren => ChildItems.Any();

    public List<string> Breadcrumbs { get; set; } = new List<string>();

}