using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

/// <summary>
/// Tracks calibration events for instruments with user attestation,
/// electronic signature, and supporting documentation.
///
/// IMMUTABLE RECORD: Once created, calibration records cannot be edited
/// to maintain audit trail integrity.
///
/// Documents are stored via InstrumentLabDocument with DocumentType='Calibration'
/// and matched by CalibrationDate with Document EffectiveOn.
/// </summary>
public class InstrumentCalibration : BaseModel
{
    /// <summary>
    /// Foreign key to parent instrument
    /// </summary>
    [Required]
    public int InstrumentId { get; set; }

    /// <summary>
    /// Date and time when calibration was completed
    /// </summary>
    [Required]
    public DateTime CalibrationDate { get; set; }

    /// <summary>
    /// Correlation coefficient (R² value) from calibration
    /// Must be between 0 and 1
    /// </summary>
    [Required]
    [Range(0.0, 1.0)]
    public double CorrelationCoefficient { get; set; }

    /// <summary>
    /// User who performed the calibration
    /// </summary>
    [Required]
    public int PerformedByUserId { get; set; }

    /// <summary>
    /// Electronic signature name typed by user
    /// </summary>
    [Required]
    [StringLength(250)]
    public string ElectronicSignatureName { get; set; }

    /// <summary>
    /// User's attestation text affirming calibration validity
    /// </summary>
    [Required]
    [StringLength(500)]
    public string AffirmationText { get; set; }

    /// <summary>
    /// Date and time when this record was created
    /// </summary>
    [Required]
    public DateTime RecordedDateTime { get; set; }

    /// <summary>
    /// User who entered this calibration record
    /// </summary>
    [Required]
    public int RecordedByUserId { get; set; }

    // Navigation properties
    public Instrument Instrument { get; set; }
    public ApplicationUser PerformedByUser { get; set; }
    public ApplicationUser RecordedByUser { get; set; }
    public ICollection<InstrumentConfigurationFile> Documents { get; set; }
}
