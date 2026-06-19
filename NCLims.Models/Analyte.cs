using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class Analyte : BaseModel, INamedModel
{
    [StringLength(50)]
    public string Cas { get; set; }
    [Required]
    [StringLength(150)]
    public string Name { get; set; }

    [StringLength(150)]
    public string CcCompoundName { get; set; }
    [Obsolete("This has been moved to PanelAnalyte", true)]
    public bool Computed { get; set; }

    public virtual ICollection<InstrumentTypeAnalyte> InstrumentTypeAnalytes { get; set; } = new List<InstrumentTypeAnalyte>();
    public virtual ICollection<InstrumentTypeAnalyteLoq> InstrumentTypeAnalyteLoqs { get; set; } = new List<InstrumentTypeAnalyteLoq>();
    public virtual ICollection<AnalyteLimit> AnalyteLimits { get; set; } = new List<AnalyteLimit>();
    public virtual ICollection<AnalyteStateFileFormat> AnalyteStateFileFormats { get; set; } = new List<AnalyteStateFileFormat>();
    public virtual ICollection<AnalyteCoAFormat> AnalyteCoAFormats { get; set; } = new List<AnalyteCoAFormat>();
}