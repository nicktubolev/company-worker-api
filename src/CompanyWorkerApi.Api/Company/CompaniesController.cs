using System.ComponentModel.DataAnnotations;
using CompanyWorkerApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace CompanyWorkerApi.Api.Company;

[ApiController]
[Route("api/v1/[controller]")]
public class CompaniesController(ICompanyOrchestrator orchestrator) : ControllerBase
{
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyResponseDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _orchestrator.GetByIdAsync(id, ct);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<CompanyResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<CompanyResponseDto>>> GetAll(
        [FromQuery][Range(1, int.MaxValue)] int page = 1,
        [FromQuery][Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _orchestrator.GetAllAsync(page, pageSize, ct);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CompanyResponseDto>> Create([FromBody] Contract.CompanyCreateRequest request, CancellationToken ct)
    {
        var dto = CompanyMap.ToCreateDto(request);
        var result = await _orchestrator.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CompanyResponseDto>> Update(int id, [FromBody] Contract.CompanyUpdateRequest request, CancellationToken ct)
    {
        var dto = CompanyMap.ToUpdateDto(request);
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
