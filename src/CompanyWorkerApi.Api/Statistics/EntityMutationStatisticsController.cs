using CompanyWorkerApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace CompanyWorkerApi.Api.Statistics;

[ApiController]
[Route("api/v1/statistics")]
public class EntityMutationStatisticsController(IEntityMutationStatisticsStore store) : ControllerBase
{
    [HttpGet("entity-mutations")]
    [ProducesResponseType(typeof(EntityMutationStatisticsResponseDto), StatusCodes.Status200OK)]
    public ActionResult<EntityMutationStatisticsResponseDto> GetEntityMutations() =>
        Ok(store.GetSnapshot());
}
