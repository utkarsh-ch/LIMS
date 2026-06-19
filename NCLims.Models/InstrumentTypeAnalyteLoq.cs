using System;
using JetBrains.Annotations;

namespace NCLims.Models;

public class InstrumentTypeAnalyteLoq : DynamicRowModel
{
    public double? InstrumentLLoq { get; set; }
    public double? InstrumentULoq { get; set; }
    public int InstrumentTypeId { get; set; }
    public InstrumentType InstrumentType { get; set; }
}