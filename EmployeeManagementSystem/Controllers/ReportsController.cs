using EmployeeManagementSystem.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize] // Protect reporting access
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // GET: api/reports/excel/directory
        [HttpGet("excel/directory")]
        public async Task<IActionResult> DownloadDirectoryExcel()
        {
            var fileContents = await _reportService.ExportEmployeeDirectoryExcelAsync();
            var fileName = $"Employee_Directory_{DateTime.UtcNow:yyyyMMdd}.xlsx";

            return File(
                fileContents,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        // GET: api/reports/pdf/attendance
        [HttpGet("pdf/attendance")]
        public async Task<IActionResult> DownloadAttendancePdf()
        {
            var fileContents = await _reportService.ExportAttendancePatternPdfAsync();
            var fileName = $"Attendance_Patterns_{DateTime.UtcNow:yyyyMMdd}.pdf";

            return File(
                fileContents,
                "application/pdf",
                fileName
            );
        }

        // GET: api/reports/hiring-trends
        [HttpGet("hiring-trends")]
        public async Task<IActionResult> GetHiringTrends()
        {
            return Ok(await _reportService.GetHiringTrendsAsync());
        }
    }
}
