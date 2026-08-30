using Backend.DataAccess.Repositories;
using Backend.Endpoints.Responses;

namespace Backend.UseCases.Services
{
    public class AssetAssignmentService : Backend.UseCases.Interfaces.IAssetAssignmentService
    {
        private readonly IAssetAssignmentRepository _repo;

        public AssetAssignmentService(IAssetAssignmentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AssetAssignmentResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(a => new AssetAssignmentResponse
            {
                AssignmentId = a.AssignmentId,
                AssetId = a.AssetId,
                AssetTag = a.Asset?.AssetTag ?? string.Empty,
                EmployeeId = a.EmployeeId,
                EmployeeName = a.Employee?.Name ?? string.Empty,
                AssignedDate = a.AssignedDate,
                ReturnedDate = a.ReturnedDate,
                Notes = a.Notes
            });
        }

        public async Task<AssetAssignmentResponse?> GetByIdAsync(int id)
        {
            var a = await _repo.GetByIdAsync(id);
            if (a == null) return null;
            return new AssetAssignmentResponse
            {
                AssignmentId = a.AssignmentId,
                AssetId = a.AssetId,
                AssetTag = a.Asset?.AssetTag ?? string.Empty,
                EmployeeId = a.EmployeeId,
                EmployeeName = a.Employee?.Name ?? string.Empty,
                AssignedDate = a.AssignedDate,
                ReturnedDate = a.ReturnedDate,
                Notes = a.Notes
            };
        }
    }
}
