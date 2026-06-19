using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using AutoFixture;
using FluentAssertions;
using NCLims.Business;
using Xunit;

namespace NCLims.BusinessTests;

public class ReportQueueIndicatorServiceTests
{

    // Happy Path
    [Fact]
    [Trait("AddReport", "Unit")]
    public async Task Multithread_AddReport()
    {
        // Arrange
        var fixture = new Fixture();
        var isUnitTesting = true;
        var threadSleepTimeInMS = 10000;
        var labId1 = fixture.Create<int>();
        var labId2 = fixture.Create<int>();
        Stopwatch stopwatch1 = new Stopwatch();
        Stopwatch stopwatch2 = new Stopwatch();

        var sut = new ReportQueueIndicatorService(isUnitTesting, threadSleepTimeInMS);

        Thread th = new Thread(() =>
        {
            sut.SetReportInQueue(labId1);
            stopwatch1.Stop();
        });

        stopwatch1.Start();
        th.Start();

        Thread.Sleep(100);

        Thread th1 = new Thread(() =>
        {
            sut.SetReportInQueue(labId2);
            stopwatch2.Stop();
        });

        stopwatch2.Start();
        th1.Start();

        Thread.Sleep((threadSleepTimeInMS * 2) + 1000);

        stopwatch1.ElapsedMilliseconds.Should().BeCloseTo(threadSleepTimeInMS, 100);

        stopwatch2.ElapsedMilliseconds.Should().BeCloseTo(threadSleepTimeInMS * 2, 100);
    }

}