using Backend.Endpoints.Responses;

namespace Backend.UseCases.Interfaces
{
    public interface IAssetAssignmentService
    {
        Task<IEnumerable<AssetAssignmentResponse>> GetAllAsync();
        Task<AssetAssignmentResponse?> GetByIdAsync(int id);
    }
}
