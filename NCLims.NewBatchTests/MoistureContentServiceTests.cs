using FluentAssertions;
using NCLims.Business.Lims6000.Analysis;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class MoistureContentServiceTests
    {
        [Fact]
        public void DryWeightFromPcAndWetWeightTest()
        {
            var sut = new MoistureContentService();

            var expectedDryWeight = .22;
            var wetWeight = .25;

            var percentLossOnDrying = sut.PercentLossOnDrying(wetWeight, expectedDryWeight);
            var result = sut.DryWeightFromPcAndWetWeight(percentLossOnDrying, wetWeight);

            result.Should().Be(expectedDryWeight);
        }
    }
}
