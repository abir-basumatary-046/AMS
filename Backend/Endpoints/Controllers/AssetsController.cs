using Microsoft.AspNetCore.Mvc;
using Backend.UseCases.Interfaces;
using Backend.Endpoints.Requests;
using Backend.Endpoints.Responses;

namespace Backend.Endpoints.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _service;
        private readonly IAssignmentService _assignmentService;

        public AssetsController(IAssetService service, IAssignmentService assignmentService)
        {
            _service = service;
            _assignmentService = assignmentService;
        }

        [HttpGet]
        public async Task<IEnumerable<AssetResponse>> Get()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetResponse>> GetById(int id)
        {
            var a = await _service.GetByIdAsync(id);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpPost]
        public async Task<ActionResult<AssetResponse>> Create(AssetCreateRequest request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.AssetId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AssetCreateRequest request)
        {
            await _service.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/assign")]
        public async Task<IActionResult> Assign(int id, AssignRequest request)
        {
            await _assignmentService.AssignAsync(id, request);
            return NoContent();
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> Return(int id, ReturnRequest request)
        {
            await _assignmentService.ReturnAsync(id, request);
            return NoContent();
        }
    }
}
