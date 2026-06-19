using System;
using System.Linq;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Renders the Research and Development disclaimer banner on CoA pages
/// Adapted from LIMS5000 to work with ISampleReportGraph
/// </summary>
public class CoAResearchAndDevelopmentDisclaimer
{
    protected int Height { get; set; } = 30;
    protected int Left { get; set; } = 433;
    protected int Top { get; set; } = 44;
    protected int Width { get; set; } = 346;

    public const string ResearchAndDevelopmentDisclaimer = "For research and development only. Not for sale.";

    /// <summary>
    /// Renders the R&D disclaimer if the sample has R&D test category
    /// </summary>
    public virtual void Render(RadFixedPage page, ISampleReportGraph sampleGraph)
    {
        // Check if any assay has a Research/Development test category
        var hasRnDCategory = sampleGraph.SampleAssays
            .Any(sa => sa.TestCategory?.Name?.Contains("Research", StringComparison.OrdinalIgnoreCase) == true ||
                       sa.TestCategory?.Name?.Contains("Development", StringComparison.OrdinalIgnoreCase) == true);

        if (!hasRnDCategory) return;

        RenderDisclaimer(page);
    }

    /// <summary>
    /// Renders the disclaimer banner directly
    /// </summary>
    public virtual void RenderDisclaimer(RadFixedPage page)
    {
        var editor = new FixedContentEditor(page);

        CoAHelper.BlotRectangle(editor, Left, Top, Width, Height, CoAColors.MutedGreen);

        editor = new FixedContentEditor(page);
        var pos = new SimplePosition();

        pos.Translate(Left + 8, Top + 8);
        editor.Position = pos;
        var notesBlock = new Block();
        notesBlock.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        notesBlock.TextProperties.Font = FontsRepository.HelveticaBold;
        notesBlock.TextProperties.FontSize = 13;
        notesBlock.TextProperties.CharacterSpacing = 0.6;
        notesBlock.GraphicProperties.FillColor = CoAColors.Red;
        notesBlock.InsertText(ResearchAndDevelopmentDisclaimer);
        editor.DrawBlock(notesBlock);
    }
}
