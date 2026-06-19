using Microsoft.EntityFrameworkCore;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;

public partial class UserLabRs
{
    public static async Task<List<UserLabRs>> FetchUeUserLabRss(IQueryable<UserLab> query)
    {
        var ret = await query
            .OrderByDescending(q => q.IsDefault)
            .ThenBy(q => q.Lab.Name)
            .Select(q => new UserLabRs
        {
            LabId = q.LabId,
            IsDefaultLab = q.IsDefault,
            LabName = q.Lab.Name,
            StateAbbreviation = q.Lab.State.Abbreviation,
            StateId = q.Lab.StateId,
            UserId = q.AspNetUserId,
            UserLabId = q.Id
        }).ToListAsync();
        return ret;
    }
}