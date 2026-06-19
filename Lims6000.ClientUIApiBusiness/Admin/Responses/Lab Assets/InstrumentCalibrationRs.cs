using System.ComponentModel.DataAnnotations;
using NCLims.Models;
using Microsoft.EntityFrameworkCore;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

/// <summary>
/// Instrument Calibration Record
///
/// Tracks calibration events for instruments with user attestation,
/// electronic signature, and supporting documentation.
///
/// IMMUTABLE RECORD: Once created, calibration records cannot be edited
/// to maintain audit trail integrity.
///
/// Documents are stored via InstrumentLabDocument with DocumentType='Calibration'
/// and matched by CalibrationDate with Document EffectiveOn.
///
/// API Endpoints:
/// - GET: /api/admin/FetchInstrumentCalibrationRss/{instrumentId}
/// - POST: /api/admin/AddInstrumentCalibration (uses AddInstrumentCalibrationRequest)
/// </summary>
public partial class InstrumentCalibrationRs
{
    /// <summary>
    /// Primary Key. No display, no edit
    /// </summary>
    public int InstrumentCalibrationId { get; set; }

    /// <summary>
    /// Foreign key to parent instrument. No display, no edit
    /// </summary>
    public int InstrumentId { get; set; }

    /// <summary>
    /// Date and time when calibration was completed
    /// @validation Required
    /// @ui DateTime picker
    /// </summary>
    [Required]
    public DateTime CalibrationDate { get; set; }

    /// <summary>
    /// Correlation coefficient (R² value) from calibration
    /// @validation Required, must be between 0 and 1
    /// </summary>
    [Required]
    [Range(0.0, 1.0)]
    public double CorrelationCoefficient { get; set; }

    /// <summary>
    /// User who performed the calibration
    /// @validation Required
    /// @ui Dropdown control. Choices come from AdminSelectors.userLabs
    /// </summary>
    [Required]
    public int PerformedByUserId { get; set; }

    /// <summary>
    /// Display name of user who performed calibration (for UI)
    /// </summary>
    public string? PerformedByName { get; set; }

    /// <summary>
    /// Electronic signature name typed by user
    /// @validation Required
    /// @maxLength 250
    /// </summary>
    [Required]
    [StringLength(250)]
    public string ElectronicSignatureName { get; set; } = string.Empty;

    /// <summary>
    /// User's attestation text affirming calibration validity
    /// @validation Required
    /// </summary>
    [Required]
    [StringLength(500)]
    public string AffirmationText { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when this record was created
    /// @ui Display only
    /// </summary>
    [Required]
    public DateTime RecordedDateTime { get; set; }

    /// <summary>
    /// User who entered this calibration record
    /// @ui Display only
    /// </summary>
    [Required]
    public int RecordedByUserId { get; set; }

    /// <summary>
    /// Display name of user who recorded the calibration (for UI)
    /// </summary>
    public string? RecordedByName { get; set; }

    /// <summary>
    /// Associated documents uploaded with this calibration
    /// Now uses InstrumentConfigurationFile instead of InstrumentCalibrationDocument
    /// </summary>
    public List<InstrumentConfigurationFileRs> Documents { get; set; } = [];

    /// <summary>
    /// Fetches all calibration records for a specific instrument
    /// </summary>
    public static async Task<List<InstrumentCalibrationRs>> FetchInstrumentCalibrations(
        IQueryable<InstrumentCalibration> query)
    {
        var calibrations = await query
            .Include(ic => ic.PerformedByUser)
            .Include(ic => ic.RecordedByUser)
            .Include(ic => ic.Documents)
                .ThenInclude(d => d.UploadedByUser)
            .Include(ic => ic.Documents)
                .ThenInclude(d => d.FileStorage)
            .OrderByDescending(ic => ic.CalibrationDate)
            .ToListAsync();

        return calibrations.Select(calibration => new InstrumentCalibrationRs
        {
            InstrumentCalibrationId = calibration.Id,
            InstrumentId = calibration.InstrumentId,
            CalibrationDate = calibration.CalibrationDate,
            CorrelationCoefficient = calibration.CorrelationCoefficient,
            PerformedByUserId = calibration.PerformedByUserId,
            PerformedByName = calibration.PerformedByUser != null
                ? $"{calibration.PerformedByUser.FirstName} {calibration.PerformedByUser.LastName}"
                : null,
            ElectronicSignatureName = calibration.ElectronicSignatureName,
            AffirmationText = calibration.AffirmationText,
            RecordedDateTime = calibration.RecordedDateTime,
            RecordedByUserId = calibration.RecordedByUserId,
            RecordedByName = calibration.RecordedByUser != null
                ? $"{calibration.RecordedByUser.FirstName} {calibration.RecordedByUser.LastName}"
                : null,
            Documents = calibration.Documents?
                .Where(d => d.Active)
                .Select(d => new InstrumentConfigurationFileRs
                {
                    InstrumentConfigurationFileId = d.Id,
                    InstrumentId = d.InstrumentId,
                    Name = d.Name,
                    FileType = d.FileType,
                    InstrumentCalibrationId = d.InstrumentCalibrationId,
                    Version = d.Version,
                    EffectiveOn = d.EffectiveOn,
                    FileName = d.FileName,
                    Description = d.Description,
                    UploadedAt = d.UploadedAt,
                    UploadedByUserId = d.UploadedByUserId,
                    UploadedByName = d.UploadedByUser != null
                        ? $"{d.UploadedByUser.FirstName} {d.UploadedByUser.LastName}"
                        : null,
                    FileStorageId = d.FileStorageId,
                    Active = d.Active,
                    LabId = d.LabId
                })
                .OrderByDescending(d => d.UploadedAt)
                .ToList() ?? []
        }).ToList();
    }
}
