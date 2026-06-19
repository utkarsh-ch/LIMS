using System;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using Xunit;

namespace NCLims.OHAnalyzerTests.InstrumentPanels;

public class OhInstrumentPanelAnalyzerCannabinoidProducerTests
{
    private OHReplicatePanelAnalyzer _sut;
    private SampleGraph.AliquotInfo _nonPlantAliquotInfo;
    private Fixture _fixture;
    private double _dontCareDouble;
    private string _dontCareString;

    public OhInstrumentPanelAnalyzerCannabinoidProducerTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        _dontCareString = _fixture.Create<string>();

        var ohAnalyzer = new OHAnalyzer(new QualitativeFirst(), new ServingAndContainerAnalyzer());

        _sut = new OHReplicatePanelAnalyzer(ohAnalyzer);

        _nonPlantAliquotInfo = SetupFactory.CreateAliquotInfo(
            0.02,
            20,
            0.2245,  // actually dry weight for processed products.
            0.25,
            2.42,  // CBG on the Product spreadsheet.
            "anything but plant");
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults_NonPlant()
    {
        var moistureContent = 10.15;
        var expectedConcentration = 4.31;
        var expectedLoq = 0.45;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, 2);
        result.LLoq.Should().BeApproximately(expectedLoq, .01);
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults__Plant_ThrowsIfNullSampleWeight()
    {
        _nonPlantAliquotInfo.WetWeightG = null;
        var moistureContent = 11.36;

        Action act = () => _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        act.Should().Throw<InvalidOperationException>().WithMessage("*sample weight*");
    }


    [Fact]
    public void AnalyzeCannabinoidReplicateResults_Plant_YieldsNullResultsWithNullExtractionVolume()
    {

        _nonPlantAliquotInfo.ExtractionVolumeL = null;
        double? moistureContent = _dontCareDouble;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeNull();
    }

    [Fact]
    public void AnalyzeCannabinoidReplicateResults_Plant_YieldsNullResultsWithNullDilution()
    {

        _nonPlantAliquotInfo.FinalDilutionFactor = null;
        double? moistureContent = _dontCareDouble;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
            
        result.Concentration.Should().BeNull();
    }



    [Theory]
    [InlineData(2.42, 4.31)]
    [InlineData(13.36, 4.31)]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_ConcentrationDoesntVaryWithMoistureContent(
        double moistureContent,
        double expectedConcentration)
    {
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }

    [Theory]
    [InlineData(20, 4.31)]
    [InlineData(40, 2 * 4.31)]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_ConcentrationVariesWithDilution(
        double dilution,
        double expectedConcentration)
    {
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;

        var moistureContent = 11.36;
        _nonPlantAliquotInfo.FinalDilutionFactor = dilution;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }

    [Theory]
    [InlineData(0.02, 4.31)]
    [InlineData(0.04, 2 * 4.31)]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_ConcentrationVariesWithExtractionVolume(
        double extractionVolume,
        double expectedConcentration)
    {
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;

        var moistureContent = _dontCareDouble;
        _nonPlantAliquotInfo.ExtractionVolumeL = extractionVolume;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }

    [Theory]
    [InlineData(20, 0.45)]
    [InlineData(40, 2 * 0.45)]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_LoqVariesWithDilution(
        double dilution,
        double expectedLoq)
    {
        _nonPlantAliquotInfo.FinalDilutionFactor = dilution;
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;
        var moistureContent = _dontCareDouble;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.LLoq.Should().BeApproximately(expectedLoq, .01, $"loq");
    }

    [Theory]
    [InlineData(0.02, 0.45)]
    [InlineData(0.04, 2 * 0.45)]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_LoqVariesWithExtractionVolume(
        double extractionVolume,
        double expectedLoq)
    {
        _nonPlantAliquotInfo.ExtractionVolumeL = extractionVolume;
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;
        var moistureContent = _dontCareDouble;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.LLoq.Should().BeApproximately(expectedLoq, .01, $"loq");
    }


    [Theory]
    [InlineData(11.36, 0.4454)]
    [InlineData(13.36, 0.4454)]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_LoqDoesntVaryWithMoistureContent(
        double moistureContent,
        double expectedConcentration)
    {
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.LLoq.Should().BeApproximately(expectedConcentration, .01, $"moisture content");
    }


    [Fact]
    public void AnalyzeCannabinoidReplicateResults_NonPlant_ProducesResultsWithNullMoistureContent()
    {
        _nonPlantAliquotInfo.ReplicateResult.SamplePanelAnalyte.SamplePanel.Sample.ItemCategory.ItemType.Name =
            _dontCareString;

        double? moistureContent = null;
        var expectedConcentration = 4.311;
        var expectedLoq = 0.445;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01);
        result.LLoq.Should().BeApproximately(expectedLoq, .01);
    }

    [Theory]
    [InlineData(4.47, 7.9643)]
    [InlineData(1.0, 1.781)]
    [InlineData(0.99, 0.00)]
    public void AnalyzeCannabinoidReplicateResults_ConcentrationisZeroIfLessThanLoq(
        double measuredValue,
        double expectedConcentration)
    {
        var moistureContent = 11.36;
        _nonPlantAliquotInfo.ReplicateResult.InstrumentLLoq = 1.0;
        _nonPlantAliquotInfo.ReplicateResult.MeasuredResult = measuredValue;

        _sut.AnalyzeCannabinoidReplicateResults(_nonPlantAliquotInfo);

        var result = _nonPlantAliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01);
    }
}