using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class BaseModel
{
    [Key]
    public int Id { get; set; }

    public bool Active { get; set; } = true;
    public bool Deleted { get; set; } = false;
}