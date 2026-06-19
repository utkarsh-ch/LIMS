using System;

namespace NCLims.Models;

public interface IDynamicRowModel
{
    public int Id { get; set; }
    public int AnalyteId { get; set; }
    public int? ItemCategoryId { get; set; }
    public ItemCategory ItemCategory { get; set; }
    public int? ItemTypeId { get; set; }
    public ItemType ItemType { get; set; }
    public int? ClientLicenseCategoryId { get; set; }
    public ClientLicenseCategory ClientLicenseCategory { get; set; }
    public int? ClientLicenseTypeId { get; set; }
    public ClientLicenseType ClientLicenseType { get; set; }
    public int? TestCategoryId { get; set; }
    public TestCategory TestCategory { get; set; }
    public int? PotencyCategoryId { get; set; }
    public PotencyCategory PotencyCategory { get; set; }
    public bool? Inhaled { get; set; }
    public bool? Solvent { get; set; }
    public bool Retest { get; set; }
    public DateTime EffectiveOn { get; set; }
    public bool Active { get; set; }
}