using Backend.Endpoints.Requests;
using Backend.Endpoints.Responses;
using Backend.DataAccess.Repositories;
using Backend.DataAccess.Entities;
using Backend.Common.Exceptions;

namespace Backend.UseCases.Services
{
    public class AssetService : Backend.UseCases.Interfaces.IAssetService
    {
        private readonly IAssetRepository _repo;

        public AssetService(IAssetRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AssetResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(a => new AssetResponse
            {
                AssetId = a.AssetId,
                AssetTag = a.AssetTag,
                AssetName = a.AssetName,
                AssetType = a.AssetType,
                PurchaseDate = a.PurchaseDate,
                PurchaseCost = a.PurchaseCost,
                Status = a.Status,
                Condition = a.Condition
            });
        }

        public async Task<AssetResponse?> GetByIdAsync(int id)
        {
            var a = await _repo.GetByIdAsync(id);
            if (a == null) return null;
            return new AssetResponse
            {
                AssetId = a.AssetId,
                AssetTag = a.AssetTag,
                AssetName = a.AssetName,
                AssetType = a.AssetType,
                PurchaseDate = a.PurchaseDate,
                PurchaseCost = a.PurchaseCost,
                Status = a.Status,
                Condition = a.Condition
            };
        }

        public async Task<AssetResponse> CreateAsync(AssetCreateRequest request)
        {
            if (await _repo.ExistsByTagAsync(request.AssetTag))
                throw new ConflictException("AssetTag already exists.");

            if (request.PurchaseCost < 0)
                throw new BadRequestException("PurchaseCost cannot be negative.");

            var a = new Asset
            {
                AssetTag = request.AssetTag,
                AssetName = request.AssetName,
                AssetType = request.AssetType,
                PurchaseDate = request.PurchaseDate,
                PurchaseCost = request.PurchaseCost,
                Status = request.Status,
                Condition = request.Condition
            };

            await _repo.AddAsync(a);

            return new AssetResponse
            {
                AssetId = a.AssetId,
                AssetTag = a.AssetTag,
                AssetName = a.AssetName,
                AssetType = a.AssetType,
                PurchaseDate = a.PurchaseDate,
                PurchaseCost = a.PurchaseCost,
                Status = a.Status,
                Condition = a.Condition
            };
        }

        public async Task UpdateAsync(int id, AssetCreateRequest request)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new NotFoundException("Asset not found.");

            if (!string.Equals(existing.AssetTag, request.AssetTag, StringComparison.OrdinalIgnoreCase))
            {
                if (await _repo.ExistsByTagAsync(request.AssetTag))
                    throw new ConflictException("AssetTag already exists.");
            }

            if (request.PurchaseCost < 0)
                throw new BadRequestException("PurchaseCost cannot be negative.");

            existing.AssetTag = request.AssetTag;
            existing.AssetName = request.AssetName;
            existing.AssetType = request.AssetType;
            existing.PurchaseDate = request.PurchaseDate;
            existing.PurchaseCost = request.PurchaseCost;
            existing.Status = request.Status;
            existing.Condition = request.Condition;

            await _repo.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new NotFoundException("Asset not found.");
            await _repo.DeleteAsync(id);
        }
    }
}
