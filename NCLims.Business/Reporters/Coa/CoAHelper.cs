using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model.ColorSpaces;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Editing.Tables;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Helper methods for Certificate of Analysis report generation
/// Adapted from LIMS5000 to work with LIMS6000 SampleAssay/SampleAnalyteReportableResult models
/// </summary>
public static class CoAHelper
{
    /// <summary>
    /// Draws a filled rectangle on the page (useful for backgrounds)
    /// </summary>
    public static void BlotRectangle(FixedContentEditor editor, int posX, int posY, int width, int height, ColorBase fillColor)
    {
        using var x = editor.SaveProperties();
        editor.GraphicProperties.FillColor = fillColor;
        editor.GraphicProperties.StrokeColor = CoAColors.White;
        editor.DrawRectangle(new Rect(posX, posY, width, height));
    }

    /// <summary>
    /// Draws a filled rectangle on the page (double precision version)
    /// </summary>
    public static void BlotRectangle(FixedContentEditor editor, double posX, double posY, double width, double height, ColorBase fillColor)
    {
        using var x = editor.SaveProperties();
        editor.GraphicProperties.FillColor = fillColor;
        editor.GraphicProperties.StrokeColor = CoAColors.White;
        editor.DrawRectangle(new Rect(posX, posY, width, height));
    }

    /// <summary>
    /// Creates a border with no style (invisible)
    /// </summary>
    public static Border BorderNone => new Border(BorderStyle.None);

    /// <summary>
    /// Creates a standard table with fixed layout and border spacing
    /// </summary>
    public static Table TableCreate()
    {
        var table = new Table
        {
            LayoutType = TableLayoutType.FixedWidth,
            BorderSpacing = 1,
            BorderCollapse = BorderCollapse.Collapse,
        };

        return table;
    }

    /// <summary>
    /// Creates a standard table without borders
    /// </summary>
    public static Table TableCreateWithoutBorders()
    {
        var table = TableCreate();
        table.DefaultCellProperties.Borders = new TableCellBorders(BorderNone, BorderNone, BorderNone, BorderNone);
        table.BorderSpacing = 0D;

        return table;
    }

    /// <summary>
    /// Formats a double value for display, handling nulls and significant digits
    /// </summary>
    public static string FormatDouble(this double? value, int? significantDigits, int? decimalFormatType)
    {
        if (value == null) return "ND";
        if (value.Value < 0.000000001D) return "ND";

        var digits = significantDigits ?? 2;
        var formatString = $"F{digits}";
        return value.Value.ToString(formatString, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Formats a limit value for CoA display
    /// </summary>
    public static string CoAFormattedLimit(this double? limit)
    {
        if (limit is null) return string.Empty;
        if (limit.Value < .000000001D) return "ND";
        return limit.Value.ToString(CultureInfo.InvariantCulture);
    }

    #region AnalyteCoAFormat Support - Adapted from LIMS5000

    /// <summary>
    /// Gets ordered and displayable analytes based on AnalyteCoAFormats
    /// Only analytes with CoA formats configured will be displayed
    /// Ordered by CoaOrder, then by name
    /// </summary>
    public static IEnumerable<SampleAnalyteReportableResult> OrderedDisplayableAnalytes(
        IEnumerable<SampleAnalyteReportableResult> results)
    {
        if (results == null) throw new ArgumentNullException(nameof(results));

        // Filter to only analytes that have CoA formats configured (like LIMS5000)
        var orderedDisplayableResults = results
            .Where(r => r.Analyte != null)
            .Where(r => r.Analyte.AnalyteCoAFormats?.Any() == true || ShouldIncludeWithoutFormat(r))
            .ToList();

        // Order by CoaOrder from AnalyteCoAFormats, then by display name
        var ret = orderedDisplayableResults
            .OrderBy(r => GetCoaOrder(r))
            .ThenBy(r => GetAnalyteName(r))
            .ToArray();

        return ret;
    }

    /// <summary>
    /// Gets ordered analytes sorted by value (descending) for terpenes-style panels
    /// </summary>
    public static IEnumerable<SampleAnalyteReportableResult> OrderedDisplayableAnalytesByLargestValue(
        IEnumerable<SampleAnalyteReportableResult> results)
    {
        if (results == null) throw new ArgumentNullException(nameof(results));

        var orderedDisplayableResults = results
            .Where(r => r.Analyte != null)
            .Where(r => r.Analyte.AnalyteCoAFormats?.Any() == true || ShouldIncludeWithoutFormat(r))
            .ToList();

        var ret = orderedDisplayableResults
            .OrderByDescending(r => r.AverageResult ?? 0)
            .ThenBy(r => GetAnalyteName(r));

        return ret;
    }

    /// <summary>
    /// Determines if an analyte should be included even without CoA format
    /// (fallback for systems without full CoA format configuration)
    /// </summary>
    private static bool ShouldIncludeWithoutFormat(SampleAnalyteReportableResult result)
    {
        // Include if it has results and analyte name, even without CoA format
        return result.Analyte != null && (result.AverageResult.HasValue || result.BelowLLoq == true);
    }

    /// <summary>
    /// Gets the CoA order for an analyte from AnalyteCoAFormats
    /// </summary>
    private static int GetCoaOrder(SampleAnalyteReportableResult result)
    {
        var coaFormat = result.Analyte?.AnalyteCoAFormats?.FirstOrDefault();
        return coaFormat?.CoaOrder ?? result.DisplayOrder ?? 9999;
    }

    /// <summary>
    /// Determines if the analyte should be displayed in bold based on AnalyteCoAFormats
    /// </summary>
    public static bool IsBold(SampleAnalyteReportableResult result)
    {
        if (result?.Analyte == null) return false;
        var coaFormat = result.Analyte.AnalyteCoAFormats?.FirstOrDefault();
        return coaFormat?.BoldStyle ?? false;
    }

    /// <summary>
    /// Gets the superscript text for an analyte from AnalyteCoAFormats
    /// </summary>
    public static string? GetSuperscript(SampleAnalyteReportableResult result)
    {
        if (result?.Analyte == null) return null;
        var coaFormat = result.Analyte.AnalyteCoAFormats?.FirstOrDefault();
        return coaFormat?.Superscript;
    }

    /// <summary>
    /// Gets the display name for an analyte - uses CoaName if available, otherwise Analyte.Name
    /// </summary>
    public static string GetAnalyteName(SampleAnalyteReportableResult result)
    {
        if (result?.Analyte == null) return "Unknown";

        var coaFormat = result.Analyte.AnalyteCoAFormats?.FirstOrDefault();
        var coaName = coaFormat?.CoaName;

        return !string.IsNullOrWhiteSpace(coaName) ? coaName : result.Analyte.Name ?? "Unknown";
    }

    /// <summary>
    /// Determines if analyte with no results should be suppressed
    /// </summary>
    public static bool SuppressAnalyteWithNoResults(SampleAnalyteReportableResult result, bool allowPartialResults)
    {
        if (result == null) return true;
        var analyteHasResults = result.AverageResult.HasValue || result.BelowLLoq == true;
        return allowPartialResults && !analyteHasResults;
    }

    #endregion

    #region SOP Selection - Adapted from LIMS5000

    /// <summary>
    /// Selects the appropriate SOP name based on item type
    /// Uses AnalyticalBatchSop or PrepBatchSop names
    /// </summary>
    public static string SelectSop(SampleAssay sampleAssay)
    {
        if (sampleAssay == null) return string.Empty;

        // Try to get SOP from AnalyticalBatchSop first
        var analyticalBatchSop = sampleAssay.AnalyticalBatchSop;
        if (analyticalBatchSop != null && !string.IsNullOrWhiteSpace(analyticalBatchSop.Name))
        {
            return analyticalBatchSop.Name;
        }

        // Fall back to PrepBatchSop
        var prepBatchSop = sampleAssay.PrepBatchSop;
        if (prepBatchSop != null && !string.IsNullOrWhiteSpace(prepBatchSop.Name))
        {
            return prepBatchSop.Name;
        }

        // Fall back to Assay name
        return sampleAssay.Assay?.Name ?? "N/A";
    }

    #endregion

    #region Reporting Helpers

    /// <summary>
    /// Determines if results should be reported as percentage based on item type
    /// </summary>
    public static bool ReportAsPercentage(ISampleReportGraph sampleGraph, SampleAssay sampleAssay)
    {
        if (sampleGraph == null || sampleAssay == null) return false;

        var isPlant = sampleGraph.ItemTypeName?.Equals("Plant", StringComparison.OrdinalIgnoreCase) == true;
        var slug = sampleAssay.Assay?.Slug?.ToUpperInvariant() ?? "";

        // Cannabinoids and Terpenes for plant material are typically reported as %
        var isPotencyOrTerpenes = slug.StartsWith("POT") || slug.StartsWith("TERP");

        return isPotencyOrTerpenes && isPlant;
    }

    /// <summary>
    /// Gets the units string for display based on reporting mode
    /// </summary>
    public static string GetUnits(SampleAssay sampleAssay, ISampleReportGraph sampleGraph)
    {
        if (sampleAssay == null) return "mg/g";

        // Check first result for ReportPercent flag
        var firstResult = sampleAssay.SampleAnalyteReportableResults?
            .FirstOrDefault(r => r.Active && !r.Deleted);

        if (firstResult?.ReportPercent == true)
            return "%";

        // Default based on assay type
        var slug = sampleAssay.Assay?.Slug?.ToUpperInvariant() ?? "";

        if (slug.StartsWith("POT") || slug.StartsWith("TERP"))
        {
            return ReportAsPercentage(sampleGraph, sampleAssay) ? "%" : "mg/g";
        }

        if (slug.StartsWith("HM") || slug.StartsWith("PEST") || slug.StartsWith("RSA") || slug.StartsWith("MYCO"))
            return "µg/g";

        if (slug.StartsWith("MC"))
            return "%";

        if (slug.StartsWith("WA"))
            return "aw";

        if (slug.StartsWith("MICRO"))
            return "CFU/g";

        if (slug.StartsWith("FM"))
            return "%";

        return "mg/g";
    }

    /// <summary>
    /// Gets the significant digits for the assay type
    /// </summary>
    public static int GetSignificantDigits(SampleAssay sampleAssay)
    {
        var slug = sampleAssay?.Assay?.Slug?.ToUpperInvariant() ?? "";

        if (slug.StartsWith("POT"))
            return 2;

        if (slug.StartsWith("TERP"))
            return 3;

        if (slug.StartsWith("HM") || slug.StartsWith("PEST"))
            return 3;

        if (slug.StartsWith("MC") || slug.StartsWith("WA"))
            return 2;

        return 2;
    }

    #endregion
}
