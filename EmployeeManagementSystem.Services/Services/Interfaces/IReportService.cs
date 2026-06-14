using EmployeeManagementSystem.Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services.Services.Interfaces
{
    public interface IReportService
    {
        Task<byte[]> ExportEmployeeDirectoryExcelAsync();
        Task<byte[]> ExportAttendancePatternPdfAsync();
        Task<List<HiringTrendDto>> GetHiringTrendsAsync(); // Feeds the dashboard charts
    }
}
