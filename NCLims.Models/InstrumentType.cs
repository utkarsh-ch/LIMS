using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NCLims.Models.Enums;

namespace NCLims.Models;

public class InstrumentType : BaseModel
{
    [Required]
    public string Name { get; set; }
    public string MeasurementType { get; set; }
    public string DataFolder { get; set; }
    public int? PeakAreaSaturationThreshold { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public InstrumentFileParserType InstrumentFileParser { get; set; }
    [StringLength(50)]
    public virtual ICollection<InstrumentTypeAnalyte> InstrumentTypeAnalytes { get; set; } = new List<InstrumentTypeAnalyte>();
    public virtual ICollection<Instrument> Instruments { get; set; } = new List<Instrument>();
}