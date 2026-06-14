using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repository.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.UtcNow;

        // Foreign Key & Navigation for Department
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // Navigation property for EF Core (1-to-Many relationship)
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
