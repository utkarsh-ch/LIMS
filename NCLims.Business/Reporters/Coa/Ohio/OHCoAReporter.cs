using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NCLims.Business.FileStorage;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.Windows.Documents.Fixed.FormatProviders.Pdf;
using Telerik.Windows.Documents.Fixed.Model;

namespace NCLims.Business.Reporters.Coa.Ohio;

/// <summary>
/// Ohio-specific CoA reporter with cover page support
/// Adapted from LIMS5000 to work with SampleAssay instead of SamplePanel
/// </summary>
public class OHCoAReporter : CoAReporter
{
    private readonly OHCoACoverPageRenderer _coverPageRenderer;
    private readonly OHCoAPanelSummaryReporter _summaryReporter;

    // Ohio-specific assay slugs
    private static readonly string[] NonSummaryAssaySlugs = { "EA", "NITRO", "SULF", "SEX", "VIR", "PLANTPATH" };

    /// <summary>
    /// Factory method to create an Ohio CoA reporter with all dependencies
    /// </summary>
    public static OHCoAReporter Create(IFileStorageService fileStorageService)
    {
        var panelReporter = new OHPanelReporter();
        var tableReporter = new TableReporter();
        var limitTableReporter = new LimitTableReporter(tableReporter);
        var nonLimitTableReporter = new NonLimitTableReporter(tableReporter);

        var clientReporter = new OHCoAClientReporter();
        var sampleInfoReporter = new OHCoASampleInfoReporter();
        var disclaimerReporter = new OHCoAResearchAndDevelopmentDisclaimer();

        var pageReporter = new OHCoAPageReporter(clientReporter, disclaimerReporter, sampleInfoReporter, panelReporter);
        var summaryReporter = new OHCoAPanelSummaryReporter(panelReporter);
        var coverPageRenderer = new OHCoACoverPageRenderer(summaryReporter, panelReporter, fileStorageService);

        return new OHCoAReporter(
            pageReporter,
            panelReporter,
            summaryReporter,
            limitTableReporter,
            nonLimitTableReporter,
            coverPageRenderer);
    }

    public OHCoAReporter(
        OHCoAPageReporter pageReporter,
        PanelReporter panelReporter,
        OHCoAPanelSummaryReporter summaryReporter,
        LimitTableReporter limitTableReporter,
        NonLimitTableReporter nonLimitTableReporter,
        OHCoACoverPageRenderer coverPageRenderer)
        : base(pageReporter, panelReporter, summaryReporter, limitTableReporter, nonLimitTableReporter)
    {
        _coverPageRenderer = coverPageRenderer ?? throw new ArgumentNullException(nameof(coverPageRenderer));
        _summaryReporter = summaryReporter ?? throw new ArgumentNullException(nameof(summaryReporter));
    }

    /// <summary>
    /// Generates a CoA PDF with Ohio-specific cover page
    /// </summary>
    public override byte[] ProcessCoA(
        ISampleReportGraph sampleGraph,
        Stream pdfTemplateStream,
        IEnumerable<SampleAssay> assaysToReport)
    {
        if (sampleGraph == null) throw new ArgumentNullException(nameof(sampleGraph));
        if (pdfTemplateStream == null) throw new ArgumentNullException(nameof(pdfTemplateStream));
        if (assaysToReport == null) throw new ArgumentNullException(nameof(assaysToReport));

        try
        {
            var reportableAssays = assaysToReport.ToList();
            if (!reportableAssays.Any())
                return Array.Empty<byte>();

            var provider = new PdfFormatProvider();
            var doc = provider.Import(pdfTemplateStream);

            // Check for cannabinoid assay
            var cannabinoidAssay = reportableAssays.FirstOrDefault(a =>
                a.Assay?.Slug?.StartsWith(SLUG_POTENCY, StringComparison.OrdinalIgnoreCase) == true);
            var hasCannabinoid = cannabinoidAssay != null;

            // Check for non-summary assays (special Ohio panels)
            var hasNonSummaryAssays = reportableAssays.Any(a =>
                NonSummaryAssaySlugs.Contains(a.Assay?.Slug?.ToUpperInvariant()));

            // Calculate pages: cover page + 1 per assay (cannabinoid may be on page 2)
            var assaysForPages = reportableAssays.ToList();
            var totalPages = CalculateNumberOfPages(assaysForPages, hasCannabinoid || hasNonSummaryAssays);
            totalPages += 1; // Add cover page

            if (doc.Pages.Count < totalPages)
            {
                throw new InvalidOperationException(
                    $"PDF template has only {doc.Pages.Count} pages but {totalPages} are needed.");
            }

            var currentPageIndex = 0;

            // Page 1: Always render cover page for Ohio
            var coverPage = doc.Pages[currentPageIndex++];
            _pageReporter.RenderPageHeadings(coverPage, sampleGraph, 1, totalPages);
            _coverPageRenderer.RenderCoverPage(coverPage, sampleGraph);
            if (reportableAssays.Any())
            {
                _pageReporter.RenderPageFooter(coverPage, reportableAssays.First());
            }

            // Page 2+: Cannabinoid panel (if present) - without summary boxes (they're on cover page)
            if (hasCannabinoid)
            {
                var page = doc.Pages[currentPageIndex++];
                _pageReporter.RenderPageHeadings(page, sampleGraph, currentPageIndex, totalPages);
                RenderAssayPanel(page, cannabinoidAssay, sampleGraph);
                _pageReporter.RenderPageFooter(page, cannabinoidAssay);

                // Remove cannabinoid from remaining assays
                assaysForPages = assaysForPages.Where(a => a != cannabinoidAssay).ToList();
            }

            // Remaining pages: Other assays
            foreach (var assay in assaysForPages.OrderBy(a => a.Assay?.Name))
            {
                var page = doc.Pages[currentPageIndex++];
                _pageReporter.RenderPageHeadings(page, sampleGraph, currentPageIndex, totalPages);
                RenderPanel(page, assay, sampleGraph);
                _pageReporter.RenderPageFooter(page, assay);
            }

            // Remove unused pages
            var pageCount = doc.Pages.Count;
            for (var i = pageCount - 1; i >= currentPageIndex; i--)
                doc.Pages.RemoveAt(i);

            using var ms = new MemoryStream();
            provider.Export(doc, ms);
            return ms.ToArray();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate Ohio CoA PDF: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Routes to the appropriate panel renderer based on assay type
    /// </summary>
    protected virtual void RenderPanel(RadFixedPage page, SampleAssay assay, ISampleReportGraph sampleGraph)
    {
        var slug = assay.Assay?.Slug?.ToUpperInvariant() ?? "";

        // Route based on assay slug
        if (IsTerpenesAssay(slug))
        {
            RenderNonLimitPanel(page, assay, sampleGraph);
        }
        else
        {
            RenderLimitPanel(page, assay, sampleGraph);
        }
    }

    /// <summary>
    /// Renders a limit-based panel (pesticides, heavy metals, etc.)
    /// </summary>
    protected virtual void RenderLimitPanel(RadFixedPage page, SampleAssay assay, ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Unknown Assay";

        _panelReporter.RenderPanelHeader(
            page,
            assayName,
            null, // analysisType
            null, // sop
            null, // testDate
            null);

        _limitTableReporter.Render(page, _panelReporter.TableX, _panelReporter.TableY, _panelReporter.TableWidth,
            assay, sampleGraph);

        var notesPosY = _panelReporter.PanelWellY + 425;
        _panelReporter.RenderNotes(page, null, _panelReporter.PanelWellX, notesPosY);
    }

    /// <summary>
    /// Renders a non-limit panel (terpenes - sorted by value, no pass/fail)
    /// </summary>
    protected virtual void RenderNonLimitPanel(RadFixedPage page, SampleAssay assay, ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Unknown Assay";

        _panelReporter.RenderPanelHeader(
            page,
            assayName,
            null,
            null,
            null,
            null);

        var results = assay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        var units = GetUnitsForAssay(assay.Assay?.Slug ?? "", results.FirstOrDefault());
        var significantDigits = GetSignificantDigitsForAssay(assay.Assay?.Slug ?? "");

        _nonLimitTableReporter.Render(
            page,
            _panelReporter.TableX,
            _panelReporter.TableY,
            _panelReporter.TableWidth,
            results,
            units,
            significantDigits,
            null,
            sortByValue: true);

        var notesPosY = _panelReporter.PanelWellY + 425;
        _panelReporter.RenderNotes(page, null, _panelReporter.PanelWellX, notesPosY);
    }

    /// <summary>
    /// Calculates number of pages needed for Ohio CoA (excluding cover page)
    /// </summary>
    protected virtual int CalculateNumberOfPages(List<SampleAssay> reportableAssays, bool hasCannabinoidOrNonSummary)
    {
        var totalPages = reportableAssays.Count;

        // If no cannabinoid panel, we add a summary page (but Ohio has cover page instead)
        // For Ohio, cover page replaces summary page, so we don't need to add 1 here
        return totalPages;
    }
}
