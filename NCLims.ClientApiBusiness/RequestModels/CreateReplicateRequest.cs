using NCLims.Models.Enums;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace NCLims.ClientApiBusiness.RequestModels
{
    public class CreateReplicateRequest
    {
        [Required]
        [SwaggerSchema(Description = "The identifier for the associated sample assay.")]
        public int SampleAssayId { get; set; }

        [Required]
        [SwaggerSchema(Description = "The number of replicates requested.")]
        public int Replicates { get; set; }

        [SwaggerSchema(Description = "The desired goal time for the replicate request.")]
        public DateTime? GoalTime { get; set; }

        [SwaggerSchema(Description = "The estimated time of arrival for the replicate request.")]
        public DateTime? ETA { get; set; }

        [Required]
        [SwaggerSchema(Description = "Additional notes or comments about the replicate request.")]
        public string Notes { get; set; }
    }

    public class ReplicateRequestStatusRequest
    {
        [Required]
        [SwaggerSchema(Description = "Unique identifier for the replicate request.")]
        public int ReplicateRequestId { get; set; }

        [Required]
        [SwaggerSchema(Description = "The status of the replicate request.")]
        public ReplicateRequestStatus Status { get; set; }
    }

}
