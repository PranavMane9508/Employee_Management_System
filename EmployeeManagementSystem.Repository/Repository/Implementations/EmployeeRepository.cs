using EmployeeManagementSystem.Repository.Entities;
using EmployeeManagementSystem.Repository.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repository.Repository.Implementations
{
    public class EmployeeRepository : IRepository<Employee>
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync() =>
            await _context.Employees.Include(e => e.Department).ToListAsync();

        public async Task<Employee?> GetByIdAsync(int id) =>
            await _context.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);

        public async Task AddAsync(Employee entity) => await _context.Employees.AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<Employee> entities) => await _context.AddRangeAsync(entities);

        public async Task ExecuteTransactionAsync(Func<Task> action)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await action();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateAsync(Employee entity) => _context.Employees.Update(entity);

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null) _context.Employees.Remove(employee);
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task DeleteRangeAsync(IEnumerable<int> ids)
        {
            var targets = await _context.Employees.Where(e => ids.Contains((int)e.GetType().GetProperty("Id").GetValue(e))).ToListAsync();
            if (targets.Any())
            {
                _context.RemoveRange(targets);
            }
        }
    }
}
