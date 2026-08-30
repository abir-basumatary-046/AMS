using Backend.Endpoints.Requests;
using Backend.DataAccess.Repositories;
using Backend.DataAccess.Entities;
using Backend.Common.Exceptions;

namespace Backend.UseCases.Services
{
    public class AssignmentService : Backend.UseCases.Interfaces.IAssignmentService
    {
        private readonly IAssetRepository _assetRepo;
        private readonly IAssetAssignmentRepository _assignmentRepo;

        public AssignmentService(IAssetRepository assetRepo, IAssetAssignmentRepository assignmentRepo)
        {
            _assetRepo = assetRepo;
            _assignmentRepo = assignmentRepo;
        }

        public async Task AssignAsync(int assetId, AssignRequest request)
        {
            var asset = await _assetRepo.GetByIdAsync(assetId);
            if (asset == null) throw new NotFoundException("Asset not found.");

            if (asset.Status == "Retired")
                throw new ConflictException("Cannot assign a retired asset.");

            var active = await _assignmentRepo.GetActiveAssignmentForAssetAsync(assetId);
            if (active != null)
                throw new ConflictException("Asset already has an active assignment.");

            var assignment = new AssetAssignment
            {
                AssetId = assetId,
                EmployeeId = request.EmployeeId,
                AssignedDate = DateTime.UtcNow,
                ReturnedDate = null,
                Notes = request.Notes
            };

            await _assignmentRepo.AddAsync(assignment);

            // update asset status to Assigned
            asset.Status = "Assigned";
            await _assetRepo.UpdateAsync(asset);
        }

        public async Task ReturnAsync(int assetId, ReturnRequest request)
        {
            var asset = await _assetRepo.GetByIdAsync(assetId);
            if (asset == null) throw new NotFoundException("Asset not found.");

            var active = await _assignmentRepo.GetActiveAssignmentForAssetAsync(assetId);
            if (active == null)
                throw new ConflictException("No active assignment found for asset.");

            active.ReturnedDate = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(request.Notes))
            {
                active.Notes = (active.Notes ?? "") + " | Return: " + request.Notes;
            }

            await _assignmentRepo.UpdateAsync(active);

            // set asset status back to Available if not retired or under repair
            if (asset.Status != "Retired")
            {
                asset.Status = "Available";
                await _assetRepo.UpdateAsync(asset);
            }
        }
    }
}
