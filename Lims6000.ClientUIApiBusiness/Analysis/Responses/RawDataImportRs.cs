using System;
using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Analysis.Responses;

/// <summary>
/// Response model for raw data import operations
/// Returns analysis metadata and QC results extracted from the imported file
///
/// API Endpoint:
/// - POST: /api/Analysis/ImportRawData
/// </summary>
public class RawDataImportRs
{
    /// <summary>
    /// Analysis start timestamp extracted from the raw data file
    /// Updates the "Analysis Start" field in the Overview tab
    /// </summary>
    public DateTime? AnalysisStartTimestamp { get; set; }

    /// <summary>
    /// Analysis end timestamp extracted from the raw data file
    /// Updates the "Analysis End" field in the Overview tab
    /// </summary>
    public DateTime? AnalysisEndTimestamp { get; set; }

    /// <summary>
    /// QC performance results extracted from the raw data
    /// Includes SSC, ICV, and Internal Standards results
    /// </summary>
    public QCResultsRs? QCResults { get; set; }

    /// <summary>
    /// Number of samples that were successfully processed from the file
    /// </summary>
    public int ProcessedSampleCount { get; set; }

    /// <summary>
    /// Number of analyte results imported
    /// </summary>
    public int ProcessedResultCount { get; set; }

    /// <summary>
    /// The ID of the analytical batch that received the data
    /// Will be the same as the request if provided, or a new batch ID if created
    /// </summary>
    public int AnalyticalBatchId { get; set; }

    /// <summary>
    /// File storage ID where the raw data file was stored
    /// Can be used to retrieve the original file later
    /// </summary>
    public int FileStorageId { get; set; }

    /// <summary>
    /// Warnings that occurred during import but did not prevent processing
    /// Examples: missing optional fields, data quality warnings
    /// </summary>
    public List<string> Warnings { get; set; } = new();

    /// <summary>
    /// Informational messages about the import process
    /// </summary>
    public List<string> InfoMessages { get; set; } = new();
}

/// <summary>
/// QC performance results extracted from raw data
/// Represents System Suitability Check, Independent Calibration Verification,
/// and Internal Standards performance
/// </summary>
public class QCResultsRs
{
    /// <summary>
    /// System Suitability Check status and summary
    /// Example: "Pass - 15/15 analytes within specification"
    /// </summary>
    public string? SSCStatus { get; set; }

    /// <summary>
    /// Independent Calibration Verification status and summary
    /// Example: "Pass - Recovery 98.5% (95-105% required)"
    /// </summary>
    public string? ICVStatus { get; set; }

    /// <summary>
    /// Internal Standards performance summary
    /// Example: "Pass - All IS within 30% of target"
    /// </summary>
    public string? InternalStandardsStatus { get; set; }

    /// <summary>
    /// Detailed SSC results by analyte
    /// </summary>
    public List<QCAnalyteResultRs> SSCResults { get; set; } = new();

    /// <summary>
    /// Detailed ICV results by analyte
    /// </summary>
    public List<QCAnalyteResultRs> ICVResults { get; set; } = new();

    /// <summary>
    /// Detailed Internal Standards results
    /// </summary>
    public List<QCAnalyteResultRs> InternalStandardResults { get; set; } = new();
}

/// <summary>
/// Individual analyte result for QC samples
/// </summary>
public class QCAnalyteResultRs
{
    /// <summary>
    /// Analyte name
    /// </summary>
    public string AnalyteName { get; set; } = null!;

    /// <summary>
    /// Measured value
    /// </summary>
    public double? MeasuredValue { get; set; }

    /// <summary>
    /// Expected/target value
    /// </summary>
    public double? ExpectedValue { get; set; }

    /// <summary>
    /// Recovery percentage (for ICV)
    /// </summary>
    public double? RecoveryPercent { get; set; }

    /// <summary>
    /// Whether this analyte passed QC criteria
    /// </summary>
    public bool Passed { get; set; }

    /// <summary>
    /// Failure reason if applicable
    /// </summary>
    public string? FailureReason { get; set; }
}
