using System;

namespace Backend.DataAccess.Entities
{
    public class AssetAssignment
    {
        public int AssignmentId { get; set; }
        public int AssetId { get; set; }
        public Asset? Asset { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string? Notes { get; set; }
    }
}
