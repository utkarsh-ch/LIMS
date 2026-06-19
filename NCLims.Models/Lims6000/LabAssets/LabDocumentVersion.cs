using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000.LabAssets;

public class LabDocumentVersion : BaseModel
{
    [StringLength(250)]
    public string Version { get; set; }
    public int LabDocumentId { get; set; }
    public LabDocument LabDocument { get; set; }
    public DateTime EffectiveOn { get; set; } 
    public FileStorage FileStorage { get; set; }
}