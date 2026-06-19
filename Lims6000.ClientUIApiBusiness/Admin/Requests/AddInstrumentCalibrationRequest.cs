using System.ComponentModel.DataAnnotations;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

namespace Lims6000.ClientUIApiBusiness.Admin.Requests;

/// <summary>
/// Request to add a new instrument calibration record
/// </summary>
public class AddInstrumentCalibrationRequest
{
    [Required]
    public int InstrumentId { get; set; }

    [Required]
    public DateTime CalibrationDate { get; set; }

    [Required]
    [Range(0.0, 1.0)]
    public double CorrelationCoefficient { get; set; }

    [Required]
    public int PerformedByUserId { get; set; }

    [Required]
    [StringLength(250)]
    public string ElectronicSignatureName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string AffirmationText { get; set; } = string.Empty;

    [Required]
    public int LabId { get; set; }

    /// <summary>
    /// Documents to upload with this calibration
    /// </summary>
    public List<DocumentUploadRequest> Documents { get; set; } = [];
}

/// <summary>
/// Document upload request for calibration files
/// </summary>
public class DocumentUploadRequest
{
    [Required]
    public string EntityType { get; set; } = string.Empty;

    [Required]
    public int EntityId { get; set; }

    [Required]
    public string Folder { get; set; } = string.Empty;

    [Required]
    public string DocumentType { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Version { get; set; } = string.Empty;

    [Required]
    public DateTime EffectiveOn { get; set; }

    [Required]
    public string FileContent { get; set; } = string.Empty; // Base64

    [Required]
    public string FileName { get; set; } = string.Empty;

    [Required]
    public int LabId { get; set; }
}
