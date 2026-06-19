using System.Linq;
using AutoFixture;
using FluentAssertions;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using NCLims.Models;
using Xunit;

namespace NCLims.OHAnalyzerTests.ManualPanels;

public class UpdateHeavyMetalsTests
{
    private SamplePanel _samplePanel;
    private Fixture _fixture;
    private OHManualEntryPanelAnalyzersHeavyMetalsCrack _sut;
    private string _dontCareString;
    private double _dontCareDouble;

    public UpdateHeavyMetalsTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        _dontCareString = _fixture.Create<string>();
        _sut = new OHManualEntryPanelAnalyzersHeavyMetalsCrack(new QualitativeFirst(), new ServingAndContainerAnalyzer());
        _samplePanel = SetupFactory.CreateSamplePanelForHeavyMetals(
            sampleWeightG: 0.289,
            .05,
            2.0,
            1.37,
            0.25,
            0.42,
            _dontCareString);
    }

    [Fact]
    public void UpdateHeavyMetals_HappyPath()
    {
        var expectedConcentration = 0.474;
        var expectedLoq = 0.0865;

        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        var result = _samplePanel.SamplePanelAnalytes.First();

        result.AverageResult.Should().BeApproximately(expectedConcentration, .001, "concentration");
        result.LLoq.Should().BeApproximately(expectedLoq, .001, "loq");
        result.Failed.Should().BeTrue("concentration is less than limit.");
    }

    [Fact]
    public void UpdateHeavyMetals_NullResultsIfManualResultIsNull()
    {
        var samplePanelAnalyte = _samplePanel.SamplePanelAnalytes.First();
        samplePanelAnalyte.ManualResult = null;

        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        samplePanelAnalyte.AverageResult.Should().BeNull();
        samplePanelAnalyte.Detected.Should().BeNull();
        samplePanelAnalyte.Failed.Should().BeNull();
        samplePanelAnalyte.LLoqPc.Should().BeNull();
        samplePanelAnalyte.Rsd.Should().BeNull();
        samplePanelAnalyte.Stdev.Should().BeNull();
    }

    [Fact]
    public void UpdateHeavyMetals_NullResultsIfDilutionIsNull()
    {
        var samplePanelAnalyte = _samplePanel.SamplePanelAnalytes.First();
        _samplePanel.Dilution = null;

        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        samplePanelAnalyte.AverageResult.Should().BeNull();
        samplePanelAnalyte.Detected.Should().BeNull();
        samplePanelAnalyte.Failed.Should().BeNull();
        samplePanelAnalyte.LLoqPc.Should().BeNull();
        samplePanelAnalyte.Rsd.Should().BeNull();
        samplePanelAnalyte.Stdev.Should().BeNull();
    }

    [Fact]
    public void UpdateHeavyMetals_NullResultsIfExtractionVolumeIsNull()
    {
        var samplePanelAnalyte = _samplePanel.SamplePanelAnalytes.First();
        _samplePanel.ExtractionVolume = null;

        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        samplePanelAnalyte.AverageResult.Should().BeNull();
        samplePanelAnalyte.Detected.Should().BeNull();
        samplePanelAnalyte.Failed.Should().BeNull();
        samplePanelAnalyte.LLoqPc.Should().BeNull();
        samplePanelAnalyte.Rsd.Should().BeNull();
        samplePanelAnalyte.Stdev.Should().BeNull();
    }

    [Fact]
    public void UpdateHeavyMetals_NullResultsIfSampleWeightIsNull()
    {
        var samplePanelAnalyte = _samplePanel.SamplePanelAnalytes.First();
        _samplePanel.SampleWeight = null;

        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        samplePanelAnalyte.AverageResult.Should().BeNull();
        samplePanelAnalyte.Detected.Should().BeNull();
        samplePanelAnalyte.Failed.Should().BeNull();
        samplePanelAnalyte.LLoqPc.Should().BeNull();
        samplePanelAnalyte.Rsd.Should().BeNull();
        samplePanelAnalyte.Stdev.Should().BeNull();
    }

    [Theory]
    [InlineData(2.0, 0.474, 0.0865)]
    [InlineData(4.0, 2 * 0.474, 2 * 0.0865)]
    public void UpdateHeavyMetals_ResultsVaryWithDilution(
        double dilution,
        double expectedConcentration,
        double expectedLoq)
    {
        _samplePanel.Dilution = dilution;
        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        var result = _samplePanel.SamplePanelAnalytes.First();

        result.AverageResult.Should().BeApproximately(expectedConcentration, 1, "concentration");
        result.LLoq.Should().BeApproximately(expectedLoq, .001, "loq");
    }

    [Theory]
    [InlineData(0.05, 0.474, 0.0865)]
    [InlineData(0.1, 2 * 0.474, 2 * 0.0865)]
    public void UpdateHeavyMetals_ResultsVaryWithExtractionVolume(
        double extractionVolume,
        double expectedConcentration,
        double expectedLoq)
    {
        _samplePanel.ExtractionVolume = extractionVolume;
        _sut.UpdateHeavyMetalsCrack(_samplePanel);
        var result = _samplePanel.SamplePanelAnalytes.First();

        result.AverageResult.Should().BeApproximately(expectedConcentration, 1, "concentration");
        result.LLoq.Should().BeApproximately(expectedLoq, .001, "loq");
    }
}

public class OHManualEntryPanelAnalyzersHeavyMetalsCrack : OHManualEntryPanelAnalyzer
{
    public OHManualEntryPanelAnalyzersHeavyMetalsCrack(
        QualitativeFirst qualitativeFirst,
        ServingAndContainerAnalyzer servingAndContainerAnalyzer) : base(qualitativeFirst, servingAndContainerAnalyzer)
    {

    }

    public void UpdateHeavyMetalsCrack(SamplePanel samplePanel)
    {
        base.UpdateHeavyMetals(samplePanel);
    }
}