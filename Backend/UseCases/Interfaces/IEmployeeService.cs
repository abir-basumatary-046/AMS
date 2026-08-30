using Backend.Endpoints.Requests;
using Backend.Endpoints.Responses;

namespace Backend.UseCases.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponse>> GetAllAsync();
        Task<EmployeeResponse?> GetByIdAsync(int id);
        Task<EmployeeResponse> CreateAsync(EmployeeCreateRequest request);
        Task UpdateAsync(int id, EmployeeCreateRequest request);
        Task DeleteAsync(int id);
    }
}
