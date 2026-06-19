using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model.ColorSpaces;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Editing.Tables;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Base class for table rendering in CoA reports
/// </summary>
public class TableReporter
{
    /// <summary>
    /// Adds a cell to a table row with specified formatting
    /// </summary>
    public virtual void AddCell(
        TableRow row,
        string text,
        string? superscript,
        int width,
        bool leftJustified = false,
        PanelTextStyle panelTextStyle = PanelTextStyle.Normal,
        bool greyBorder = true,
        int padding = 1,
        int fontSize = 9,
        RgbColor? bottomBorderColor = null,
        RgbColor? textColor = null)
    {
        var bottomBorder = greyBorder
            ? new Border(.2, CoAColors.LightGrey)
            : new Border(.2, CoAColors.Black);

        if (bottomBorderColor != null)
            bottomBorder = new Border(.2, bottomBorderColor);

        var noBorder = new Border(BorderStyle.None);
        var cell = row.Cells.AddTableCell();
        cell.Borders = new TableCellBorders(noBorder, noBorder, noBorder, bottomBorder);
        cell.PreferredWidth = width;
        cell.Padding = new Thickness(0, padding, 0, padding);

        var block = cell.Blocks.AddBlock();
        block.TextProperties.FontSize = fontSize;
        block.TextProperties.Font = panelTextStyle == PanelTextStyle.Bold
            ? FontsRepository.HelveticaBold
            : FontsRepository.Helvetica;
        block.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        block.GraphicProperties.FillColor = textColor ?? (panelTextStyle == PanelTextStyle.Grey
            ? CoAColors.Grey
            : CoAColors.Black);
        block.HorizontalAlignment = leftJustified
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Right;

        block.InsertText(text ?? string.Empty);

        if (text is null || superscript is null) return;
        block.TextProperties.BaselineAlignment = BaselineAlignment.Superscript;
        block.InsertText(superscript);
    }

    /// <summary>
    /// Adds a status cell with appropriate coloring (red for failed, black for passed)
    /// </summary>
    public virtual void AddStatusCell(
        TableRow row,
        string text,
        int width,
        bool leftJustified = false,
        PanelTextStyle panelTextStyle = PanelTextStyle.Normal,
        bool greyBorder = true,
        int padding = 1,
        int fontSize = 9,
        RgbColor? bottomBorderColor = null)
    {
        bool isFailed = IsFailed(text);
        panelTextStyle = isFailed ? PanelTextStyle.Bold : panelTextStyle;
        AddCell(row, text, null, width, leftJustified, panelTextStyle, greyBorder, padding, fontSize,
            bottomBorderColor, textColor: StatusColor(isFailed));
    }

    /// <summary>
    /// Converts value to "ND" (Non-Detectable) if below threshold
    /// </summary>
    public virtual string DetectableNonDetectable(string? value)
    {
        if (value is null || value.Contains(">")) return value ?? string.Empty;
        if (!double.TryParse(value, out var resultP)) return value;
        var notDetectable = resultP <= .000000000001D;
        return notDetectable ? "ND" : value;
    }

    private bool IsFailed(string? value)
    {
        return value?.ToLower() == "failed" || value?.ToLower() == "fail";
    }

    private RgbColor StatusColor(bool isFailed)
    {
        return isFailed ? CoAColors.Red : CoAColors.Black;
    }
}
