using System;

namespace NCLims.Models;

public class UserDoC : BaseModel
{
    public int UserId { get; set; }
    public int DoCTypeId { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public ApplicationUser User { get; set; }
    public DoCType DoCType { get; set; }
}