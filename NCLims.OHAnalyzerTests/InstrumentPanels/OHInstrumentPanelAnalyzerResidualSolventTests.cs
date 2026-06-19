using System;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using Xunit;

namespace NCLims.OHAnalyzerTests.InstrumentPanels;

public class OHInstrumentPanelAnalyzerResidualSolventTests
{
    private OHReplicatePanelAnalyzer _sut;
    private SampleGraph.AliquotInfo _aliquotInfo;
    private Fixture _fixture;
    private double _dontCareDouble;
    private string _dontCareString;

    public OHInstrumentPanelAnalyzerResidualSolventTests()
    {
        _fixture = new Fixture();
        _dontCareDouble = _fixture.Create<double>();
        _dontCareString = _fixture.Create<string>();

        var ohAnalyzer = new OHAnalyzer(new QualitativeFirst(), new ServingAndContainerAnalyzer());

        _sut = new OHReplicatePanelAnalyzer(ohAnalyzer);
        _aliquotInfo = SetupFactory.CreateAliquotInfo(
            _dontCareDouble,
            2,
            .0261,
            0.5,
            9.9364,
            _dontCareString);
    }

    [Fact]
    public void AnalyzeResidualSolventReplicateResults()
    {
        var expectedConcentration = 2 * 380.705;  // the 2x is still controversial
        var expectedLoq = 38.314;

        _sut.AnalyzeResidualSolventReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .001);
        result.LLoq.Should().BeApproximately(expectedLoq, .001);
    }

    [Fact]
    public void AnalyzeResidualSolventReplicateResults_ThrowsIfNullSampleWeight()
    {
        _aliquotInfo.WetWeightG = null;
        Action act = () => _sut.AnalyzeResidualSolventReplicateResults(_aliquotInfo);

        act.Should().Throw<InvalidOperationException>().WithMessage("*sample weight*");
    }

    [Fact]
    public void AnalyzeResidualSolventReplicateResults_NullResultsIfNullDilution()
    {
        _aliquotInfo.FinalDilutionFactor = null;

        _sut.AnalyzeResidualSolventReplicateResults(_aliquotInfo);
        var result = _aliquotInfo.ReplicateResult;

        result.Concentration.Should().BeNull("concentration");
        result.LLoq.Should().BeNull("loq");
    }

    [Theory]
    [InlineData(2, 2 * 380.705, 38.314)]
    [InlineData(4, 4 * 380.705, 2 * 38.314)]
    public void AnalyzeResidualSolventReplicateResults_ConcentrationAndLoqVaryWithDilution(
        double? dilution,
        double? expectedConcentration,
        double? expectedLoq)
    {
        _aliquotInfo.FinalDilutionFactor = dilution;

        _sut.AnalyzeResidualSolventReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .001);
        result.LLoq.Should().BeApproximately(expectedLoq, .001);
    }
}