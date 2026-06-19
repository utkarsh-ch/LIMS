using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class ReplicateResultRequest
    {
        [SwaggerSchema("Replicate Request Id.")]
        public int SamplePanelId { get; set; }

        [SwaggerSchema("List of analytes. Example is total_aflatoxins.")]
        public List<string> Analytes { get; set; } = new List<string>();
    }
}
