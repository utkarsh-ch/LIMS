using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Analysis.Requests;

/// <summary>
/// Request model for importing raw data from an instrument
/// Used in the Terpenes Analysis Dashboard Import Raw Data functionality
///
/// API Endpoint:
/// - POST: /api/Analysis/ImportRawData
/// </summary>
public class ImportRawDataRq
{
    /// <summary>
    /// The instrument that generated the data
    /// Required for associating the raw data with the correct instrument
    /// </summary>
    [Required]
    public int InstrumentId { get; set; }

    /// <summary>
    /// The analytical batch to import data into
    /// If null, a new analytical batch will be created
    /// </summary>
    public int? AnalyticalBatchId { get; set; }

    /// <summary>
    /// The file parser configuration to use for parsing the raw data file
    /// References FileParser table
    /// </summary>
    [Required]
    public int FileParserId { get; set; }

    /// <summary>
    /// The raw data file content encoded as base64
    /// File will be uploaded to Azure File Storage
    /// </summary>
    [Required]
    public string FileContent { get; set; } = null!;

    /// <summary>
    /// Original filename for audit trail and storage
    /// </summary>
    [Required]
    [StringLength(500)]
    public string FileName { get; set; } = null!;

    /// <summary>
    /// Optional notes about this import
    /// </summary>
    [StringLength(2000)]
    public string? Notes { get; set; }
}
