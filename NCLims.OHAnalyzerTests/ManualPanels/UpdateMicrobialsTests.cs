using AutoFixture;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using NCLims.Models;

namespace NCLims.OHAnalyzerTests.ManualPanels;

public class UpdateMicrobialsTests
{
    private SamplePanel _samplePanel;
    private Fixture _fixture;
    private OHManualEntryPanelAnalyzersMicrobialsCrack _sut;
    private string _dontCareString;
    private double _dontCareDouble;

    public UpdateMicrobialsTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        _dontCareString = _fixture.Create<string>();
        _sut = new OHManualEntryPanelAnalyzersMicrobialsCrack(new QualitativeFirst(), new ServingAndContainerAnalyzer());
        _samplePanel = SetupFactory.CreateSamplePanelForMicrobials(
            sampleWeightG: 0.32,
            .01,
            _dontCareDouble,
            400,
            1,
            1000,
            _dontCareString);
    }
}

public class OHManualEntryPanelAnalyzersMicrobialsCrack : OHManualEntryPanelAnalyzer
{
    public OHManualEntryPanelAnalyzersMicrobialsCrack(
        QualitativeFirst qualitativeFirst,
        ServingAndContainerAnalyzer servingAndContainerAnalyzer) : base(qualitativeFirst, servingAndContainerAnalyzer)
    {
            
    }
}