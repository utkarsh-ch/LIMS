namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Item category (sample type) for manifest receiving dropdown selection
    /// </summary>
    public class ItemCategoryRs
    {
        /// <summary>
        /// Primary key identifier (ItemCategory.Id)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Display name of the item category (e.g., "Flower", "Concentrate", "Edible")
        /// </summary>
        public string Name { get; set; }
    }
}