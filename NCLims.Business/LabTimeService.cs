using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Utilities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NCLims.Business
{
    public interface ILabTimeService
    {
        Task<DateTime> GetTAT(int? testCategoryId, List<int?> panelIds, int labId, bool hasAdditionalTests, bool isEarlyStart = false);
    }
    [Obsolete("This needs to be modified to no longer use Panels", false)]
    public class LabTimeService : ILabTimeService
    {
        private readonly INCLimsContextFactory _ctxFactory;
        private readonly int _additionalTestCategoryId = 4;
        private readonly int _researchAndDevelopmentCategoryId = 3;
        private readonly string _microbialPanelSlug = "MICRO";

        public LabTimeService(INCLimsContextFactory ctxFactory)
        {
            Guard.Against.Null(ctxFactory, nameof(ctxFactory));

            _ctxFactory = ctxFactory;
        }

        public async Task<DateTime> GetTAT(int? testCategoryId, List<int?> panelIds, int labId, bool hasAdditionalTests, bool isEarlyStart = false)
        {
            await using var ctx = _ctxFactory.Create;

            var isMich = await ctx.Labs.AnyAsync(l => l.Id == labId && l.Slug == "NCTLM");

            // Todo: Fix this.
        //    var microbialPanelId = (await ctx.Panels.SingleAsync(p => p.Slug == _microbialPanelSlug && p.LabId == labId)).Id;
        var microbialPanelId = 0;
            var isResearchAndDevelopment = testCategoryId == _researchAndDevelopmentCategoryId;
            var isMicroSelected = panelIds?.Contains(microbialPanelId);

            testCategoryId = (hasAdditionalTests && !isResearchAndDevelopment && isMich) ? _additionalTestCategoryId : testCategoryId;

            var todayDate = DateTime.Today;

            var neededBy = await ctx.NeededBy
                .SingleOrDefaultAsync(n =>
                    n.TestCategoryId == testCategoryId
                    && n.LabId == labId
                    && n.ReceivedDow == todayDate.DayOfWeek
                    && n.IsEarlyStart == isEarlyStart
                    && (n.MicroSelected == isMicroSelected || n.MicroSelected == null));

            if (neededBy != null)
            {
                return todayDate.Next(neededBy.NeededByDow, neededBy.NeededByTime);
            }

            return todayDate;
        }
    }
}
