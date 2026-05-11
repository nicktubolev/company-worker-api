namespace CompanyWorkerApi.Model.CompanyCorporationGroupLink;

public interface ICompanyCorporationGroupLinkOrchestrator
{
    Task<CompanyCorporationGroupLinkResponseDto> CreateAsync(
        int companyId,
        string corporationGroupId,
        CompanyCorporationGroupLinkCreateDto dto,
        CancellationToken ct = default);

    Task<CompanyCorporationGroupLinkResponseDto> UpdateAsync(
        int companyId,
        string corporationGroupId,
        CompanyCorporationGroupLinkUpdateDto dto,
        CancellationToken ct = default);

    Task DeleteAsync(int companyId, string corporationGroupId, CancellationToken ct = default);
}
