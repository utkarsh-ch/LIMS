using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000;
using Serilog;

namespace NCLims.Business.Lims6000
{
    public interface INavMenuService
    {
        Task<List<NavBatchSopVm>> GetAnalyticalSops(NavMenuItemVm navMenuItemVm);
        Task<List<NavMenuItemVm>> GetNavMenu(NavMenuKey menuKey);
        Task<List<NavBatchSopVm>> GetPrepSops(NavMenuItemVm navMenuItemVm);
    }

    public class NavMenuService(
        IUserDetailService userService,
        INCLimsContextFactory ctxFactory,
        IPrepBatchService prepBatchService,
        IAnalyticalBatchService analyticalBatchService
        )
        : INavMenuService
    {
        public async Task<List<NavMenuItemVm>> GetNavMenu(NavMenuKey menuKey)
        {
            await using var ctx = ctxFactory.Create;
            var labId = userService.Lab.Id;

            var menuItems = await ctx.NavMenuItem
                .Where(mi =>
                    mi.LabId == labId
                    && mi.MenuKey == menuKey)
                .Select(mi => new NavMenuItemVm
                {
                    MenuKey = mi.MenuKey,
                    Icon = mi.Icon,
                    Id = mi.Id,
                    AppUrl = mi.Url,
                    UrlArgs = mi.UrlArgs,
                    Name = mi.Name,
                    PageTitle = mi.PageTitle,
                    Order = mi.Order,
                    ParentItemId = mi.ParentItemId,
                    Slug = mi.Slug,
                    Breadcrumb = mi.Name,
                    SpecialProcessingArgs = mi.SpecialProcessingArgs,
                    SpecialProcessingMethod = mi.SpecialProcessingMethod
                }).ToListAsync();

            foreach (var menuItem in menuItems)
            {
                menuItem.Breadcrumb = menuItem.Name;
                if (menuItem.ParentItemId is null) continue;
                var parentItem = menuItems.Single(mi => mi.Id == menuItem.ParentItemId);

                parentItem.ChildItems.ForEach(x => x.Breadcrumb = parentItem.Breadcrumb + ">" + x.Name);

                var link = string.IsNullOrEmpty(menuItem.AppUrl) ? "" : menuItem.AppUrl.ToLower();
                List<NavBatchSopVm> Sops = [];
                if (link.Contains("prep-batch"))
                    Sops = await GetPrepSops(menuItem);
                else if (link.Contains("analytical-batch") || link.Contains("analytical-review"))
                {
                    Sops = await GetAnalyticalSops(menuItem);
                }

                var Url = menuItem.AppUrl;
                switch (Sops.Count)
                {
                    case 0:
                        break;
                    case 1:
                        Url = Url += $@"/{Sops.Single().Id}";
                        break;
                    case > 1:
                        menuItem.ArbitratorVisible = true;
                        menuItem.Sops = Sops;
                        break;
                }

                menuItem.NavigationUrl = Url;

                parentItem.ChildItems.Add(menuItem);
            }

            await NavMenuSpecialProcessing(menuItems);

            return menuItems;
        }
        public async Task<List<NavBatchSopVm>> GetAnalyticalSops(NavMenuItemVm navMenuItemVm)
        {
            var ctx = ctxFactory.Create;
            //var sopId = await analyticalBatchService.EffectiveAnalyticalBatchSopId(navMenuItemVm.UrlArgs);
            var navBatchSopVms = await ctx.AnalyticalBatchSops
                .Where(sop => sop.SopGroup == navMenuItemVm.UrlArgs)
                .Select(sop => NavBatchSopVm.Create(sop.Id, sop.Name, sop.Sop, navMenuItemVm.AppUrl))
                .ToListAsync();

            return navBatchSopVms;
        }

        public async Task<List<NavBatchSopVm>> GetPrepSops(NavMenuItemVm navMenuItemVm)
        {
            if (navMenuItemVm == null) throw new ArgumentNullException(nameof(navMenuItemVm));

            var ctx = ctxFactory.Create;
            var sopIds = await prepBatchService.EffectivePrepBatchSopIds(navMenuItemVm.UrlArgs);
            var navBatchSopVms = await ctx.PrepBatchSops
                .Where(sop => sop.SopGroup == navMenuItemVm.UrlArgs && sopIds.Contains(sop.Id))
                .Select(sop => NavBatchSopVm.Create(sop.Id, sop.Name, sop.Sop, navMenuItemVm.AppUrl))
                .ToListAsync();

            return navBatchSopVms;
        }

        private async Task NavMenuSpecialProcessing(List<NavMenuItemVm> menuItems)
        {
            foreach (var menuItem in menuItems)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(menuItem.SpecialProcessingMethod))
                    {
                        var thisType = GetType();
                        var methods = thisType.GetMethods(BindingFlags.Public | BindingFlags.Instance);
                        var method = methods.SingleOrDefault(m => m.Name.Equals(menuItem.SpecialProcessingMethod));
                        if (method.GetParameters().Length == 2)
                            await (Task)method.Invoke(this, [menuItem, menuItems]);
                        else
                            await (Task)method.Invoke(this, [menuItem]);
                    }

                    // Recursive traversal down the branch.
                    //await NavMenuSpecialProcessing(menuItem.ChildItems);

                }
                catch (Exception ex)
                {
                    Log.Logger.Error(ex, ex.Message);
                    menuItem.Value = "error, see systemlog.";
                }
            }
        }

        // Called by Reflection - Don't delete
        public async Task PendingPrepBatchSamplesRollup(NavMenuItemVm menuItem, List<NavMenuItemVm> menuItems)
        {
            // Expects to get the top level menu for an sop that has children sops with specific
            // SopGroups as an argument.
            var totalSamples = 0;
            var totalRush = false;
            foreach (var mi in menuItem.ChildItems)
            {
                var sopGroup = mi.SpecialProcessingArgs;
                var sampleCount = await prepBatchService.UnbatchedAssayRequestCount(sopGroup, userService.Lab.Id);
                totalSamples += sampleCount.AssayRequestCount;
                if (sampleCount.AnyRush) totalRush = true;
                var displayCount = $"{sampleCount.AssayRequestCount}";
                var rushFlag = sampleCount.AnyRush ? " - Rush" : string.Empty;
                mi.Value = (sampleCount.AssayRequestCount > 0) ? displayCount + rushFlag : null;
            }

            var displayTotalRush = totalRush ? "- Rush" : string.Empty;
            menuItem.Value = (totalSamples > 0) ? $"{totalSamples}{displayTotalRush}" : null;
        }

        // Called by Reflection - Don't delete
        public async Task PendingPrepBatchSamples(NavMenuItemVm menuItem)
        {
            var sopGroup = menuItem.SpecialProcessingArgs;
            var sampleCount = await prepBatchService.UnbatchedAssayRequestCount(sopGroup, userService.Lab.Id);
            var displayCount = $"{sampleCount.AssayRequestCount}";
            var rushFlag = sampleCount.AnyRush ? " - Rush" : string.Empty;
            menuItem.Value = (sampleCount.AssayRequestCount > 0) ? displayCount + rushFlag : null;
        }

        public async Task PendingPrepBatchRollup(NavMenuItemVm menuItem, List<NavMenuItemVm> menuItems)
        {
            // Expects to get the top level menu for an sop that has children sops with specific
            // SopGroups as an argument.
            var totalSamples = 0;
            var totalPrepBatches = 0;
            var totalRush = false;
            foreach (var mi in menuItems.Where(i => i.ParentItemId == menuItem.ParentItemId))
            {
                var sopGroup = mi.SpecialProcessingArgs;
                var sampleCount = await analyticalBatchService.UnbatchedPrepBatches(sopGroup, userService.Lab.Id);
                totalSamples += sampleCount.AssayRequestCount;
                if (sampleCount.AnyRush) totalRush = true;
                totalPrepBatches += sampleCount.PrepBatchCount;
                var displayCount = $"{sampleCount.PrepBatchCount}, {sampleCount.AssayRequestCount}";
                var rushFlag = sampleCount.AnyRush ? " - Rush" : string.Empty;
                mi.Value = (sampleCount.PrepBatchCount > 0) ? displayCount + rushFlag : null;
            }

            var displayTotalRush = totalRush ? "- Rush" : string.Empty;
            menuItem.Value = (totalPrepBatches > 0) ? $"{totalSamples}{displayTotalRush}" : null;
        }

        // Called by Reflection - Don't delete
        public async Task PendingPrepBatches(NavMenuItemVm menuItem)
        {
            var sopGroup = menuItem.SpecialProcessingArgs;
            var sampleCount = await analyticalBatchService.UnbatchedPrepBatches(sopGroup, userService.Lab.Id);
            var displayCount = $"{sampleCount.PrepBatchCount}, {sampleCount.AssayRequestCount}";
            var rushFlag = sampleCount.AnyRush ? " - Rush" : string.Empty;
            menuItem.Value = (sampleCount.PrepBatchCount > 0) ? displayCount + rushFlag : null;
        }
    }

    public class NavBatchSopVm
    {
        private NavBatchSopVm(int id, string name, string sop, string uriPrefix)
        {
            Id = id;
            Name = name;
            Sop = sop;
            UriPrefix = uriPrefix;
        }

        public static NavBatchSopVm Create(int id, string name, string sop, string uriPrefix)
        {
            return new NavBatchSopVm(id, name, sop, uriPrefix);
        }

        public int Id { get; set; }
        public string DisplayName => $"{Sop} - {Name}";
        public string Name { get; set; }
        public string Sop { get; set; }
        private string UriPrefix { get; set; }
        public string Url => $"{UriPrefix}/{Id}";
    }
}
