using System;
using Ardalis.GuardClauses;
using FluentAssertions;
using Xunit;

namespace NCLims.Utilities.Tests;

public class GuardExtensionsTests
{
    [Fact]
    public void NotEqual_DoesNotThrowIfEqual()
    {
        Action act = () => Guard.Against.NotEqual(10, 10);
        act.Should().NotThrow("Because they are equal");
    }

    [Fact]
    public void NotEqual_ThrowsIfNotEqual()
    {
        Action act = () => Guard.Against.NotEqual(10, 11);
        act.Should().Throw<GuardException>().WithMessage("*not equal*");
    }

    [Fact]
    public void Any_ThrowsIfAnyHaveTheGivenPredicate()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = null } };
        Action act = () => Guard.Against.Any(nonEmptySequence, s => s.IntThing == 5, "");
        act.Should().Throw<GuardException>("*empty*");
    }

    [Fact]
    public void Any_DoesNotThrowIfNoneHaveTheGivenPredicate()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = null } };
        Action act = () => Guard.Against.Any(nonEmptySequence, s => s.IntThing == 6, "");
        act.Should().NotThrow();
    }

    [Fact]
    public void None_ThrowsIfNoneWithGivenPredicate()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = null } };
        Action act = () => Guard.Against.None(nonEmptySequence, t => t.IntThing == 6, "hey there");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void None_DoesNotThrowIfEmpty()
    {
        var nonEmptySequence = new TestClass[0];
        Action act = () => Guard.Against.None(nonEmptySequence, t => t.IntThing == 5, "");
        act.Should().NotThrow();
    }


    [Fact]
    public void Empty_DoesNotThrowIfNotEmpty()
    {
        var nonEmptySequence = new[] {1, 2, 3};
        Action act = () => Guard.Against.Empty(nonEmptySequence, "");
        act.Should().NotThrow();
    }

    [Fact]
    public void Empty_ThrowsIfEmpty()
    {
        var nonEmptySequence = new int[] { };
        Action act = () => Guard.Against.Empty(nonEmptySequence, "");
        act.Should().Throw<GuardException>("*empty*");
    }

    [Fact]
    public void All_ThrowsIfAllHaveGivenPredicate()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = 5 } };
        Action act = () => Guard.Against.All(nonEmptySequence, t => t.IntThing == 5, "hey there");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void All_DoesNotThrowIfNotAllHaveGivenPredicate()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = 6 } };
        Action act = () => Guard.Against.All(nonEmptySequence, t => t.IntThing == 5, "");
        act.Should().NotThrow();
    }

    [Fact]
    public void NullIn_ThrowsIfNullInSequence()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, null };
        Action act = () => Guard.Against.NullIn(nonEmptySequence, "hey there");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void NullIn_DoesNotThrowIfNoNullInSequence()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = 6 } };
        Action act = () => Guard.Against.NullIn(nonEmptySequence, "");
        act.Should().NotThrow();
    }

    [Fact]
    public void Distinct_ThrowsIfGivenSelectorIsDistinct()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass { IntThing = 6 } };
        Action act = () => Guard.Against.Distinct(nonEmptySequence, s => s.IntThing, "hey there");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void Distinct_DoesNotThrowIfGivenSelectorIsNotDistinct()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = 5 }, new TestClass { IntThing = 7} };
        Action act = () => Guard.Against.Distinct(nonEmptySequence, t => t.IntThing, "");
        act.Should().NotThrow();
    }

    [Fact]
    public void NotDistinct_ThrowsIfGivenSelectorIsNotDistinct()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass { IntThing = 5 } };
        Action act = () => Guard.Against.NotDistinct(nonEmptySequence, s => s.IntThing, "hey there");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void NotDistinct_DoesNotThrowIfGivenSelectorIsDistinct()
    {
        var nonEmptySequence = new[] { new TestClass { IntThing = 5 }, new TestClass() { IntThing = 6 } };
        Action act = () => Guard.Against.NotDistinct(nonEmptySequence, t => t.IntThing, "");
        act.Should().NotThrow();
    }
    
    [Fact]
    public void IsTrue_ThrowsIfConditionIsTrue()
    {
        var bigger = 9;
        var smaller = 7;
        Action act = () => Guard.Against.IsTrue(bigger > smaller, "");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void IsTrue_DoesNotThrowIfConditionIsFalse()
    {
        var bigger = 9;
        var smaller = 7;
        Action act = () => Guard.Against.IsTrue(bigger < smaller, "");
        act.Should().NotThrow();
    }

    [Fact]
    public void IsFalse_ThrowsIfConditionIsFalse()
    {
        var bigger = 9;
        var smaller = 7;
        Action act = () => Guard.Against.IsFalse(bigger == smaller, "");
        act.Should().Throw<GuardException>("*hey there*");
    }

    [Fact]
    public void IsFalse_DoesNotThrowIfConditionIsTrue()
    {
        var bigger = 9;
        var smaller = 7;
        Action act = () => Guard.Against.IsFalse(bigger > smaller, "");
        act.Should().NotThrow();
    }

    public class TestClass
    {
        public int? IntThing { get; set; }
    }
}