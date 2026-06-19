using System;
using NCLims.Models.Enums;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Base class for rendering panel sections in CoA reports
/// </summary>
public class PanelReporter
{
    public readonly int PanelWellX = 48;
    public readonly int PanelWellY = 320;
    public readonly int PanelWellWidth = 722;

    public readonly int TableX;
    public readonly int TableY;
    public readonly int TableWidth;

    public PanelReporter()
    {
        TableX = PanelWellX + 25;
        TableY = PanelWellY + 10;
        TableWidth = PanelWellWidth - (2 * PanelWellX);
    }

    /// <summary>
    /// Renders the panel header with name, method, date, and analyst
    /// </summary>
    public virtual void RenderPanelHeader(
        RadFixedPage page,
        string panelName,
        string? analysisType,
        string? sop,
        DateTime? testDate,
        string? analystName,
        bool panelNameOnly = false)
    {
        var editor = new FixedContentEditor(page);

        const int posX = 50;
        const int posY = 290;

        var pos = new SimplePosition();
        pos.Translate(posX, posY + 2);
        editor.Position = pos;

        var titleBlock = new Block();
        titleBlock.TextProperties.FontSize = 17.5;
        titleBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        titleBlock.TextProperties.Font = FontsRepository.Helvetica;
        titleBlock.TextProperties.CharacterSpacing = 0.6;
        titleBlock.InsertText(panelName);
        editor.DrawBlock(titleBlock);

        var firstFragmentWidth = titleBlock.ActualSize.Width;

        if (!panelNameOnly)
        {
            var methodBlock = new Block();
            methodBlock.TextProperties.FontSize = 15;
            methodBlock.GraphicProperties.FillColor = CoAColors.Grey;
            methodBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
            methodBlock.TextProperties.Font = FontsRepository.Helvetica;
            methodBlock.TextProperties.CharacterSpacing = 0.2;
            methodBlock.TextProperties.BaselineAlignment = BaselineAlignment.Subscript;

            var methodText = analysisType is not null
                ? $"by {analysisType} / {sop} / Date Tested - {testDate?.Date:MM/dd/yyyy}"
                : $"by {sop} / Date Tested - {testDate?.Date:MM/dd/yyyy}";

            methodBlock.InsertText(methodText);

            pos.Translate(posX + firstFragmentWidth + 5, posY + 11);
            editor.Position = pos;

            editor.DrawBlock(methodBlock);
        }

        pos = new SimplePosition();
        pos.Translate(posX, posY + 27);

        editor.Position = pos;
        var lineStart = new Point(0, 0);
        var lineEnd = new Point(722, 0);
        editor.DrawLine(lineStart, lineEnd);
    }

    /// <summary>
    /// Renders a notes section at the specified position
    /// </summary>
    public virtual void RenderNotes(RadFixedPage page, string? notes, int posX = 47, int posY = 700)
    {
        var editor = new FixedContentEditor(page);

        const int width = 722;

        var pos = new SimplePosition();
        pos.Translate(posX + 2, posY - 6);

        var linePosY = posY + 10;
        var startPoint = new Point(posX, linePosY);
        var endPoint = new Point(posX + width, linePosY);
        editor.GraphicProperties.StrokeColor = CoAColors.Grey;
        editor.GraphicProperties.FillColor = CoAColors.Grey;
        editor.GraphicProperties.StrokeThickness = .05;
        editor.DrawLine(startPoint, endPoint);

        editor.Position = pos;
        var titleBlock = new Block();
        titleBlock.TextProperties.FontSize = 13;
        titleBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        titleBlock.TextProperties.Font = FontsRepository.Helvetica;
        titleBlock.TextProperties.CharacterSpacing = 0.6;
        titleBlock.GraphicProperties.FillColor = CoAColors.Grey;
        titleBlock.InsertText("NOTES");
        editor.DrawBlock(titleBlock);

        if (string.IsNullOrWhiteSpace(notes)) return;

        editor = new FixedContentEditor(page);
        pos = new SimplePosition();
        pos.Translate(posX + 2, posY + 14);
        editor.Position = pos;
        var notesBlock = new Block();
        notesBlock.TextProperties.FontSize = 9;
        notesBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        notesBlock.TextProperties.Font = FontsRepository.Helvetica;
        notesBlock.TextProperties.CharacterSpacing = 0.6;
        notesBlock.GraphicProperties.FillColor = CoAColors.Black;
        notesBlock.InsertText(notes);
        editor.DrawBlock(notesBlock, new Size(726, double.PositiveInfinity));
    }

    /// <summary>
    /// Converts PassFailComplete enum to display string
    /// </summary>
    public virtual string FromPassFailComplete(PassFailComplete result)
    {
        return result switch
        {
            PassFailComplete.Complete => "Tested",
            PassFailComplete.Fail => "Fail",
            PassFailComplete.Pass => "Pass",
            PassFailComplete.NoResult => "Not Tested",
            PassFailComplete.MissingResults => "Missing Results",
            PassFailComplete.PartialResults => "Partial Results",
            _ => "Pending" // Handle default/unset value (0) gracefully
        };
    }
}
