using EmployeeManagementSystem.Repository.Entities;
using EmployeeManagementSystem.Repository.Repository.Interfaces;
using EmployeeManagementSystem.Services.DTOs;
using EmployeeManagementSystem.Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IRepository<Employee> _repo;

        public EmployeeService(IRepository<Employee> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _repo.GetAllAsync();
            return employees.Select(e => MapToDto(e));
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            return employee == null ? null : MapToDto(employee);
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId,
                HireDate = DateTime.UtcNow
            };

            await _repo.AddAsync(employee);
            await _repo.SaveAsync();
            return MapToDto(employee);
        }

        public async Task<int> AddBulkEmployeesAsync(IEnumerable<EmployeeDto> employeeDtos)
        {
            if (employeeDtos == null || !employeeDtos.Any()) return 0;

            var entities = employeeDtos.Select(dto => new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId,
                HireDate = DateTime.UtcNow
            }).ToList();

            // Use the generic repository to execute transaction lifecycle bubbles safely
            await _repo.ExecuteTransactionAsync(async () =>
            {
                await _repo.AddRangeAsync(entities);
                await _repo.SaveAsync();
            });

            return entities.Count;
        }

        public async Task<bool> DeleteBulkEmployeesAsync(IEnumerable<int> ids)
        {
            if (ids == null || !ids.Any()) return false;

            await _repo.ExecuteTransactionAsync(async () =>
            {
                await _repo.DeleteRangeAsync(ids);
                await _repo.SaveAsync();
            });

            return true;
        }

        public async Task<bool> UpdateEmployeeAsync(int id, CreateEmployeeDto dto)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return false;

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;

            await _repo.UpdateAsync(employee);
            await _repo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return false;

            await _repo.DeleteAsync(id);
            await _repo.SaveAsync();
            return true;
        }

        // Helper method to keep mapping centralized without heavy libraries
        private static EmployeeDto MapToDto(Employee employee) => new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Salary = employee.Salary,
            HireDate = employee.HireDate,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department?.Name ?? "Unassigned"
        };
    }
}
