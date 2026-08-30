namespace Backend.Endpoints.Responses
{
    public class AssetAssignmentResponse
    {
        public int AssignmentId { get; set; }
        public int AssetId { get; set; }
        public string AssetTag { get; set; } = null!;
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string? Notes { get; set; }
    }
}
