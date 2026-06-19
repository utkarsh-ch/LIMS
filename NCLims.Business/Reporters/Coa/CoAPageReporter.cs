using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using NCLims.Models.Lims6000;
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Editing.Flow;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Resources;
using Telerik.Windows.Documents.Fixed.Model.Text;

namespace NCLims.Business.Reporters.Coa;

/// <summary>
/// Renders page-level elements: headers, footers, client info, sample info
/// Adapted from LIMS5000 to use component reporters
/// </summary>
public class CoAPageReporter
{
    protected readonly CoAClientReporter _clientReporter;
    protected readonly CoASampleInfoReporter _sampleInfoReporter;

    public CoAPageReporter() : this(new CoAClientReporter(), new CoASampleInfoReporter())
    {
    }

    public CoAPageReporter(CoAClientReporter clientReporter, CoASampleInfoReporter sampleInfoReporter)
    {
        _clientReporter = clientReporter ?? new CoAClientReporter();
        _sampleInfoReporter = sampleInfoReporter ?? new CoASampleInfoReporter();
    }

    /// <summary>
    /// Renders page headings including client info and sample info.
    /// </summary>
    public virtual void RenderPageHeadings(
        RadFixedPage page,
        ISampleReportGraph sampleGraph,
        int currentPage,
        int totalPages)
    {
        _clientReporter.Render(page, sampleGraph);
        _sampleInfoReporter.Render(page, sampleGraph);
        PageNofM(page, currentPage, totalPages, string.Empty);
    }

    /// <summary>
    /// Renders page number (Page N of M)
    /// </summary>
    public virtual void PageNofM(RadFixedPage page, int n, int m, string pageId)
    {
        var posX = 72;
        var posY = 1002;

        var editor = new FixedContentEditor(page);
        editor.TextProperties.FontSize = 11;
        editor.TextProperties.RenderingMode = RenderingMode.FillAndAddToClippingPath;
        editor.TextProperties.Font = FontsRepository.HelveticaBold;

        // White out existing template placeholder text
        CoAHelper.BlotRectangle(editor, posX - 30, posY, 200, 50, CoAColors.White);

        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        editor.DrawText($"Page {n} of {m}");
    }

    /// <summary>
    /// Renders page footer with accreditation info
    /// </summary>
    public virtual void RenderPageFooter(RadFixedPage page, SampleAssay? sampleAssay)
    {
        // Footer can be customized in state-specific subclasses
        // Base implementation renders generated timestamp on right side
        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(680, 1002);  // Right side, aligned with page number
        editor.Position = pos;

        var block = new Block();
        block.TextProperties.FontSize = 8;
        block.TextProperties.Font = FontsRepository.Helvetica;
        block.GraphicProperties.FillColor = CoAColors.Grey;
        block.InsertText($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        editor.DrawBlock(block);
    }

    /// <summary>
    /// Renders sample or client image at specified position
    /// </summary>
    public virtual bool RenderImage(RadFixedPage page, int posX, int posY, byte[]? imageBytes, int width = 259, int height = 210)
    {
        if (imageBytes is null || imageBytes.Length == 0) return false;

        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(posX, posY);
        editor.Position = pos;

        using var stream = new MemoryStream(imageBytes);
        var imageSource = new ImageSource(stream);
        editor.DrawImage(imageSource, width, height);

        return true;
    }

    /// <summary>
    /// Renders the accreditation image from embedded resources
    /// </summary>
    public virtual void RenderAccreditationImage(RadFixedPage page, Stream imageStream, int x = 705, int y = 950)
    {
        try
        {
            if (imageStream == null) return;

            var imageSource = new ImageSource(imageStream);

            var editor = new FixedContentEditor(page);
            editor.Position.Translate(x, y);

            editor.DrawImage(imageSource, new Size(70, 70));
        }
        catch
        {
            // Silently fail if image cannot be loaded
        }
    }
}
