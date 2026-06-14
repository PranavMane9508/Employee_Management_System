using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services.DTOs
{
    public class AttendancePatternDto
    {
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalPresent { get; set; }
        public int TotalAbsent { get; set; }
        public decimal AverageHoursWorked { get; set; }
    }

    public class HiringTrendDto
    {
        public int Year { get; set; }
        public string Month { get; set; } = string.Empty;
        public int HiredCount { get; set; }
    }
}
