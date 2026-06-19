using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;

namespace NCLims.Data.Tests
{
    public class SamplePanelAnalyteConstituentGenerator
    {
        [Fact]
        [Trait("Category", "Backfill")]
        public void DoIt()
        {
            var ctxString = "Server =.;Database=NCLimsQALocal;Trusted_Connection=True;MultipleActiveResultSets=true;";
            // var ctxString = "Server=tcp:lims5000.database.windows.net,1433;Initial Catalog=NCLimsQA;Persist Security Info=False;User ID=limsadmin;Password=YXx2enk$HKvY1H&Bz&m770FY;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            var ctxFactory = new NCLimsContextFactory(null, ctxString);
            using var ctx = ctxFactory.Create;

            var panelGraph = ctx.Panels
                .Include(p => p.PanelAnalytes)
                .ThenInclude(pa => pa.PanelAnalyteConstituents)
                .Include(p => p.PanelAnalytes)
                .ThenInclude(pa => pa.Analyte)
                .ToList();

            ctx.Database.ExecuteSqlRaw(
                "update SamplePanelAnalyte set ComputeReplicate = 0, ComputeAggregate = 0");

            ctx.Database.ExecuteSqlRaw("delete from SamplePanelAnalyteConstituent");

            var batchSize = 1000;
            var lastSampleId = 0;
            var totalInserts = 0;
            while (true)
            {
                var samples = ctx.Samples.AsNoTracking()
                    .Include(s => s.SamplePanels)
                    .ThenInclude(sp => sp.SamplePanelAnalytes)
                    .ThenInclude(spa => spa.Analyte)
                    .Where(s => s.Id > lastSampleId)
                    .OrderBy(s => s.Id)
                    .Take(batchSize)
                    .ToList();

                if (!samples.Any()) break;

                lastSampleId = samples.Max(s => s.Id);

                foreach (var sample in samples)
                {
                    using (var newCtx = ctxFactory.Create)
                    {
                        foreach (var samplePanel in sample.SamplePanels)
                        {
                            var panelAnalytes = panelGraph
                                .SelectMany(p => p.PanelAnalytes)
                                .Where(pa => pa.PanelId == samplePanel.PanelId)
                                .ToList();

                            //foreach (var pac in panelAnalytes.SelectMany(pa => pa.PanelAnalyteConstituents))
                            //    Debug.WriteLine(
                            //        $"{pac.ComputedPanelAnalyte.Panel.Name}, {pac.ComputedPanelAnalyte.Analyte.Name}, {pac.ConstituentPanelAnalyte.Analyte.Name}");

                            foreach (var samplePanelAnalyte in samplePanel.SamplePanelAnalytes)
                            {
                                var computedPanelAnalyte = panelAnalytes
                                    .SingleOrDefault(pa =>
                                        pa.AnalyteId == samplePanelAnalyte.AnalyteId
                                        && pa.Computed);

                                if (computedPanelAnalyte is null) continue;

                                samplePanelAnalyte.ComputeReplicate = computedPanelAnalyte.ComputeReplicate;
                                samplePanelAnalyte.ComputeAggregate = computedPanelAnalyte.ComputeAggregate;

                                foreach (var panelAnalyteConstituent in computedPanelAnalyte.PanelAnalyteConstituents)
                                {
                                    var constituentSpa = samplePanel.SamplePanelAnalytes
                                        .SingleOrDefault(spa =>
                                            spa.AnalyteId == panelAnalyteConstituent.ConstituentPanelAnalyte.AnalyteId);

                                    if (constituentSpa is null) continue;

                                    var samplePanelAnalyteConstituent = new SamplePanelAnalyteConstituent
                                    {
                                        ComputedSamplePanelAnalyteId = samplePanelAnalyte.Id,
                                        ConstituentSamplePanelAnalyteId = constituentSpa.Id,
                                        Weighting = panelAnalyteConstituent.Weighting
                                    };
                                    newCtx.SamplePanelAnalyteConstituents.Add(samplePanelAnalyteConstituent);
                                    //Debug.WriteLine(
                                    //    $" Sample: {sample.LabSampleNr}, Panel: {computedPanelAnalyte.Panel.Name}, compSpa: {samplePanelAnalyte.Analyte.Name}, ConstituentSpa: {constituentSpa.Analyte.Name}");
                                }
                            }
                        }

                        newCtx.SaveChanges();
                        totalInserts += batchSize;
                        Debug.WriteLine(totalInserts);
                    }
                }
            }
        }
    }
}
