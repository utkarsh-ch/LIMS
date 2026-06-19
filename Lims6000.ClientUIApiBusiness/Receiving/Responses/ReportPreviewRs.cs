using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for report preview
    /// </summary>
    public class ReportPreviewRs
    {
        public int SampleId { get; set; }
        public string PdfFileName { get; set; }
        public string PdfContentBase64 { get; set; }
        public string CsvFileName { get; set; }
        public string CsvContent { get; set; }
        public List<ReportableAssayRs> ReportableAssays { get; set; } = new List<ReportableAssayRs>();

        public static ReportPreviewRs Create(
            int sampleId,
            string pdfContentBase64,
            string pdfFileName,
            string csvContent,
            string csvFileName,
            List<ReportableAssayRs> reportableAssays)
        {
            return new ReportPreviewRs
            {
                SampleId = sampleId,
                PdfContentBase64 = pdfContentBase64,
                PdfFileName = pdfFileName,
                CsvContent = csvContent,
                CsvFileName = csvFileName,
                ReportableAssays = reportableAssays
            };
        }
    }

    public class ReportableAssayRs
    {
        public int AssayId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsSelected { get; set; }
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Fetches reportable assays for a sample
        /// MIGRATED: From Panel-based FetchReportableAssays
        /// </summary>
        public static async Task<List<ReportableAssayRs>> FetchReportableAssays(int sampleId, int? labId, NCLimsContext ctx)
        {
            var sampleAssays = await ctx.SampleAssays
                .AsNoTracking()
                .Include(sa => sa.Assay)
                .Where(sa => sa.SampleId == sampleId &&
                             sa.Active && !sa.Deleted &&
                             sa.Sample.Manifest.LabId == labId)
                .ToListAsync();

            return sampleAssays.Select(sa => new ReportableAssayRs
            {
                AssayId = sa.AssayId,
                Name = sa.Assay?.Name ?? "",
                Code = sa.Assay?.Slug ?? "",
                IsSelected = true,
                IsAvailable = true
            }).ToList();
        }

        /// <summary>
        /// Fetches reportable assays for a sample by specific assay IDs
        /// MIGRATED: From Panel-based FetchReportableAssaysByPanelIds
        /// FIX: Changed to filter by AssayId (not SampleAssay.Id) and added sampleId parameter
        /// </summary>
        public static async Task<List<ReportableAssayRs>> FetchReportableAssaysByAssayIds(int sampleId, List<int> assayIds, int? labId, NCLimsContext ctx)
        {
            var sampleAssays = await ctx.SampleAssays
                .AsNoTracking()
                .Include(sa => sa.Assay)
                .Where(sa => sa.SampleId == sampleId &&
                             assayIds.Contains(sa.AssayId) &&
                             sa.Active && !sa.Deleted &&
                             sa.Sample.Manifest.LabId == labId)
                .ToListAsync();

            return sampleAssays.Select(sa => new ReportableAssayRs
            {
                AssayId = sa.AssayId,
                Name = sa.Assay?.Name ?? "",
                Code = sa.Assay?.Slug ?? "",
                IsSelected = true,
                IsAvailable = true
            }).ToList();
        }
    }
}
