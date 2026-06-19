using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class AnalytesBulkExportRequest
    {
        [SwaggerSchema("Start Date format is MM-dd-yyyy. Example is 10-30-2024.")]
        [Required]
        public string? ReceivedStartDate { get; set; }

        [SwaggerSchema("End Date format is MM-dd-yyyy. Example is 10-31-2024.")]
        [Required]
        public string? ReceivedEndDate { get; set; }

        [SwaggerSchema("List of analytes. Example is total_aflatoxins.")]
        public List<string> Analytes { get; set; } = new List<string>();

        [SwaggerSchema("List of Test slug. Example is MICRO.")]

        public List<string> Tests { get; set; } = new List<string>();

        [SwaggerSchema("List of Test Categories. Example is Raw Plant Material.")]

        public List<string> TestCategories { get; set; } = new List<string>();

        [SwaggerSchema("Order by either 'Analyte' or 'Sample'. Default is 'Analyte'")]
        public string OrderBy { get; set; } = "analyte";

    }

}
