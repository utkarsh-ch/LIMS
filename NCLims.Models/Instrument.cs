using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models;

public class Instrument : BaseModel
{
    [Required]
    [StringLength(150)]
    public string  Name { get; set; }
    [Required]
    public int InstrumentTypeId { get; set; }
    public DateTime? LastPM { get; set; }
    public DateTime? NextPm { get; set; }
    public bool OutOfService { get; set; }

    [StringLength(100)]
    public string SoftwareVersion { get; set; }

    [StringLength(100)]
    public string FirmwareVersion { get; set; }

    public InstrumentType InstrumentType { get; set; }
    public ICollection<InstrumentLabDocument> Documents { get; set; } = [];
    public ICollection<InstrumentPeripheral> InstrumentPeripherals { get; set; } = [];
}