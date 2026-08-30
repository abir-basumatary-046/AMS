using Backend.DataAccess.Entities;
using Backend.DataAccess.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Backend.DataAccess.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly ApplicationDbContext _db;

        public AssetRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Asset>> GetAllAsync()
        {
            return await _db.Assets.AsNoTracking().ToListAsync();
        }

        public async Task<Asset?> GetByIdAsync(int id)
        {
            return await _db.Assets.FindAsync(id);
        }

        public async Task AddAsync(Asset asset)
        {
            _db.Assets.Add(asset);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Asset asset)
        {
            _db.Assets.Update(asset);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var a = await _db.Assets.FindAsync(id);
            if (a == null) return;
            _db.Assets.Remove(a);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ExistsByTagAsync(string tag)
        {
            return await _db.Assets.AnyAsync(x => x.AssetTag == tag);
        }
    }
}
