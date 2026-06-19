using System;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using Xunit;

namespace NCLims.OHAnalyzerTests.InstrumentPanels;

public class OHInstrumentPanelAnalyzerCannabinoidFlowerTests
{
    private OHReplicatePanelAnalyzer _sut;
    private SampleGraph.AliquotInfo _plantAliquotInfo;
    private Fixture _fixture;
    private double _dontCareDouble;

    public OHInstrumentPanelAnalyzerCannabinoidFlowerTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        var ohAnalyzer = new OHAnalyzer(new QualitativeFirst(), new ServingAndContainerAnalyzer());

        _sut = new OHReplicatePanelAnalyzer(ohAnalyzer);
        _plantAliquotInfo = SetupFactory.CreateAliquotInfo(
            0.02,
            20,
            0.2332,
            10,
            7.89,  // CBGA on the Flower spreadsheet.
            "Plant");
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults_Plant()
    {
        var moistureContent = 10.91;

        var expectedConcentration = 15.19;
        var expectedLoq = 0.96;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01);
        result.LLoq.Should().BeApproximately(expectedLoq, .01);
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults__Plant_ThrowsIfNullSampleWeight()
    {
        _plantAliquotInfo.WetWeightG = null;
        var moistureContent = 10.91;

        Action act = () => _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        act.Should().Throw<InvalidOperationException>().WithMessage("*sample weight*");
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults_Plant_YieldsNullResultsWithNullExtractionVolume()
    {

        _plantAliquotInfo.ExtractionVolumeL = null;
        double? moistureContent = _dontCareDouble;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeNull();
    }
        
    [Fact]
    public void AnalyzeCannabinoidReplicateResults_Plant_YieldsNullResultsWithNullDilution()
    {

        _plantAliquotInfo.FinalDilutionFactor = null;
        double? moistureContent = _dontCareDouble;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeNull();
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults_Plant_YieldsNullResultsWithNullMoistureContent()
    {
        double? moistureContent = null;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeNull();
        result.LLoq.Should().BeNull("loq");
    }

    [Theory]
    [InlineData(10.91, 15.19)]
    [InlineData(13.36, 15.62)]
    public void AnalyzeCannabinoidReplicateResults_Plant_ConcentrationVariesWithMoistureContent(
        double moistureContent, 
        double expectedConcentration)
    {
        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }

    [Theory]
    [InlineData(20, 15.19)]
    [InlineData(40, 2 * 15.19)]
    public void AnalyzeCannabinoidReplicateResults_Plant_ConcentrationVariesWithDilution(
        double dilution,
        double expectedConcentration)
    {
        _plantAliquotInfo.FinalDilutionFactor = dilution;
        var moistureContent = 10.91;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }

    [Theory]
    [InlineData(0.02, 15.19)]
    [InlineData(0.04, 2 * 15.19)]
    public void AnalyzeCannabinoidReplicateResults_Plant_ConcentrationVariesWithExtractionVolume(
        double extractionVolume,
        double expectedConcentration)
    {
        _plantAliquotInfo.ExtractionVolumeL = extractionVolume;
        var moistureContent = 10.91;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }

    [Theory]
    [InlineData(10.91, 0.96)]
    [InlineData(13.36, 0.9898)]
    public void AnalyzeCannabinoidReplicateResults_Plant_LoqVariesWithMoistureContent(
        double moistureContent,
        double expectedLoq)
    {
        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.LLoq.Should().BeApproximately(expectedLoq, .01, "loq");
    }

    [Theory]
    [InlineData(20, 0.96)]
    [InlineData(40, 2 * 0.96)]
    public void AnalyzeCannabinoidReplicateResults_Plant_LoqDoesVariesWithDilution(
        double dilution,
        double expectedLoq)
    {
        _plantAliquotInfo.FinalDilutionFactor = dilution;
        var moistureContent = 10.91;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.LLoq.Should().BeApproximately(expectedLoq, .01, "loq");
    }

    [Theory]
    [InlineData(0.02, 0.96)]
    [InlineData(0.04, 2 * 0.96)]
    public void AnalyzeCannabinoidReplicateResults_Plant_LoqVariesWithExtractionVolume(
        double extractionVolume,
        double expectedLoq)
    {
        _plantAliquotInfo.ExtractionVolumeL = extractionVolume;
        var moistureContent = 10.91;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.LLoq.Should().BeApproximately(expectedLoq, .01, "loq");
    }

    [Theory]
    [InlineData(7.89, 15.19)]
    [InlineData(1.0, 1.925)]
    [InlineData(0.99, 0.00)]
    public void AnalyzeCannabinoidReplicateResults_ConcentrationisZeroIfLessThanLoq(
        double measuredValue,
        double expectedConcentration)
    {
        var moistureContent = 10.91;
        _plantAliquotInfo.ReplicateResult.InstrumentLLoq = 1.0;
        _plantAliquotInfo.ReplicateResult.MeasuredResult = measuredValue;

        _sut.AnalyzeCannabinoidReplicateResults(_plantAliquotInfo);

        var result = _plantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01);
    }
}