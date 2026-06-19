namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Clients;

public partial class ClientPricingRs
{
    // Primary Key.  No Display, no edit.
    public int ClientPricingId { get; set; }
    // Dropdown Control. Selections come from AdminSelectors.Clients
    // @validation: Uniqueness Constraint(AssayId, ClientId)
    public int ClientId { get; set; }
    // Dropdown Control.  Selections come from AdminSelectors.Assays
    // @validation: Uniqueness Constraint(AssayId, ClientId)
    public int AssayId { get; set; }
    public int? Value { get; set; }
    public bool IsPercent { get; set; }
}