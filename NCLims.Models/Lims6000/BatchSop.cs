using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models.Lims6000;
public abstract class BatchSop : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [Required]
    [StringLength(50)]
    public string Sop { get; set; }
    [Required] 
    [StringLength(10)]
    public string Version { get; set; } = "1.0.0";
    [NotMapped]
    public string FullName =>  $"Sop {Sop} v{Version}";
    [StringLength(50)]
    public string SopGroup { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }

    public int SignificantDigits { get; set; }

     public DecimalFormatType DecimalFormatType { get; set; }

    public ICollection<SopField> SopFields { get; set; } = new List<SopField>();
    public ICollection<SopProcedure> SopProcedures { get; set; } = new List<SopProcedure>();
    public ICollection<SopEnumType> SopEnums { get; set; } = new List<SopEnumType>();
    public ICollection<SopLabDocument> Documents { get; set; } = [];
}