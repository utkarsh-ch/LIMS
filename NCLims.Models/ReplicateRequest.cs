using NCLims.Models.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models
{
    public class ReplicateRequest : BaseModel
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int SamplePanelId { get; set; }

        [Required]
        public int Replicates { get; set; } 

        [Required]
        public DateTime RequestDateTime { get; set; } 

        [Required]
        public ReplicateRequestStatus Status { get; set; } 

        [Required]
        public bool ReanalysisRushRequestFlag { get; set; }
        public bool FromManifest { get; set; }

        public DateTime? GoalTime { get; set; } 

        public DateTime? ETA { get; set; } 

        [StringLength(500)]
        public string Notes { get; set; }

        public int? ModifiedBy { get; set; }
        public virtual ApplicationUser User { get; set; }
    //    public virtual SamplePanel SamplePanel { get; set; }
    }
}
