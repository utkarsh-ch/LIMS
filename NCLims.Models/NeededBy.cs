using NCLims.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Models
{
    public class NeededBy : BaseModel
    {
        public int LabId { get; set; }
        public int TestCategoryId { get; set; }
        public bool? MicroSelected { get; set; }

        [StringLength(10)]
        public DayOfWeek ReceivedDow { get; set; }

        [StringLength(10)]
        public DayOfWeek NeededByDow { get; set; }

        [StringLength(5)]
        public string NeededByTime { get; set; }

        public bool IsEarlyStart { get; set; }

        public Lab Lab { get; set; }
        public TestCategory TestCategory { get; set; }
        public DeadlineType DeadlineType { get; set; } = DeadlineType.GoalDue;
    }
}
