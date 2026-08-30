using Backend.DataAccess.Entities;
using Backend.DataAccess.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Backend.DataAccess.Repositories
{
    public class AssetAssignmentRepository : IAssetAssignmentRepository
    {
        private readonly ApplicationDbContext _db;

        public AssetAssignmentRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<AssetAssignment>> GetAllAsync()
        {
            return await _db.AssetAssignments.Include(a => a.Asset).Include(a => a.Employee).AsNoTracking().ToListAsync();
        }

        public async Task<AssetAssignment?> GetByIdAsync(int id)
        {
            return await _db.AssetAssignments.Include(a => a.Asset).Include(a => a.Employee).FirstOrDefaultAsync(a => a.AssignmentId == id);
        }

        public async Task AddAsync(AssetAssignment assignment)
        {
            _db.AssetAssignments.Add(assignment);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(AssetAssignment assignment)
        {
            _db.AssetAssignments.Update(assignment);
            await _db.SaveChangesAsync();
        }

        public async Task<AssetAssignment?> GetActiveAssignmentForAssetAsync(int assetId)
        {
            return await _db.AssetAssignments.FirstOrDefaultAsync(a => a.AssetId == assetId && a.ReturnedDate == null);
        }
    }
}
