using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000;

public class DBEnum : BaseModel
{
    [Required, StringLength(150)]
    public string Name { get; set; }
    [Required, StringLength(150)]
    public string Enum { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }

    public static string ConcUomPurchaseReagentEnum = "ConcUomPurchaseReagentEnum";
    public static string QuantityUoMPurchasedReagent = "QuantityUoMPurchasedReagent";
    public static string UnitSizeUoMPurchasedReagent = "UnitSizeUoMPurchasedReagent";
    public static string StoreConditionsPurchasedReagent = "StoreConditionsPurchasedReagent";
    public static string LocationPurchasedReagent = "LocationPurchasedReagent";
    public static string LabDocumentTypeSlug = "LabDocumentTypeSlug";
    public static string NBInstrumentPeripheralTypeSlug = "NBInstrumentPeripheralTypeSlug";
}
