
using NCLims.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models
{
    public class PotencyTargetGroup : BaseModel
    {
        [Required]
        [StringLength(200)]
        public int ItemCategoryId { get; set; }
      
        [StringLength(100)]
        public TargetGroupEnum TargetGroup { get; set; }
        [Required]

        public PotencyRuleEnum PotencyRule { get; set; }
        [Required]
        public PotencyTargetUnitEnum UnitsOfMeasure { get; set; }

        public virtual ItemCategory ItemCategories { get; set; }
    }
}
