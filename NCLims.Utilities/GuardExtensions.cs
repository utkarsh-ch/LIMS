using System;
using System.Collections.Generic;
using System.Linq;

// ReSharper disable once CheckNamespace
namespace Ardalis.GuardClauses;

public static class GuardExtensions
{
    public static IGuardClause NotEqual(this IGuardClause guardClause, int int1, int int2, string message = null)
    {
        if (int1 != int2)
            throw new GuardException($"{int1} not equal {int2} - {message}");
        return guardClause;
    }

    public static IGuardClause Any<T>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        AssertNone(sequence, predicate, message);
        return guardClause;
    }

    public static IGuardClause None<T>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        AssertAny(sequence, predicate, message);
        return guardClause;
    }

    public static IGuardClause Empty<T>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        string message)
    {
        if (!sequence.Any())
            throw new GuardException(message);
        return guardClause;
    }

    public static IGuardClause All<T>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        AssertNotAll(sequence, predicate, message);
        return guardClause;
    }

    public static IGuardClause NullIn<T>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        string message)
    {
        AssertNoNullIn(sequence, message);
        return guardClause;
    }

    public static IGuardClause Distinct<T, TResult>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        Func<T, TResult> selector,
        string message
    )
    {
        AssertNotDistinct(sequence, selector, message);
        return guardClause;
    }

    public static IGuardClause NotDistinct<T, TResult>(
        this IGuardClause guardClause,
        IEnumerable<T> sequence,
        Func<T, TResult> selector,
        string message
    )
    {
        AssertAllDistinct(sequence, selector, message);
        return guardClause;
    }
        
    public static IGuardClause IsTrue(
        this IGuardClause guardClause,
        bool condition, 
        string message)
    {
        if (condition)
            throw new GuardException(message);
        return guardClause;
    }

    public static IGuardClause IsFalse(
        this IGuardClause guardClause,
        bool condition,
        string message)
    {
        if (!condition)
            throw new GuardException(message);
        return guardClause;
    }

    private static void AssertAny<T>(
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        if (!sequence.Any()) return;
        AssertTrue(() => sequence.Any(predicate), message);
    }

    private static void AssertAll<T>(
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        if (!sequence.Any()) return;
        AssertTrue(() => sequence.All(predicate), message);
    }

    private static void AssertNone<T>(
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        if (!sequence.Any()) return;
        AssertFalse(() => sequence.Any(predicate), message);
    }

    private static void AssertNotAll<T>(
        IEnumerable<T> sequence,
        Func<T, bool> predicate,
        string message)
    {
        if (!sequence.Any()) return;
        AssertFalse(() => sequence.All(predicate), message);
    }

    private static void AssertNoNullIn<T>(
        IEnumerable<T> sequence,
        string message) => AssertAll(sequence, item => item != null, message);

    private static void AssertNotDistinct<T, TResult>(
        IEnumerable<T> sequence,
        Func<T, TResult> selector,
        string message)
    {
        if (!sequence.Any()) return;
        if (sequence.Count() == 1) return;
        var distinctCount = sequence.Select(selector).Distinct().Count();
        var allCount = sequence.Count();
        var distinct = distinctCount == allCount;
        if (distinct)
            throw new GuardException(message);
    }

    private static void AssertAllDistinct<T, TResult>(
        IEnumerable<T> sequence,
        Func<T, TResult> selector,
        string message)
    {
        if (!sequence.Any()) return;
        if (sequence.Select(selector).Distinct().Count() != sequence.Count())
            throw new GuardException(message);
    }

    private static void AssertTrue(Func<bool> predicate, string message)
    {
        if (!predicate())
            throw new GuardException(message);
    }

    private static void AssertFalse(Func<bool> predicate, string message)
    {
        if (predicate())
            throw new GuardException(message);
    }
}

public class GuardException : Exception
{
    public GuardException()
    {

    }

    public GuardException(string message)
        : base(message)
    {

    }
}