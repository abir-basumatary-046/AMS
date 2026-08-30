using System;

namespace Backend.DataAccess.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Department { get; set; }
        public DateTime JoiningDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
