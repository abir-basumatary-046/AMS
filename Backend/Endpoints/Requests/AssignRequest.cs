using System.ComponentModel.DataAnnotations;

namespace Backend.Endpoints.Requests
{
    public class AssignRequest
    {
        [Required]
        public int EmployeeId { get; set; }

        public string? Notes { get; set; }
    }
}
