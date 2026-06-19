
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class AliquotRequest
    {
        [SwaggerSchema("Id of SamplePanel.")]
        public int? SamplePanelId { get; set; }

        [SwaggerSchema("Start Date format is MM-dd-yyyy. Example: 10-30-2024.")]
        //[Required]
        public string? ReceivedStartDate { get; set; }

        [SwaggerSchema("End Date format is MM-dd-yyyy. Example: 10-31-2024.")]
        //[Required]
        public string? ReceivedEndDate { get; set; }

        [SwaggerSchema("Page number. Default is 1.")]
        public int PageNumber { get; set; } = 1;

        [SwaggerSchema("Number of records per page. Default is 0 (fetch all).")]
        public int PageSize { get; set; } = 0;
    }
}
