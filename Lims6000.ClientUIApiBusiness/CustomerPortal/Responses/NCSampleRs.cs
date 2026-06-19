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
    public class NCSampleRs
    {
        public int Id { get; set; }
        public string SampleNumber { get; set; } // Lab sample number
        public string COA { get; set; } // Certificate of Analysis status
        public string Name { get; set; } // Product/Item name
        public string Strain { get; set; }
        public string ClientName { get; set; }
        public string Order { get; set; } // Manifest number
        public string OrderStatus { get; set; } // Manifest status
        public string Status { get; set; } // Sample status (Pass/Fail/Complete/In Progress)
        public List<string> Tests { get; set; } // List of test panels
        public DateTime? LastUpdated { get; set; }
        
        // Additional fields for other views
        public string Compliance { get; set; }
        public string MetrcSample { get; set; } // METRC package number
        public string MetrcStatus { get; set; }
        public string ManifestId { get; set; }
        public string Category { get; set; } // Item category
        public string Type { get; set; } // Item type
        
        // Date fields
        public DateTime? DateCreated { get; set; }
        public DateTime? DateReceived { get; set; }
        public DateTime? DateCompleted { get; set; }
        
        // License info
        public string LicenseNumber { get; set; }
        public string LabId { get; set; }

        /// <summary>
        /// Fetches samples for a specific client with pagination
        /// Keep it simple - just get the basic data that's readily available
        /// </summary>
        public static async Task<NCSamplesPagedResult> FetchClientSamples(
            NCLimsContext ctx, 
            int clientId, 
            int page, 
            int pageSize, 
            string search = null)
        {
            // Build base query - samples for this client through manifest->clientStateLicense->client
            var query = ctx.Samples
                .Include(s => s.Manifest)
                    .ThenInclude(m => m.ClientStateLicense)
                        .ThenInclude(csl => csl.Client)
                .Include(s => s.ItemCategory)
                .Include(s => s.SampleAssays)
                    .ThenInclude(sa => sa.Assay)
                .Where(s => s.Active && !s.Deleted 
                    && s.Manifest != null
                    && s.Manifest.ClientStateLicense != null
                    && s.Manifest.ClientStateLicense.ClientId == clientId);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => 
                    s.LabSampleNr.ToString().Contains(search) ||
                    (s.MetrcPackageNr != null && s.MetrcPackageNr.Contains(search)) ||
                    (s.ItemBrand != null && s.ItemBrand.Contains(search)) ||
                    (s.Strain != null && s.Strain.Contains(search)) ||
                    s.Manifest.MetrcManifestId.Contains(search));
            }

            // Get total count for pagination
            var totalCount = await query.CountAsync();

            // Apply pagination and projection - keeping it simple
            var samples = await query
                .OrderByDescending(s => s.ReceivedOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new NCSampleRs
                {
                    Id = s.Id,
                    SampleNumber = s.LabSampleNr.ToString(),
                    Name = s.ItemBrand ?? "-",
                    Strain = s.Strain ?? "-",
                    ClientName = s.Manifest != null && s.Manifest.ClientStateLicense != null && s.Manifest.ClientStateLicense.Client != null 
                        ? s.Manifest.ClientStateLicense.Client.Name 
                        : "-",
                    Order = s.Manifest != null ? (s.Manifest.MetrcManifestId ?? "-") : "-",
                    Status = MapSampleStatus(s.SamplePassFail),
                    Tests = s.SampleAssays
                        .Where(sa => sa.Active && !sa.Deleted && sa.Assay != null)
                        .Select(sa => sa.Assay.Name)
                        .ToList(),
                    LastUpdated = s.ReceivedOn,
                    
                    // Basic fields
                    MetrcSample = s.MetrcPackageNr ?? "-",
                    ManifestId = s.Manifest != null ? (s.Manifest.MetrcManifestId ?? "-") : "-",
                    Category = s.ItemCategory != null ? s.ItemCategory.Name : "-",
                    
                    // Dates
                    DateCreated = s.ReceivedOn,
                    DateReceived = s.ReceivedOn,
                    
                    // License info
                    LicenseNumber = s.Manifest != null && s.Manifest.ClientStateLicense != null 
                        ? (s.Manifest.ClientStateLicense.LicenseNumber ?? "-") 
                        : "-",
                    LabId = s.LabSampleNr.ToString(),
                    
                    // Simple status fields - TBD: awaiting business requirements
                    COA = s.SamplePassFail == PassFailComplete.Pass ? "Available" : "Pending",
                    OrderStatus = "TBD",  // TODO: Determine business logic for order status
                    Compliance = "TBD",   // TODO: Determine compliance calculation logic
                    MetrcStatus = "TBD",  // TODO: Determine METRC status tracking requirements
                    Type = "TBD"          // TODO: Determine if this should come from ItemType
                })
                .AsNoTracking()
                .ToListAsync();

            return new NCSamplesPagedResult
            {
                Items = samples,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        /// <summary>
        /// Fetches samples with advanced filtering and sorting for AG-Grid
        /// </summary>
        public static async Task<NCSamplesPagedResult> FetchSamplesGrid(
            NCLimsContext ctx,
            int clientId,
            GridFilterRequest request)
        {
            // Build base query
            var query = ctx.Samples
                .Include(s => s.Manifest)
                    .ThenInclude(m => m.ClientStateLicense)
                        .ThenInclude(csl => csl.Client)
                .Include(s => s.ItemCategory)
                .Include(s => s.SampleAssays)
                    .ThenInclude(sa => sa.Assay)
                .Where(s => s.Active && !s.Deleted
                    && s.Manifest != null
                    && s.Manifest.ClientStateLicense != null
                    && s.Manifest.ClientStateLicense.ClientId == clientId);

            // Apply column-specific filters
            if (request.FilterModel != null && request.FilterModel.Any())
            {
                foreach (var filter in request.FilterModel)
                {
                    var columnName = filter.Key;
                    var columnFilter = filter.Value;

                    if (columnFilter.ValueKind == JsonValueKind.Null || columnFilter.ValueKind == JsonValueKind.Undefined) continue;

                    query = ApplyColumnFilter(query, columnName, columnFilter);
                }
            }

            // Get total count after filtering
            var totalCount = await query.CountAsync();

            // Apply sorting
            if (request.SortModel != null && request.SortModel.Any())
            {
                IOrderedQueryable<Sample> orderedQuery = null;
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
                query = query.OrderByDescending(s => s.ReceivedOn);
            }

            // Apply pagination and projection
            var samples = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => new NCSampleRs
                {
                    Id = s.Id,
                    SampleNumber = s.LabSampleNr.ToString(),
                    Name = s.ItemBrand ?? "-",
                    Strain = s.Strain ?? "-",
                    ClientName = s.Manifest != null && s.Manifest.ClientStateLicense != null && s.Manifest.ClientStateLicense.Client != null
                        ? s.Manifest.ClientStateLicense.Client.Name
                        : "-",
                    Order = s.Manifest != null ? (s.Manifest.MetrcManifestId ?? "-") : "-",
                    Status = MapSampleStatus(s.SamplePassFail),
                    Tests = s.SampleAssays
                        .Where(sa => sa.Active && !sa.Deleted && sa.Assay != null)
                        .Select(sa => sa.Assay.Name)
                        .ToList(),
                    LastUpdated = s.ReceivedOn,

                    MetrcSample = s.MetrcPackageNr ?? "-",
                    ManifestId = s.Manifest != null ? (s.Manifest.MetrcManifestId ?? "-") : "-",
                    Category = s.ItemCategory != null ? s.ItemCategory.Name : "-",

                    DateCreated = s.ReceivedOn,
                    DateReceived = s.ReceivedOn,

                    LicenseNumber = s.Manifest != null && s.Manifest.ClientStateLicense != null
                        ? (s.Manifest.ClientStateLicense.LicenseNumber ?? "-")
                        : "-",
                    LabId = s.LabSampleNr.ToString(),

                    COA = s.SamplePassFail == PassFailComplete.Pass ? "Available" : "Pending",
                    OrderStatus = "TBD",
                    Compliance = "TBD",
                    MetrcStatus = "TBD",
                    Type = "TBD"
                })
                .AsNoTracking()
                .ToListAsync();

            return new NCSamplesPagedResult
            {
                Items = samples,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            };
        }

        /// <summary>
        /// Applies column-specific filtering based on AG-Grid filter model
        /// </summary>
        private static IQueryable<Sample> ApplyColumnFilter(IQueryable<Sample> query, string columnName, JsonElement filterElement)
        {
            // Parse the filter JSON - determine filter type
            string filterType = null;
            if (filterElement.TryGetProperty("filterType", out var filterTypeElement))
            {
                filterType = filterTypeElement.GetString();
            }
            
            // If no filterType specified, try to detect based on properties
            if (string.IsNullOrEmpty(filterType))
            {
                if (filterElement.TryGetProperty("values", out _))
                    filterType = "set";
                else if (filterElement.TryGetProperty("filter", out _))
                    filterType = "text";
                else if (filterElement.TryGetProperty("dateFrom", out _) || filterElement.TryGetProperty("dateTo", out _))
                    filterType = "date";
                else
                    return query; // Unknown filter type
            }
            
            // Handle text filters
            if (filterType == "text")
            {
                if (!filterElement.TryGetProperty("filter", out var filterValueElement))
                    return query;
                    
                var filterValue = filterValueElement.GetString();
                if (string.IsNullOrEmpty(filterValue)) return query;
                
                var typeStr = "contains"; // default
                if (filterElement.TryGetProperty("type", out var typeElement))
                {
                    typeStr = typeElement.GetString()?.ToLower() ?? "contains";
                }

                // Simple, direct LINQ approach - no expression trees
                switch (columnName.ToLower())
                {
                    case "samplenumber":
                        if (typeStr == "equals")
                            query = query.Where(s => s.LabSampleNr.ToString() == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.LabSampleNr.ToString() != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.LabSampleNr.ToString().Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => !s.LabSampleNr.ToString().Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.LabSampleNr.ToString().StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.LabSampleNr.ToString().EndsWith(filterValue));
                        break;
                        
                    case "name":
                        if (typeStr == "equals")
                            query = query.Where(s => s.ItemBrand == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.ItemBrand != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.ItemBrand != null && s.ItemBrand.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => s.ItemBrand == null || !s.ItemBrand.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.ItemBrand != null && s.ItemBrand.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.ItemBrand != null && s.ItemBrand.EndsWith(filterValue));
                        break;
                        
                    case "strain":
                        if (typeStr == "equals")
                            query = query.Where(s => s.Strain == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.Strain != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.Strain != null && s.Strain.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => s.Strain == null || !s.Strain.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.Strain != null && s.Strain.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.Strain != null && s.Strain.EndsWith(filterValue));
                        break;
                        
                    case "clientname":
                        if (typeStr == "equals")
                            query = query.Where(s => s.Manifest.ClientStateLicense.Client.Name == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.Manifest.ClientStateLicense.Client.Name != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.Manifest.ClientStateLicense.Client.Name.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => !s.Manifest.ClientStateLicense.Client.Name.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.Manifest.ClientStateLicense.Client.Name.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.Manifest.ClientStateLicense.Client.Name.EndsWith(filterValue));
                        break;
                        
                    case "order":
                        if (typeStr == "equals")
                            query = query.Where(s => s.Manifest.MetrcManifestId == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.Manifest.MetrcManifestId != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.Manifest.MetrcManifestId != null && s.Manifest.MetrcManifestId.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => s.Manifest.MetrcManifestId == null || !s.Manifest.MetrcManifestId.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.Manifest.MetrcManifestId != null && s.Manifest.MetrcManifestId.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.Manifest.MetrcManifestId != null && s.Manifest.MetrcManifestId.EndsWith(filterValue));
                        break;
                        
                    case "metrcsample":
                        if (typeStr == "equals")
                            query = query.Where(s => s.MetrcPackageNr == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.MetrcPackageNr != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.MetrcPackageNr != null && s.MetrcPackageNr.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => s.MetrcPackageNr == null || !s.MetrcPackageNr.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.MetrcPackageNr != null && s.MetrcPackageNr.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.MetrcPackageNr != null && s.MetrcPackageNr.EndsWith(filterValue));
                        break;
                        
                    case "category":
                        if (typeStr == "equals")
                            query = query.Where(s => s.ItemCategory.Name == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.ItemCategory.Name != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.ItemCategory.Name.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => !s.ItemCategory.Name.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.ItemCategory.Name.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.ItemCategory.Name.EndsWith(filterValue));
                        break;
                        
                    case "licensenumber":
                        if (typeStr == "equals")
                            query = query.Where(s => s.Manifest.ClientStateLicense.LicenseNumber == filterValue);
                        else if (typeStr == "notequal")
                            query = query.Where(s => s.Manifest.ClientStateLicense.LicenseNumber != filterValue);
                        else if (typeStr == "contains")
                            query = query.Where(s => s.Manifest.ClientStateLicense.LicenseNumber != null && s.Manifest.ClientStateLicense.LicenseNumber.Contains(filterValue));
                        else if (typeStr == "notcontains")
                            query = query.Where(s => s.Manifest.ClientStateLicense.LicenseNumber == null || !s.Manifest.ClientStateLicense.LicenseNumber.Contains(filterValue));
                        else if (typeStr == "startswith")
                            query = query.Where(s => s.Manifest.ClientStateLicense.LicenseNumber != null && s.Manifest.ClientStateLicense.LicenseNumber.StartsWith(filterValue));
                        else if (typeStr == "endswith")
                            query = query.Where(s => s.Manifest.ClientStateLicense.LicenseNumber != null && s.Manifest.ClientStateLicense.LicenseNumber.EndsWith(filterValue));
                        break;
                        
                    case "status":
                        // For status, we need to handle the enum mapping
                        query = ApplyStatusFilter(query, filterElement);
                        break;
                }
            }
            else if (filterType == "date")
            {
                // Handle date filters
                DateTime dateFrom, dateTo;
                switch (columnName.ToLower())
                {
                    case "lastupdated":
                    case "datereceived":
                    case "datecreated":
                        if (filterElement.TryGetProperty("dateFrom", out var dateFromElement) && 
                            !string.IsNullOrEmpty(dateFromElement.GetString()) && 
                            DateTime.TryParse(dateFromElement.GetString(), out dateFrom))
                            query = query.Where(s => s.ReceivedOn >= dateFrom);
                        if (filterElement.TryGetProperty("dateTo", out var dateToElement) && 
                            !string.IsNullOrEmpty(dateToElement.GetString()) && 
                            DateTime.TryParse(dateToElement.GetString(), out dateTo))
                            query = query.Where(s => s.ReceivedOn <= dateTo);
                        break;
                    case "datecompleted":
                        // TODO: Add completion date field when available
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
                            case "coa":
                                // Filter by COA status
                                var lowerValues = values.Select(v => v?.ToLower()).ToList();
                                if (lowerValues.Contains("available") && lowerValues.Contains("pending"))
                                {
                                    // Both selected - no additional filtering needed
                                }
                                else if (lowerValues.Contains("available"))
                                {
                                    query = query.Where(s => s.SamplePassFail == PassFailComplete.Pass);
                                }
                                else if (lowerValues.Contains("pending"))
                                {
                                    query = query.Where(s => s.SamplePassFail != PassFailComplete.Pass);
                                }
                                break;
                                
                            case "status":
                                // Filter by sample status
                                var statusValues = values.Select(v => v?.ToLower()).ToList();
                                var statusEnums = new List<PassFailComplete?>();
                                bool includeInProgress = false;
                                
                                foreach (var status in statusValues)
                                {
                                    switch (status)
                                    {
                                        case "pass":
                                            statusEnums.Add(PassFailComplete.Pass);
                                            break;
                                        case "fail":
                                            statusEnums.Add(PassFailComplete.Fail);
                                            break;
                                        case "in progress":
                                        case "incomplete":
                                            // "In Progress" means not Pass, Fail, or Complete
                                            includeInProgress = true;
                                            break;
                                    }
                                }
                                
                                if (includeInProgress && statusEnums.Any())
                                {
                                    // Include both specific statuses AND in-progress samples
                                    query = query.Where(s => statusEnums.Contains(s.SamplePassFail) ||
                                        (s.SamplePassFail != PassFailComplete.Pass && 
                                         s.SamplePassFail != PassFailComplete.Fail && 
                                         s.SamplePassFail != PassFailComplete.Complete));
                                }
                                else if (includeInProgress)
                                {
                                    // Only in-progress samples
                                    query = query.Where(s => 
                                        s.SamplePassFail != PassFailComplete.Pass && 
                                        s.SamplePassFail != PassFailComplete.Fail && 
                                        s.SamplePassFail != PassFailComplete.Complete);
                                }
                                else if (statusEnums.Any())
                                {
                                    // Only specific statuses
                                    query = query.Where(s => statusEnums.Contains(s.SamplePassFail));
                                }
                                break;
                                
                            case "tests":
                                // Filter by test assays
                                query = query.Where(s => s.SampleAssays.Any(sa =>
                                    sa.Active && !sa.Deleted &&
                                    values.Contains(sa.Assay.Name)));
                                break;
                                
                            case "category":
                                // Filter by item category
                                query = query.Where(s => s.ItemCategory != null && values.Contains(s.ItemCategory.Name));
                                break;
                                
                            case "orderstatus":
                                // Filter by order status - currently TBD
                                // TODO: Implement when order status logic is defined
                                break;
                                
                            case "compliance":
                                // Filter by compliance status - currently TBD
                                // TODO: Implement when compliance logic is defined
                                break;
                                
                            case "metrcstatus":
                                // Filter by METRC status - currently TBD
                                // TODO: Implement when METRC status tracking is defined
                                break;
                        }
                    }
                }
            }

            return query;
        }


        /// <summary>
        /// Applies status-specific filtering
        /// </summary>
        private static IQueryable<Sample> ApplyStatusFilter(IQueryable<Sample> query, JsonElement filterElement)
        {
            // Extract filter properties from JsonElement
            var typeStr = "equals"; // default
            if (filterElement.TryGetProperty("type", out var typeElement))
            {
                typeStr = typeElement.GetString()?.ToLower() ?? "equals";
            }
            
            if (!filterElement.TryGetProperty("filter", out var filterValueElement))
                return query;
                
            var filterValue = filterValueElement.GetString()?.ToLower();

            if (string.IsNullOrEmpty(filterValue)) return query;

            PassFailComplete? statusEnum = null;
            switch (filterValue)
            {
                case "pass":
                    statusEnum = PassFailComplete.Pass;
                    break;
                case "fail":
                    statusEnum = PassFailComplete.Fail;
                    break;
                case "complete":
                    statusEnum = PassFailComplete.Complete;
                    break;
                case "in progress":
                    statusEnum = null; // Represents default/in progress
                    break;
            }

            if (typeStr == "equals")
            {
                if (statusEnum.HasValue)
                    query = query.Where(s => s.SamplePassFail == statusEnum);
                else
                    query = query.Where(s => s.SamplePassFail == null || 
                        (s.SamplePassFail != PassFailComplete.Pass && 
                         s.SamplePassFail != PassFailComplete.Fail && 
                         s.SamplePassFail != PassFailComplete.Complete));
            }
            else if (typeStr == "notequal")
            {
                if (statusEnum.HasValue)
                    query = query.Where(s => s.SamplePassFail != statusEnum);
                else
                    query = query.Where(s => s.SamplePassFail != null && 
                        (s.SamplePassFail == PassFailComplete.Pass || 
                         s.SamplePassFail == PassFailComplete.Fail || 
                         s.SamplePassFail == PassFailComplete.Complete));
            }

            return query;
        }


        /// <summary>
        /// Applies sorting to the query
        /// </summary>
        private static IOrderedQueryable<Sample> ApplySorting(IQueryable<Sample> query, string columnId, bool ascending, bool isFirst)
        {
            IOrderedQueryable<Sample> orderedQuery = null;
            
            // Apply sorting based on column using simple switch
            switch (columnId.ToLower())
            {
                case "samplenumber":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.LabSampleNr) : query.OrderByDescending(s => s.LabSampleNr);
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.LabSampleNr) : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.LabSampleNr);
                    break;
                    
                case "name":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.ItemBrand ?? "") : query.OrderByDescending(s => s.ItemBrand ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.ItemBrand ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.ItemBrand ?? "");
                    break;
                    
                case "strain":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.Strain ?? "") : query.OrderByDescending(s => s.Strain ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.Strain ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.Strain ?? "");
                    break;
                    
                case "clientname":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.Manifest.ClientStateLicense.Client.Name ?? "") : query.OrderByDescending(s => s.Manifest.ClientStateLicense.Client.Name ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.Manifest.ClientStateLicense.Client.Name ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.Manifest.ClientStateLicense.Client.Name ?? "");
                    break;
                    
                case "order":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.Manifest.MetrcManifestId ?? "") : query.OrderByDescending(s => s.Manifest.MetrcManifestId ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.Manifest.MetrcManifestId ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.Manifest.MetrcManifestId ?? "");
                    break;
                    
                case "status":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.SamplePassFail) : query.OrderByDescending(s => s.SamplePassFail);
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.SamplePassFail) : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.SamplePassFail);
                    break;
                    
                case "metrcsample":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.MetrcPackageNr ?? "") : query.OrderByDescending(s => s.MetrcPackageNr ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.MetrcPackageNr ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.MetrcPackageNr ?? "");
                    break;
                    
                case "category":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.ItemCategory.Name ?? "") : query.OrderByDescending(s => s.ItemCategory.Name ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.ItemCategory.Name ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.ItemCategory.Name ?? "");
                    break;
                    
                case "licensenumber":
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.Manifest.ClientStateLicense.LicenseNumber ?? "") : query.OrderByDescending(s => s.Manifest.ClientStateLicense.LicenseNumber ?? "");
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.Manifest.ClientStateLicense.LicenseNumber ?? "") : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.Manifest.ClientStateLicense.LicenseNumber ?? "");
                    break;
                    
                case "lastupdated":
                case "datereceived":
                default:
                    if (isFirst)
                        orderedQuery = ascending ? query.OrderBy(s => s.ReceivedOn ?? DateTime.MinValue) : query.OrderByDescending(s => s.ReceivedOn ?? DateTime.MinValue);
                    else
                        orderedQuery = ascending ? ((IOrderedQueryable<Sample>)query).ThenBy(s => s.ReceivedOn ?? DateTime.MinValue) : ((IOrderedQueryable<Sample>)query).ThenByDescending(s => s.ReceivedOn ?? DateTime.MinValue);
                    break;
            }
            
            return orderedQuery;
        }

        /// <summary>
        /// Fetches a single sample by ID for a specific client
        /// </summary>
        public static async Task<NCSampleRs?> FetchClientSampleById(
            NCLimsContext ctx, 
            int clientId, 
            int sampleId)
        {
            return await ctx.Samples
                .Include(s => s.Manifest)
                    .ThenInclude(m => m.ClientStateLicense)
                        .ThenInclude(csl => csl.Client)
                .Include(s => s.ItemCategory)
                .Include(s => s.SampleAssays)
                    .ThenInclude(sa => sa.Assay)
                .Where(s => s.Id == sampleId 
                    && s.Active && !s.Deleted
                    && s.Manifest != null
                    && s.Manifest.ClientStateLicense != null
                    && s.Manifest.ClientStateLicense.ClientId == clientId)
                .Select(s => new NCSampleRs
                {
                    Id = s.Id,
                    SampleNumber = s.LabSampleNr.ToString(),
                    Name = s.ItemBrand ?? "-",
                    Strain = s.Strain ?? "-",
                    ClientName = s.Manifest != null && s.Manifest.ClientStateLicense != null && s.Manifest.ClientStateLicense.Client != null 
                        ? s.Manifest.ClientStateLicense.Client.Name 
                        : "-",
                    Order = s.Manifest != null ? (s.Manifest.MetrcManifestId ?? "-") : "-",
                    Status = MapSampleStatus(s.SamplePassFail),
                    Tests = s.SampleAssays
                        .Where(sa => sa.Active && !sa.Deleted && sa.Assay != null)
                        .Select(sa => sa.Assay.Name)
                        .ToList(),
                    LastUpdated = s.ReceivedOn,

                    MetrcSample = s.MetrcPackageNr ?? "-",
                    ManifestId = s.Manifest != null ? (s.Manifest.MetrcManifestId ?? "-") : "-",
                    Category = s.ItemCategory != null ? s.ItemCategory.Name : "-",
                    
                    DateCreated = s.ReceivedOn,
                    DateReceived = s.ReceivedOn,
                    
                    LicenseNumber = s.Manifest != null && s.Manifest.ClientStateLicense != null 
                        ? (s.Manifest.ClientStateLicense.LicenseNumber ?? "-") 
                        : "-",
                    LabId = s.LabSampleNr.ToString(),
                    
                    COA = s.SamplePassFail == PassFailComplete.Pass ? "Available" : "Pending",
                    OrderStatus = "TBD",  // TODO: Determine business logic for order status
                    Compliance = "TBD",   // TODO: Determine compliance calculation logic
                    MetrcStatus = "TBD",  // TODO: Determine METRC status tracking requirements
                    Type = "TBD"          // TODO: Determine if this should come from ItemType
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        private static string MapSampleStatus(PassFailComplete status)
        {
            switch (status)
            {
                case PassFailComplete.Pass:
                    return "Pass";
                case PassFailComplete.Fail:
                    return "Fail";
                case PassFailComplete.Complete:
                    return "Complete";
                default:
                    return "In Progress";
            }
        }
    }

    public class NCSamplesPagedResult
    {
        public List<NCSampleRs> Items { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}