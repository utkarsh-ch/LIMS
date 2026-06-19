using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Analysis.Responses;

/// <summary>
/// TerpenesInstrumentRs
///
/// Represents an instrument configured for terpenes analysis.
/// Used for instrument selection in the Terpenes Analysis Dashboard.
///
/// API Endpoints:
/// - GET: /api/Analysis/TerpenesInstruments
/// </summary>
public class TerpenesInstrumentRs
{
    /// <summary>
    /// Primary key identifier
    /// </summary>
    public int InstrumentId { get; set; }

    /// <summary>
    /// Name of the instrument
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Foreign key to instrument type
    /// </summary>
    public int InstrumentTypeId { get; set; }

    /// <summary>
    /// Name of the instrument type (e.g., "GC-MS", "HPLC")
    /// </summary>
    public string InstrumentTypeName { get; set; } = null!;

    /// <summary>
    /// Whether the instrument is currently active and available for use
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Date of the most recent calibration (recorded date/time)
    /// </summary>
    public DateTime? LastCalibrationDate { get; set; }

    /// <summary>
    /// Calibration due date (from calibration date field)
    /// </summary>
    public DateTime? CalibrationDueDate { get; set; }

    /// <summary>
    /// Name of the user who performed the most recent calibration
    /// </summary>
    public string? CalibratedBy { get; set; }

    /// <summary>
    /// Correlation coefficient (R²) from the most recent calibration
    /// </summary>
    public double? CorrelationCoefficient { get; set; }

    /// <summary>
    /// Information about the column currently installed on this instrument
    /// </summary>
    public ColumnInfoRs? ColumnInfo { get; set; }

    /// <summary>
    /// Fetch all instruments configured for terpenes analysis
    /// Includes the most recent calibration information for each instrument
    /// </summary>
    public static async Task<List<TerpenesInstrumentRs>> FetchTerpenesInstruments(
        IQueryable<Instrument> instrumentQuery,
        IQueryable<InstrumentCalibration> calibrationQuery)
    {
        var instruments = await instrumentQuery
            .Include(i => i.InstrumentType)
            .Include(i => i.InstrumentPeripherals)
                .ThenInclude(p => p.DurableLabAsset)
            .ToListAsync();

        var calibrations = await calibrationQuery
            .Include(c => c.PerformedByUser)
            .ToListAsync();

        return instruments.Select(i =>
        {
            var latestCalibration = calibrations
                .Where(c => c.InstrumentId == i.Id)
                .OrderByDescending(c => c.CalibrationDate)
                .FirstOrDefault();

            // Get column information from instrument peripherals
            var columnPeripheral = i.InstrumentPeripherals
                .FirstOrDefault(p => p.PeripheralType.Equals("Column", StringComparison.OrdinalIgnoreCase));

            ColumnInfoRs? columnInfo = null;
            if (columnPeripheral?.DurableLabAsset != null)
            {
                var column = columnPeripheral.DurableLabAsset;
                columnInfo = new ColumnInfoRs
                {
                    Manufacturer = column.Manufacturer,
                    PartNumber = column.Model, // Part number stored in Model field
                    SerialNumber = column.SerialNr
                };
            }

            return new TerpenesInstrumentRs
            {
                InstrumentId = i.Id,
                Name = i.Name,
                InstrumentTypeId = i.InstrumentTypeId,
                InstrumentTypeName = i.InstrumentType.Name,
                Active = i.Active,
                LastCalibrationDate = latestCalibration?.RecordedDateTime,
                CalibrationDueDate = latestCalibration?.CalibrationDate,
                CalibratedBy = latestCalibration?.PerformedByUser?.UserName,
                CorrelationCoefficient = latestCalibration?.CorrelationCoefficient,
                ColumnInfo = columnInfo
            };
        }).ToList();
    }
}

/// <summary>
/// Information about a GC column installed on an instrument
/// Columns are tracked as DurableLabAssets linked via InstrumentPeripheral with PeripheralType = "Column"
/// </summary>
public class ColumnInfoRs
{
    /// <summary>
    /// Manufacturer of the column (e.g., "Restek")
    /// Stored in DurableLabAsset.Manufacturer
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Manufacturer part number (e.g., "PN 16094")
    /// Stored in DurableLabAsset.Model field
    /// </summary>
    public string? PartNumber { get; set; }

    /// <summary>
    /// Serial number of the column
    /// Stored in DurableLabAsset.SerialNr
    /// </summary>
    public string? SerialNumber { get; set; }
}
