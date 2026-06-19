using System;
using System.IO;
using System.Reflection;
using NCLims.Models.Lims6000;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Resources;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa.Michigan;

/// <summary>
/// Michigan-specific page reporter with custom positioning and elements
/// </summary>
public class MICoAPageReporter : CoAPageReporter
{
    private readonly MICoAResearchAndDevelopmentDisclaimer? _disclaimerReporter;

    public MICoAPageReporter()
        : base(new MICoAClientReporter(), new MICoASampleInfoReporter())
    {
        _disclaimerReporter = new MICoAResearchAndDevelopmentDisclaimer();
    }

    public MICoAPageReporter(
        MICoAClientReporter clientReporter,
        MICoASampleInfoReporter sampleInfoReporter)
        : base(clientReporter, sampleInfoReporter)
    {
        _disclaimerReporter = new MICoAResearchAndDevelopmentDisclaimer();
    }

    public MICoAPageReporter(
        MICoAClientReporter clientReporter,
        MICoAResearchAndDevelopmentDisclaimer disclaimerReporter,
        MICoASampleInfoReporter sampleInfoReporter,
        MIPanelReporter panelReporter)
        : base(clientReporter, sampleInfoReporter)
    {
        _disclaimerReporter = disclaimerReporter;
    }

    public override void RenderPageHeadings(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int pageNumber,
        int numberOfPages)
    {
        base.RenderPageHeadings(page, sampleGraph, pageNumber, numberOfPages);
        ConfidentCannabisSampleId(page, sampleGraph.ConfidentCannabisId);
        DateApproved(page, DateTime.Today);

        // Render R&D disclaimer if applicable
        _disclaimerReporter?.Render(page, sampleGraph);
    }

    public override void PageNofM(RadFixedPage page, int n, int m, string pageId)
    {
        var posX = 715;
        var posY = 1022;
        var editor = new FixedContentEditor(page);
        editor.TextProperties.FontSize = 10;
        editor.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        editor.TextProperties.Font = FontsRepository.Helvetica;

        CoAHelper.BlotRectangle(editor, posX, posY, 55, 13, CoAColors.White);

        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        editor.DrawText($"Page {n} of {m}");
    }

    /// <summary>
    /// Renders Confident Cannabis sample ID at bottom-left
    /// </summary>
    public void ConfidentCannabisSampleId(RadFixedPage page, string? ccSampleId)
    {
        if (string.IsNullOrEmpty(ccSampleId)) return;

        var posX = 20;
        var posY = 1022;
        var editor = new FixedContentEditor(page);
        editor.TextProperties.FontSize = 10;
        editor.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        editor.TextProperties.Font = FontsRepository.Helvetica;

        CoAHelper.BlotRectangle(editor, posX, posY, 136, 14, CoAColors.White);

        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        editor.DrawText($"{ccSampleId}");
    }

    /// <summary>
    /// Renders date approved
    /// </summary>
    public void DateApproved(RadFixedPage page, DateTime approvedOn)
    {
        var posX = 615;
        var posY = 865;
        var editor = new FixedContentEditor(page);
        editor.TextProperties.FontSize = 10;
        editor.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        editor.TextProperties.Font = FontsRepository.Helvetica;

        CoAHelper.BlotRectangle(editor, posX, posY, 50, 14, CoAColors.White);

        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        editor.DrawText($"{approvedOn.ToShortDateString()}");
    }

    public override void RenderPageFooter(RadFixedPage page, SampleAssay? sampleAssay)
    {
        // Michigan may render accreditation image based on assay
        // For now, base implementation is sufficient
        base.RenderPageFooter(page, sampleAssay);
    }
}
