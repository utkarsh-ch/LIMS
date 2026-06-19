using System;
using System.IO;
using NCLims.Business.FileStorage;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.Fonts;
using Telerik.Windows.Documents.Fixed.Model.Resources;

namespace NCLims.Business.Reporters.Coa.Ohio;

/// <summary>
/// Renders the Ohio-specific cover page with summary boxes on left and sample image on right
/// Adapted from LIMS5000 to work with ISampleReportGraph
/// </summary>
public class OHCoACoverPageRenderer
{
    // Layout constants for consistent positioning
    private const int SUMMARY_BOXES_START_X = 60;
    private const int SUMMARY_BOXES_START_Y = 360;
    private const int IMAGE_START_X = 425;
    private const int IMAGE_START_Y = 390;
    private const int IMAGE_WIDTH = 274;
    private const int IMAGE_HEIGHT = 210;

    private readonly OHCoAPanelSummaryReporter _summaryReporter;
    private readonly OHPanelReporter _panelReporter;
    private readonly IFileStorageService _fileStorageService;

    public OHCoACoverPageRenderer(
        OHCoAPanelSummaryReporter summaryReporter,
        OHPanelReporter panelReporter,
        IFileStorageService fileStorageService)
    {
        _summaryReporter = summaryReporter ?? throw new ArgumentNullException(nameof(summaryReporter));
        _panelReporter = panelReporter ?? throw new ArgumentNullException(nameof(panelReporter));
        _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
    }

    /// <summary>
    /// Renders the complete cover page with summary boxes and sample image
    /// </summary>
    public void RenderCoverPage(RadFixedPage page, ISampleReportGraph sampleGraph)
    {
        // Render summary boxes on the left side
        RenderSummaryBoxes(page, sampleGraph, SUMMARY_BOXES_START_X, SUMMARY_BOXES_START_Y);

        // Render sample image on the right side
        RenderSampleImages(page, sampleGraph, IMAGE_START_X, IMAGE_START_Y);
    }

    private void RenderSummaryBoxes(RadFixedPage page, ISampleReportGraph sampleGraph, int startX, int startY)
    {
        var currentBox = 1;
        var boxWidth = 100;
        var horizontalCount = 3;
        var displayAreaWidth = 340;
        var spacing = (displayAreaWidth - (horizontalCount * boxWidth)) / (horizontalCount - 1);
        var xpos = startX;
        var ypos = startY;

        // Render all assay summary boxes
        _summaryReporter.RenderAssayValueBoxes(
            page, startX, startY, boxWidth, displayAreaWidth, horizontalCount, sampleGraph);
    }

    private void RenderSampleImages(RadFixedPage page, ISampleReportGraph sampleGraph, int startX, int startY)
    {
        try
        {
            // Try to get sample image first, then fall back to client logo
            var sampleImage = sampleGraph.GetSampleImage();
            var clientLogo = sampleGraph.GetClientLogo();

            var image = sampleImage ?? clientLogo;

            if (image != null && image.Length > 0)
            {
                var editor = new FixedContentEditor(page);
                var pos = new SimplePosition();
                pos.Translate(startX, startY);
                editor.Position = pos;

                using var stream = new MemoryStream(image);
                var imageSource = new ImageSource(stream);
                editor.DrawImage(imageSource, IMAGE_WIDTH, IMAGE_HEIGHT);
            }
            else
            {
                RenderImagePlaceholder(page, startX, startY);
            }
        }
        catch
        {
            RenderImagePlaceholder(page, startX, startY);
        }
    }

    private void RenderImagePlaceholder(RadFixedPage page, int startX, int startY)
    {
        var editor = new FixedContentEditor(page);
        var pos = new SimplePosition();
        pos.Translate(startX + 50, startY + 100);
        editor.Position = pos;

        editor.TextProperties.Font = FontsRepository.Helvetica;
        editor.TextProperties.FontSize = 10;
        editor.GraphicProperties.FillColor = CoAColors.Grey;
        editor.DrawText("Sample Image Not Available");
    }
}
