using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public partial class InstrumentTypeRs
{
    // Primary Key.  No display, no edit
    public int InstrumentTypeId { get; set; }
    // @validation:  Unique in the list.
    [Required]
    [StringLength(150)]
    public string? Name { get; set; }
    [Required]
    [StringLength(150)]
    public string MeasurementType { get; set; }
    [Required]
    [StringLength(250)]
    public string DataFolder { get; set; }
    public int? PeakAreaSaturationThreshold { get; set; }
    // Dropdown control.  Choices come from AdminSelectors.InstrumentFileParserTypes.
    [Required]
    public string? InstrumentFileParser { get; set; }

    // Defaults to true on new.
    public bool Active { get; set; } = true;

    public int LabId { get; set; }

    [JsonPropertyOrder(100)]
    public List<InstrumentRs> InstrumentRss { get; set; } = [];
    [JsonPropertyOrder(101)]
    public List<InstrumentTypeAnalyteRs> InstrumentTypeAnalyteRss { get; set; } = [];

}
