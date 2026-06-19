using System;

namespace NCLims.Models;

public abstract class EffectiveDateBaseModel : BaseModel
{
    public DateTime EffectiveOn { get; set; } = DateTime.MinValue;
}