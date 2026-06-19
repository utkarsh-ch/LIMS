using System;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using NCLims.Business.Analyzers;
using NCLims.Business.Analyzers.Ohio;
using Xunit;

namespace NCLims.OHAnalyzerTests.InstrumentPanels;

public class OHInstrumentPanelAnalyzerTerpeneProductTests
{
    private readonly OHReplicatePanelAnalyzer _sut;
    private SampleGraph.AliquotInfo _aliquotInfo;
    private readonly string _dontCareString;
    private readonly double? _randomMoistureContent;

    public OHInstrumentPanelAnalyzerTerpeneProductTests()
    {
        var fixture = new Fixture();
        var dontCareDouble = fixture.Create<double>();
        _dontCareString = fixture.Create<string>();
        double extractionVolume = 1;
        _randomMoistureContent = dontCareDouble;
        var ohAnalyzer = new OHAnalyzer(new QualitativeFirst(), new ServingAndContainerAnalyzer());

        _sut = new OHReplicatePanelAnalyzer(ohAnalyzer);
        _aliquotInfo = SetupFactory.CreateAliquotInfo(
            extractionVolume,
            1,
            0.0251,
            0.125,
            11.915,
            _dontCareString);
    }

    [Fact]
    public void AnalyzeTerpenesReplicate_NonPlant_Ryan_Results()
    {

        _aliquotInfo = SetupFactory.CreateAliquotInfo(
            0.0075,
            1,
            0.5443,
            10,
            113.718,
            _dontCareString);

        var expectedConcentration = 1.56693;
        var expectedLoq = 0.13779;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, 0.00001);
        result.LLoq.Should().BeApproximately(expectedLoq, 0.00001);
    }

    [Fact]
    public void AnalyzeTerpenesReplicate_NonPlant_Results()
    {
        var expectedConcentration = 474.70120;
        var expectedLoq = 4.98008;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, 0.00001);
        result.LLoq.Should().BeApproximately(expectedLoq, 0.00001);
    }
        
    [Fact]
    public void AnalyzeTerpenesReplicateResults_NonPlant_Throws_If_Null_SampleWeight()
    {
        _aliquotInfo.WetWeightG = null;

        Action act = () => _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        act.Should().Throw<InvalidOperationException>().Where(e => e.Message.Contains("sample weight"));
    }

    [Fact]
    public void AnalyzeTerpenesReplicateResults_NonPlant_Yields_Null_Results_If_Null_Dilution()
    {
        _aliquotInfo.FinalDilutionFactor = null;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeNull("concentration");
        result.LLoq.Should().BeNull("loq");
    }

    [Fact]
    public void AnalyzeTerpenesReplicateResults_NonPlant_Yields_Not_Null_Results_If_No_PercentMoisture()
    {
        var percentMoisture = (double?) null;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().NotBeNull("concentration");
        result.LLoq.Should().NotBeNull("loq");
    }

    [Theory]
    [InlineData(11.4, 474.70120, 4.98008)]
    [InlineData(24.8, 474.70120, 4.98008)]
    [InlineData(null, 474.70120, 4.98008)]
    public void AnalyzeTerpeneReplicateResults_NonPlant_Concentration_And_Loq_Dont_Vary_With_MoistureContent(
        double? moistureContent,
        double expectedConcentration,
        double expectedLoq)
    {
        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);
            
        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .00001, $"moisture content {moistureContent}");
        result.LLoq.Should().BeApproximately(expectedLoq, .00001, $"moisture content {moistureContent}");
    }

    [Theory]
    [InlineData(1, 474.70120, 4.98008)]
    [InlineData(2, 949.40239, 9.960156)] 
    public void AnalyzeTerpeneReplicateResults_NonPlant_Concentration_And_Loq_Varies_With_Dilution(
        double dilution,
        double expectedConcentration,
        double expectedLoq)
    {
        _aliquotInfo.FinalDilutionFactor = dilution;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;
        result.Concentration.Should().BeApproximately(expectedConcentration, .00001, $"moisture content {_randomMoistureContent}");
        result.LLoq.Should().BeApproximately(expectedLoq, .00001, $"moisture content {_randomMoistureContent}");
    }

    [Theory]

    [InlineData(1, 474.70120, 4.98008)]
    [InlineData(0.0075, 3.56026, 0.03735)]
    [InlineData(0.005, 2.37351, 0.0249)]
    public void AnalyzeTerpenesReplicate_NonPlant_Concentration_And_Loq_Vary_With_ExtractionVolume(
        double extractionVolume,
        double expectedConcentration,
        double expectedLoq)
    {
        _aliquotInfo.ExtractionVolumeL = extractionVolume;

        _sut.AnalyzeTerpeneReplicateResults(_aliquotInfo);

        var result = _aliquotInfo.ReplicateResult;

        result.Concentration.Should().BeApproximately(expectedConcentration, 0.00001);
        result.LLoq.Should().BeApproximately(expectedLoq, 0.00001);
    }
}