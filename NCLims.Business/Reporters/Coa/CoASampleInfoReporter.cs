using System;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Tables;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Renders sample information section on the CoA
/// Includes METRC ID header and two-column sample info table
/// Adapted from LIMS5000 to work with ISampleReportGraph
/// </summary>
public class CoASampleInfoReporter
{
    protected int Left { get; set; } = 62;
    protected int RegionWidth { get; set; } = 710;
    protected int TopMetricId { get; set; } = 135;
    protected int TopSampleInfo { get; set; } = 162;

    public virtual void Render(RadFixedPage page, ISampleReportGraph sampleGraph)
    {
        RenderMetrcId(page, sampleGraph);
        RenderSampleInfo(page, sampleGraph, 500);
    }

    protected virtual void RenderMetrcId(RadFixedPage page, ISampleReportGraph sampleGraph)
    {
        var editor = new FixedContentEditor(page);
        editor.TextProperties.FontSize = 14;
        editor.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        editor.TextProperties.Font = FontsRepository.HelveticaBold;

        var pos = new SimplePosition();
        pos.Translate(Left, TopMetricId);
        editor.Position = pos;

        editor.DrawText($"METRC ID: {sampleGraph.MetrcTag ?? "N/A"}");
    }

    protected virtual void RenderSampleInfo(RadFixedPage page, ISampleReportGraph sampleGraph, int sourceHarvestLength)
    {
        var editor = new FixedContentEditor(page);
        editor.TextProperties.FontSize = 11;
        editor.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        editor.TextProperties.Font = FontsRepository.HelveticaBold;

        var pos = new SimplePosition();
        pos.Translate(Left, TopSampleInfo);
        editor.Position = pos;

        var table = CoAHelper.TableCreate();
        table.DefaultCellProperties.Padding = new Thickness(0, 6, 5, 6);
        table.DefaultCellProperties.Borders = new TableCellBorders(
            CoAHelper.BorderNone,
            CoAHelper.BorderNone,
            CoAHelper.BorderNone,
            new Border(1, CoAColors.Grey));

        // Row 1: Report Created / CC ID
        AddRow(table,
            $"Report Created:  {DateTime.Now:d}",
            $"CC ID:  {sampleGraph.ConfidentCannabisId ?? "N/A"}");

        // Row 2: Sample Received / LIMS ID
        AddRow(table,
            $"Sample Received:  {sampleGraph.ReceivedDate?.Date.ToString("d") ?? "N/A"}",
            $"LIMS ID:  {sampleGraph.SampleIdDisplay}");

        // Row 3: Item / METRC Batch
        AddRow(table,
            $"Item:  {sampleGraph.ProductName}",
            $"METRC Batch:  {sampleGraph.MetrcBatch ?? "N/A"}");

        // Row 4: Strain / Product Category
        AddRow(table,
            $"Strain:  {sampleGraph.Strain ?? "N/A"}",
            $"Product Category:  {sampleGraph.ItemCategoryName ?? "N/A"}");

        editor.DrawTable(table);
    }

    protected virtual void AddRow(Table table, string leftText, string rightText, string? fullText = null)
    {
        var row = table.Rows.AddTableRow();
        if (!string.IsNullOrEmpty(fullText))
        {
            AddCell(row, fullText, RegionWidth, colspan: 2);
        }
        else
        {
            AddCell(row, leftText, RegionWidth / 2);
            AddCell(row, rightText, RegionWidth / 2);
        }
    }

    protected virtual void AddCell(TableRow row, string text, double? width = null, int? colspan = null)
    {
        var cell = row.Cells.AddTableCell();
        cell.PreferredWidth = width;
        if (colspan.HasValue)
            cell.ColumnSpan = colspan.Value;
        AddBlock(cell, text);
    }

    protected virtual void AddBlock(TableCell cell, string text)
    {
        var block = cell.Blocks.AddBlock();
        block.TextProperties.FontSize = 11;
        block.TextProperties.Font = FontsRepository.HelveticaBold;
        block.TextProperties.RenderingMode = RenderingMode.Fill;
        block.InsertText(text ?? string.Empty);
    }
}
