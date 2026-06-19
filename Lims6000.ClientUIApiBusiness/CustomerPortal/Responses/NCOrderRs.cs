using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Enums;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Requests;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Responses
{
    public class NCOrderRs
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string ClientName { get; set; }
        public string SampleNumber { get; set; } // First sample number in the order
        public string Status { get; set; } // Derived from sample statuses
        public bool Paid { get; set; } // Default false since no payment tracking
        public string Delivery { get; set; } // Default based on client location
        public DateTime? LastUpdated { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateVerified { get; set; } // Derived from first sample verification
        public DateTime? DateCompleted { get; set; } // Derived when all samples complete

        /// <summary>
        /// Fetches orders for a specific client with server-side pagination and filtering for AG-Grid
        /// Uses Manifest as the "Order" entity
        /// </summary>
        public static async Task<NCOrdersPagedResult> FetchOrdersGrid(
            NCLimsContext ctx,
            int clientId,
            GridFilterRequest request)
        {
            // Build base query - manifests for this client
            var query = ctx.Manifests
                .Include(m => m.ClientStateLicense)
                    .ThenInclude(csl => csl.Client)
                        .ThenInclude(c => c.Lab)
                            .ThenInclude(l => l.State)
                .Include(m => m.Samples.Where(s => s.Active && !s.Deleted))
                .Where(m => m.Active && !m.Deleted
                    && m.ClientStateLicense != null
                    && m.ClientStateLicense.ClientId == clientId);

            // Apply quick filter (search) if provided in request
            if (request.FilterModel != null && request.FilterModel.ContainsKey("quickFilter"))
            {
                var quickFilter = request.FilterModel["quickFilter"];
                if (quickFilter.ValueKind == JsonValueKind.String)
                {
                    var searchText = quickFilter.GetString()?.ToLower();
                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        query = query.Where(m =>
                            (m.MetrcManifestId != null && m.MetrcManifestId.ToLower().Contains(searchText)) ||
                            m.Id.ToString().Contains(searchText) ||
                            (m.ClientStateLicense.Client.Name != null && m.ClientStateLicense.Client.Name.ToLower().Contains(searchText)) ||
                            m.Samples.Any(s => s.LabSampleNr.ToString().Contains(searchText)));
                    }
                }
            }

            // Validate clientId filter matches JWT context if provided
            if (request.FilterModel?.ContainsKey("clientId") == true)
            {
                var clientIdFilter = request.FilterModel["clientId"];
                if (clientIdFilter.TryGetProperty("filter", out var filterClientIdElement) &&
                    filterClientIdElement.TryGetInt32(out var filterClientId) &&
                    filterClientId != clientId)
                {
                    // Client ID mismatch - return empty result for security
                    return new NCOrdersPagedResult
                    {
                        Items = new List<NCOrderRs>(),
                        TotalCount = 0,
                        Page = request.Page,
                        PageSize = request.PageSize,
                        TotalPages = 0
                    };
                }
            }

            // Apply column-specific filters
            if (request.FilterModel != null && request.FilterModel.Any())
            {
                foreach (var filter in request.FilterModel.Where(f => f.Key != "quickFilter"))
                {
                    var columnName = filter.Key;
                    var columnFilter = filter.Value;

                    if (columnFilter.ValueKind == JsonValueKind.Null || columnFilter.ValueKind == JsonValueKind.Undefined) 
                        continue;

                    query = ApplyColumnFilter(query, columnName, columnFilter);
                }
            }

            // Get total count after filtering
            var totalCount = await query.CountAsync();

            // Apply sorting
            if (request.SortModel != null && request.SortModel.Any())
            {
                IOrderedQueryable<Manifest> orderedQuery = null;
                bool isFirst = true;

                foreach (var sort in request.SortModel)
                {
                    var ascending = sort.Sort?.ToLower() == "asc";
                    
                    if (isFirst)
                    {
                        orderedQuery = ApplySorting(query, sort.ColId, ascending, true);
                        isFirst = false;
                    }
                    else
                    {
                        orderedQuery = ApplySorting(orderedQuery, sort.ColId, ascending, false);
                    }
                }

                query = orderedQuery ?? query;
            }
            else
            {
                // Default sort by received date descending
                query = query.OrderByDescending(m => m.ReceivedOn);
            }

            // Apply pagination and projection
            var orders = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(m => new NCOrderRs
                {
                    Id = m.Id,
                    OrderNumber = m.MetrcManifestId ?? $"ORD-{m.Id:000000}",
                    ClientName = m.ClientStateLicense.Client.Name ?? "Unknown",
                    SampleNumber = m.Samples.Where(s => s.Active && !s.Deleted)
                                           .OrderBy(s => s.LabSampleNr)
                                           .Select(s => s.LabSampleNr.ToString())
                                           .FirstOrDefault() ?? "No Samples",
                    Status = DeriveOrderStatus(m.Samples.Where(s => s.Active && !s.Deleted)),
                    Paid = false, // Default - no payment tracking yet
                    Delivery = DeriveDeliveryMethod(m.ClientStateLicense.Client),
                    LastUpdated = m.ReceivedOn,
                    DateCreated = m.ReceivedOn,
                    DateVerified = m.Samples.Where(s => s.Active && !s.Deleted && s.ReceivedOn.HasValue)
                                           .Min(s => s.ReceivedOn),
                    DateCompleted = DeriveCompletionDate(m.Samples.Where(s => s.Active && !s.Deleted))
                })
                .AsNoTracking()
                .ToListAsync();

            return new NCOrdersPagedResult
            {
                Items = orders,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            };
        }

        /// <summary>
        /// Applies column-specific filtering based on AG-Grid filter model
        /// </summary>
        private static IQueryable<Manifest> ApplyColumnFilter(IQueryable<Manifest> query, string columnName, JsonElement filterElement)
        {
            // Determine filter type
            string filterType = null;
            if (filterElement.TryGetProperty("filterType", out var filterTypeElement))
            {
                filterType = filterTypeElement.GetString();
            }
            
            if (string.IsNullOrEmpty(filterType))
            {
                if (filterElement.TryGetProperty("values", out _))
                    filterType = "set";
                else if (filterElement.TryGetProperty("filter", out _))
                    filterType = "text";
                else if (filterElement.TryGetProperty("dateFrom", out _) || filterElement.TryGetProperty("dateTo", out _))
                    filterType = "date";
                else
                    return query;
            }
            
            // Handle text filters
            if (filterType == "text")
            {
                if (!filterElement.TryGetProperty("filter", out var filterValueElement))
                    return query;
                    
                var filterValue = filterValueElement.GetString();
                if (string.IsNullOrEmpty(filterValue)) return query;
                
                var typeStr = "contains";
                if (filterElement.TryGetProperty("type", out var typeElement))
                {
                    typeStr = typeElement.GetString()?.ToLower() ?? "contains";
                }

                switch (columnName.ToLower())
                {
                    case "ordernumber":
                        if (typeStr == "equals")
                            query = query.Where(m => (m.MetrcManifestId ?? $"ORD-{m.Id:000000}") == filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(m => (m.MetrcManifestId ?? $"ORD-{m.Id:000000}").Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(m => (m.MetrcManifestId ?? $"ORD-{m.Id:000000}").StartsWith(filterValue));
                        break;
                        
                    case "clientname":
                        if (typeStr == "equals")
                            query = query.Where(m => m.ClientStateLicense.Client.Name == filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(m => m.ClientStateLicense.Client.Name.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(m => m.ClientStateLicense.Client.Name.StartsWith(filterValue));
                        break;
                        
                    case "samplenumber":
                        if (typeStr == "equals")
                            query = query.Where(m => m.Samples.Any(s => s.LabSampleNr.ToString() == filterValue));
                        else if (typeStr == "contains")
                            query = query.Where(m => m.Samples.Any(s => s.LabSampleNr.ToString().Contains(filterValue)));
                        break;
                }
            }
            else if (filterType == "set")
            {
                // Handle set filters (multiple selection)
                if (filterElement.TryGetProperty("values", out var valuesElement) && 
                    valuesElement.ValueKind == JsonValueKind.Array)
                {
                    var values = new List<string>();
                    foreach (var value in valuesElement.EnumerateArray())
                    {
                        if (value.ValueKind == JsonValueKind.String)
                            values.Add(value.GetString());
                    }
                    
                    if (values.Any())
                    {
                        switch (columnName.ToLower())
                        {
                            case "status":
                                // Filter by derived order status
                                var statusValues = values.Where(v => !string.IsNullOrEmpty(v)).ToList();
                                if (statusValues.Any())
                                {
                                    var showPlaced = statusValues.Contains("Placed");
                                    var showProcessing = statusValues.Contains("Processing") || statusValues.Contains("In Progress");
                                    var showCompleted = statusValues.Contains("Completed");
                                    var showCancelled = statusValues.Contains("Cancelled");
                                    
                                    if (showPlaced || showProcessing || showCompleted || showCancelled)
                                    {
                                        query = query.Where(m =>
                                            (showPlaced && (!m.Samples.Any(s => s.Active && !s.Deleted) || 
                                                           m.Samples.Where(s => s.Active && !s.Deleted).All(s => s.SamplePassFail == null))) ||
                                            (showProcessing && m.Samples.Where(s => s.Active && !s.Deleted).Any(s => s.SamplePassFail != null) &&
                                                              !m.Samples.Where(s => s.Active && !s.Deleted).All(s => s.SamplePassFail == PassFailComplete.Pass || s.SamplePassFail == PassFailComplete.Fail || s.SamplePassFail == PassFailComplete.Complete)) ||
                                            (showCompleted && m.Samples.Where(s => s.Active && !s.Deleted).Any() &&
                                                             m.Samples.Where(s => s.Active && !s.Deleted).All(s => s.SamplePassFail == PassFailComplete.Pass || s.SamplePassFail == PassFailComplete.Fail || s.SamplePassFail == PassFailComplete.Complete))
                                            // Note: Cancelled is not currently implemented in the data model
                                        );
                                    }
                                }
                                break;
                                
                            case "paid":
                                var paidValues = values.Select(v => v?.ToLower()).Where(v => !string.IsNullOrEmpty(v)).ToList();
                                if (paidValues.Any())
                                {
                                    var showPaid = paidValues.Contains("paid");
                                    var showUnpaid = paidValues.Contains("not paid");
                                    
                                    if (showPaid && !showUnpaid)
                                        query = query.Where(m => false); // No orders are paid yet - filter out all
                                    else if (showUnpaid && !showPaid)
                                        query = query.Where(m => true); // All orders are unpaid - show all
                                    // If both are selected or neither, show all
                                }
                                break;
                                
                            case "delivery":
                                var deliveryValues = values.Where(v => !string.IsNullOrEmpty(v)).ToList();
                                if (deliveryValues.Any())
                                {
                                    var showPickup = deliveryValues.Any(v => v.ToLower() == "pickup");
                                    var showDelivery = deliveryValues.Any(v => v.ToLower() == "delivery");
                                    
                                    if (showPickup && !showDelivery)
                                    {
                                        // Show only pickup orders (clients with addresses)
                                        query = query.Where(m => !string.IsNullOrEmpty(m.ClientStateLicense.Client.Address1));
                                    }
                                    else if (showDelivery && !showPickup)
                                    {
                                        // Show only delivery orders (clients without addresses)
                                        query = query.Where(m => string.IsNullOrEmpty(m.ClientStateLicense.Client.Address1));
                                    }
                                    // If both are selected or neither, show all
                                }
                                break;
                        }
                    }
                }
            }
            else if (filterType == "date")
            {
                // Handle date filters
                switch (columnName.ToLower())
                {
                    case "lastupdated":
                        if (filterElement.TryGetProperty("dateFrom", out var dateFromElement) && 
                            !string.IsNullOrEmpty(dateFromElement.GetString()) && 
                            DateTime.TryParse(dateFromElement.GetString(), out var dateFrom))
                            query = query.Where(m => m.ReceivedOn >= dateFrom);
                        if (filterElement.TryGetProperty("dateTo", out var dateToElement) && 
                            !string.IsNullOrEmpty(dateToElement.GetString()) && 
                            DateTime.TryParse(dateToElement.GetString(), out var dateTo))
                            query = query.Where(m => m.ReceivedOn <= dateTo);
                        break;
                        
                    case "datecreated":
                        if (filterElement.TryGetProperty("dateFrom", out dateFromElement) && 
                            !string.IsNullOrEmpty(dateFromElement.GetString()) && 
                            DateTime.TryParse(dateFromElement.GetString(), out dateFrom))
                            query = query.Where(m => m.ReceivedOn >= dateFrom);
                        if (filterElement.TryGetProperty("dateTo", out dateToElement) && 
                            !string.IsNullOrEmpty(dateToElement.GetString()) && 
                            DateTime.TryParse(dateToElement.GetString(), out dateTo))
                            query = query.Where(m => m.ReceivedOn <= dateTo);
                        break;
                }
            }

            return query;
        }

        /// <summary>
        /// Applies sorting to the query
        /// </summary>
        private static IOrderedQueryable<Manifest> ApplySorting(IQueryable<Manifest> query, string columnId, bool ascending, bool isFirst)
        {
            IOrderedQueryable<Manifest> orderedQuery = null;
            
            switch (columnId.ToLower())
            {
                case "ordernumber":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(m => m.MetrcManifestId ?? $"ORD-{m.Id:000000}") 
                                                : query.OrderByDescending(m => m.MetrcManifestId ?? $"ORD-{m.Id:000000}");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Manifest>)query).ThenBy(m => m.MetrcManifestId ?? $"ORD-{m.Id:000000}") 
                                                : ((IOrderedQueryable<Manifest>)query).ThenByDescending(m => m.MetrcManifestId ?? $"ORD-{m.Id:000000}");
                    break;
                    
                case "clientname":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(m => m.ClientStateLicense.Client.Name ?? "") 
                                                : query.OrderByDescending(m => m.ClientStateLicense.Client.Name ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Manifest>)query).ThenBy(m => m.ClientStateLicense.Client.Name ?? "") 
                                                : ((IOrderedQueryable<Manifest>)query).ThenByDescending(m => m.ClientStateLicense.Client.Name ?? "");
                    break;
                    
                case "samplenumber":
                    // Sort by first sample number in manifest
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(m => m.Samples.Where(s => s.Active && !s.Deleted).Min(s => s.LabSampleNr)) 
                                                : query.OrderByDescending(m => m.Samples.Where(s => s.Active && !s.Deleted).Min(s => s.LabSampleNr));
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Manifest>)query).ThenBy(m => m.Samples.Where(s => s.Active && !s.Deleted).Min(s => s.LabSampleNr)) 
                                                : ((IOrderedQueryable<Manifest>)query).ThenByDescending(m => m.Samples.Where(s => s.Active && !s.Deleted).Min(s => s.LabSampleNr));
                    break;
                    
                case "lastupdated":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(m => m.ReceivedOn) 
                                                : query.OrderByDescending(m => m.ReceivedOn);
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Manifest>)query).ThenBy(m => m.ReceivedOn) 
                                                : ((IOrderedQueryable<Manifest>)query).ThenByDescending(m => m.ReceivedOn);
                    break;
                    
                case "datecreated":
                default:
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(m => m.ReceivedOn) : query.OrderByDescending(m => m.ReceivedOn);
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Manifest>)query).ThenBy(m => m.ReceivedOn) : ((IOrderedQueryable<Manifest>)query).ThenByDescending(m => m.ReceivedOn);
                    break;
            }
            
            return orderedQuery;
        }

        /// <summary>
        /// Fetches a single order by ID for a specific client
        /// </summary>
        public static async Task<NCOrderDetailRs?> FetchOrderById(
            NCLimsContext ctx, 
            int clientId, 
            int orderId)
        {
            var manifest = await ctx.Manifests
                .Include(m => m.ClientStateLicense)
                    .ThenInclude(csl => csl.Client)
                        .ThenInclude(c => c.Lab)
                            .ThenInclude(l => l.State)
                .Include(m => m.Samples.Where(s => s.Active && !s.Deleted))
                    .ThenInclude(s => s.SampleAssays)
                        .ThenInclude(sa => sa.Assay)
                .Include(m => m.Samples.Where(s => s.Active && !s.Deleted))
                    .ThenInclude(s => s.ItemCategory)
                .Where(m => m.Id == orderId 
                    && m.Active && !m.Deleted
                    && m.ClientStateLicense != null
                    && m.ClientStateLicense.ClientId == clientId)
                .AsNoTracking()
                .FirstOrDefaultAsync();
                
            if (manifest == null) 
                return null;
                
            var activeSamples = manifest.Samples.Where(s => s.Active && !s.Deleted).ToList();
            
            return new NCOrderDetailRs
            {
                Id = manifest.Id,
                OrderNumber = manifest.MetrcManifestId ?? $"ORD-{manifest.Id:000000}",
                ExternalId = manifest.MetrcManifestId,
                ClientName = manifest.ClientStateLicense?.Client?.Name ?? "Unknown",
                LabName = manifest.ClientStateLicense?.Client?.Lab?.Name ?? "TBD",
                LicenseNumber = manifest.ClientStateLicense?.LicenseNumber,
                Phone = manifest.ClientStateLicense?.Client?.Phone,
                Email = manifest.ClientStateLicense?.Client?.Email,
                SampleNumbers = activeSamples.Select(s => s.LabSampleNr.ToString()).ToList(),
                Status = DeriveOrderStatus(activeSamples),
                Paid = false,
                Delivery = manifest.ClientStateLicense?.Client != null ? DeriveDeliveryMethod(manifest.ClientStateLicense.Client) : "TBD",
                TotalAmount = "TBD",
                InvoiceNumber = $"INV-{manifest.Id:000000}",
                LastUpdated = manifest.ReceivedOn.ToString("O"),
                DateCreated = manifest.ReceivedOn.ToString("O"),
                DateReceived = activeSamples.Where(s => s.ReceivedOn.HasValue).Min(s => s.ReceivedOn)?.ToString("O"),
                DateVerified = activeSamples.Where(s => s.ReceivedOn.HasValue).Min(s => s.ReceivedOn)?.ToString("O"),
                DateCompleted = DeriveCompletionDate(activeSamples)?.ToString("O"),
                AddressLine1 = manifest.ClientStateLicense?.Client?.Address1,
                AddressLine2 = manifest.ClientStateLicense?.Client?.Address2,
                City = manifest.ClientStateLicense?.Client?.City,
                State = manifest.ClientStateLicense?.Client?.Lab?.State?.Name ?? "TBD",
                Zip = manifest.ClientStateLicense?.Client?.PostalCode
            };
        }

        // Helper methods to derive data from existing models
        private static string DeriveOrderStatus(IEnumerable<Sample> samples)
        {
            if (!samples.Any()) return "Placed";
            
            var sampleStatuses = samples.Select(s => s.SamplePassFail).ToList();
            
            if (sampleStatuses.All(s => s == PassFailComplete.Pass || s == PassFailComplete.Fail || s == PassFailComplete.Complete))
                return "Completed";
            else if (sampleStatuses.Any(s => s != null))
                return "Processing";
            else
                return "Placed";
        }

        private static string DeriveDeliveryMethod(Client client)
        {
            // Simple logic: if client has address, assume pickup; otherwise TBD
            return !string.IsNullOrEmpty(client.Address1) ? "Pickup" : "TBD";
        }

        private static DateTime? DeriveCompletionDate(IEnumerable<Sample> samples)
        {
            if (!samples.Any()) return null;
            
            var completedSamples = samples.Where(s => 
                s.SamplePassFail == PassFailComplete.Pass || 
                s.SamplePassFail == PassFailComplete.Fail || 
                s.SamplePassFail == PassFailComplete.Complete).ToList();
            
            if (completedSamples.Count == samples.Count())
            {
                // All samples complete - use the latest received date as completion
                return samples.Where(s => s.ReceivedOn.HasValue).Max(s => s.ReceivedOn);
            }
            
            return null;
        }
    }

    public class NCOrdersPagedResult
    {
        public List<NCOrderRs> Items { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class NCOrderDetailRs
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string ExternalId { get; set; }
        public string ClientName { get; set; }
        public string LabName { get; set; }
        public string LicenseNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<string> SampleNumbers { get; set; }
        public string Status { get; set; }
        public bool Paid { get; set; }
        public string Delivery { get; set; }
        public string TotalAmount { get; set; }
        public string InvoiceNumber { get; set; }
        public string LastUpdated { get; set; }
        public string DateCreated { get; set; }
        public string DateReceived { get; set; }
        public string DateVerified { get; set; }
        public string DateCompleted { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
    }
}