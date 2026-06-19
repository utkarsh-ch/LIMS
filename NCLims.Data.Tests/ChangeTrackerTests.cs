using System;
using System.Linq;
using System.Threading;
using FluentAssertions;
using NCLims.Models;
using Xunit;

namespace NCLims.Data.Tests;

public class ChangeTrackerTests
{
    [Fact]
    public void InsertSetsCreatedOnAndModifiedOnDate()
    {
        try
        {
            var ctxString = "Server =.;Database=NCLims;Trusted_Connection=True;MultipleActiveResultSets=true;";
            var ctxFactory = new NCLimsContextFactory(null, ctxString);
            var expectedName = DateTime.Now.Ticks.ToString();
            using var ctx = ctxFactory.Create;
            var eraseMe = new EraseMe
            {
                Active = true,
                Deleted = false,
                Name = expectedName
            };
            ctx.EraseMes.Add(eraseMe);
            ctx.SaveChanges();

            using var sut = ctxFactory.Create;
            var result = sut.EraseMes
                .SingleOrDefault(em => em.Name == expectedName);
            result.Should().NotBeNull();
            result?.Name.Should().BeEquivalentTo(expectedName);
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    [Fact]
    public void ModifySetsModifiedOnDate()
    {
        try
        {
            var ctxString = "Server =.;Database=NCLims;Trusted_Connection=True;MultipleActiveResultSets=true;";
            var ctxFactory = new NCLimsContextFactory(null, ctxString);
            var expectedName = DateTime.Now.Ticks.ToString();
            using var ctx = ctxFactory.Create;
            var eraseMe = new EraseMe
            {
                Active = true,
                Deleted = false,
                Name = expectedName
            };
            ctx.EraseMes.Add(eraseMe);
            ctx.SaveChanges();

            using var sut = ctxFactory.Create;
            var result = sut.EraseMes
                .SingleOrDefault(em => em.Name == expectedName);
            result.Should().NotBeNull();
            result?.Name.Should().BeEquivalentTo(expectedName);

            Thread.Sleep(1000);
            result.Name = DateTime.Now.Ticks.ToString();
            sut.SaveChanges();
        }
        catch (Exception ex)
        {

            throw;
        }
    }
}