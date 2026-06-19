using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class SuccessResponse
    {
        [SwaggerSchema(Description = "Indicates if the operation was successful.")]
        public bool Success { get; set; }

        [SwaggerSchema(Description = "A message providing additional information about the operation's result.")]
        public string Message { get; set; }
    }
}
