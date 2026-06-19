using System.IO;
using System.Reflection;
using NCLims.Models.Lims6000;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Resources;

namespace NCLims.Business.Reporters.Coa.Ohio;

/// <summary>
/// Ohio-specific page reporter with R&D disclaimer and accreditation support
/// </summary>
public class OHCoAPageReporter : CoAPageReporter
{
    private readonly OHCoAResearchAndDevelopmentDisclaimer _disclaimerReporter;
    private readonly OHPanelReporter _panelReporter;

    public OHCoAPageReporter() : this(
        new OHCoAClientReporter(),
        new OHCoAResearchAndDevelopmentDisclaimer(),
        new OHCoASampleInfoReporter(),
        new OHPanelReporter())
    {
    }

    public OHCoAPageReporter(
        OHCoAClientReporter clientReporter,
        OHCoAResearchAndDevelopmentDisclaimer disclaimerReporter,
        OHCoASampleInfoReporter sampleInfoReporter,
        OHPanelReporter panelReporter)
        : base(clientReporter, sampleInfoReporter)
    {
        _disclaimerReporter = disclaimerReporter;
        _panelReporter = panelReporter;
    }

    /// <summary>
    /// Renders Ohio page headings including R&D disclaimer if applicable
    /// </summary>
    public override void RenderPageHeadings(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int currentPage,
        int totalPages)
    {
        base.RenderPageHeadings(page, sampleGraph, currentPage, totalPages);

        // Render R&D disclaimer if applicable
        _disclaimerReporter.Render(page, sampleGraph);
    }

    /// <summary>
    /// Renders Ohio page footer with accreditation image
    /// </summary>
    public override void RenderPageFooter(RadFixedPage page, SampleAssay? sampleAssay)
    {
        base.RenderPageFooter(page, sampleAssay);

        // Render accreditation image (PJLA logo)
        RenderAccreditationImageFromResources(page);
    }

    /// <summary>
    /// Attempts to load and render the accreditation image from embedded resources
    /// </summary>
    private void RenderAccreditationImageFromResources(RadFixedPage page)
    {
        try
        {
            // Try to find the PJLA logo in embedded resources
            var resourceName = "NCLims.App.Resources.PJLA Logo - North Coast.jpg";
            var stream = FindEmbeddedResource(resourceName);

            if (stream != null)
            {
                using (stream)
                {
                    RenderAccreditationImage(page, stream, 705, 950);
                }
            }
        }
        catch
        {
            // Silently fail - accreditation image is not critical
        }
    }

    private Stream? FindEmbeddedResource(string resourceName)
    {
        var entryAssembly = Assembly.GetEntryAssembly();
        if (entryAssembly != null)
        {
            var stream = entryAssembly.GetManifestResourceStream(resourceName);
            if (stream != null) return stream;
        }

        var loadedAssemblies = System.AppDomain.CurrentDomain.GetAssemblies();
        foreach (var assembly in loadedAssemblies)
        {
            try
            {
                if (assembly.IsDynamic) continue;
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
}
