using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NCLims.Data;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public class NCClientService : INCClientService
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly ILogger<NCClientService> _logger;

        public NCClientService(NCLimsContextFactory ctxFactory, ILogger<NCClientService> logger)
        {
            _ctxFactory = ctxFactory;
            _logger = logger;
        }

        public async Task<List<NCClientSummaryRs>> GetClientsListAsync(int clientId, string? search = null)
        {
            _logger.LogInformation($"Fetching client {clientId} with search: '{search}'");
            
            using var ctx = _ctxFactory.Create;
            return await NCClientSummaryRs.FetchClientsList(ctx, clientId, search);
        }

        public async Task<NCClientDetailRs?> GetClientByIdAsync(int clientId, int labId)
        {
            _logger.LogInformation($"Fetching client {clientId} details for lab {labId}");
            
            using var ctx = _ctxFactory.Create;
            return await NCClientDetailRs.FetchClientById(ctx, clientId, labId);
        }

        public async Task<NCClientStatsRs> GetClientStatsAsync(int clientId, int labId)
        {
            _logger.LogInformation($"Fetching statistics for client {clientId} in lab {labId}");
            
            using var ctx = _ctxFactory.Create;
            return await NCClientStatsRs.FetchClientStats(ctx, clientId, labId);
        }

        public async Task<NCClientsStatsRs> GetClientsStatsAsync(int labId)
        {
            _logger.LogInformation($"Fetching overall clients statistics for lab {labId}");
            
            using var ctx = _ctxFactory.Create;
            return await NCClientsStatsRs.FetchClientsStats(ctx, labId);
        }

        public async Task<List<NCClientTeamMemberRs>> GetClientTeamAsync(int clientId, int labId)
        {
            _logger.LogInformation($"Fetching team members for client {clientId} in lab {labId}");
            
            using var ctx = _ctxFactory.Create;
            return await NCClientTeamMemberRs.FetchClientTeam(ctx, clientId, labId);
        }
    }
}