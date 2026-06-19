using System;
using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class DownloadReportResponse
    {
        public int SampleId { get; set; }
        public string Format { get; set; }
        public List<DownloadFileRs> Files { get; set; } = new List<DownloadFileRs>();
    }

    public class DownloadFileRs
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string Content { get; set; } // Base64 encoded content
        public string FileType { get; set; } // "PDF" or "CSV"

        public static DownloadFileRs CreatePdf(string fileName, byte[] pdfContent)
        {
            return new DownloadFileRs
            {
                FileName = fileName,
                ContentType = "application/pdf",
                Content = Convert.ToBase64String(pdfContent),
                FileType = "PDF"
            };
        }

        public static DownloadFileRs CreateCsv(string fileName, byte[] csvContent)
        {
            return new DownloadFileRs
            {
                FileName = fileName,
                ContentType = "text/csv",
                Content = Convert.ToBase64String(csvContent),
                FileType = "CSV"
            };
        }
    }
}