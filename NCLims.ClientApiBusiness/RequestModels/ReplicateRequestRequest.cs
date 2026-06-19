using NCLims.Models.Enums;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class ReplicateRequestRequest
    {
        [SwaggerSchema("Start Date format is MM-dd-yyyy. Example is 10-30-2024.")]
        public string? ReceivedStartDate { get; set; }

        [SwaggerSchema("End Date format is MM-dd-yyyy. Example is 10-31-2024.")]
        public string? ReceivedEndDate { get; set; }
    }
}
