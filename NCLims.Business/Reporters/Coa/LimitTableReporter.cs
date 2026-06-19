using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Tables;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Renders tables for limit-based panels (Pesticides, Heavy Metals, Mycotoxins, Microbials, etc.)
/// These panels show analytes with LOQ, Result, Limit, and Pass/Fail status
/// Adapted from LIMS5000 to work with SampleAnalyteReportableResult
/// </summary>
public class LimitTableReporter : TableReporter
{
    private const double NameCellFraction = .3;
    private const double ValueCellFraction = .7D / 4D;
    private const int TwoTableSpacing = 30;

    protected readonly TableReporter _tableReporter;
    protected int MaxNumberOfRows = 27;

    public LimitTableReporter(TableReporter tableReporter)
    {
        _tableReporter = tableReporter;
    }

    /// <summary>
    /// Renders the limit panel table at the specified position
    /// Uses SampleAssay and ISampleReportGraph for context
    /// </summary>
    public virtual void Render(
        RadFixedPage page,
        int posX,
        int posY,
        int width,
        SampleAssay sampleAssay,
        ISampleReportGraph sampleGraph)
    {
        if (sampleAssay == null) return;

        var results = sampleAssay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        if (!results.Any()) return;

        var analyteList = CoAHelper.OrderedDisplayableAnalytes(results).ToList();
        var analyteCount = analyteList.Count;

        if (analyteCount == 0) return;

        var table = CoAHelper.TableCreate();

        var firstTableCount = analyteCount;
        var firstTableAnalytes = analyteList;
        var actualWidth = width;

        // Split into two columns if more than max rows
        if (analyteCount > MaxNumberOfRows)
        {
            firstTableCount = (int)Math.Round(analyteCount / 2D, MidpointRounding.AwayFromZero);
            firstTableAnalytes = analyteList.Take(firstTableCount).ToList();
            actualWidth = (width / 2) - TwoTableSpacing;
        }

        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        var nameCellWidth = (int)(actualWidth * NameCellFraction);
        var valueCellWidth = (int)(actualWidth * ValueCellFraction);

        var units = CoAHelper.GetUnits(sampleAssay, sampleGraph);
        var significantDigits = CoAHelper.GetSignificantDigits(sampleAssay);

        RenderTable(table, firstTableAnalytes, sampleGraph.StateLimitName, units, nameCellWidth, valueCellWidth,
            significantDigits, null, false, editor);

        // Render second table if needed
        var secondTableAnalytes = analyteList.Skip(firstTableCount).ToList();
        if (!secondTableAnalytes.Any()) return;

        var table2 = CoAHelper.TableCreate();
        var editor2 = new FixedContentEditor(page);
        var pos2 = new SimplePosition();
        pos2.Translate(posX + actualWidth + (2 * TwoTableSpacing), posY);
        editor2.Position = pos2;

        RenderTable(table2, secondTableAnalytes, sampleGraph.StateLimitName, units, nameCellWidth, valueCellWidth,
            significantDigits, null, false, editor2);
    }

    /// <summary>
    /// Renders the limit panel table at the specified position (legacy signature for compatibility)
    /// </summary>
    public virtual void Render(
        RadFixedPage page,
        int posX,
        int posY,
        int width,
        IEnumerable<SampleAnalyteReportableResult> results,
        string stateLimitName,
        string units,
        int? significantDigits = null,
        int? decimalFormatType = null,
        bool allowPartialAnalytes = false)
    {
        // Get ordered analytes and filter to only those with results (unless allowing partial)
        var analyteList = CoAHelper.OrderedDisplayableAnalytes(results)
            .Where(r => allowPartialAnalytes || r.AverageResult.HasValue || r.BelowLLoq == true || r.ReportingResult.HasValue)
            .ToList();
        var analyteCount = analyteList.Count;

        if (analyteCount == 0) return;

        var table = CoAHelper.TableCreate();

        var firstTableCount = analyteCount;
        var firstTableAnalytes = analyteList;
        var actualWidth = width;

        // Split into two columns if more than max rows
        if (analyteCount > MaxNumberOfRows)
        {
            firstTableCount = (int)Math.Round(analyteCount / 2D, MidpointRounding.AwayFromZero);
            firstTableAnalytes = analyteList.Take(firstTableCount).ToList();
            actualWidth = (width / 2) - TwoTableSpacing;
        }

        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        var nameCellWidth = (int)(actualWidth * NameCellFraction);
        var valueCellWidth = (int)(actualWidth * ValueCellFraction);

        RenderTable(table, firstTableAnalytes, stateLimitName, units, nameCellWidth, valueCellWidth,
            significantDigits, decimalFormatType, allowPartialAnalytes, editor);

        // Render second table only if there are analytes for it
        var secondTableAnalytes = analyteList.Skip(firstTableCount).ToList();
        if (!secondTableAnalytes.Any()) return;

        var table2 = CoAHelper.TableCreate();
        var editor2 = new FixedContentEditor(page);
        var pos2 = new SimplePosition();
        pos2.Translate(posX + actualWidth + (2 * TwoTableSpacing), posY);
        editor2.Position = pos2;

        RenderTable(table2, secondTableAnalytes, stateLimitName, units, nameCellWidth, valueCellWidth,
            significantDigits, decimalFormatType, allowPartialAnalytes, editor2);
    }

    /// <summary>
    /// Renders a single table with header and analyte rows
    /// </summary>
    protected virtual void RenderTable(
        Table table,
        IEnumerable<SampleAnalyteReportableResult> results,
        string stateLimitName,
        string units,
        int nameCellWidth,
        int valueCellWidth,
        int? significantDigits,
        int? decimalFormatType,
        bool allowPartialAnalytes,
        FixedContentEditor editor)
    {
        AddHeaderAndUnitsRows(table, stateLimitName, units.Trim(), nameCellWidth, valueCellWidth);

        foreach (var result in results)
        {
            // Only skip if we're suppressing partial results AND there's no result data at all
            if (!allowPartialAnalytes && result.AverageResult is null && result.BelowLLoq != true && result.ReportingResult is null)
                continue;

            var status = result.Failed switch
            {
                true => "Failed",
                false => "Passed",
                _ => null
            };

            var limit = DisplayLimit(result);
            var lloq = DisplayLloq(result, significantDigits, decimalFormatType);
            var averageResult = DisplayAverageResult(result, significantDigits, decimalFormatType);

            AddAnalyteRow(
                table,
                CoAHelper.GetAnalyteName(result),
                lloq,
                averageResult,
                limit,
                status,
                nameCellWidth,
                valueCellWidth,
                CoAHelper.IsBold(result),
                CoAHelper.GetSuperscript(result));
        }

        editor.DrawTable(table);
    }

    /// <summary>
    /// Formats the average result for display
    /// </summary>
    protected virtual string DisplayAverageResult(
        SampleAnalyteReportableResult result,
        int? significantDigits,
        int? decimalFormatType)
    {
        if (result.BelowLLoq == true)
            return "<LOQ";

        if (result.ExceedsULoq == true && result.ULoq.HasValue)
            return $">{((double?)result.ULoq.Value).FormatDouble(significantDigits, decimalFormatType)}";

        // Use ReportingResult if available (handles percent scaling)
        var valueToDisplay = result.ReportingResult ?? result.AverageResult;
        return valueToDisplay.FormatDouble(significantDigits, decimalFormatType);
    }

    /// <summary>
    /// Formats the LLOQ for display
    /// </summary>
    protected virtual string DisplayLloq(
        SampleAnalyteReportableResult result,
        int? significantDigits,
        int? decimalFormatType)
    {
        // Use ReportingLLoq if available (handles percent scaling)
        var lloqToDisplay = result.ReportingLLoq ?? result.LLoq;
        return lloqToDisplay.FormatDouble(significantDigits, decimalFormatType) ?? string.Empty;
    }

    /// <summary>
    /// Formats the action limit for display
    /// </summary>
    protected virtual string DisplayLimit(SampleAnalyteReportableResult result)
    {
        return result.ActionLimit.CoAFormattedLimit();
    }

    /// <summary>
    /// Adds header and units rows to the table
    /// </summary>
    public virtual void AddHeaderAndUnitsRows(
        Table table,
        string stateLimitName,
        string units,
        int nameCellWidth,
        int valueCellWidth)
    {
        var row = table.Rows.AddTableRow();
        _tableReporter.AddCell(row, "Analyte", null, nameCellWidth, true, PanelTextStyle.Bold, false, 0);
        _tableReporter.AddCell(row, "LOQ", null, valueCellWidth, false, PanelTextStyle.Grey, false, 0);
        _tableReporter.AddCell(row, stateLimitName, null, valueCellWidth + 15, false, PanelTextStyle.Grey, false, 0);
        _tableReporter.AddCell(row, "Result", null, valueCellWidth + 15, false, PanelTextStyle.Bold, false, 0);
        _tableReporter.AddCell(row, "Status", null, valueCellWidth, false, PanelTextStyle.Bold, false, 0);

        row = table.Rows.AddTableRow();
        _tableReporter.AddCell(row, "", null, nameCellWidth, true);
        _tableReporter.AddCell(row, units, null, valueCellWidth, false, PanelTextStyle.Grey);
        _tableReporter.AddCell(row, $"{units} Limit", null, valueCellWidth + 15, false, PanelTextStyle.Grey);
        _tableReporter.AddCell(row, units, null, valueCellWidth);
        _tableReporter.AddCell(row, "", null, valueCellWidth);
    }

    /// <summary>
    /// Adds a single analyte row to the table
    /// </summary>
    public virtual void AddAnalyteRow(
        Table table,
        string analyte,
        string? loq,
        string? result,
        string? limit,
        string? status,
        int nameCellWidth,
        int valueCellWidth,
        bool boldAnalyte = false,
        string? superscript = null)
    {
        var textStyle = boldAnalyte ? PanelTextStyle.Bold : PanelTextStyle.Normal;
        var row = table.Rows.AddTableRow();

        var valueString = DetectableNonDetectable(result);

        AddCell(row, analyte, superscript, nameCellWidth, true, textStyle);
        AddCell(row, loq ?? "", null, valueCellWidth, false, PanelTextStyle.Grey);
        AddCell(row, limit ?? "", null, valueCellWidth, false, PanelTextStyle.Grey);
        AddCell(row, valueString ?? "", null, valueCellWidth + 15, false, textStyle);
        AddStatusCell(row, status ?? "", valueCellWidth, false, textStyle);
    }
}
