using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public interface INCClientService
    {
        /// <summary>
        /// Gets clients list for sidebar with search filtering - now filtered by specific clientId
        /// </summary>
        /// <param name="clientId">Client ID from JWT claims</param>
        /// <param name="search">Search term for client name/DBA</param>
        /// <returns>List containing only the authenticated user's client</returns>
        Task<List<NCClientSummaryRs>> GetClientsListAsync(int clientId, string? search = null);

        /// <summary>
        /// Gets detailed client information by ID
        /// </summary>
        /// <param name="clientId">Client ID</param>
        /// <param name="labId">Lab ID for security</param>
        /// <returns>Complete client details with licenses</returns>
        Task<NCClientDetailRs?> GetClientByIdAsync(int clientId, int labId);

        /// <summary>
        /// Gets client statistics for dashboard
        /// </summary>
        /// <param name="clientId">Client ID</param>
        /// <param name="labId">Lab ID for security</param>
        /// <returns>Client activity statistics</returns>
        Task<NCClientStatsRs> GetClientStatsAsync(int clientId, int labId);

        /// <summary>
        /// Gets overall clients statistics for header
        /// </summary>
        /// <param name="labId">Lab ID from context</param>
        /// <returns>Overall client statistics</returns>
        Task<NCClientsStatsRs> GetClientsStatsAsync(int labId);

        /// <summary>
        /// Gets team members for a specific client
        /// </summary>
        /// <param name="clientId">Client ID</param>
        /// <param name="labId">Lab ID for security</param>
        /// <returns>List of team members</returns>
        Task<List<NCClientTeamMemberRs>> GetClientTeamAsync(int clientId, int labId);
    }
}