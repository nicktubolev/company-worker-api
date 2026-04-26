using CompanyWorkerApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace CompanyWorkerApi.Api.CorporationGroup;

[ApiController]
[Route("api/v1/[controller]")]
public class CorporationGroupsController(ICorporationGroupOrchestrator orchestrator) : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CorporationGroupResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CorporationGroupResponseDto>> GetById(string id, CancellationToken ct)
    {
        var result = await orchestrator.GetByIdAsync(id, ct);
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<CorporationGroupResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<CorporationGroupResponseDto>>> GetAll(
        [FromQuery] Contract.CorporationGroupGetAllRequest request,
        CancellationToken ct = default)
    {
        var result = await orchestrator.GetAllAsync(request.Page, request.PageSize, ct);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CorporationGroupResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CorporationGroupResponseDto>> Create([FromBody] Contract.CorporationGroupCreateRequest request, CancellationToken ct)
    {
        var dto = CorporationGroupMap.ToCreateDto(request);
        var result = await orchestrator.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CorporationGroupResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CorporationGroupResponseDto>> Update(string id, [FromBody] Contract.CorporationGroupUpdateRequest request, CancellationToken ct)
    {
        var dto = CorporationGroupMap.ToUpdateDto(request);
        var result = await orchestrator.UpdateAsync(id, dto, ct);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(string id, CancellationToken ct)
    {
        await orchestrator.DeleteAsync(id, ct);
        return NoContent();
    }
}
