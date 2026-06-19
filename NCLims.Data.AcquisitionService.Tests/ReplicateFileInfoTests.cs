using Xunit;
using FluentAssertions;
using NCLims.Business.FileParsers;

namespace NCLims.Data.AcquisitionService.Tests;

public class ReplicateFileInfoTests
{
    [Fact]
    public void ValidSampleSignature_ReturnsFalseIfEmptyWhitespaceOrNull()
    {
        ReplicateFileInfo.ValidSampleName(null)
            .Should().BeFalse("SampleId cannot be null");

        ReplicateFileInfo.ValidSampleName(string.Empty)
            .Should().BeFalse("SampleId cannot be empty");

        ReplicateFileInfo.ValidSampleName(" ")
            .Should().BeFalse("SampleId cannot be whitespace");
    }

    [Fact]
    public void ValidSampleSignature_ReturnsFalseIfSampleSignatureHasWhitespace()
    {
        ReplicateFileInfo.ValidSampleName("123 4")
            .Should().BeFalse("SampleId cannot contain whitespace");
    }

    [Fact]
    public void ValidSampleSignature_ReturnsFalseIfSampleSignatureMoreThanTwoFields()
    {
        ReplicateFileInfo.ValidSampleName("12346")
            .Should().BeTrue("SampleId can have one field.");
        ReplicateFileInfo.ValidSampleName("12346-7")
            .Should().BeTrue("SampleId can have two fields.");
        ReplicateFileInfo.ValidSampleName("12346-7-5")
            .Should().BeFalse("SampleId cannot have more than two fields");
    }

    [Fact]
    public void ValidSampleSignature_ReturnsFalseIfSampleNumberIsNotAllDigits()
    {
        ReplicateFileInfo.ValidSampleName("a13454_1")
            .Should().BeFalse("sample number should be all digits.");
    }

    [Fact]
    public void ValidSampleSignature_ReturnsFalseIfReplicateNumberIsNotAllDigits()
    {
        ReplicateFileInfo.ValidSampleName("13454_a1")
            .Should().BeFalse("replicte number should be all digits.");
    }

    [Fact]
    public void ParseSampleName_FillsInSampleNumber()
    {
        var sampleNumber = 123456;
        var replicateNumber = 7;
        var sampleName = $"{sampleNumber}-{replicateNumber}";

        var sut = new ReplicateFileInfo();
        sut.ParseSampleName(sampleName);

        sut.LabSampleNr.Should().Be(sampleNumber);
    }

    [Fact]
    public void ParseSampleName_FillsInGivenReplicateNumber()
    {
        var sampleNumber = 123456;
        var replicateNumber = 7;
        var sampleName = $"{sampleNumber}-{replicateNumber}";

        var sut = new ReplicateFileInfo();
        sut.ParseSampleName(sampleName);

        sut.ReplicateNumber.Should().Be(replicateNumber);
    }

    [Fact]
    public void ParseSampleName_DefaultsToReplicateNumberOf1()
    {
        var sampleNumber = 123456;
        var sampleName = $"{sampleNumber}";

        var sut = new ReplicateFileInfo();
        sut.ParseSampleName(sampleName);

        sut.ReplicateNumber.Should().Be(1);
    }
}