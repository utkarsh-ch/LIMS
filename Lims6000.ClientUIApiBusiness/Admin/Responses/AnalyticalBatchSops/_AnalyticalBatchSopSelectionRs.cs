using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using Microsoft.EntityFrameworkCore;
using NCLims.Models.Lims6000;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;

public partial class AnalyticalBatchSopSelectionRs : BatchSopSelectionRs
{
    public static async Task<List<AnalyticalBatchSopSelectionRs>> FetchPrepBatchSopSelectionRs(IQueryable<AnalyticalBatchSop> query)
    {
        var ret = await query.Select(absop => new AnalyticalBatchSopSelectionRs
        {
            BatchSopId = absop.Id,
            LabId = absop.LabId,
            Name = absop.Name,
            Sop = absop.Sop,
            Version = absop.Version,
            SopGroup = absop.SopGroup,
            BatchCount = absop.AnalyticalBatches.Count
        }
        ).ToListAsync();
        return ret;
    }
}