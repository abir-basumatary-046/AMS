using Backend.Endpoints.Requests;
using Backend.Endpoints.Responses;

namespace Backend.UseCases.Interfaces
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetResponse>> GetAllAsync();
        Task<AssetResponse?> GetByIdAsync(int id);
        Task<AssetResponse> CreateAsync(AssetCreateRequest request);
        Task UpdateAsync(int id, AssetCreateRequest request);
        Task DeleteAsync(int id);
    }
}
