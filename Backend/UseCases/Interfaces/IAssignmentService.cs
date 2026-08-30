using Backend.Endpoints.Requests;
using Backend.Endpoints.Responses;

namespace Backend.UseCases.Interfaces
{
    public interface IAssignmentService
    {
        Task AssignAsync(int assetId, AssignRequest request);
        Task ReturnAsync(int assetId, ReturnRequest request);
    }
}
