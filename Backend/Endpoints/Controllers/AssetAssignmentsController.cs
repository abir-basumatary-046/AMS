using Microsoft.AspNetCore.Mvc;
using Backend.UseCases.Interfaces;
using Backend.Endpoints.Responses;

namespace Backend.Endpoints.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetAssignmentsController : ControllerBase
    {
        private readonly IAssetAssignmentService _service;

        public AssetAssignmentsController(IAssetAssignmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<AssetAssignmentResponse>> Get()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetAssignmentResponse>> GetById(int id)
        {
            var a = await _service.GetByIdAsync(id);
            if (a == null) return NotFound();
            return Ok(a);
        }
    }
}
