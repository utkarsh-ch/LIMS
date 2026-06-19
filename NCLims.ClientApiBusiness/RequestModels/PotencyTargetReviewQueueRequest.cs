using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class PotencyTargetReviewQueueRequest
    {
        public PotencyTargetReviewQueueRequest()
        {
            this.Analytes = new List<string>();
        }

        [SwaggerSchema("Start Date format is MM-dd-yyyy. Example is 10-30-2024.")]
        public string? ReceivedStartDate { get; set; }

        [SwaggerSchema("End Date format is MM-dd-yyyy. Example is 10-31-2024.")]
        public string? ReceivedEndDate { get; set; }

        [SwaggerSchema("Historical Days.")]
        [Required]
        public int HistoricalDays { get; set; }

        [SwaggerSchema("List of analytes. Example is total_aflatoxins.")]
        public List<string> Analytes { get; set; } = new List<string>();

        [SwaggerSchema("List of Test Categories. Example is Raw Plant Material.")]

        public List<string> TestCategories { get; set; } = new List<string>();

        [SwaggerSchema("List of Client Ids or Client names.")]
        public List<string> Clients { get; set; }

        //[SwaggerSchema("Page number. Default is 1.")]
        //public int PageNumber { get; set; } = 1;

        //[SwaggerSchema("Number of records per page. Default is 0.")]
        //public int PageSize { get; set; } = 0;

    }

}
