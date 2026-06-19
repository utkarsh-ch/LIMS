using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NCLims.Business.FileStorage;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.Windows.Documents.Fixed.FormatProviders.Pdf;
using Telerik.Windows.Documents.Fixed.Model;

namespace NCLims.Business.Reporters.Coa.Michigan;

/// <summary>
/// Michigan-specific CoA reporter with chemical residue consolidation and plant/non-plant variants
/// Adapted from LIMS5000 to work with SampleAssay instead of SamplePanel
/// </summary>
public class MICoAReporter : CoAReporter
{
    // Chemical residue assay slugs that should be consolidated onto one page
    private static readonly string[] ChemicalResidueAssaySlugs = { "CRGC", "CRLC", "CRLC1", "CRLC2" };

    private bool _hasRenderedChemicalResidue;

    /// <summary>
    /// Factory method to create a Michigan CoA reporter with all dependencies
    /// </summary>
    public static MICoAReporter Create(IFileStorageService fileStorageService, bool isPlant = true)
    {
        var panelReporter = new MIPanelReporter();
        var tableReporter = new TableReporter();
        var limitTableReporter = new LimitTableReporter(tableReporter);
        var nonLimitTableReporter = new NonLimitTableReporter(tableReporter);

        var clientReporter = new MICoAClientReporter();
        var sampleInfoReporter = new MICoASampleInfoReporter();
        var disclaimerReporter = new MICoAResearchAndDevelopmentDisclaimer();

        var pageReporter = new MICoAPageReporter(clientReporter, disclaimerReporter, sampleInfoReporter, panelReporter);
        var summaryReporter = new MICoAPanelSummaryReporter(panelReporter);

        return new MICoAReporter(
            pageReporter,
            panelReporter,
            summaryReporter,
            limitTableReporter,
            nonLimitTableReporter,
            isPlant);
    }

    private readonly bool _isPlant;

    public MICoAReporter(
        MICoAPageReporter pageReporter,
        PanelReporter panelReporter,
        MICoAPanelSummaryReporter summaryReporter,
        LimitTableReporter limitTableReporter,
        NonLimitTableReporter nonLimitTableReporter,
        bool isPlant = true)
        : base(pageReporter, panelReporter, summaryReporter, limitTableReporter, nonLimitTableReporter)
    {
        _isPlant = isPlant;
    }

    /// <summary>
    /// Generates a CoA PDF with Michigan-specific handling (chemical residue consolidation)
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
            _hasRenderedChemicalResidue = false;
            var reportableAssays = assaysToReport.ToList();
            if (!reportableAssays.Any())
                return Array.Empty<byte>();

            var provider = new PdfFormatProvider();
            var doc = provider.Import(pdfTemplateStream);

            // Check for cannabinoid assay
            var cannabinoidAssay = reportableAssays.FirstOrDefault(a =>
                a.Assay?.Slug?.StartsWith(SLUG_POTENCY, StringComparison.OrdinalIgnoreCase) == true);
            var hasCannabinoid = cannabinoidAssay != null;

            // Calculate pages (chemical residue panels consolidated to 1)
            var assaysForPages = reportableAssays.ToList();
            var totalPages = CalculateNumberOfPages(assaysForPages, hasCannabinoid);

            if (doc.Pages.Count < totalPages)
            {
                throw new InvalidOperationException(
                    $"PDF template has only {doc.Pages.Count} pages but {totalPages} are needed.");
            }

            var currentPageIndex = 0;

            // Page 1: Cannabinoid or Summary
            if (hasCannabinoid)
            {
                var page = doc.Pages[currentPageIndex++];
                _pageReporter.RenderPageHeadings(page, sampleGraph, currentPageIndex, totalPages);
                RenderCannabinoidPanel(page, cannabinoidAssay, sampleGraph);
                _pageReporter.RenderPageFooter(page, cannabinoidAssay);

                // Remove cannabinoid from remaining assays
                assaysForPages = assaysForPages.Where(a => a != cannabinoidAssay).ToList();
            }
            else
            {
                // Render summary page
                var page = doc.Pages[currentPageIndex++];
                _pageReporter.RenderPageHeadings(page, sampleGraph, currentPageIndex, totalPages);
                _panelSummaryReporter.RenderSummaryPage(page, sampleGraph);
                _pageReporter.RenderPageFooter(page, null);
            }

            // Remaining pages
            foreach (var assay in assaysForPages.OrderBy(a => a.Assay?.Name))
            {
                // Skip chemical residue panels if already rendered
                if (IsChemicalResidue(assay) && _hasRenderedChemicalResidue)
                    continue;

                var page = doc.Pages[currentPageIndex++];
                _pageReporter.RenderPageHeadings(page, sampleGraph, currentPageIndex, totalPages);
                RenderPanel(page, assay, sampleGraph, assaysForPages);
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
            throw new InvalidOperationException($"Failed to generate Michigan CoA PDF: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Renders cannabinoid panel with Michigan-specific formatting (plant vs non-plant)
    /// </summary>
    protected virtual void RenderCannabinoidPanel(RadFixedPage page, SampleAssay assay, ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Cannabinoid Profile";

        _panelReporter.RenderPanelHeader(page, assayName, null, null, null, null);

        // Render summary boxes first
        _panelSummaryReporter.RenderSummaryPage(page, sampleGraph);

        // For Michigan, cannabinoids use different units based on plant vs non-plant
        var results = assay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        var units = _isPlant ? "%" : "mg/g";
        var significantDigits = 2;

        // Render cannabinoid table below summary
        _nonLimitTableReporter.Render(
            page,
            _panelReporter.TableX,
            _panelReporter.TableY + 200, // Offset below summary boxes
            _panelReporter.TableWidth,
            results,
            units,
            significantDigits,
            null,
            sortByValue: false);
    }

    /// <summary>
    /// Routes to the appropriate panel renderer based on assay type
    /// </summary>
    protected virtual void RenderPanel(
        RadFixedPage page,
        SampleAssay assay,
        ISampleReportGraph sampleGraph,
        List<SampleAssay> allAssays)
    {
        var slug = assay.Assay?.Slug?.ToUpperInvariant() ?? "";

        if (IsChemicalResidue(assay))
        {
            // Render all chemical residue panels consolidated
            RenderChemicalResiduePanel(page, allAssays, sampleGraph);
            _hasRenderedChemicalResidue = true;
        }
        else if (IsTerpenesAssay(slug))
        {
            RenderNonLimitPanel(page, assay, sampleGraph);
        }
        else
        {
            RenderLimitPanel(page, assay, sampleGraph);
        }
    }

    /// <summary>
    /// Renders chemical residue panels consolidated onto one page
    /// </summary>
    protected virtual void RenderChemicalResiduePanel(
        RadFixedPage page,
        List<SampleAssay> allAssays,
        ISampleReportGraph sampleGraph)
    {
        _panelReporter.RenderPanelHeader(page, "Chemical Residue", null, null, null, null);

        // Get all chemical residue assays
        var chemicalResidueAssays = GetChemicalResidueAssays(allAssays);

        // Combine all results from all chemical residue panels
        var allResults = chemicalResidueAssays
            .SelectMany(a => a.SampleAnalyteReportableResults ?? Enumerable.Empty<SampleAnalyteReportableResult>())
            .Where(r => r.Active && !r.Deleted)
            .ToList();

        if (allResults.Any())
        {
            _limitTableReporter.Render(
                page,
                _panelReporter.TableX,
                _panelReporter.TableY,
                _panelReporter.TableWidth,
                allResults,
                sampleGraph.StateLimitName,
                "µg/g",
                3,
                null,
                allowPartialAnalytes: true);
        }

        var notesPosY = _panelReporter.PanelWellY + 425;
        _panelReporter.RenderNotes(page, null, _panelReporter.PanelWellX, notesPosY);
    }

    /// <summary>
    /// Renders a limit-based panel
    /// </summary>
    protected virtual void RenderLimitPanel(RadFixedPage page, SampleAssay assay, ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Unknown Assay";

        _panelReporter.RenderPanelHeader(page, assayName, null, null, null, null);

        _limitTableReporter.Render(page, _panelReporter.TableX, _panelReporter.TableY, _panelReporter.TableWidth,
            assay, sampleGraph);

        var notesPosY = _panelReporter.PanelWellY + 425;
        _panelReporter.RenderNotes(page, null, _panelReporter.PanelWellX, notesPosY);
    }

    /// <summary>
    /// Renders a non-limit panel (terpenes)
    /// </summary>
    protected virtual void RenderNonLimitPanel(RadFixedPage page, SampleAssay assay, ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Unknown Assay";

        _panelReporter.RenderPanelHeader(page, assayName, null, null, null, null);

        var results = assay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        var units = _isPlant ? "%" : "mg/g";
        var significantDigits = 3;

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
    /// Calculates number of pages needed (consolidates chemical residue panels)
    /// </summary>
    protected virtual int CalculateNumberOfPages(List<SampleAssay> reportableAssays, bool hasCannabinoid)
    {
        var totalPages = reportableAssays.Count;

        // Chemical residue panels are consolidated to 1 page
        var chemicalResidueCount = GetChemicalResidueAssays(reportableAssays).Count;
        if (chemicalResidueCount > 1)
        {
            totalPages -= (chemicalResidueCount - 1);
        }

        // If no cannabinoid, add summary page
        if (!hasCannabinoid)
        {
            totalPages += 1;
        }

        return totalPages;
    }

    private List<SampleAssay> GetChemicalResidueAssays(IEnumerable<SampleAssay> assays)
    {
        return assays
            .Where(a => ChemicalResidueAssaySlugs.Contains(a.Assay?.Slug?.ToUpperInvariant()))
            .ToList();
    }

    private bool IsChemicalResidue(SampleAssay assay)
    {
        return ChemicalResidueAssaySlugs.Contains(assay.Assay?.Slug?.ToUpperInvariant());
    }
}
