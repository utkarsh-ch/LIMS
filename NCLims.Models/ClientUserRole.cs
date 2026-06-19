namespace NCLims.Models;

public class ClientUserRole : BaseModel
{
    public int ClientUserId { get; set; }
    public ClientUser ClientUser { get; set; }
    
    public int ClientRoleId { get; set; }
    public ClientRole ClientRole { get; set; }
}