namespace EquipmentCheckoutSystem
{
    public class Equipment
    {
        public int AssetId { get; set; }
        public string AssetName { get; set; }
        public Category Category { get; set; }
        public Condition Condition { get; set; }

        public Equipment(int assetId, string assetName, Category category, Condition condition)
        {
            AssetId = assetId;
            AssetName = assetName;
            Category = category;
            Condition = condition;
        }
    }
}