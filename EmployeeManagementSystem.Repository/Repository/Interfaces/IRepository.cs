using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Repository.Repository.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id); 
        Task AddRangeAsync(IEnumerable<T> entities);
        Task ExecuteTransactionAsync(Func<Task> action);
        Task SaveAsync();
        Task DeleteRangeAsync(IEnumerable<int> ids);
    }
}
