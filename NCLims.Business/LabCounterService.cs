using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models;

namespace NCLims.Business;

public interface ILabCounterService
{
    int IncrementAndReturnNewValue(
        int labId, 
        LabCounterService.LabCounters labCounterName, 
        int increment);
}

public class LabCounterService : ILabCounterService
{
    private readonly NCLimsContextFactory _ctxFactory;

    private static readonly Dictionary<string, int> Counters  = new Dictionary<string, int>
    {
        {LabCounters.ManifestNr.GetDescription(), 10000},
        {LabCounters.SampleNr.GetDescription(), 10000},
        {LabCounters.PrepBatchNr.GetDescription(), 10000}
    };

    public LabCounterService(NCLimsContextFactory ctxFactory)
    {
        _ctxFactory = ctxFactory;
    }

    public int IncrementAndReturnNewValue(
        int labId, 
        LabCounters labCounterName, 
        int increment)
    {
        try
        {
            var ret = IncrementAndReturnNewValueX(labId, labCounterName, increment);
            return ret;
        }
        catch (Exception ex)
        {
            if (!ex.Message.Contains("unknown counter")) throw;

            var seed = Counters[labCounterName.GetDescription()];
            CreateNewCounter(labId, labCounterName, seed);
            var ret = IncrementAndReturnNewValueX(labId, labCounterName, increment);
            return ret;
        }
    }

    private int IncrementAndReturnNewValueX(
        int labId, 
        LabCounters labCounterName, 
        int increment)
    {
        using var ctx = _ctxFactory.Create;

        var counterName = labCounterName.GetDescription();
        var labCounter = ctx.LabCounters.FromSqlInterpolated(
            $"IncrementLabCounter {labId}, {counterName}, {increment}").ToArray();
        return labCounter[0].LastValue;
    }

    private void CreateNewCounter(int labId, LabCounters labCounterName, int seed)
    {
        using var ctx = _ctxFactory.Create;
        var newLabCounter = new LabCounter
        {
            LabId = labId,
            CounterName = labCounterName.GetDescription(),
            LastValue = seed,
            DateLastUpdatedUtc = DateTime.Now
        };

        ctx.LabCounters.Add(newLabCounter);
        ctx.SaveChanges();
    }

    public enum LabCounters
    {
        [Description("ManifestNr")]
        ManifestNr = 0,
        [Description("SampleNr")]
        SampleNr = 1,
        [Description("PrepBatchNr")]
        PrepBatchNr = 2
    }
}