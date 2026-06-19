using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Tables;
using Telerik.Windows.Documents.Fixed.Model.Fonts;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Renders client information section on the CoA
/// Positioned in top-right area of the page
/// Adapted from LIMS5000 to work with ISampleReportGraph
/// </summary>
public class CoAClientReporter
{
    protected int Left { get; set; } = 490;
    protected int Top { get; set; } = 74;

    public virtual void Render(RadFixedPage page, ISampleReportGraph sampleGraph)
    {
        var editor = new FixedContentEditor(page);

        var pos = new SimplePosition();
        pos.Translate(Left, Top);
        editor.Position = pos;

        var table = CoAHelper.TableCreateWithoutBorders();

        AddRow(table, "Prepared For:", sampleGraph.ClientName ?? "");
        AddRow(table, "", sampleGraph.ClientAddress1 ?? "");
        AddRow(table, "", $"{sampleGraph.ClientCity ?? ""}, {sampleGraph.ClientStateAbbreviation ?? ""} {sampleGraph.ClientPostalCode ?? ""}");
        AddRow(table, "", sampleGraph.ClientEmail ?? "");
        AddRow(table, "", sampleGraph.ClientPhone ?? "");
        AddRow(table, "", $"License: {sampleGraph.ClientLicenseNumber ?? ""}");

        editor.DrawTable(table);
    }

    protected virtual void AddRow(Table table, string leftText, string rightText)
    {
        var row = table.Rows.AddTableRow();
        AddCell(row, leftText);
        AddCell(row, rightText);
    }

    protected virtual void AddCell(TableRow row, string text)
    {
        var cell = row.Cells.AddTableCell();
        AddBlock(cell, text ?? string.Empty);
    }

    protected virtual Block AddBlock(TableCell cell, string text)
    {
        var block = cell.Blocks.AddBlock();
        block.TextProperties.FontSize = 10;
        block.TextProperties.Font = FontsRepository.HelveticaBold;
        block.TextProperties.CharacterSpacing = 1;
        block.InsertText(text ?? string.Empty);
        return block;
    }
}
