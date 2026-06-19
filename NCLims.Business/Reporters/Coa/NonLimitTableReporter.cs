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
/// Renders tables for non-limit panels (Terpenes, etc.)
/// These panels show analytes with results sorted by value, no pass/fail status
/// Adapted from LIMS5000 to work with SampleAnalyteReportableResult
/// </summary>
public class NonLimitTableReporter : TableReporter
{
    private const double NameCellFraction = .4;
    private const double ValueCellFraction = .6D / 2D;
    private const int TwoTableSpacing = 30;

    protected readonly TableReporter _tableReporter;
    protected int MaxNumberOfRows = 27;

    public NonLimitTableReporter(TableReporter tableReporter)
    {
        _tableReporter = tableReporter;
    }

    /// <summary>
    /// Renders the non-limit panel table at the specified position
    /// Uses SampleAssay and ISampleReportGraph for context
    /// </summary>
    public virtual void Render(
        RadFixedPage page,
        int posX,
        int posY,
        int width,
        SampleAssay sampleAssay,
        ISampleReportGraph sampleGraph,
        bool sortByValue = true)
    {
        if (sampleAssay == null) return;

        var results = sampleAssay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        if (!results.Any()) return;

        var units = CoAHelper.GetUnits(sampleAssay, sampleGraph);
        var significantDigits = CoAHelper.GetSignificantDigits(sampleAssay);

        // Use OrderedDisplayableAnalytesByLargestValue for terpenes (sorted by value)
        var analyteList = sortByValue
            ? CoAHelper.OrderedDisplayableAnalytesByLargestValue(results).ToList()
            : CoAHelper.OrderedDisplayableAnalytes(results).ToList();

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

        RenderTable(table, firstTableAnalytes, units, nameCellWidth, valueCellWidth,
            significantDigits, null, editor);

        // Render second table if needed
        var secondTableAnalytes = analyteList.Skip(firstTableCount).ToList();
        if (!secondTableAnalytes.Any()) return;

        var table2 = CoAHelper.TableCreate();
        var editor2 = new FixedContentEditor(page);
        var pos2 = new SimplePosition();
        pos2.Translate(posX + actualWidth + (2 * TwoTableSpacing), posY);
        editor2.Position = pos2;

        RenderTable(table2, secondTableAnalytes, units, nameCellWidth, valueCellWidth,
            significantDigits, null, editor2);
    }

    /// <summary>
    /// Renders the non-limit panel table at the specified position (legacy signature)
    /// </summary>
    public virtual void Render(
        RadFixedPage page,
        int posX,
        int posY,
        int width,
        IEnumerable<SampleAnalyteReportableResult> results,
        string units,
        int? significantDigits = null,
        int? decimalFormatType = null,
        bool sortByValue = true)
    {
        var analyteList = results.ToList();

        // Sort by result value descending for terpenes (highest first)
        if (sortByValue)
        {
            analyteList = CoAHelper.OrderedDisplayableAnalytesByLargestValue(analyteList).ToList();
        }
        else
        {
            analyteList = CoAHelper.OrderedDisplayableAnalytes(analyteList).ToList();
        }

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

        RenderTable(table, firstTableAnalytes, units, nameCellWidth, valueCellWidth,
            significantDigits, decimalFormatType, editor);

        // Render second table if needed
        var secondTableAnalytes = analyteList.Skip(firstTableCount).ToList();
        if (!secondTableAnalytes.Any()) return;

        var table2 = CoAHelper.TableCreate();
        var editor2 = new FixedContentEditor(page);
        var pos2 = new SimplePosition();
        pos2.Translate(posX + actualWidth + (2 * TwoTableSpacing), posY);
        editor2.Position = pos2;

        RenderTable(table2, secondTableAnalytes, units, nameCellWidth, valueCellWidth,
            significantDigits, decimalFormatType, editor2);
    }

    /// <summary>
    /// Renders a single table with header and analyte rows
    /// </summary>
    protected virtual void RenderTable(
        Table table,
        IEnumerable<SampleAnalyteReportableResult> results,
        string units,
        int nameCellWidth,
        int valueCellWidth,
        int? significantDigits,
        int? decimalFormatType,
        FixedContentEditor editor)
    {
        AddHeaderRow(table, units.Trim(), nameCellWidth, valueCellWidth);

        foreach (var result in results)
        {
            var analyteName = CoAHelper.GetAnalyteName(result);
            var resultValue = DisplayResult(result, significantDigits, decimalFormatType);

            AddAnalyteRow(table, analyteName, resultValue, nameCellWidth, valueCellWidth,
                CoAHelper.IsBold(result), CoAHelper.GetSuperscript(result));
        }

        editor.DrawTable(table);
    }

    /// <summary>
    /// Formats the result for display
    /// </summary>
    protected virtual string DisplayResult(
        SampleAnalyteReportableResult result,
        int? significantDigits,
        int? decimalFormatType)
    {
        if (result.BelowLLoq == true)
            return "<LOQ";

        if (result.AverageResult == null)
            return "ND";

        // Use ReportingResult if available (handles percent scaling)
        var valueToDisplay = result.ReportingResult ?? result.AverageResult;
        return valueToDisplay.FormatDouble(significantDigits, decimalFormatType);
    }

    /// <summary>
    /// Adds header row to the table
    /// </summary>
    public virtual void AddHeaderRow(
        Table table,
        string units,
        int nameCellWidth,
        int valueCellWidth)
    {
        var row = table.Rows.AddTableRow();
        _tableReporter.AddCell(row, "Analyte", null, nameCellWidth, true, PanelTextStyle.Bold, false, 0);
        _tableReporter.AddCell(row, $"Result ({units})", null, valueCellWidth, false, PanelTextStyle.Bold, false, 0);
    }

    /// <summary>
    /// Adds a single analyte row to the table
    /// </summary>
    public virtual void AddAnalyteRow(
        Table table,
        string analyte,
        string? result,
        int nameCellWidth,
        int valueCellWidth,
        bool boldAnalyte = false,
        string? superscript = null)
    {
        var textStyle = boldAnalyte ? PanelTextStyle.Bold : PanelTextStyle.Normal;
        var row = table.Rows.AddTableRow();
        AddCell(row, analyte, superscript, nameCellWidth, true, textStyle);
        AddCell(row, result ?? "", null, valueCellWidth, false, textStyle);
    }
}
