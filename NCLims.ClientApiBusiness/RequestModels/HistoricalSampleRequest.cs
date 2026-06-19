using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class HistoricalSampleRequest
    {

        [SwaggerSchema("Id of Sample Assay.")]
        public int SampleAssayId { get; set; }

        [SwaggerSchema("Historical Days.")]
        [Required]
        public int HistoricalDays { get; set; }

    }

}
