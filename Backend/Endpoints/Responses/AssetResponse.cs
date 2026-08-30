namespace Backend.Endpoints.Responses
{
    public class AssetResponse
    {
        public int AssetId { get; set; }
        public string AssetTag { get; set; } = null!;
        public string AssetName { get; set; } = null!;
        public string AssetType { get; set; } = null!;
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public string Status { get; set; } = "Available";
        public string Condition { get; set; } = "Good";
    }
}
