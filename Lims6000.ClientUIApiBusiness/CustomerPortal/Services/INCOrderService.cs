using System.Threading.Tasks;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public interface INCOrderService
    {
        /// <summary>
        /// Gets orders for a specific client with server-side pagination and filtering for AG-Grid
        /// </summary>
        /// <param name="clientId">Client ID from JWT token</param>
        /// <param name="request">Grid filter request with pagination, filters, and sorting</param>
        /// <returns>Paginated list of orders</returns>
        Task<NCOrdersPagedResult> GetOrdersGridAsync(int clientId, GridFilterRequest request);

        /// <summary>
        /// Gets a single order by ID for the authenticated client
        /// </summary>
        /// <param name="clientId">Client ID from JWT token</param>
        /// <param name="orderId">Order ID</param>
        /// <returns>Order details</returns>
        Task<NCOrderDetailRs?> GetOrderByIdAsync(int clientId, int orderId);
    }
}