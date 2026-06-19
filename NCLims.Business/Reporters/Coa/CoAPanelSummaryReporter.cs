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

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Renders the Test Summary page with status boxes for each assay
/// Adapted from LIMS5000 to work with SampleAssay instead of SamplePanel
/// </summary>
public class CoAPanelSummaryReporter
{
    protected readonly PanelReporter _panelReporter;

    public CoAPanelSummaryReporter(PanelReporter panelReporter)
    {
        _panelReporter = panelReporter ?? throw new ArgumentNullException(nameof(panelReporter));
    }

    /// <summary>
    /// Renders the summary page with all assay status boxes
    /// </summary>
    public virtual void RenderSummaryPage(RadFixedPage page, ISampleReportGraph sampleGraph)
    {
        _panelReporter.RenderPanelHeader(page, "Test Summary", null, null, null, null, true);

        var imagePresent = RenderSampleImage(page, 276, 350, sampleGraph);

        if (imagePresent)
            RenderAssayValueBoxes(page, 60, 600, 110, 700, 5, sampleGraph);
        else
            RenderAssayValueBoxes(page, 100, 450, 110, 600, 4, sampleGraph);
    }

    /// <summary>
    /// Renders sample image if available
    /// </summary>
    protected virtual bool RenderSampleImage(RadFixedPage page, int posX, int posY, ISampleReportGraph sampleGraph)
    {
        var imageBytes = sampleGraph.GetSampleImage();
        if (imageBytes == null || imageBytes.Length == 0)
            return false;

        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        using var stream = new System.IO.MemoryStream(imageBytes);
        var imageSource = new Telerik.Windows.Documents.Fixed.Model.Resources.ImageSource(stream);
        editor.DrawImage(imageSource, 259, 210);

        return true;
    }

    /// <summary>
    /// Renders status boxes for all assays
    /// </summary>
    public virtual void RenderAssayValueBoxes(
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
            var assayName = sampleAssay.Assay?.Name ?? "Unknown";
            var passFailComplete = sampleAssay.PassFailComplete;

            RenderPassFailBox(page, xpos, ypos, boxWidth, assayName, passFailComplete);
            XYpos(startXpos, horizontalCount, boxWidth, spacing, ref currentBox, ref xpos, ref ypos);
        }
    }

    /// <summary>
    /// Updates X,Y position for next box (wraps to next row if needed)
    /// </summary>
    protected virtual void XYpos(int startXPos, int horizontalCount, int boxWidth, int spacing, ref int currentBox, ref int xpos, ref int ypos)
    {
        var nextLine = (currentBox % horizontalCount == 0 && currentBox != 0);
        if (nextLine)
        {
            xpos = startXPos;
            ypos += 75;
        }
        else
        {
            xpos += (boxWidth + spacing);
        }

        currentBox++;
    }

    /// <summary>
    /// Renders a simple pass/fail status box
    /// </summary>
    protected virtual void RenderPassFailBox(RadFixedPage page, int xpos, int ypos, int boxWidth, string testName, PassFailComplete passFailComplete)
    {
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

        // Row 1: Status text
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

        var statusText = _panelReporter.FromPassFailComplete(passFailComplete);
        firstBlock.GraphicProperties.FillColor = GetStatusColor(passFailComplete);
        firstBlock.InsertText(statusText);

        // Row 2: Spacer
        var secondRow = table.Rows.AddTableRow();
        var secondCell = secondRow.Cells.AddTableCell();
        secondCell.PreferredWidth = boxWidth;
        secondCell.Padding = new Thickness(0, 1, 0, 1);

        var secondBlock = secondCell.Blocks.AddBlock();
        secondBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        secondBlock.GraphicProperties.FillColor = CoAColors.Black;
        secondBlock.VerticalAlignment = VerticalAlignment.Center;
        secondBlock.HorizontalAlignment = HorizontalAlignment.Center;
        secondBlock.TextProperties.FontSize = 10;
        secondBlock.TextProperties.Font = FontsRepository.Helvetica;
        secondBlock.InsertText(" ");

        // Row 3: Test name
        var thirdRow = table.Rows.AddTableRow();
        var thirdCell = thirdRow.Cells.AddTableCell();
        thirdCell.PreferredWidth = boxWidth;
        thirdCell.Padding = new Thickness(2, 5, 2, 0);

        var thirdBlock = thirdCell.Blocks.AddBlock();
        thirdBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        thirdBlock.GraphicProperties.FillColor = CoAColors.Black;
        thirdBlock.VerticalAlignment = VerticalAlignment.Center;
        thirdBlock.HorizontalAlignment = HorizontalAlignment.Center;
        // Use smaller font for longer names to prevent overflow
        var fontSize = testName.Length > 15 ? 7 : (testName.Length > 12 ? 8 : 9);
        thirdBlock.TextProperties.FontSize = fontSize;
        thirdBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        thirdBlock.TextProperties.CharacterSpacing = .3;
        thirdBlock.InsertText(testName);

        editor.DrawTable(table);
    }

    /// <summary>
    /// Renders a box with a value (for Terpenes, Water Activity, etc.)
    /// </summary>
    protected virtual void RenderSampleValueBox(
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

        var tested = !string.IsNullOrWhiteSpace(value);

        var table = CoAHelper.TableCreateWithoutBorders();

        // Row 1: Status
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

        var statusText = _panelReporter.FromPassFailComplete(passFailComplete);
        firstBlock.GraphicProperties.FillColor = GetStatusColor(passFailComplete);
        firstBlock.InsertText(statusText);

        // Row 2: Date (optional)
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

        var dateText = testDate is null ? " " : $"{testDate?.Date:MM/dd/yyyy}";
        secondBlock.InsertText(dateText);

        // Row 3: Value
        var thirdRow = table.Rows.AddTableRow();
        var thirdCell = thirdRow.Cells.AddTableCell();
        thirdCell.PreferredWidth = 100;
        thirdCell.Padding = new Thickness(0, 1, 0, 0);

        var thirdBlock = thirdCell.Blocks.AddBlock();
        thirdBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        thirdBlock.GraphicProperties.FillColor = CoAColors.Black;
        thirdBlock.VerticalAlignment = VerticalAlignment.Center;
        thirdBlock.HorizontalAlignment = HorizontalAlignment.Center;
        thirdBlock.TextProperties.FontSize = 8;
        thirdBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        thirdBlock.TextProperties.CharacterSpacing = .5;

        var valueText = tested ? $"{value}{units}" : "   ";
        thirdBlock.InsertText(valueText);

        // Row 4: Test name
        var fourthRow = table.Rows.AddTableRow();
        var fourthCell = fourthRow.Cells.AddTableCell();
        fourthCell.PreferredWidth = 100;
        fourthCell.Padding = new Thickness(0, 2, 0, 0);

        var fourthBlock = fourthCell.Blocks.AddBlock();
        fourthBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        fourthBlock.GraphicProperties.FillColor = RgbColors.Black;
        fourthBlock.VerticalAlignment = VerticalAlignment.Center;
        fourthBlock.HorizontalAlignment = HorizontalAlignment.Center;
        fourthBlock.TextProperties.FontSize = 8.5;
        fourthBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        fourthBlock.TextProperties.CharacterSpacing = .5;
        fourthBlock.InsertText(testName);

        editor.DrawTable(table);
    }

    /// <summary>
    /// Gets the color for a status (red for Fail, black for others)
    /// </summary>
    protected RgbColor GetStatusColor(PassFailComplete passFailComplete)
    {
        return _panelReporter.FromPassFailComplete(passFailComplete) == "Fail" ? CoAColors.Red : CoAColors.Black;
    }
}
