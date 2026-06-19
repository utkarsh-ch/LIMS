using System;
using System.Collections.Generic;

namespace NCLims.Models;

public class UserLab : BaseModel
{
    public int AspNetUserId { get; set; }
    public int LabId { get; set; }
    public bool IsDefault { get; set; }
    public ApplicationUser User { get; set; }
    public Lab Lab { get; set; }
}