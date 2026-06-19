using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.NewBatch.LabAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Business
{
    public class LabAssetService
    {
        private readonly NCLimsContextFactory _ctxFactory;

        public LabAssetService(NCLimsContextFactory ctxFactory)
        {
            _ctxFactory = ctxFactory;
        }
        public async Task<List<LabAssetType>> GetDurableAssetType(int labId)
        {
            await using var ctx = _ctxFactory.Create;
            var data = ctx.LabAssetTypes.Where(lat => lat.AssetType == AssetType.DurableAsset && lat.LabId == labId && lat.Active && !lat.Deleted).ToList();
            return data;
        }
        public async Task Update(DurableLabAsset durableLabAsset)
        {
            await using var ctx = _ctxFactory.Create;
            if (durableLabAsset.Id == 0)
            {
                ctx.DurableLabAssets.Add(durableLabAsset);
            }
            else
            {
                var existingDurableLabAsset = await ctx.DurableLabAssets.SingleAsync(p => p.Id == durableLabAsset.Id);
                existingDurableLabAsset.NCTLId = durableLabAsset.NCTLId;
                existingDurableLabAsset.OutOfService = durableLabAsset.OutOfService;
                ctx.DurableLabAssets.Update(existingDurableLabAsset);
            }
            await ctx.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            await using var ctx = _ctxFactory.Create;
            var existingAssetType = await ctx.DurableLabAssets.SingleAsync(p => p.Id == id);
            existingAssetType.Deleted = true;
            ctx.DurableLabAssets.Update(existingAssetType);
            await ctx.SaveChangesAsync();

        }
    }
}
