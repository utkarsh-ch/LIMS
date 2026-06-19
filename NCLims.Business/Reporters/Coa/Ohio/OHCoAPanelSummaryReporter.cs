using System;
using System.Linq;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa.Ohio;

/// <summary>
/// Ohio-specific panel summary reporter for cover page
/// Renders summary boxes for each assay type
/// </summary>
public class OHCoAPanelSummaryReporter : CoAPanelSummaryReporter
{
    // Ohio microbial analyte identifiers (used to aggregate microbial status)
    private static readonly string[] OhioMicrobialAnalytes = { "TABAC", "BTGN", "TOTCOLI", "STEC", "SALM", "TYAM" };

    // Nutrient assay slugs
    private static readonly string[] NutrientSlugs = { "EA", "NITRO", "SULF" };

    public OHCoAPanelSummaryReporter(OHPanelReporter panelReporter) : base(panelReporter)
    {
    }

    /// <summary>
    /// Renders all assay summary boxes in a grid layout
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

        // Render cannabinoid boxes first (Total THC, Total CBD)
        RenderCannabinoidBoxes(page, sampleGraph, startXpos, boxWidth, horizontalCount, spacing, ref xpos, ref ypos, ref currentBox);

        // Render other test boxes
        RenderNonCannabinoidBoxes(page, sampleGraph, startXpos, boxWidth, horizontalCount, spacing, ref xpos, ref ypos, ref currentBox);
    }

    /// <summary>
    /// Renders cannabinoid summary boxes (Total THC, Total CBD)
    /// </summary>
    protected virtual void RenderCannabinoidBoxes(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int startXpos,
        int boxWidth,
        int horizontalCount,
        int spacing,
        ref int xpos,
        ref int ypos,
        ref int currentBox)
    {
        var cannabinoidAssay = sampleGraph.SampleAssays
            .FirstOrDefault(sa => sa.Assay?.Slug?.StartsWith("POT", StringComparison.OrdinalIgnoreCase) == true);

        if (cannabinoidAssay == null)
        {
            // No cannabinoid results - render placeholder boxes
            RenderPassFailBox(page, xpos, ypos, boxWidth, "Total THC", PassFailComplete.NoResult);
            XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

            RenderPassFailBox(page, xpos, ypos, boxWidth, "Total CBD", PassFailComplete.NoResult);
            XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
            return;
        }

        var results = cannabinoidAssay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList();

        // Find Total THC and Total CBD results
        var totalThc = results?.FirstOrDefault(r =>
            r.Analyte?.Name?.Contains("Total THC", StringComparison.OrdinalIgnoreCase) == true ||
            r.Analyte?.Cas?.Contains("TOTTHC", StringComparison.OrdinalIgnoreCase) == true);

        var totalCbd = results?.FirstOrDefault(r =>
            r.Analyte?.Name?.Contains("Total CBD", StringComparison.OrdinalIgnoreCase) == true ||
            r.Analyte?.Cas?.Contains("TOTCBD", StringComparison.OrdinalIgnoreCase) == true);

        // Render Total THC box
        if (totalThc?.AverageResult != null)
        {
            var value = totalThc.AverageResult > 0.000001
                ? $"{totalThc.AverageResult:F2}%"
                : "ND";
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Total THC", value.Replace("%", ""),
                PassFailComplete.Complete, "%", null);
        }
        else
        {
            RenderPassFailBox(page, xpos, ypos, boxWidth, "Total THC", PassFailComplete.NoResult);
        }
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Render Total CBD box
        if (totalCbd?.AverageResult != null)
        {
            var value = totalCbd.AverageResult > 0.000001
                ? $"{totalCbd.AverageResult:F2}%"
                : "ND";
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Total CBD", value.Replace("%", ""),
                PassFailComplete.Complete, "%", null);
        }
        else
        {
            RenderPassFailBox(page, xpos, ypos, boxWidth, "Total CBD", PassFailComplete.NoResult);
        }
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
    }

    /// <summary>
    /// Renders non-cannabinoid summary boxes (Heavy Metals, Pesticides, etc.)
    /// </summary>
    protected virtual void RenderNonCannabinoidBoxes(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int startXpos,
        int boxWidth,
        int horizontalCount,
        int spacing,
        ref int xpos,
        ref int ypos,
        ref int currentBox)
    {
        var sampleAssays = sampleGraph.SampleAssays.ToList();

        // Heavy Metals
        var heavyMetals = sampleAssays.FirstOrDefault(sa => sa.Assay?.Slug == "HM");
        var status = heavyMetals?.PassFailComplete ?? PassFailComplete.NoResult;
        RenderPassFailBox(page, xpos, ypos, boxWidth, "Heavy Metals", status);
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Pesticides (from PEST_MYCO assay)
        var pesticides = sampleAssays.FirstOrDefault(sa =>
            sa.Assay?.Slug?.Contains("PEST", StringComparison.OrdinalIgnoreCase) == true);
        status = pesticides?.PassFailComplete ?? PassFailComplete.NoResult;
        RenderPassFailBox(page, xpos, ypos, boxWidth, "Pesticides", status);
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Terpenes
        var terpenes = sampleAssays.FirstOrDefault(sa => sa.Assay?.Slug == "TERPS");
        status = terpenes?.PassFailComplete ?? PassFailComplete.NoResult;
        RenderPassFailBox(page, xpos, ypos, boxWidth, "Terpenes", status);
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Residual Solvents
        var residualSolvents = sampleAssays.FirstOrDefault(sa => sa.Assay?.Slug == "RSA");
        status = residualSolvents?.PassFailComplete ?? PassFailComplete.NoResult;
        RenderPassFailBox(page, xpos, ypos, boxWidth, "Residual Solvents", status);
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Mycotoxins (from PEST_MYCO assay, look at specific analytes)
        var mycotoxins = sampleAssays.FirstOrDefault(sa =>
            sa.Assay?.Slug?.Contains("MYCO", StringComparison.OrdinalIgnoreCase) == true);
        status = mycotoxins?.PassFailComplete ?? PassFailComplete.NoResult;
        RenderPassFailBox(page, xpos, ypos, boxWidth, "Mycotoxins", status);
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Microbials
        var microbials = sampleAssays.FirstOrDefault(sa => sa.Assay?.Slug == "MICRO");
        status = microbials?.PassFailComplete ?? PassFailComplete.NoResult;
        RenderPassFailBox(page, xpos, ypos, boxWidth, "Microbials", status);
        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);

        // Moisture Content
        RenderMoistureBox(page, sampleGraph, startXpos, boxWidth, horizontalCount, spacing, ref xpos, ref ypos, ref currentBox);

        // Water Activity
        RenderWaterActivityBox(page, sampleGraph, startXpos, boxWidth, horizontalCount, spacing, ref xpos, ref ypos, ref currentBox);

        // Foreign Matter
        RenderForeignMatterBox(page, sampleGraph, startXpos, boxWidth, horizontalCount, spacing, ref xpos, ref ypos, ref currentBox);
    }

    private void RenderMoistureBox(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int startXpos,
        int boxWidth,
        int horizontalCount,
        int spacing,
        ref int xpos,
        ref int ypos,
        ref int currentBox)
    {
        var moistureAssay = sampleGraph.SampleAssays
            .FirstOrDefault(sa => sa.Assay?.Slug == "MC");

        if (moistureAssay == null)
        {
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Moisture", null, PassFailComplete.NoResult, "%");
        }
        else
        {
            var result = moistureAssay.SampleAnalyteReportableResults?
                .FirstOrDefault(r => r.Active && !r.Deleted);

            if (result?.AverageResult != null)
            {
                var value = result.AverageResult > 0.000001
                    ? result.AverageResult.Value.ToString("F2")
                    : "ND";
                RenderSampleValueBox(page, xpos, ypos, boxWidth, "Moisture", value,
                    moistureAssay.PassFailComplete, "%", null);
            }
            else
            {
                RenderSampleValueBox(page, xpos, ypos, boxWidth, "Moisture", null, PassFailComplete.NoResult, "%");
            }
        }

        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
    }

    private void RenderWaterActivityBox(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int startXpos,
        int boxWidth,
        int horizontalCount,
        int spacing,
        ref int xpos,
        ref int ypos,
        ref int currentBox)
    {
        var waAssay = sampleGraph.SampleAssays
            .FirstOrDefault(sa => sa.Assay?.Slug == "WA");

        if (waAssay == null)
        {
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Water Activity", null, PassFailComplete.NoResult, " aw");
        }
        else
        {
            var result = waAssay.SampleAnalyteReportableResults?
                .FirstOrDefault(r => r.Active && !r.Deleted);

            if (result?.AverageResult != null)
            {
                var value = result.AverageResult > 0.000001
                    ? result.AverageResult.Value.ToString("F3")
                    : "ND";
                RenderSampleValueBox(page, xpos, ypos, boxWidth, "Water Activity", value,
                    waAssay.PassFailComplete, " aw", null);
            }
            else
            {
                RenderSampleValueBox(page, xpos, ypos, boxWidth, "Water Activity", null, PassFailComplete.NoResult, " aw");
            }
        }

        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
    }

    private void RenderForeignMatterBox(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int startXpos,
        int boxWidth,
        int horizontalCount,
        int spacing,
        ref int xpos,
        ref int ypos,
        ref int currentBox)
    {
        var fmAssay = sampleGraph.SampleAssays
            .FirstOrDefault(sa => sa.Assay?.Slug == "FM");

        if (fmAssay == null)
        {
            RenderSampleValueBox(page, xpos, ypos, boxWidth, "Foreign Matter", null, PassFailComplete.NoResult, "");
        }
        else
        {
            var result = fmAssay.SampleAnalyteReportableResults?
                .FirstOrDefault(r => r.Active && !r.Deleted);

            if (result?.AverageResult != null)
            {
                var value = result.AverageResult > 0.000001 ? "Yes" : "ND";
                RenderSampleValueBox(page, xpos, ypos, boxWidth, "Foreign Matter", value,
                    PassFailComplete.Complete, "", null);
            }
            else
            {
                RenderSampleValueBox(page, xpos, ypos, boxWidth, "Foreign Matter", null, PassFailComplete.NoResult, "");
            }
        }

        XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
    }

    /// <summary>
    /// Renders a two-value box (used for cannabinoid totals with THC and CBD values)
    /// </summary>
    protected virtual void RenderTwoValueBox(
        RadFixedPage page,
        int xpos,
        int ypos,
        int boxWidth,
        string testName,
        string value1,
        string value2,
        PassFailComplete passFailComplete,
        string units)
    {
        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(xpos, ypos);
        editor.Position = pos;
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
        firstBlock.TextProperties.FontSize = 9;
        firstBlock.TextProperties.Font = FontsRepository.HelveticaBold;

        var firstBlockText = (passFailComplete == PassFailComplete.Complete)
            ? value1
            : _panelReporter.FromPassFailComplete(passFailComplete);

        firstBlock.GraphicProperties.FillColor = GetStatusColor(passFailComplete);
        firstBlock.InsertText(firstBlockText);

        var secondRow = table.Rows.AddTableRow();
        var secondCell = secondRow.Cells.AddTableCell();
        secondCell.PreferredWidth = boxWidth;
        secondCell.Padding = new Thickness(0, 1, 0, 1);

        var secondBlock = secondCell.Blocks.AddBlock();
        secondBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        secondBlock.GraphicProperties.FillColor = CoAColors.Black;
        secondBlock.VerticalAlignment = VerticalAlignment.Center;
        secondBlock.HorizontalAlignment = HorizontalAlignment.Center;
        secondBlock.TextProperties.FontSize = 8;
        secondBlock.TextProperties.Font = FontsRepository.HelveticaBold;

        var secondBlockText = passFailComplete == PassFailComplete.Complete ? value2 : " ";
        secondBlock.InsertText(secondBlockText);

        var thirdRow = table.Rows.AddTableRow();
        var thirdCell = thirdRow.Cells.AddTableCell();
        thirdCell.PreferredWidth = boxWidth;
        thirdCell.Padding = new Thickness(0, 5, 0, 0);

        var thirdBlock = thirdCell.Blocks.AddBlock();
        thirdBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        thirdBlock.GraphicProperties.FillColor = CoAColors.Black;
        thirdBlock.VerticalAlignment = VerticalAlignment.Center;
        thirdBlock.HorizontalAlignment = HorizontalAlignment.Center;
        thirdBlock.TextProperties.FontSize = 9;
        thirdBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        thirdBlock.TextProperties.CharacterSpacing = .5;
        thirdBlock.InsertText(testName);

        editor.DrawTable(table);
    }
}
