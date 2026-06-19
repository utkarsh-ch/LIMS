using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ItemCategory : BaseModel, INamedModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    public int ItemTypeId { get; set; }
    public ItemType ItemType { get; set; }
    public bool SuppressQfQn { get; set; }
    [Required]
    [Obsolete("The stateid should only be in the ItemType.")]
    public int StateId { get; set; }
    public State State { get; set; }
    public int? CcSampleTypeId { get; set; }
    public PotencyTargetGroup PotencyTargetGroup { get; set; }
    public CCSampleType SampleType { get; set; }
    public bool SuppressLimits { get; set; }
}