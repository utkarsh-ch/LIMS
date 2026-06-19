using FluentAssertions;
using System;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Xunit;

namespace NCLims.NewBatchTests;

public class SampleNameTests
{
    //public SampleNameTests()
    //{
    //}

    //#region SetSampleName



    //[Fact]
    //public void SetSampleName_ThrowsOnNullGivenSampleNamer()
    //{
    //    var sut = new SampleSpecification();
    //    var exception = Record.Exception(() => sut.SetFullSampleName(null));
    //    exception.Message.Should().Contain("null");
    //}

    [Fact]
    public void SetSampleName_ThrowsOnNullBaseNr()
    {
        var exception = () => new SampleSpecification(null, 1);
        exception.Should().Throw<ArgumentNullException>() ;
    }


    // Type 1 {ManifestSampleNr}{ReplicateLetter*}
    [Fact]
    public void ConstructsType1Rep1()
    {
        var givenSampleName = "12345";
        var sut = new SampleSpecification(givenSampleName, 1);

        sut.ControlType.Should().BeNull();
        sut.LabSampleNr.Should().Be(givenSampleName);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(1);
        sut.FullSampleName.Should().Be(givenSampleName);
    }

    // Type 1 {ManifestSampleNr}{ReplicateLetter*}
    [Fact]
    public void ConstructsType1Rep2()
    {
        var givenSampleName = "12345";
        var expectedFullName = $"{givenSampleName}b";
        var sut = new SampleSpecification(givenSampleName, 2);

        sut.ControlType.Should().BeNull();
        sut.LabSampleNr.Should().Be(givenSampleName);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(2);
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    // Type 1 {ManifestSampleNr}{ReplicateLetter*}
    [Fact]
    public void ConstructsType1ThrowsOnRepNumberLT1()
    {
        var act = () => new SampleSpecification("12345", 0);
        act.Should().Throw<Exception>();
    }



    // Type 2 {ManifestSampleNr}{ReplicateLetter*}
    [Fact]
    public void ConstructsType2Rep1WithCtl()
    {
        var givenSampleName = "12345";
        var expectedFullName = "12345-DUP";

    var sut = new SampleSpecification(givenSampleName, ControlSampleType.DUP, 1);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().Be(givenSampleName);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(1); 
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    // Type 2: {ManifestSampleNr}{ReplicateLetter*}-{ControlType*}

    [Fact]
    public void ConstructsType2Rep1WithCtlIndex2()
    {
        var givenSampleName = "12345";
        var expectedFullName = "12345-DUP2";
        var sut = new SampleSpecification(givenSampleName, ControlSampleType.DUP, 2);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().Be(givenSampleName);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(2);
        sut.ReplicateIndex.Should().Be(1); 
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    [Fact]
    public void ConstructsType2Rep2WithCtlIndex2()
    {
        var givenSampleName = "12345";
        var expectedFullName = "12345b-DUP2";
        var sut = new SampleSpecification(givenSampleName, 2, ControlSampleType.DUP, 2);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().Be(givenSampleName);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ReplicateIndex.Should().Be(2);
        sut.ControlTypeIndex.Should().Be(2);
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsType3WithDUPCtl()
    {
        var givenSampleName = "PR12345";
        var expectedFullName = "PR12345-DUP";
        var sut = new SampleSpecification(givenSampleName, ControlSampleType.DUP, 1);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().Be("PR12345");
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(1);
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsType3WithDUPCtl2()
    {
        var givenSampleName = "PR12345";
        var expectedFullName = "PR12345-DUP2";
        var sut = new SampleSpecification(givenSampleName, ControlSampleType.DUP, 2);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().Be("PR12345");
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(2);
        sut.ReplicateIndex.Should().Be(1);
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsType3WithRepDUPCtl2ThrowsWithAnyRepNumber()
    {
        var givenSampleName = "PR12345";
        var expectedFullName = "PR12345-DUP2" ;
            
        Action act = () => new SampleSpecification(givenSampleName, 1, ControlSampleType.DUP, 2);

        act.Should().Throw<Exception>();
    }

    // Type 4: {AnalyticalBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsType4WithDUPCtl2()
    {
        var givenSampleName = "AN12345";
        var expectedFullName = "AN12345-DUP2";
        var sut = new SampleSpecification(givenSampleName, ControlSampleType.DUP, 2);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().Be(givenSampleName);
        sut.ControlTypeIndex.Should().Be(2);
        sut.ReplicateIndex.Should().Be(1);
        sut.FullSampleName.Should().Be(expectedFullName);
    }

    // Type 1: {ManifestSampleNr}{ReplicateLetter*}
    [Fact]
    public void ConstructsFromType1TrivialFullName()
    {
        var fullName = "12345";
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().BeNull();
        sut.LabSampleNr.Should().Be(fullName);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(1);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 1: {ManifestSampleNr}{ReplicateLetter*}
    [Fact]
    public void ConstructsFromType1WithReplicateGreaterThan1()
    {
        var fullName = "12345b";
        var expectedLabSampleNr = "12345";
        var expectedReplicateIndex = 2;
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().BeNull();
        sut.LabSampleNr.Should().Be(expectedLabSampleNr);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 2: {ManifestSampleNr}{ReplicateLetter*}-{ControlType*}
    [Fact]
    public void ConstructsFromTrvialType2()
    {
        var fullName = "12345-DUP";
        var expectedLabSampleNr = "12345";
        var expectedReplicateIndex = 1;
        var expectedControlType = "DUP";
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().Be(expectedLabSampleNr);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 2: {ManifestSampleNr}{ReplicateLetter*}-{ControlType*}
    [Fact]
    public void ConstructsFromType2WithReplicateGT1()
    {
        var fullName = "12345b-DUP";
        var expectedLabSampleNr = "12345";
        var expectedReplicateIndex = 2;
        var expectedControlType = "DUP";
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().Be(expectedLabSampleNr);
        sut.PrepBatchNr.Should().BeNull();
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(1);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsFromType3()
    {
        var fullName = "PR12345-DUP";
        var expectedLabSampleNr = "PR12345";
        var expectedReplicateIndex = 1;
        var expectedControlType = "DUP";
        var expectedControlIndex = 1;
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().Be(expectedLabSampleNr);
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(expectedControlIndex);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsFromType3WithControlIndex()
    {
        var fullName = "PR12345-DUP2";
        var expectedLabSampleNr = "PR12345";
        var expectedReplicateIndex = 1;
        var expectedControlType = "DUP";
        var expectedControlIndex = 2;
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().Be(expectedLabSampleNr);
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(expectedControlIndex);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsFromType4()
    {
        var fullName = "PR12345-DUP";
        var expectedLabSampleNr = "PR12345";
        var expectedReplicateIndex = 1;
        var expectedControlType = "DUP";
        var expectedControlIndex = 1;
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().Be(expectedLabSampleNr);
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(expectedControlIndex);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }

    // Type 3: {PrepBatchNr}-{ControlType}{ControlTypeIndex*}
    [Fact]
    public void ConstructsFromType4WithControlIndex()
    {
        var fullName = "PR12345-DUP2";
        var expectedLabSampleNr = "PR12345";
        var expectedReplicateIndex = 1;
        var expectedControlType = "DUP";
        var expectedControlIndex = 2;
        var sut = new SampleSpecification(fullName);

        sut.ControlType.Should().Be("DUP");
        sut.LabSampleNr.Should().BeNull();
        sut.PrepBatchNr.Should().Be(expectedLabSampleNr);
        sut.AnalyticalBatchNr.Should().BeNull();
        sut.ControlTypeIndex.Should().Be(expectedControlIndex);
        sut.ReplicateIndex.Should().Be(expectedReplicateIndex);
        sut.FullSampleName.Should().Be(fullName);
    }








    //#endregion
}