using System.Collections.Generic;

namespace NCLims.Business.Lims6000;

public class BenchSheetProcedureVm
{
    public string Section { get; set; }
    public string ProcedureName { get; set; }
    public IList<BenchSheetProcedureItemVm> Items { get; set; } = new List<BenchSheetProcedureItemVm>();
}