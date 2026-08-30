using Backend.DataAccess.Entities;

namespace Backend.DataAccess.Repositories
{
    public interface IAssetAssignmentRepository
    {
        Task<IEnumerable<AssetAssignment>> GetAllAsync();
        Task<AssetAssignment?> GetByIdAsync(int id);
        Task AddAsync(AssetAssignment assignment);
        Task UpdateAsync(AssetAssignment assignment);
        Task<AssetAssignment?> GetActiveAssignmentForAssetAsync(int assetId);
    }
}
