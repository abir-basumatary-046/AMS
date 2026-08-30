using System;

namespace Backend.DataAccess.Entities
{
    public class Asset
    {
        public int AssetId { get; set; }
        public string AssetTag { get; set; } = null!;
        public string AssetName { get; set; } = null!;
        public string AssetType { get; set; } = null!; // Laptop, Monitor, Mobile, Tablet, Other
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public string Status { get; set; } = "Available"; // Available, Assigned, UnderRepair, Retired
        public string Condition { get; set; } = "Good"; // New, Good, Fair, Damaged
    }
}
