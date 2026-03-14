using System.ComponentModel.DataAnnotations;
using CompanyWorkerApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace CompanyWorkerApi.Api.Worker;

[ApiController]
[Route("api/[controller]")]
public class WorkersController : ControllerBase
{
    private readonly IWorkerOrchestrator _orchestrator;

    public WorkersController(IWorkerOrchestrator orchestrator) => _orchestrator = orchestrator;

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WorkerResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkerResponseDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _orchestrator.GetByIdAsync(id, ct);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<WorkerResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<WorkerResponseDto>>> GetAll(
        [FromQuery][Range(1, int.MaxValue)] int page = 1,
        [FromQuery][Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _orchestrator.GetAllAsync(page, pageSize, ct);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WorkerResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkerResponseDto>> Create([FromBody] Contract.WorkerCreateRequest request, CancellationToken ct)
    {
        var dto = WorkerMap.ToCreateDto(request);
        var result = await _orchestrator.CreateAsync(dto, ct);
        if (result == null) return NotFound("Company not found.");
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(WorkerResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkerResponseDto>> Update(int id, [FromBody] Contract.WorkerUpdateRequest request, CancellationToken ct)
    {
        var dto = WorkerMap.ToUpdateDto(request);
        var result = await _orchestrator.UpdateAsync(id, dto, ct);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _orchestrator.DeleteAsync(id, ct);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
