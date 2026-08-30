using System.ComponentModel.DataAnnotations;

namespace Backend.Endpoints.Requests
{
    public class AssetCreateRequest
    {
        [Required]
        public string AssetTag { get; set; } = null!;

        [Required]
        public string AssetName { get; set; } = null!;

        [Required]
        public string AssetType { get; set; } = null!;

        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

        [Range(0, double.MaxValue)]
        public decimal PurchaseCost { get; set; } = 0m;

        public string Status { get; set; } = "Available";

        public string Condition { get; set; } = "Good";
    }
}
