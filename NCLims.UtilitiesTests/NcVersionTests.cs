using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using Xunit;

namespace NCLims.Utilities.Tests
{
    public class NcVersionTests
    {
        
        [Trait("Category", "Unit")]
        [Theory]
        [InlineData(1, 2, 3, "1.2.3")]
        [InlineData(0, 0, 0, "0.0.0")]
        [InlineData(1, 0, -1, "1.0")]
         public void Constructor_ParsesGoodVersion(
            int expectedMajor,
            int expectedMinor,
            int expectedRevision,
            string testVersion)
        {
            var sut = new NcVersion(testVersion);

            sut.Major.Should().Be(expectedMajor);
            sut.Minor.Should().Be(expectedMinor);
            sut.Revision.Should().Be(expectedRevision);
        }

        [Trait("Category", "Unit")]
        [Theory]
        [InlineData("1.x.3")]
        [InlineData("bogus")]
        [InlineData("fred")]
        [InlineData("y.5.4")]
        [InlineData("1.4..3")]
        [InlineData("1..4.3")]
        [InlineData("1.")]
        [InlineData("1")]
        [InlineData("1..4.3")]
        [InlineData("")]
        public void Constructor_ThrowsOnInvalidGivenVersionString(string version)
        {
            var act = () => new NcVersion(version);
            act.Should().Throw<ArgumentOutOfRangeException>().WithMessage("*not a valid*");
        }
    }
}
