using NCLims.Models.Lims6000;

namespace NCLims.Models;
public class ClientPricing : BaseModel
{
    public int Value { get; set; }
    public bool IsPercent { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; }
    public int AssayId { get; set; }
    public Assay Assay { get; set; }
}