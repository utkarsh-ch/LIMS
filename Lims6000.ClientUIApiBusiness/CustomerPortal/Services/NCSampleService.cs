using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NCLims.Data;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public class NCSampleService : INCSampleService
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly ILogger<NCSampleService> _logger;

        public NCSampleService(NCLimsContextFactory ctxFactory, ILogger<NCSampleService> logger)
        {
            _ctxFactory = ctxFactory;
            _logger = logger;
        }

        public async Task<NCSamplesPagedResult> GetClientSamplesAsync(int clientId, int page, int pageSize, string search = null)
        {
            using var ctx = _ctxFactory.Create;
            return await NCSampleRs.FetchClientSamples(ctx, clientId, page, pageSize, search);
        }

        public async Task<NCSampleRs> GetClientSampleByIdAsync(int clientId, int sampleId)
        {
            using var ctx = _ctxFactory.Create;
            return await NCSampleRs.FetchClientSampleById(ctx, clientId, sampleId);
        }

        public async Task<NCSamplesPagedResult> GetSamplesGridAsync(int clientId, GridFilterRequest request)
        {
            using var ctx = _ctxFactory.Create;
            return await NCSampleRs.FetchSamplesGrid(ctx, clientId, request);
        }

        public async Task<List<ItemCategoryRs>> GetSampleCategoriesAsync(int clientId)
        {
            using var ctx = _ctxFactory.Create;
            
            // Get the client's lab (clients typically work with one lab)
            var client = await ctx.Clients
                .Include(c => c.Lab)
                .Where(c => c.Id == clientId && c.Active)
                .FirstOrDefaultAsync();

            if (client == null || client.Lab == null)
            {
                _logger.LogWarning($"No active client or lab found for client {clientId}");
                return new List<ItemCategoryRs>();
            }

            var labId = client.LabId;
            var stateId = client.Lab.StateId;

            // Get all active ItemCategories for this state
            var itemCategories = await ctx.ItemCategories
                .Where(ic => ic.Active && ic.State.Id == stateId)
                .Select(ic => new ItemCategoryRs
                {
                    Id = ic.Id,
                    Name = ic.Name
                })
                .OrderBy(ic => ic.Name)
                .ToListAsync();

            return itemCategories;
        }
    }
}