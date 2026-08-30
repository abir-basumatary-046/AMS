using Backend.Endpoints.Requests;
using Backend.Endpoints.Responses;
using Backend.DataAccess.Repositories;
using Backend.DataAccess.Entities;
using Backend.Common.Exceptions;

namespace Backend.UseCases.Services
{
    public class EmployeeService : Backend.UseCases.Interfaces.IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<EmployeeResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(e => new EmployeeResponse
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive
            });
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;
            return new EmployeeResponse
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive
            };
        }

        public async Task<EmployeeResponse> CreateAsync(EmployeeCreateRequest request)
        {
            if (await _repo.ExistsByCodeAsync(request.EmployeeCode))
                throw new ConflictException("EmployeeCode already exists.");
            if (await _repo.ExistsByEmailAsync(request.Email))
                throw new ConflictException("Email already exists.");

            var e = new Employee
            {
                EmployeeCode = request.EmployeeCode,
                Name = request.Name,
                Email = request.Email,
                Department = request.Department,
                JoiningDate = request.JoiningDate,
                IsActive = request.IsActive
            };

            await _repo.AddAsync(e);

            return new EmployeeResponse
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive
            };
        }

        public async Task UpdateAsync(int id, EmployeeCreateRequest request)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new NotFoundException("Employee not found.");

            // Check uniqueness if changed
            if (!string.Equals(existing.EmployeeCode, request.EmployeeCode, StringComparison.OrdinalIgnoreCase))
            {
                if (await _repo.ExistsByCodeAsync(request.EmployeeCode))
                    throw new ConflictException("EmployeeCode already exists.");
            }

            if (!string.Equals(existing.Email, request.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (await _repo.ExistsByEmailAsync(request.Email))
                    throw new ConflictException("Email already exists.");
            }

            existing.EmployeeCode = request.EmployeeCode;
            existing.Name = request.Name;
            existing.Email = request.Email;
            existing.Department = request.Department;
            existing.JoiningDate = request.JoiningDate;
            existing.IsActive = request.IsActive;

            await _repo.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new NotFoundException("Employee not found.");
            await _repo.DeleteAsync(id);
        }
    }
}
