using AutoMapper;
using CompanyWorkerApi.Model;
using CompanyWorkerApi.Model.CompanyCorporationGroupLink;
using Microsoft.AspNetCore.Mvc;

namespace CompanyWorkerApi.Api.CompanyCorporationGroupLink;

[ApiController]
[Route("api/v1/companies/{companyId:int}/corporation-groups/{corporationGroupId}/link")]
public class CompanyCorporationGroupLinkController(
    ICompanyCorporationGroupLinkOrchestrator orchestrator,
    IMapper mapper) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CompanyCorporationGroupLinkResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CompanyCorporationGroupLinkResponseDto>> Create(
        int companyId,
        string corporationGroupId,
        [FromBody] Contract.CompanyCorporationGroupLinkCreateRequest request,
        CancellationToken ct)
    {
        var dto = mapper.Map<CompanyCorporationGroupLinkCreateDto>(request);
        var result = await orchestrator.CreateAsync(companyId, corporationGroupId, dto, ct);
        return Created(Request.Path, result);
    }

    [HttpPut]
    [ProducesResponseType(typeof(CompanyCorporationGroupLinkResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyCorporationGroupLinkResponseDto>> Update(
        int companyId,
        string corporationGroupId,
        [FromBody] Contract.CompanyCorporationGroupLinkUpdateRequest request,
        CancellationToken ct)
    {
        var dto = mapper.Map<CompanyCorporationGroupLinkUpdateDto>(request);
        var result = await orchestrator.UpdateAsync(companyId, corporationGroupId, dto, ct);
        return Ok(result);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int companyId, string corporationGroupId, CancellationToken ct)
    {
        await orchestrator.DeleteAsync(companyId, corporationGroupId, ct);
        return NoContent();
    }
}
