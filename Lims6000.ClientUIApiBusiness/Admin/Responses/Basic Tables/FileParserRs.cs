using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

public partial class FileParserRs
{
    // Primary key.  No display, no edit.
    public int FileParserId { get; set; }

    [Required]
    [StringLength(50)] 
    public string? Version { get; set; }

    // ComboBox component. Choices come from AdminSelectors.DataFileTypes
    [Required]
    public string? FileType { get; set; }
    // ComboBox component. Choices come from AdminSelectors.FieldDelimiterTypes
    [Required]
    public string? FieldDelimiter { get; set; }

    // ComboBox component. Choices come from AdminSelectors.DataFileSampleMultiplicities
    [Required]
    public string? SampleMultiplicity { get; set; }

    // ComboBox component. Choices come from AdminSelectors.InstrumentTypes
    [Required]
    public int? InstrumentTypeId { get; set; }

    [JsonPropertyOrder(100)]
    public List<FileParserFieldRs> FileParserFieldRss { get; set; } = [];

}