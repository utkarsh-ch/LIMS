using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000;

public class NavMenuItem : BaseModel
{
    [Required]
    [Column(TypeName = "nvarchar(20)")]
    public NavMenuKey MenuKey { get; set; }
    [Required]
    [StringLength(50)]
    public string Name { get; set; }
    [Required]
    [StringLength(50)]
    public string Slug { get; set; }
    [StringLength(250)]
    public string? Url { get; set; }
    [StringLength(250)]
    public string? UrlArgs { get; set; }
    [StringLength(500)]
    public string Icon { get; set; }
    public int Order { get; set; }

    [StringLength(250)]
    public string SpecialProcessingMethod { get; set; }
    [StringLength(500)]
    public string SpecialProcessingArgs { get; set; }

    [StringLength(250)]
    public string PageTitle { get; set; }

    public int LabId { get; set; }
    public Lab Lab { get; set; }

    public int? ParentItemId { get; set; }
    public NavMenuItem ParentItem { get; set; }

    public ICollection<NavMenuItem> ChildItems { get; set; } = new List<NavMenuItem>();
}

public enum NavMenuKey
{
    MainNavMenu = 1
}