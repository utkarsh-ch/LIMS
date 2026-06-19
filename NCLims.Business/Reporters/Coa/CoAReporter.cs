using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NCLims.Business.FileStorage;
using NCLims.Business.Reporters.Coa.Michigan;
using NCLims.Business.Reporters.Coa.Ohio;
using NCLims.Models;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.FormatProviders.Pdf;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Fonts;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Main Certificate of Analysis reporter that orchestrates PDF generation using templates
/// </summary>
public class CoAReporter
{
    // Assay slug constants (matching SlugConstants.Assays)
    protected const string SLUG_POTENCY = "POT";
    protected const string SLUG_TERPENES = "TERPS";
    protected const string SLUG_MICROBIALS = "MICRO";
    protected const string SLUG_MOISTURE = "MC";
    protected const string SLUG_WATER_ACTIVITY = "WA";
    protected const string SLUG_FOREIGN_MATTER = "FM";
    protected const string SLUG_HEAVY_METALS = "HM";
    protected const string SLUG_PESTICIDES = "PEST";
    protected const string SLUG_RESIDUAL_SOLVENTS = "RSA";

    protected readonly CoAPageReporter _pageReporter;
    protected readonly PanelReporter _panelReporter;
    protected readonly CoAPanelSummaryReporter _panelSummaryReporter;
    protected readonly LimitTableReporter _limitTableReporter;
    protected readonly NonLimitTableReporter _nonLimitTableReporter;

    public CoAReporter(
        CoAPageReporter pageReporter,
        PanelReporter panelReporter,
        CoAPanelSummaryReporter panelSummaryReporter,
        LimitTableReporter limitTableReporter,
        NonLimitTableReporter nonLimitTableReporter)
    {
        _pageReporter = pageReporter ?? throw new ArgumentNullException(nameof(pageReporter));
        _panelReporter = panelReporter ?? throw new ArgumentNullException(nameof(panelReporter));
        _panelSummaryReporter = panelSummaryReporter ?? throw new ArgumentNullException(nameof(panelSummaryReporter));
        _limitTableReporter = limitTableReporter ?? throw new ArgumentNullException(nameof(limitTableReporter));
        _nonLimitTableReporter = nonLimitTableReporter ?? throw new ArgumentNullException(nameof(nonLimitTableReporter));
    }

    /// <summary>
    /// Creates a CoAReporter with default dependencies (Ohio)
    /// </summary>
    public static CoAReporter Create()
    {
        return Create("OH", null);
    }

    /// <summary>
    /// Creates a state-specific CoAReporter
    /// </summary>
    public static CoAReporter Create(string stateAbbreviation)
    {
        return Create(stateAbbreviation, null);
    }

    /// <summary>
    /// Creates a state-specific CoAReporter with file storage service
    /// This is the recommended factory method for full functionality
    /// </summary>
    public static CoAReporter Create(string stateAbbreviation, IFileStorageService? fileStorageService, bool isPlant = true)
    {
        return stateAbbreviation?.ToUpperInvariant() switch
        {
            "MI" => fileStorageService != null
                ? MICoAReporter.Create(fileStorageService, isPlant)
                : CreateMichiganReporterBasic(),
            "OH" => fileStorageService != null
                ? OHCoAReporter.Create(fileStorageService)
                : CreateOhioReporterBasic(),
            _ => fileStorageService != null
                ? OHCoAReporter.Create(fileStorageService)
                : CreateOhioReporterBasic()
        };
    }

    private static CoAReporter CreateMichiganReporterBasic()
    {
        var tableReporter = new TableReporter();
        var panelReporter = new PanelReporter();
        var limitTableReporter = new LimitTableReporter(tableReporter);
        var nonLimitTableReporter = new NonLimitTableReporter(tableReporter);
        var pageReporter = new MICoAPageReporter();
        var panelSummaryReporter = new MICoAPanelSummaryReporter(panelReporter);
        return new CoAReporter(pageReporter, panelReporter, panelSummaryReporter, limitTableReporter, nonLimitTableReporter);
    }

    private static CoAReporter CreateOhioReporterBasic()
    {
        var tableReporter = new TableReporter();
        var panelReporter = new PanelReporter();
        var limitTableReporter = new LimitTableReporter(tableReporter);
        var nonLimitTableReporter = new NonLimitTableReporter(tableReporter);
        var pageReporter = new CoAPageReporter();
        var panelSummaryReporter = new CoAPanelSummaryReporter(panelReporter);
        return new CoAReporter(pageReporter, panelReporter, panelSummaryReporter, limitTableReporter, nonLimitTableReporter);
    }

    // Maximum analytes per page (2 columns x 27 rows each)
    protected const int MaxAnalytesPerPage = 54;

    /// <summary>
    /// Generates a Certificate of Analysis PDF using a template
    /// </summary>
    /// <param name="sampleGraph">Sample data for the report</param>
    /// <param name="pdfTemplateStream">Stream containing the PDF template</param>
    /// <param name="assaysToReport">Assays to include in the report</param>
    /// <returns>PDF content as byte array</returns>
    public virtual byte[] ProcessCoA(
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

            // Import the PDF template (template has multiple pages with background)
            var provider = new PdfFormatProvider();
            var doc = provider.Import(pdfTemplateStream);

            // Calculate pages needed (1 summary + pages per assay based on analyte count)
            var totalPages = 1; // Summary page
            foreach (var assay in reportableAssays)
            {
                var analyteCount = assay.SampleAnalyteReportableResults?
                    .Count(r => r.Active && !r.Deleted) ?? 0;
                totalPages += Math.Max(1, (int)Math.Ceiling(analyteCount / (double)MaxAnalytesPerPage));
            }

            var currentPageIndex = 0;

            // Use existing template pages (they already have the leaf background)
            // Templates should have at least 10 pages - if not enough, throw an error
            if (doc.Pages.Count < totalPages)
            {
                throw new InvalidOperationException(
                    $"PDF template has only {doc.Pages.Count} pages but {totalPages} are needed. " +
                    $"Template must have enough pages with the background design.");
            }

            // First page: Summary
            var summaryPage = doc.Pages[currentPageIndex++];
            _pageReporter.RenderPageHeadings(summaryPage, sampleGraph, 1, totalPages);
            RenderSummaryPage(summaryPage, sampleGraph, reportableAssays);
            _pageReporter.RenderPageFooter(summaryPage, reportableAssays.FirstOrDefault());

            // Subsequent pages: One or more per assay (use existing template pages with background)
            foreach (var assay in reportableAssays.OrderBy(a => a.Assay?.Name))
            {
                var pagesUsed = RenderAssayPanelMultiPage(doc, ref currentPageIndex, totalPages, assay, sampleGraph);
            }

            // Remove unused pages from template (same as LIMS5000)
            var pageCount = doc.Pages.Count;
            for (var i = pageCount - 1; i >= currentPageIndex; i--)
                doc.Pages.RemoveAt(i);

            // Export to bytes
            using var ms = new MemoryStream();
            provider.Export(doc, ms);
            return ms.ToArray();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate CoA PDF: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Generates a CoA PDF using the appropriate state template
    /// </summary>
    public virtual byte[] ProcessCoA(
        ISampleReportGraph sampleGraph,
        IEnumerable<SampleAssay> assaysToReport)
    {
        var templateResourceName = GetTemplateResourceName(sampleGraph.StateAbbreviation);

        // Try to find the template in loaded assemblies
        var templateStream = FindEmbeddedResource(templateResourceName);

        if (templateStream != null)
        {
            using (templateStream)
            {
                return ProcessCoA(sampleGraph, templateStream, assaysToReport);
            }
        }

        // Fallback: Generate PDF without template
        return GeneratePdfWithoutTemplate(sampleGraph, assaysToReport);
    }

    /// <summary>
    /// Generates a PDF without using a template (fallback when template not found)
    /// </summary>
    protected virtual byte[] GeneratePdfWithoutTemplate(
        ISampleReportGraph sampleGraph,
        IEnumerable<SampleAssay> assaysToReport)
    {
        var reportableAssays = assaysToReport.ToList();
        if (!reportableAssays.Any())
            return Array.Empty<byte>();

        var provider = new PdfFormatProvider();
        var doc = new RadFixedDocument();

        // Calculate total pages
        var totalPages = reportableAssays.Count + 1;

        // First page: Summary
        var summaryPage = doc.Pages.AddPage();
        summaryPage.Size = new Size(612, 792); // Letter size
        _pageReporter.RenderPageHeadings(summaryPage, sampleGraph, 1, totalPages);
        RenderSummaryPage(summaryPage, sampleGraph, reportableAssays);
        _pageReporter.RenderPageFooter(summaryPage, reportableAssays.FirstOrDefault());

        // Subsequent pages: One per assay
        var pageNum = 2;
        foreach (var assay in reportableAssays.OrderBy(a => a.Assay?.Name))
        {
            var page = doc.Pages.AddPage();
            page.Size = new Size(612, 792);
            _pageReporter.RenderPageHeadings(page, sampleGraph, pageNum, totalPages);
            RenderAssayPanel(page, assay, sampleGraph);
            _pageReporter.RenderPageFooter(page, assay);
            pageNum++;
        }

        using var ms = new MemoryStream();
        provider.Export(doc, ms);
        return ms.ToArray();
    }

    /// <summary>
    /// Finds an embedded resource by searching through loaded assemblies
    /// </summary>
    protected virtual Stream? FindEmbeddedResource(string resourceName)
    {
        // First try entry assembly
        var entryAssembly = Assembly.GetEntryAssembly();
        if (entryAssembly != null)
        {
            var stream = entryAssembly.GetManifestResourceStream(resourceName);
            if (stream != null) return stream;
        }

        // Try to find assembly by name (NCLims.App)
        var appAssemblyName = resourceName.Split('.')[0] + "." + resourceName.Split('.')[1]; // e.g., "NCLims.App"
        var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        foreach (var assembly in loadedAssemblies)
        {
            try
            {
                if (assembly.IsDynamic) continue;

                // Check if this assembly might contain our resource
                var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream != null) return stream;
            }
            catch
            {
                // Skip assemblies that can't be inspected
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the embedded resource name for the state's PDF template.
    /// Resource names match the actual file paths in NCLims.App/Resources/
    /// </summary>
    protected virtual string GetTemplateResourceName(string stateAbbreviation)
    {
        return stateAbbreviation?.ToUpperInvariant() switch
        {
            "OH" => "NCLims.App.Resources.NCTL Ohio CoA Template - PJLA.pdf",
            "MI" => "NCLims.App.Resources.NCTL Michigan CoA Template - PJLA.pdf",
            _ => "NCLims.App.Resources.NCTL Ohio CoA Template - PJLA.pdf" // Default to Ohio
        };
    }

    /// <summary>
    /// Renders the summary page with overview of all assays using the panel summary reporter
    /// </summary>
    protected virtual void RenderSummaryPage(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        IEnumerable<SampleAssay> assays)
    {
        _panelSummaryReporter.RenderSummaryPage(page, sampleGraph);
    }

    /// <summary>
    /// Renders a single assay panel with its results
    /// </summary>
    protected virtual void RenderAssayPanel(
        RadFixedPage page,
        SampleAssay assay,
        ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Unknown Assay";
        var assaySlug = assay.Assay?.Slug?.ToUpperInvariant() ?? "";

        // Simplified - these properties may not exist in LIMS6000 models
        string? analysisType = null;
        string? sop = null;
        var testDate = DateTime.Now;

        _panelReporter.RenderPanelHeader(
            page,
            assayName,
            analysisType,
            sop,
            testDate,
            null);

        // Render the results table
        var results = assay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        if (results.Any())
        {
            // Determine units based on assay type and reporting mode
            var units = GetUnitsForAssay(assaySlug, results.FirstOrDefault());
            var significantDigits = GetSignificantDigitsForAssay(assaySlug);

            // Route to appropriate table reporter based on assay type
            if (IsTerpenesAssay(assaySlug))
            {
                // Terpenes use non-limit table (no pass/fail, sorted by value)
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
            }
            else
            {
                // All other assays use limit table (with pass/fail status)
                // Note: allowPartialAnalytes=true shows all analytes even without results
                // Set to false once samples have completed analysis
                _limitTableReporter.Render(
                    page,
                    _panelReporter.TableX,
                    _panelReporter.TableY,
                    _panelReporter.TableWidth,
                    results,
                    sampleGraph.StateLimitName,
                    units,
                    significantDigits,
                    null,
                    allowPartialAnalytes: true);
            }
        }

        // Render notes section (with empty notes since model doesn't have ExternalNotes)
        var notesPosY = _panelReporter.PanelWellY + 425;
        _panelReporter.RenderNotes(page, null, _panelReporter.PanelWellX, notesPosY);
    }

    /// <summary>
    /// Renders an assay panel across multiple pages if needed for large datasets
    /// </summary>
    /// <returns>Number of pages used</returns>
    protected virtual int RenderAssayPanelMultiPage(
        RadFixedDocument doc,
        ref int currentPageIndex,
        int totalPages,
        SampleAssay assay,
        ISampleReportGraph sampleGraph)
    {
        var assayName = assay.Assay?.Name ?? "Unknown Assay";
        var assaySlug = assay.Assay?.Slug?.ToUpperInvariant() ?? "";

        // Get all results for this assay
        var allResults = assay.SampleAnalyteReportableResults?
            .Where(r => r.Active && !r.Deleted)
            .ToList() ?? new List<SampleAnalyteReportableResult>();

        // Order the results
        var orderedResults = CoAHelper.OrderedDisplayableAnalytes(allResults).ToList();

        // Calculate how many pages we need
        var pagesNeeded = Math.Max(1, (int)Math.Ceiling(orderedResults.Count / (double)MaxAnalytesPerPage));
        var pagesUsed = 0;

        // Determine units and formatting
        var units = GetUnitsForAssay(assaySlug, orderedResults.FirstOrDefault());
        var significantDigits = GetSignificantDigitsForAssay(assaySlug);
        var isTerpenes = IsTerpenesAssay(assaySlug);

        // Render each page
        for (var pageNum = 0; pageNum < pagesNeeded; pageNum++)
        {
            var page = doc.Pages[currentPageIndex++];
            pagesUsed++;

            // Render page headings
            _pageReporter.RenderPageHeadings(page, sampleGraph, currentPageIndex, totalPages);

            // Render panel header (with continuation indicator if not first page)
            var headerText = pageNum > 0 ? $"{assayName} (continued)" : assayName;
            _panelReporter.RenderPanelHeader(
                page,
                headerText,
                null, // analysisType
                null, // sop
                DateTime.Now,
                null);

            // Get the subset of results for this page
            var startIndex = pageNum * MaxAnalytesPerPage;
            var pageResults = orderedResults.Skip(startIndex).Take(MaxAnalytesPerPage).ToList();

            if (pageResults.Any())
            {
                if (isTerpenes)
                {
                    // Terpenes use non-limit table (no pass/fail, sorted by value)
                    _nonLimitTableReporter.Render(
                        page,
                        _panelReporter.TableX,
                        _panelReporter.TableY,
                        _panelReporter.TableWidth,
                        pageResults,
                        units,
                        significantDigits,
                        null,
                        sortByValue: false); // Already ordered, don't re-sort
                }
                else
                {
                    // All other assays use limit table (with pass/fail status)
                    _limitTableReporter.Render(
                        page,
                        _panelReporter.TableX,
                        _panelReporter.TableY,
                        _panelReporter.TableWidth,
                        pageResults,
                        sampleGraph.StateLimitName,
                        units,
                        significantDigits,
                        null,
                        allowPartialAnalytes: true);
                }
            }

            // Only render notes on the last page of this assay
            if (pageNum == pagesNeeded - 1)
            {
                var notesPosY = _panelReporter.PanelWellY + 425;
                _panelReporter.RenderNotes(page, null, _panelReporter.PanelWellX, notesPosY);
            }

            // Render page footer
            _pageReporter.RenderPageFooter(page, assay);
        }

        return pagesUsed;
    }

    /// <summary>
    /// Determines if the assay is a terpenes assay
    /// </summary>
    protected virtual bool IsTerpenesAssay(string slug)
    {
        return slug.StartsWith(SLUG_TERPENES, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines if the assay is a potency/cannabinoid assay
    /// </summary>
    protected virtual bool IsPotencyAssay(string slug)
    {
        return slug.StartsWith(SLUG_POTENCY, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets the appropriate units for the assay type
    /// </summary>
    protected virtual string GetUnitsForAssay(string slug, SampleAnalyteReportableResult? firstResult)
    {
        // Check if results are reported as percentage
        if (firstResult?.ReportPercent == true)
            return "%";

        // Default units based on assay type
        if (IsPotencyAssay(slug) || IsTerpenesAssay(slug))
        {
            // For flower, report as %; for processed products, report as mg/g
            // If ReportPercent is set on result, use that; otherwise default to mg/g
            return firstResult?.ReportPercent == true ? "%" : "mg/g";
        }

        if (slug.StartsWith(SLUG_HEAVY_METALS, StringComparison.OrdinalIgnoreCase))
            return "µg/g";

        if (slug.StartsWith(SLUG_PESTICIDES, StringComparison.OrdinalIgnoreCase))
            return "µg/g";

        if (slug.StartsWith(SLUG_RESIDUAL_SOLVENTS, StringComparison.OrdinalIgnoreCase))
            return "µg/g";

        if (slug.StartsWith(SLUG_MOISTURE, StringComparison.OrdinalIgnoreCase))
            return "%";

        if (slug.StartsWith(SLUG_WATER_ACTIVITY, StringComparison.OrdinalIgnoreCase))
            return "aw";

        if (slug.StartsWith(SLUG_MICROBIALS, StringComparison.OrdinalIgnoreCase))
            return "CFU/g";

        if (slug.StartsWith(SLUG_FOREIGN_MATTER, StringComparison.OrdinalIgnoreCase))
            return "%";

        // Default
        return "mg/g";
    }

    /// <summary>
    /// Gets the significant digits for the assay type
    /// </summary>
    protected virtual int GetSignificantDigitsForAssay(string slug)
    {
        if (IsPotencyAssay(slug))
            return 2;

        if (IsTerpenesAssay(slug))
            return 3;

        if (slug.StartsWith(SLUG_HEAVY_METALS, StringComparison.OrdinalIgnoreCase))
            return 3;

        if (slug.StartsWith(SLUG_PESTICIDES, StringComparison.OrdinalIgnoreCase))
            return 3;

        if (slug.StartsWith(SLUG_MOISTURE, StringComparison.OrdinalIgnoreCase))
            return 2;

        if (slug.StartsWith(SLUG_WATER_ACTIVITY, StringComparison.OrdinalIgnoreCase))
            return 3;

        // Default
        return 2;
    }
}
