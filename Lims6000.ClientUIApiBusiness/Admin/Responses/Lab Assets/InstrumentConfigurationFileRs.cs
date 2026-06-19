using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

/// <summary>
/// InstrumentConfigurationFileRs
///
/// Represents a configuration file associated with an instrument.
/// FileType distinguishes between:
/// - "Calibration" - Calibration certificates and documents
/// - "Method" - Instrument method files
/// - "Tuning" - Instrument tuning files
///
/// API Endpoints:
/// - GET: /api/admin/FetchInstrumentConfigurationFiles/{instrumentId}
/// - POST: /api/admin/UploadInstrumentConfigurationFile
/// - GET: /api/admin/DownloadInstrumentConfigurationFile/{fileStorageId}
/// </summary>
public class InstrumentConfigurationFileRs
{
    /// <summary>
    /// Primary key identifier
    /// </summary>
    public int InstrumentConfigurationFileId { get; set; }

    /// <summary>
    /// Instrument ID (no display, not editable)
    /// </summary>
    public int InstrumentId { get; set; }

    /// <summary>
    /// Display name of the file
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// File category: "Method", "Tuning", "Calibration", etc.
    /// </summary>
    public string FileType { get; set; } = null!;

    /// <summary>
    /// Optional link to calibration event (null for standalone files)
    /// </summary>
    public int? InstrumentCalibrationId { get; set; }

    /// <summary>
    /// Version string
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// Date/time when this file becomes effective
    /// </summary>
    public DateTime? EffectiveOn { get; set; }

    /// <summary>
    /// Original filename
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// Optional description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Date/time when uploaded
    /// </summary>
    public DateTime UploadedAt { get; set; }

    /// <summary>
    /// User who uploaded the file
    /// </summary>
    public int UploadedByUserId { get; set; }

    /// <summary>
    /// Name of user who uploaded
    /// </summary>
    public string? UploadedByName { get; set; }

    /// <summary>
    /// File storage ID for download
    /// </summary>
    public int FileStorageId { get; set; }

    /// <summary>
    /// Whether the file is active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Lab ID (no display, not editable)
    /// </summary>
    public int LabId { get; set; }

    /// <summary>
    /// Fetch all files for a specific instrument
    /// </summary>
    public static async Task<List<InstrumentConfigurationFileRs>> FetchInstrumentConfigurationFiles(
        IQueryable<InstrumentConfigurationFile> query)
    {
        return await query
            .Include(f => f.UploadedByUser)
            .OrderByDescending(f => f.UploadedAt)
            .Select(f => new InstrumentConfigurationFileRs
            {
                InstrumentConfigurationFileId = f.Id,
                InstrumentId = f.InstrumentId,
                Name = f.Name,
                FileType = f.FileType,
                InstrumentCalibrationId = f.InstrumentCalibrationId,
                Version = f.Version,
                EffectiveOn = f.EffectiveOn,
                FileName = f.FileName,
                Description = f.Description,
                UploadedAt = f.UploadedAt,
                UploadedByUserId = f.UploadedByUserId,
                UploadedByName = f.UploadedByUser.UserName,
                FileStorageId = f.FileStorageId,
                Active = f.Active,
                LabId = f.LabId
            })
            .ToListAsync();
    }
}

/// <summary>
/// Request for uploading an instrument file
/// </summary>
public class UploadInstrumentFileRequest
{
    public int InstrumentId { get; set; }
    public string Name { get; set; } = null!;
    public string FileType { get; set; } = null!;
    public int? InstrumentCalibrationId { get; set; }
    public string? Version { get; set; }
    public DateTime? EffectiveOn { get; set; }
    public string FileName { get; set; } = null!;
    public string? Description { get; set; }
    public string FileContent { get; set; } = null!; // Base64 encoded
}
