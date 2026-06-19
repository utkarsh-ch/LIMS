using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;
using NCLims.Models.Lims6000;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;

namespace Lims6000.ClientUIApiBusiness.Receiving.Extensions
{
    /// <summary>
    /// Extension methods for projecting query results to response models
    /// </summary>
    public static class QueryableExtensions
    {
        public static async Task<List<ClientSelectionRs>> ProjectToClientSelectionRs(this IQueryable<Client> query)
        {
            return await query
                .Select(c => new ClientSelectionRs
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public static async Task<List<AssaySelectionRs>> ProjectToAssaySelectionRs(this IQueryable<Assay> query)
        {
            return await query
                .Select(a => new AssaySelectionRs
                {
                    Id = a.Id,
                    Name = a.Name
                })
                .ToListAsync();
        }

        /// <summary>
        /// Gets sample report data for report generation
        /// MIGRATED: Added for Panel→Assay migration
        /// </summary>
        public static async Task<SampleReportData> GetSampleReportData(this IQueryable<Sample> query, int sampleId, int labId)
        {
            return await query
                .AsNoTracking()
                .Where(s => s.Id == sampleId && s.Manifest.LabId == labId)
                .Select(s => new SampleReportData
                {
                    SampleId = s.Id,
                    LabSampleNr = s.LabSampleNr,
                    ClientName = s.Manifest.ClientStateLicense.Client.PreferredName ?? s.Manifest.ClientStateLicense.Client.Name
                })
                .FirstOrDefaultAsync();
        }
    }

    /// <summary>
    /// Data class for sample report generation
    /// </summary>
    public class SampleReportData
    {
        public int SampleId { get; set; }
        public int LabSampleNr { get; set; }
        public string ClientName { get; set; }
    }
}
