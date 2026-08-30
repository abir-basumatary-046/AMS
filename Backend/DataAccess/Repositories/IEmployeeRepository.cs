using Backend.DataAccess.Entities;

namespace Backend.DataAccess.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByCodeAsync(string code);
    }
}
