using System;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using Xunit;

namespace NCLims.OHAnalyzerTests.InstrumentPanels;

public class OHInstrumentPanelAnalyzerTerpeneFlowerTests
{
    private readonly OHReplicatePanelAnalyzer _sut;
    private SampleGraph.AliquotInfo _aliquotInfo;
    private double _dontCareDouble;
    private string _dontCareString;
    private readonly double _extractionVolume;
    private readonly Fixture _fixture;

    public OHInstrumentPanelAnalyzerTerpeneFlowerTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        _dontCareString = _fixture.Create<string>();
        _extractionVolume = 1;
        var ohAnalyzer = new OHAnalyzer(new QualitativeFirst(), new ServingAndContainerAnalyzer());

        _sut = new OHReplicatePanelAnalyzer(ohAnalyzer);
        _aliquotInfo = SetupFactory.CreateAliquotInfo(
            _extractionVolume,
            1,
            0.0251,
            0.125,
            11.915,
            "Plant");
    }

    [Fact]
    public void AnalyzeTerpenesReplicate_Plant_Ryan_Results()
    {

        _aliquotInfo = SetupFactory.CreateAliquotInfo(
            0.0075,
            1,
            0.5443,
            10,
            113.718,
            "Plant");

        _aliquotInfo.MoistureContentPc = 13.1;

        var expectedConcentration = 1.80315;
        var expectedLoq = 0.15856;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, 0.00001);
        result.LLoq.Should().BeApproximately(expectedLoq, 0.00001);
    }

    [Fact]
    public void AnalyzeTerpenesReplicate_Plant_Results()
    {
        var expectedConcentration = 535.78013;
        var expectedLoq = 5.62086;

        _aliquotInfo.MoistureContentPc = 13.1;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, 0.00001);
        result.LLoq.Should().BeApproximately(expectedLoq, 0.00001);
    }

    [Fact]
    public void AnalyzeTerpenesReplicateResults_Plant_Yields_Null_Results_If_Null_PercentMoisture()
    {
        var moistureContent = (double?)null;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeNull("concentration");
        result.LLoq.Should().BeNull("loq");
    }

    [Theory]
    [InlineData(11.4, 535.78013, 5.62086)]
    [InlineData(24.8, 631.25159, 6.62245)]
    public void AnalyzeTerpeneReplicateResults_Plant_Concentration_And_Loq_Varies_With_MoistureContent(
        double moistureContent,
        double expectedConcentration,
        double expectedLoq)
    {
        _aliquotInfo.MoistureContentPc = moistureContent;
        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .00001, $"moisture content {moistureContent}");
        result.LLoq.Should().BeApproximately(expectedLoq, .00001, $"moisture content {moistureContent}");
    }
}