using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models
{
    public class CCSampleType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CcId { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        public int CcSampleCategoryId { get; set; }
        public virtual CcSampleCategory SampleCategory { get; set; }
        public virtual ICollection<ItemCategory> ItemCategories { get; set; }
    }
}
