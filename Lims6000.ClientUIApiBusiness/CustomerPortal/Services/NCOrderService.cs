using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NCLims.Data;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Services
{
    public class NCOrderService : INCOrderService
    {
        private readonly NCLimsContextFactory _ctxFactory;
        private readonly ILogger<NCOrderService> _logger;

        public NCOrderService(NCLimsContextFactory ctxFactory, ILogger<NCOrderService> logger)
        {
            _ctxFactory = ctxFactory;
            _logger = logger;
        }

        public async Task<NCOrdersPagedResult> GetOrdersGridAsync(int clientId, GridFilterRequest request)
        {
            _logger.LogInformation($"Fetching orders grid for client {clientId}, page {request.Page}, pageSize {request.PageSize}");
            
            using var ctx = _ctxFactory.Create;
            return await NCOrderRs.FetchOrdersGrid(ctx, clientId, request);
        }

        public async Task<NCOrderDetailRs?> GetOrderByIdAsync(int clientId, int orderId)
        {
            _logger.LogInformation($"Fetching order {orderId} for client {clientId}");
            
            using var ctx = _ctxFactory.Create;
            return await NCOrderRs.FetchOrderById(ctx, clientId, orderId);
        }
    }
}