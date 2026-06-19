using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NCLims.Models;

public class InstrumentTypeAnalyte
{
    [Required]
    [StringLength(150)]
    public string AnalyteAlias { get; set; }
    public int AnalyteId { get; set; }
    public Analyte Analyte { get; set; }
    public int InstrumentTypeId { get; set; }
    public InstrumentType InstrumentType { get; set; }
}