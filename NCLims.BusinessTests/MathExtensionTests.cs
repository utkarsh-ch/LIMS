using System;
using FluentAssertions;
using NCLims.Business;
using Xunit;

namespace NCLims.BusinessTests;

public class MathExtensionTests
{
    [Fact]
    public void STdDev_ThrowsIfGivenValuesIsNull()
    {
        double[] values = null;
        Action act = () => values.StdDev();

        act.Should().Throw<ArgumentNullException>().WithMessage("*values*");
    }

    [Fact]
    public void STdDev_ReturnsNullIfGivenLessThanThreeValues()
    {
        double[] values = { 1, 2,};
        var result = values.StdDev();
        result.Should().BeNull();
    }

    [Fact]
    public void STdDev_ReturnsStdDevWhenGivenMoreThanTwoValues()
    {
        double[] values = { 1.1, 2.5, 3.7};
        var result = values.StdDev();
        result.Should().BeApproximately(1.3012814197295424, .000000001);
    }

    [Fact]
    public void RSD_ReturnsProperValues()
    {
        double[] values = { 1.1, 2.5, 3.7 };
        var std = values.StdDev();
        var result = values.Rsd(std);
        result.Should().BeApproximately(53.477318619022284, .000000001);
    }

    [Fact]
    public void RPD_ReturnsProperValues()
    {
        double[] values = { 1.1, 3.7 };
        var result = MathExtensions.Rpd(values[0], values[1]);
        result.Should().BeApproximately(expectedValue: 108.333333333333, .000000001);
    }

    [Fact]
    public void RoundToSignificantDigits_ReturnsNullIfGivenNull()
    {
        var result = MathExtensions.RoundToSignificantDigits(null, 3);
        result.Should().BeNull();
    }

    [Theory]
    [InlineData(1.23, "1.23")]
    [InlineData(12.3, "12.3")]
    [InlineData(123, "123")]
    [InlineData(1234, "1230")]
    [InlineData(1235, "1240")]
    [InlineData(0.000001, "0.00000100")]
    [InlineData(0.00001, "0.0000100")]
    [InlineData(0.0000110, "0.0000110")]
    [InlineData(0.0001, "0.000100")]
    [InlineData(0.01, "0.0100")]
    [InlineData(0.0101, "0.0101")]
    [InlineData(0.010001, "0.0100")]
    [InlineData(0.1, "0.100")]
    [InlineData(1.0, "1.00")]
    [InlineData(10.0, "10.0")]
    [InlineData(100, "100")]
    [InlineData(1000, "1000")]
    [InlineData(10000, "10000")]
    [InlineData(100000, "100000")]
    [InlineData(1000000, "1000000")]
    [InlineData(10000000, "10000000")]
    [InlineData(1234000.2, "1230000")]
    public void RoundToSignificantDigits_ReturnsThreeDigitsIfTrailingDigitIsZero(double value, string expected)
    {
        var result = value.RoundToSignificantDigits(3);
        result.Should().Be(expected);

    }
}