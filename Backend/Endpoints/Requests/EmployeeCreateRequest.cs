using System.ComponentModel.DataAnnotations;

namespace Backend.Endpoints.Requests
{
    public class EmployeeCreateRequest
    {
        [Required]
        public string EmployeeCode { get; set; } = null!;

        [Required]
        public string Name { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        public string? Department { get; set; }

        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
