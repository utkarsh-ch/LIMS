namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Clients
{
    /// <summary>
    /// Represents a role that can be assigned to client users
    /// </summary>
    public class ClientRoleRs
    {
        /// <summary>
        /// Primary key (no display, not editable)
        /// </summary>
        public int ClientRoleId { get; set; }
        
        /// <summary>
        /// Role name
        /// @validation Required, max 50 chars
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// Role description
        /// @validation Max 200 chars
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// Whether role is active
        /// @default true
        /// </summary>
        public bool Active { get; set; } = true;
    }
}