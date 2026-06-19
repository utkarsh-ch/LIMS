using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;

public partial class SopProcedureRs
{
    // Primary Key.  No display, no edit.
    public int SopProcedureId { get; set; }
    // Foreign Key. No display, no edit.
    // @validation: unique-combination: BatchSopId, Section, ProcedureName
    public int BatchSopId { get; set; }

    // @validation: unique-combination: BatchSopId, Section, ProcedureName
    [Required]
    [StringLength(50)]
    public string Section { get; set; }
    // @validation: unique-combination: BatchSopId, Section, ProcedureName
    [Required]
    [StringLength(50)]
    public string ProcedureName { get; set; }
    public List<SopProcedureItemRs> ProcedureItems { get; set; }
}