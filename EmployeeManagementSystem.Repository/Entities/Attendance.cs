using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repository.Entities
{
    public class Attendance
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }

        // e.g., "Present", "Absent", "Leave"
        public string Status { get; set; } = "Present";
        public decimal HoursWorked { get; set; }

        // Foreign Key & Navigation for Employee
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}
