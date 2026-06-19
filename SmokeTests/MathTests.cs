using Microsoft.VisualStudio.TestTools.UnitTesting;
using NCLims.Business;
using NCLims.Models.Enums;

namespace SmokeTests;

[TestClass]
public class MathTests
{
    [TestMethod]
    public void StdDev()
    {
        var x = new[] {3.245, 2.556, 3.444};

        var stdev = x.StdDev();

        var rsd = x.Rsd(stdev);

    }

    [TestMethod]
    public void SignificantDigitsTest()
    {
        double? x = (12.5 + 15.6) / 2D;
            
        var y = x.FormatDouble(3, DecimalFormatType.SignificantDigits);
    }
}