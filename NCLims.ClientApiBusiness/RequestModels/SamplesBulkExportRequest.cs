using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class SamplesBulkExportRequest
    {
        [SwaggerSchema("Start Date format is MM-dd-yyyy. Example is 10-30-2024.")]
        [Required]
        public string? ReceivedStartDate { get; set; }

        [SwaggerSchema("End Date format is MM-dd-yyyy. Example is 10-31-2024.")]
        [Required]
        public string? ReceivedEndDate { get; set; }

        [SwaggerSchema("Page number. Default is 1.")]
        public int PageNumber { get; set; } = 1;

        [SwaggerSchema("Number of records per page. Default is 0.")]
        public int PageSize { get; set; } = 0;

    }

}
