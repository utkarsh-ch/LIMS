using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Enums;

namespace Lims6000.ClientUIApiBusiness.CustomerPortal.Responses
{
    /// <summary>
    /// Client summary for lists and searches
    /// </summary>
    public class NCClientSummaryRs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DbaName { get; set; }
        public string PreferredName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime? LastActivity { get; set; }
        public bool Active { get; set; }

        /// <summary>
        /// Fetches the authenticated user's client with optional search filtering
        /// Note: This will typically return 1 client (the user's client) or 0 if search doesn't match
        /// </summary>
        public static async Task<List<NCClientSummaryRs>> FetchClientsList(
            NCLimsContext ctx, 
            int clientId, 
            string? search = null)
        {
            var query = ctx.Clients
                .Where(c => c.Id == clientId && c.Active && !c.Deleted);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.Trim().ToLower();
                query = query.Where(c => 
                    c.Name.ToLower().Contains(searchTerm) ||
                    c.DbaName.ToLower().Contains(searchTerm) ||
                    c.ContactFirstName.ToLower().Contains(searchTerm) ||
                    c.ContactLastName.ToLower().Contains(searchTerm));
            }

            var clients = await query
                .OrderBy(c => c.Name)
                .Select(c => new NCClientSummaryRs
                {
                    Id = c.Id,
                    Name = c.Name,
                    DbaName = c.DbaName,
                    PreferredName = c.DbaName ?? c.Name,
                    Phone = c.Phone,
                    Email = c.Email,
                    Active = c.Active,
                    // Get last activity from most recent manifest
                    LastActivity = c.ClientLicenses
                        .SelectMany(cl => cl.Manifests
                            .Where(m => m.Active && !m.Deleted))
                        .OrderByDescending(m => m.ReceivedOn)
                        .Select(m => (DateTime?)m.ReceivedOn)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return clients;
        }
    }

    /// <summary>
    /// Complete client details with licenses and addresses
    /// </summary>
    public class NCClientDetailRs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DbaName { get; set; }
        public string PreferredName { get; set; }
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string ContactName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public bool Active { get; set; }
        public List<NCClientLicenseRs> Licenses { get; set; } = new();
        public string ApiKey { get; set; }
        public string ApiId { get; set; }

        /// <summary>
        /// Fetches detailed client information by ID
        /// </summary>
        public static async Task<NCClientDetailRs?> FetchClientById(
            NCLimsContext ctx, 
            int clientId, 
            int labId)
        {
            var client = await ctx.Clients
                .Include(c => c.Lab)
                    .ThenInclude(l => l.State)
                .Include(c => c.ClientLicenses.Where(cl => cl.Active && !cl.Deleted))
                    .ThenInclude(cl => cl.ClientLicenseType)
                .Where(c => c.Id == clientId && c.LabId == labId && c.Active && !c.Deleted)
                .FirstOrDefaultAsync();

            if (client == null) return null;

            return new NCClientDetailRs
            {
                Id = client.Id,
                Name = client.Name,
                DbaName = client.DbaName,
                PreferredName = client.DbaName ?? client.Name,
                ContactFirstName = client.ContactFirstName,
                ContactLastName = client.ContactLastName,
                ContactName = $"{client.ContactFirstName?.Trim()} {client.ContactLastName}".Trim(),
                Phone = client.Phone,
                Email = client.Email,
                Address1 = client.Address1,
                Address2 = client.Address2,
                City = client.City,
                PostalCode = client.PostalCode,
                State = client.Lab?.State?.Abbreviation,
                Active = client.Active,
                ApiKey = client.LimsClientApiKey,
                ApiId = client.LimsClientApiID,
                Licenses = client.ClientLicenses
                    .Where(cl => cl.Active && !cl.Deleted)
                    .Select(cl => new NCClientLicenseRs
                    {
                        Id = cl.Id,
                        Name = cl.Name,
                        LicenseNumber = cl.LicenseNumber,
                        LicenseType = cl.ClientLicenseType?.Name,
                        LicenseTypeId = cl.ClientLicenseTypeId,
                        Active = cl.Active
                    })
                    .OrderBy(l => l.Name)
                    .ToList()
            };
        }
    }

    /// <summary>
    /// Client license information
    /// </summary>
    public class NCClientLicenseRs
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LicenseNumber { get; set; }
        public string LicenseType { get; set; }
        public int LicenseTypeId { get; set; }
        public bool Active { get; set; }
    }

    /// <summary>
    /// Client team member information
    /// </summary>
    public class NCClientTeamMemberRs
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Fetches team members for a specific client
        /// </summary>
        public static async Task<List<NCClientTeamMemberRs>> FetchClientTeam(
            NCLimsContext ctx,
            int clientId,
            int labId)
        {
            // First verify the client belongs to the lab
            var clientExists = await ctx.Clients
                .Where(c => c.Id == clientId && c.LabId == labId && c.Active && !c.Deleted)
                .AnyAsync();

            if (!clientExists) return new List<NCClientTeamMemberRs>();

            var teamMembers = await ctx.ClientUsers
                .Include(cu => cu.UserRoles)
                    .ThenInclude(ur => ur.ClientRole)
                .Where(cu => cu.ClientId == clientId && cu.Active && !cu.Deleted)
                .OrderBy(cu => cu.LastName)
                .ThenBy(cu => cu.FirstName)
                .Select(cu => new NCClientTeamMemberRs
                {
                    Id = cu.Id,
                    FirstName = cu.FirstName,
                    LastName = cu.LastName,
                    Name = $"{cu.FirstName} {cu.LastName}".Trim(),
                    Email = cu.Email,
                    Phone = "", // ClientUser doesn't have phone field
                    Role = cu.UserRoles.FirstOrDefault() != null 
                        ? cu.UserRoles.First().ClientRole.Name 
                        : "User",
                    IsActive = cu.IsActive,
                    EmailConfirmed = cu.EmailConfirmed,
                    LastLoginDate = cu.LastLoginDate,
                    CreatedOn = cu.CreatedOn
                })
                .ToListAsync();

            return teamMembers;
        }
    }

    /// <summary>
    /// Client statistics for individual client dashboard
    /// </summary>
    public class NCClientStatsRs
    {
        public int OpenOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int TotalOrders { get; set; }
        public int TotalSamples { get; set; }
        public DateTime? LastActivity { get; set; }

        /// <summary>
        /// Fetches statistics for a specific client
        /// </summary>
        public static async Task<NCClientStatsRs> FetchClientStats(
            NCLimsContext ctx,
            int clientId,
            int labId)
        {
            // Verify client belongs to lab
            var clientExists = await ctx.Clients
                .Where(c => c.Id == clientId && c.LabId == labId && c.Active && !c.Deleted)
                .AnyAsync();

            if (!clientExists)
            {
                return new NCClientStatsRs();
            }

            // Get all manifests (orders) for this client
            var manifestQuery = ctx.Manifests
                .Include(m => m.ClientStateLicense)
                .Include(m => m.Samples)
                .Where(m => m.Active && !m.Deleted 
                    && m.ClientStateLicense != null 
                    && m.ClientStateLicense.ClientId == clientId);

            var manifests = await manifestQuery.ToListAsync();

            // Calculate stats
            var totalOrders = manifests.Count;
            var totalSamples = manifests.SelectMany(m => m.Samples).Count(s => s.Active && !s.Deleted);
            
            // Count completed orders (all samples have results)
            var completedOrders = manifests.Count(m =>
                m.Samples.Any() &&
                m.Samples.Where(s => s.Active && !s.Deleted).All(s =>
                    // Sample is complete when all its assays are complete
                    s.SampleAssays.Where(sa => sa.Active && !sa.Deleted).All(sa =>
                        sa.PassFailComplete == PassFailComplete.Complete)));
            
            var openOrders = totalOrders - completedOrders;
            
            var lastActivity = manifests
                .OrderByDescending(m => m.ReceivedOn)
                .Select(m => (DateTime?)m.ReceivedOn)
                .FirstOrDefault();

            return new NCClientStatsRs
            {
                OpenOrders = openOrders,
                CompletedOrders = completedOrders,
                TotalOrders = totalOrders,
                TotalSamples = totalSamples,
                LastActivity = lastActivity
            };
        }
    }

    /// <summary>
    /// Overall clients statistics for header display
    /// </summary>
    public class NCClientsStatsRs
    {
        public int TotalClients { get; set; }
        public int ActiveClients { get; set; }
        public int OpenOrdersCount { get; set; }
        public int CompletedOrdersCount { get; set; }

        /// <summary>
        /// Fetches overall client statistics for a lab
        /// </summary>
        public static async Task<NCClientsStatsRs> FetchClientsStats(
            NCLimsContext ctx,
            int labId)
        {
            var clients = await ctx.Clients
                .Where(c => c.LabId == labId && !c.Deleted)
                .CountAsync();

            var activeClients = await ctx.Clients
                .Where(c => c.LabId == labId && c.Active && !c.Deleted)
                .CountAsync();

            // Get all manifests for this lab
            var manifestQuery = ctx.Manifests
                .Include(m => m.ClientStateLicense)
                .Include(m => m.Samples)
                .Where(m => m.Active && !m.Deleted 
                    && m.LabId == labId
                    && m.ClientStateLicense != null);

            var manifests = await manifestQuery.ToListAsync();

            // Count completed orders
            var completedOrders = manifests.Count(m =>
                m.Samples.Any() &&
                m.Samples.Where(s => s.Active && !s.Deleted).All(s =>
                    // Sample is complete when all its assays are complete
                    s.SampleAssays.Where(sa => sa.Active && !sa.Deleted).All(sa =>
                        sa.PassFailComplete == PassFailComplete.Complete)));
            
            var openOrders = manifests.Count - completedOrders;

            return new NCClientsStatsRs
            {
                TotalClients = clients,
                ActiveClients = activeClients,
                OpenOrdersCount = openOrders,
                CompletedOrdersCount = completedOrders
            };
        }
    }
}