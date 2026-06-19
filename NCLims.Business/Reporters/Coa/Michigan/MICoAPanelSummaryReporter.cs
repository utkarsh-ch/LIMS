using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.ColorSpaces;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Editing.Tables;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa.Michigan;

/// <summary>
/// Michigan-specific panel summary reporter
/// Renders status boxes with values for certain assays (Terpenes, Water Activity, etc.)
/// </summary>
public class MICoAPanelSummaryReporter : CoAPanelSummaryReporter
{
    // Assay slug constants
    private const string SLUG_POTENCY = "POT";
    private const string SLUG_TERPENES = "TERP";
    private const string SLUG_WATER_ACTIVITY = "WA";
    private const string SLUG_FOREIGN_MATTER = "FM";
    private const string SLUG_MOISTURE = "MC";

    public MICoAPanelSummaryReporter(PanelReporter panelReporter) : base(panelReporter)
    {
    }

    /// <summary>
    /// Renders assay boxes with Michigan-specific styling
    /// </summary>
    public override void RenderAssayValueBoxes(
        RadFixedPage page,
        int startXpos,
        int startYpos,
        int boxWidth,
        int displayAreaWidth,
        int horizontalCount,
        ISampleReportGraph sampleGraph)
    {
        var currentBox = 1;
        var spacing = (displayAreaWidth - (horizontalCount * boxWidth)) / (horizontalCount - 1);
        spacing -= 2;
        var xpos = startXpos;
        var ypos = startYpos;

        var sampleAssays = sampleGraph.SampleAssays.ToList();

        foreach (var sampleAssay in sampleAssays.OrderBy(sa => sa.Assay?.Name))
        {
            RenderAssayBox(page, xpos, ypos, boxWidth, sampleAssay, sampleGraph);
            XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
        }
    }

    /// <summary>
    /// Renders a single assay box with appropriate styling based on assay type
    /// </summary>
    protected virtual void RenderAssayBox(
        RadFixedPage page,
        int xpos,
        int ypos,
        int boxWidth,
        SampleAssay sampleAssay,
        ISampleReportGraph sampleGraph)
    {
        var assayName = sampleAssay.Assay?.Name ?? "Unknown";
        var assaySlug = sampleAssay.Assay?.Slug?.ToUpperInvariant() ?? "";
        var passFailComplete = sampleAssay.PassFailComplete;

        // Special handling for assays that show values
        if (assaySlug.StartsWith(SLUG_TERPENES))
        {
            RenderTerpenesBox(page, xpos, ypos, boxWidth, sampleAssay, sampleGraph);
        }
        else if (assaySlug.StartsWith(SLUG_WATER_ACTIVITY))
        {
            RenderWaterActivityBox(page, xpos, ypos, boxWidth, sampleAssay, sampleGraph);
        }
        else
        {
            // Default: simple pass/fail box
            RenderPassFailBox(page, xpos, ypos, boxWidth, assayName, passFailComplete);
        }
    }

    /// <summary>
    /// Renders Terpenes box with total value
    /// </summary>
    protected virtual void RenderTerpenesBox(
        RadFixedPage page,
        int xpos,
        int ypos,
        int boxWidth,
        SampleAssay sampleAssay,
        ISampleReportGraph sampleGraph)
    {
        var passFailComplete = sampleAssay.PassFailComplete;
        var results = sampleAssay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        // Find total terpenes analyte or sum all results
        var totalTerpResult = results.FirstOrDefault(r =>
            r.Analyte?.Cas?.Trim().Equals("TOTTERP", StringComparison.OrdinalIgnoreCase) == true);

        double? totalTerpenes;
        if (totalTerpResult != null)
        {
            totalTerpenes = sampleGraph.IsPlant
                ? totalTerpResult.ReportingResult ?? totalTerpResult.AverageResult
                : totalTerpResult.AverageResult;
        }
        else
        {
            totalTerpenes = results.Sum(r => r.AverageResult ?? 0);
        }

        if (totalTerpenes == null || totalTerpenes == 0)
        {
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Terpenes", null, PassFailComplete.NoResult, "%");
        }
        else
        {
            var value = totalTerpenes > 0
                ? totalTerpenes.Value.ToString("F2")
                : "ND";

            if (passFailComplete == PassFailComplete.NoResult)
                value = null;

            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Total Terpenes", value, passFailComplete, "%");
        }
    }

    /// <summary>
    /// Renders Water Activity box with aw value
    /// </summary>
    protected virtual void RenderWaterActivityBox(
        RadFixedPage page,
        int xpos,
        int ypos,
        int boxWidth,
        SampleAssay sampleAssay,
        ISampleReportGraph sampleGraph)
    {
        var passFailComplete = sampleAssay.PassFailComplete;
        var results = sampleAssay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        var waterActivityResult = results.FirstOrDefault(r =>
            r.Analyte?.Cas?.Trim().Equals("WATACT", StringComparison.OrdinalIgnoreCase) == true);

        if (waterActivityResult?.AverageResult == null)
        {
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Water Activity", null, PassFailComplete.NoResult, " aw");
        }
        else
        {
            var value = waterActivityResult.AverageResult > 0
                ? waterActivityResult.AverageResult.Value.ToString("F3")
                : "ND";

            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Water Activity", value, passFailComplete, " aw");
        }
    }

    /// <summary>
    /// Renders a sample value box with Michigan styling
    /// </summary>
    protected override void RenderSampleValueBox(
        RadFixedPage page,
        int xpos,
        int ypos,
        int boxWidth,
        string testName,
        string? value,
        PassFailComplete passFailComplete,
        string units,
        DateTime? testDate = null)
    {
        var tested = !string.IsNullOrWhiteSpace(value);

        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(xpos, ypos);
        editor.Position = pos;
        // Draw the box with green border and white fill (for readability)
        editor.GraphicProperties.FillColor = CoAColors.White;
        editor.GraphicProperties.StrokeColor = CoAColors.MutedGreen;
        editor.GraphicProperties.StrokeThickness = 3;
        editor.DrawRectangle(new Rect(0, 0, boxWidth, 50));

        editor.GraphicProperties.StrokeColor = CoAColors.Black;

        var table = CoAHelper.TableCreateWithoutBorders();
        var firstRow = table.Rows.AddTableRow();
        var firstCell = firstRow.Cells.AddTableCell();
        firstCell.PreferredWidth = boxWidth;
        firstCell.Padding = new Thickness(0, 5, 0, 1);

        var firstBlock = firstCell.Blocks.AddBlock();
        firstBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        firstBlock.VerticalAlignment = VerticalAlignment.Center;
        firstBlock.HorizontalAlignment = HorizontalAlignment.Center;
        firstBlock.TextProperties.FontSize = 11;
        firstBlock.TextProperties.Font = FontsRepository.HelveticaBold;

        var firstBlockText = _panelReporter.FromPassFailComplete(passFailComplete);
        if (tested)
            firstBlockText = string.Empty;

        firstBlock.GraphicProperties.FillColor = GetStatusColor(passFailComplete);
        firstBlock.InsertText(firstBlockText);

        var fontSize = 13;
        var thirdTopPadding = 2;
        var thirdBottomPadding = 4;
        var fourthTopPadding = 13;
        if (tested)
        {
            thirdTopPadding = 8;
            fourthTopPadding = 3;
        }

        if (testDate is not null)
        {
            fontSize = 11;

            var secondRow = table.Rows.AddTableRow();
            var secondCell = secondRow.Cells.AddTableCell();
            secondCell.PreferredWidth = boxWidth;
            secondCell.Padding = new Thickness(0, 1, 0, 1);

            var secondBlock = secondCell.Blocks.AddBlock();
            secondBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
            secondBlock.GraphicProperties.FillColor = CoAColors.Black;
            secondBlock.VerticalAlignment = VerticalAlignment.Center;
            secondBlock.HorizontalAlignment = HorizontalAlignment.Center;
            secondBlock.TextProperties.FontSize = 6;
            secondBlock.TextProperties.Font = FontsRepository.Helvetica;

            var secondBlockText = testDate is null ? " " : $"{testDate?.Date:MM/dd/yyyy}";

            secondBlock.InsertText(secondBlockText);
            thirdTopPadding += -3;
            thirdBottomPadding = 4;
            fourthTopPadding = 0;
        }

        var thirdRow = table.Rows.AddTableRow();
        var thirdCell = thirdRow.Cells.AddTableCell();
        thirdCell.PreferredWidth = 100;
        thirdCell.Padding = new Thickness(0, thirdTopPadding, 0, thirdBottomPadding);

        var a = thirdCell.Blocks.AddBlock();
        var thirdBlock = thirdCell.Blocks.AddBlock();
        thirdBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        thirdBlock.GraphicProperties.FillColor = CoAColors.Black;
        thirdBlock.VerticalAlignment = VerticalAlignment.Center;
        thirdBlock.HorizontalAlignment = HorizontalAlignment.Center;
        thirdBlock.TextProperties.FontSize = fontSize;
        thirdBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        thirdBlock.TextProperties.CharacterSpacing = .5;

        var thirdBlockText = tested ? $"{value}" : "";
        thirdBlock.InsertText(thirdBlockText);

        if (tested)
        {
            if (units.ToLower() == " aw")
            {
                thirdBlock.InsertText(" a");
                thirdBlock.TextProperties.BaselineAlignment = BaselineAlignment.Subscript;
                thirdBlock.InsertText("w");
            }
            else
            {
                thirdBlock.InsertText(units);
            }
        }
        else
            fourthTopPadding = 13;

        var fourthRow = table.Rows.AddTableRow();
        var fourthCell = fourthRow.Cells.AddTableCell();
        fourthCell.PreferredWidth = 100;
        fourthCell.Padding = new Thickness(0, fourthTopPadding, 0, 0);

        var fourthBlock = fourthCell.Blocks.AddBlock();
        fourthBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        fourthBlock.GraphicProperties.FillColor = RgbColors.Black;
        fourthBlock.VerticalAlignment = VerticalAlignment.Center;
        fourthBlock.HorizontalAlignment = HorizontalAlignment.Center;
        fourthBlock.TextProperties.FontSize = 9;
        fourthBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        fourthBlock.TextProperties.CharacterSpacing = .5;

        var fourthBlockText = testName;
        fourthBlock.InsertText(fourthBlockText);

        editor.DrawTable(table);
    }
}
