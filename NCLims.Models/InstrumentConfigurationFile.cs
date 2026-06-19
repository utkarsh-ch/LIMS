using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

/// <summary>
/// Stores instrument configuration and calibration files such as Method Files, Tuning Files, and Calibration Documents.
/// Uses FileType field to distinguish between different types:
/// - "Calibration" - Calibration certificates and documents
/// - "Method" - Instrument method files
/// - "Tuning" - Instrument tuning files
/// - Other types as needed
///
/// This is separate from InstrumentFile (in Lims6000 namespace) which stores raw analytical data files.
/// </summary>
public class InstrumentConfigurationFile : BaseModel
{
    /// <summary>
    /// Foreign key to instrument
    /// </summary>
    [Required]
    public int InstrumentId { get; set; }

    /// <summary>
    /// Foreign key to file storage (Azure File Share)
    /// </summary>
    [Required]
    public int FileStorageId { get; set; }

    /// <summary>
    /// Display name of the file (e.g., "Tuning File 1", "Calibration Certificate", "Terpenes Method v2")
    /// </summary>
    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    /// <summary>
    /// File type/category: "Calibration", "Method", "Tuning", etc.
    /// Used to distinguish different types of configuration files
    /// </summary>
    [Required]
    [StringLength(50)]
    public string FileType { get; set; }

    /// <summary>
    /// Optional: Link to calibration event for calibration documents
    /// Null for standalone files like methods and tuning files
    /// </summary>
    public int? InstrumentCalibrationId { get; set; }

    /// <summary>
    /// Version string (e.g., "1.0", "2.1")
    /// </summary>
    [StringLength(50)]
    public string Version { get; set; }

    /// <summary>
    /// Date/time when this file becomes effective/valid
    /// </summary>
    public DateTime? EffectiveOn { get; set; }

    /// <summary>
    /// Original filename from upload
    /// </summary>
    [Required]
    [StringLength(250)]
    public string FileName { get; set; }

    /// <summary>
    /// Optional description
    /// </summary>
    [StringLength(1000)]
    public string Description { get; set; }

    /// <summary>
    /// Date and time when file was uploaded
    /// </summary>
    [Required]
    public DateTime UploadedAt { get; set; }

    /// <summary>
    /// User who uploaded this file
    /// </summary>
    [Required]
    public int UploadedByUserId { get; set; }

    /// <summary>
    /// Laboratory context for multi-tenancy
    /// </summary>
    [Required]
    public int LabId { get; set; }

    // Navigation properties
    public Instrument Instrument { get; set; }
    public InstrumentCalibration InstrumentCalibration { get; set; }
    public FileStorage FileStorage { get; set; }
    public ApplicationUser UploadedByUser { get; set; }
    public Lab Lab { get; set; }
}
