using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class TestsResponse
    {
        [SwaggerSchema(Description = "The name of the test.")]
        public string Name { get; set; }

        [SwaggerSchema(Description = "A unique slug identifier associated with the test.")]
        public string Slug { get; set; }
    }
}