using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Models
{
    public class TransferPackageLabTestBatchMetrc 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int TransferPackageId { get; set; }
        public int PackageId { get; set; }
        public int LabTestBatchId { get; set; }
        public string LabTestBatchName { get; set; }
        public virtual TransferPackageMetrc TransferPackage { get; set; }
    }
}
