using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Services;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Responses;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;
using Lims6000.ClientUIApiBusiness.Admin;

namespace NCLims.App.CustomerPortalControllers
{
    [Route("api/client-portal/orders")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "ClientJwtBearer")]
    public class NCOrdersController : ControllerBase
    {
        private readonly INCOrderService _ncOrderService;
        private readonly ILogger<NCOrdersController> _logger;

        public NCOrdersController(
            INCOrderService ncOrderService,
            ILogger<NCOrdersController> logger)
        {
            _ncOrderService = ncOrderService;
            _logger = logger;
        }

        /// <summary>
        /// Gets orders with server-side pagination, filtering, and sorting for AG-Grid
        /// </summary>
        /// <param name="request">Grid filter request with pagination, filters, and sorting</param>
        /// <returns>Paginated list of orders</returns>
        [HttpPost("grid")]
        public async Task<IActionResult> GetOrdersGrid([FromBody] GridFilterRequest request)
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                // Validate request
                if (request == null)
                {
                    request = new GridFilterRequest { Page = 1, PageSize = 50 };
                }

                // Ensure reasonable page size limits
                request.PageSize = Math.Min(request.PageSize, 500); // Max 500 rows per page
                request.Page = Math.Max(request.Page, 1); // Min page 1

                var result = await _ncOrderService.GetOrdersGridAsync(clientId, request);

                return Ok(new ServiceResponse<NCOrdersPagedResult>
                {
                    Success = true,
                    Data = result,
                    Message = "Orders retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders grid data");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving orders"
                });
            }
        }

        /// <summary>
        /// Gets a single order by ID for the authenticated client
        /// </summary>
        /// <param name="orderId">Order ID</param>
        /// <returns>Order details</returns>
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                var order = await _ncOrderService.GetOrderByIdAsync(clientId, orderId);
                
                if (order == null)
                {
                    return NotFound(new ServiceResponse<object>
                    {
                        Success = false,
                        Message = "Order not found or access denied"
                    });
                }

                return Ok(new ServiceResponse<NCOrderDetailRs>
                {
                    Success = true,
                    Data = order,
                    Message = "Order retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving order {orderId}");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the order"
                });
            }
        }

        /// <summary>
        /// AG-Grid server-side datasource endpoint - alternative to the grid POST endpoint
        /// This endpoint matches the pattern expected by AG-Grid's server-side row model
        /// </summary>
        [HttpPost("datasource")]
        public async Task<IActionResult> GetOrdersDatasource([FromBody] GridFilterRequest request)
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                // Validate request
                if (request == null)
                {
                    request = new GridFilterRequest { Page = 1, PageSize = 50 };
                }

                var result = await _ncOrderService.GetOrdersGridAsync(clientId, request);

                // Return in AG-Grid expected format
                return Ok(new
                {
                    rowData = result.Items,
                    rowCount = result.TotalCount,
                    success = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders datasource");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving orders"
                });
            }
        }

        /// <summary>
        /// Simple endpoint to get basic order statistics for dashboard
        /// </summary>
        [HttpGet("stats")]
        public async Task<IActionResult> GetOrderStats()
        {
            try
            {
                // Get client ID from JWT claims
                var clientIdClaim = User.FindFirst("ClientId");
                if (clientIdClaim == null || !int.TryParse(clientIdClaim.Value, out var clientId))
                {
                    return Unauthorized(new { message = "Invalid client context" });
                }

                // Get all orders to calculate stats
                var allOrdersRequest = new GridFilterRequest { Page = 1, PageSize = int.MaxValue };
                var allOrders = await _ncOrderService.GetOrdersGridAsync(clientId, allOrdersRequest);

                // Calculate order and sample counts by status
                var placedOrders = allOrders.Items.Where(o => o.Status == "Placed").ToList();
                var processingOrders = allOrders.Items.Where(o => o.Status == "Processing").ToList();
                var completedOrders = allOrders.Items.Where(o => o.Status == "Completed").ToList();

                // Get detailed order data with sample counts for each status group
                var placedSampleCount = 0;
                var processingSampleCount = 0;
                var completedSampleCount = 0;

                foreach (var order in placedOrders)
                {
                    var orderDetail = await _ncOrderService.GetOrderByIdAsync(clientId, order.Id);
                    if (orderDetail != null)
                        placedSampleCount += orderDetail.SampleNumbers?.Count ?? 0;
                }

                foreach (var order in processingOrders)
                {
                    var orderDetail = await _ncOrderService.GetOrderByIdAsync(clientId, order.Id);
                    if (orderDetail != null)
                        processingSampleCount += orderDetail.SampleNumbers?.Count ?? 0;
                }

                foreach (var order in completedOrders)
                {
                    var orderDetail = await _ncOrderService.GetOrderByIdAsync(clientId, order.Id);
                    if (orderDetail != null)
                        completedSampleCount += orderDetail.SampleNumbers?.Count ?? 0;
                }

                var stats = new
                {
                    placed = new { orders = placedOrders.Count, samples = placedSampleCount },
                    processing = new { orders = processingOrders.Count, samples = processingSampleCount },
                    completed = new { orders = completedOrders.Count, samples = completedSampleCount }
                };

                return Ok(new ServiceResponse<object>
                {
                    Success = true,
                    Data = stats,
                    Message = "Order statistics retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order statistics");
                return StatusCode(500, new ServiceResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while retrieving order statistics"
                });
            }
        }
    }
}