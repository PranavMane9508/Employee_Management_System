using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using EmployeeManagementSystem.Repository.Entities;
using EmployeeManagementSystem.Services.DTOs;
using EmployeeManagementSystem.Services.Services.Interfaces;

namespace EmployeeManagementSystem.Services.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
            // QuestPDF requires a license setup for community use
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            Environment.SetEnvironmentVariable("QUEST_PDF_LICENSE", "Community");
        }

        // 🟢 EXCEL GENERATION: Employee Directory
        public async Task<byte[]> ExportEmployeeDirectoryExcelAsync()
        {
            var employees = await _context.Employees.Include(e => e.Department).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employee Directory");

            // Headers
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "First Name";
            worksheet.Cell(1, 3).Value = "Last Name";
            worksheet.Cell(1, 4).Value = "Email";
            worksheet.Cell(1, 5).Value = "Department";
            worksheet.Cell(1, 6).Value = "Salary";
            worksheet.Cell(1, 7).Value = "Hire Date";

            // Style headers
            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.PastelBlue;

            // Data Rows
            int row = 2;
            foreach (var emp in employees)
            {
                worksheet.Cell(row, 1).Value = emp.Id;
                worksheet.Cell(row, 2).Value = emp.FirstName;
                worksheet.Cell(row, 3).Value = emp.LastName;
                worksheet.Cell(row, 4).Value = emp.Email;
                worksheet.Cell(row, 5).Value = emp.Department?.Name ?? "N/A";
                worksheet.Cell(row, 6).Value = emp.Salary;
                worksheet.Cell(row, 7).Value = emp.HireDate.ToString("yyyy-MM-dd");
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        // 🔴 PDF GENERATION: Attendance Patterns (Bonus Feature)
        public async Task<byte[]> ExportAttendancePatternPdfAsync()
        {
            var data = await _context.Employees
                .Select(e => new AttendancePatternDto
                {
                    EmployeeName = $"{e.FirstName} {e.LastName}",
                    TotalPresent = e.Attendances.Count(a => a.Status == "Present"),
                    TotalAbsent = e.Attendances.Count(a => a.Status == "Absent"),
                    AverageHoursWorked = e.Attendances.Any() ? e.Attendances.Average(a => a.HoursWorked) : 0
                }).ToListAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.Header().Text("Attendance Report")
                        .SemiBold().FontSize(18).FontColor(Colors.Blue.Darken3);

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Name
                            columns.RelativeColumn(1); // Present
                            columns.RelativeColumn(1); // Absent
                            columns.RelativeColumn(2); // Avg Hours
                        });

                        // Table Headers
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Employee Name").Bold();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Present").Bold();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Absent").Bold();
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Avg Hours").Bold();
                        });

                        // Table Rows
                        foreach (var item in data)
                        {
                            table.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten1).Padding(5).Text(item.EmployeeName);
                            table.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten1).Padding(5).Text(item.TotalPresent.ToString());
                            table.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten1).Padding(5).Text(item.TotalAbsent.ToString());
                            table.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten1).Padding(5).Text(item.AverageHoursWorked.ToString("0.0"));
                        }
                    });

                    page.Footer().AlignCenter().Text(x => x.CurrentPageNumber());
                });
            });

            return document.GeneratePdf();
        }

        // 📈 LINQ METRICS: Hiring Trend Tracker (Bonus Feature)
        public async Task<List<HiringTrendDto>> GetHiringTrendsAsync()
        {
            var rawData = await _context.Employees.ToListAsync();

            return rawData
                .GroupBy(e => new { e.HireDate.Year, e.HireDate.Month })
                .Select(g => new HiringTrendDto
                {
                    Year = g.Key.Year,
                    Month = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key.Month),
                    HiredCount = g.Count()
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();
        }
    }
}
