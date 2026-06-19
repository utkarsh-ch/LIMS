using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class AnalyteResponse
    {
        [SwaggerSchema(Description = "The name of the analyte being tested")]
        public string Name { get; set; }

        [SwaggerSchema(Description = "The CAS number associated with the analyte")]
        public string Cas { get; set; }
    }
}
