using Telerik.Windows.Documents.Fixed.Model;

namespace NCLims.Business.Reporters.Coa.Michigan;

/// <summary>
/// Michigan-specific sample info reporter with adjusted positioning
/// </summary>
public class MICoASampleInfoReporter : CoASampleInfoReporter
{
    public MICoASampleInfoReporter()
    {
        Left = 62;
        RegionWidth = 710;
        TopMetricId = 135 + 20;  // Michigan template has different positioning
        TopSampleInfo = 162 + 13;
    }

    protected override void RenderSampleInfo(RadFixedPage page, ISampleReportGraph sampleGraph, int sourceHarvestLength)
    {
        base.RenderSampleInfo(page, sampleGraph, 105);
    }
}
