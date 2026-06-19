using System;

namespace NCLims.Models;

public class FieldAuditLog : BaseModel
{
    public string TableName { get; set; }
    public string EntityName { get; set; }
    public string KeyValues { get; set; }
    public string Action { get; set; }
    public string User { get; set; }
    public DateTime ActionOn  { get; set; }
    public string OldValues { get; set; }
    public string NewValues { get; set; }
}