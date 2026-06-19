using System;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using Xunit;

namespace NCLims.OHAnalyzerTests.InstrumentPanels;

public class OHInstrumentPanelAnalyzerPesticideTests
{
    private OHReplicatePanelAnalyzer _sut;
    private SampleGraph.AliquotInfo _aliquotInfo;
    private Fixture _fixture;
    private double _dontCareDouble;
    private string _dontCareString;

    public OHInstrumentPanelAnalyzerPesticideTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        _dontCareString = _fixture.Create<string>();

        var ohAnalyzer = new OHAnalyzer(new QualitativeFirst(), new ServingAndContainerAnalyzer());

        _sut = new OHReplicatePanelAnalyzer(ohAnalyzer);
        _aliquotInfo = SetupFactory.CreateAliquotInfo(
            0.005,
            1,
            0.535,
            5,
            14.669,
            _dontCareString);
    }

    [Fact]
    public void AnalyzePesticideReplicate_Results()
    {
        var expectedConcentration = 137.09;
        var expectedLoq = 46.73;

        _sut.AnalyzePesticideReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01);
        result.LLoq.Should().BeApproximately(expectedLoq, .01);
    }

    [Fact]
    public void AnalyzePesticideReplicateResults_ThrowsIfNullSampleWeight()
    {
        _aliquotInfo.WetWeightG = null;
        Action act = () => _sut.AnalyzePesticideReplicateResults(_aliquotInfo);

        act.Should().Throw<InvalidOperationException>().WithMessage("*sample weight*");
    }

    [Fact]
    public void AnalyzePesticideReplicateResults_NullResultsIfNullDilution()
    {
        _aliquotInfo.FinalDilutionFactor = null;

        _sut.AnalyzePesticideReplicateResults(_aliquotInfo);
        var result = _aliquotInfo.ReplicateResult;

        result.Concentration.Should().BeNull("concentration");
        result.LLoq.Should().BeNull("loq");
    }

    [Fact]
    public void AnalyzePesticideReplicateResults_NullResultsIfNullExtractionVolume()
    {
        _aliquotInfo.ExtractionVolumeL = null;

        _sut.AnalyzePesticideReplicateResults(_aliquotInfo);
        var result = _aliquotInfo.ReplicateResult;

        result.Concentration.Should().BeNull("concentration");
        result.LLoq.Should().BeNull("loq");
    }

    [Theory]
    [InlineData(1, 137.09, 46.73)]
    [InlineData(2, 274.18, 93.46)]
    public void AnalyzePesticideReplicate_ConcentrationAndLoqVaryWithDilution(
        double dilution, 
        double expectedConcentration,
        double expectedLoq)
    {
        _aliquotInfo.FinalDilutionFactor = dilution;
        _sut.AnalyzePesticideReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, "concentration");
        result.LLoq.Should().BeApproximately(expectedLoq, .01, "loq");
    }

    [Theory]
    [InlineData(0.005, 137.09, 46.73)]
    [InlineData(0.01, 274.18, 93.46)]
    public void AnalyzePesticideReplicate_ConcentrationAndLoqVaryWithExtractionVolume(
        double extraction,
        double expectedConcentration,
        double expectedLoq)
    {
        _aliquotInfo.ExtractionVolumeL = extraction;
        _sut.AnalyzePesticideReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .01, "concentration");
        result.LLoq.Should().BeApproximately(expectedLoq, .01, "loq");
    }
}