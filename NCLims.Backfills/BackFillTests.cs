using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Data;

namespace NCLims.Backfills;

public class BackFillTests
{
    [Fact]
    [Trait("Category", "Backfill")]
    public async Task BackFillSamplePanelFlags()
    {
        var ctxString =
            "Server=.;Database=NCLimsQALocal;Trusted_Connection=True;MultipleActiveResultSets=true;";
        var ctxFactory = new NCLimsContextFactory(null, ctxString);

        var sampleService = new SampleService(ctxFactory);

        var stopwatch = new Stopwatch();
        stopwatch.Reset();
        stopwatch.Start();

        var nrManifestsEach = 100;
        var manifestsSoFar = 0;
        while (true)
        {
            await using (var ctx = ctxFactory.Create)
            {
                var manifests = await ctx.Manifests
                    .Include(m => m.ClientStateLicense.ClientLicenseType.State)
                    .Include(m => m.ClientStateLicense.ClientLicenseType.ClientLicenseCategory)
                    .Include(m => m.Samples)
                    .ThenInclude(s => s.SamplePanels)
                    .ThenInclude(sp => sp.SamplePanelAnalytes)
                    .OrderBy(m => m.Id)
                    .Skip(manifestsSoFar)
                    .Take(nrManifestsEach)
                    .ToListAsync();

                if (!manifests.Any()) break;

                var samples = manifests.SelectMany(m => m.Samples).ToList();
                foreach (var sample in samples)
                {
                    await sampleService.SetReportableToMetrcFlags(sample,
                        sample.Manifest.ClientStateLicense.ClientLicenseType.State.Abbreviation);
                    await sampleService.SetReportedToMetrcFlags(sample);
                    await sampleService.SetIsAnalysisBatchCompletedFlags(sample);
                }

                await ctx.SaveChangesAsync();
            }

            manifestsSoFar += nrManifestsEach;
            Debug.WriteLine($"{manifestsSoFar} manifests so far at {stopwatch.ElapsedMilliseconds / 1000} seconds.");
        }
    }
}