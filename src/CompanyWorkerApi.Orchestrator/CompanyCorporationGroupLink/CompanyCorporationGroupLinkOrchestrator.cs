using System.Text.Json;
using CompanyWorkerApi.Model;
using CompanyWorkerApi.Model.CompanyCorporationGroupLink;
using CompanyWorkerApi.Platform.BlobStorage;

namespace CompanyWorkerApi.Orchestrator.CompanyCorporationGroupLink;

public class CompanyCorporationGroupLinkOrchestrator : ICompanyCorporationGroupLinkOrchestrator
{
    private const string LinkEntityName = "CompanyCorporationGroupLink";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly ICompanyRepository _companies;
    private readonly ICorporationGroupRepository _groups;
    private readonly IBlobStorage _blob;

    public CompanyCorporationGroupLinkOrchestrator(
        ICompanyRepository companies,
        ICorporationGroupRepository groups,
        IBlobStorage blob)
    {
        _companies = companies;
        _groups = groups;
        _blob = blob;
    }

    public async Task<CompanyCorporationGroupLinkResponseDto> CreateAsync(
        int companyId,
        string corporationGroupId,
        CompanyCorporationGroupLinkCreateDto dto,
        CancellationToken ct = default)
    {
        await EnsureEntitiesExistAsync(companyId, corporationGroupId, ct).ConfigureAwait(false);
        var path = CompanyCorporationGroupLinkBlobPath.Build(companyId, corporationGroupId);
        if (await _blob.ExistsAsync(path, ct).ConfigureAwait(false))
        {
            throw new EntityConflict(
                $"A link already exists for company '{companyId}' and corporation group '{corporationGroupId}'.");
        }

        await WritePayloadAsync(path, dto.Notes, dto.RelationshipType, ct).ConfigureAwait(false);
        return new CompanyCorporationGroupLinkResponseDto(companyId, corporationGroupId, dto.Notes, dto.RelationshipType);
    }

    public async Task<CompanyCorporationGroupLinkResponseDto> UpdateAsync(
        int companyId,
        string corporationGroupId,
        CompanyCorporationGroupLinkUpdateDto dto,
        CancellationToken ct = default)
    {
        await EnsureEntitiesExistAsync(companyId, corporationGroupId, ct).ConfigureAwait(false);
        var path = CompanyCorporationGroupLinkBlobPath.Build(companyId, corporationGroupId);
        if (!await _blob.ExistsAsync(path, ct).ConfigureAwait(false))
        {
            throw new EntityNotFound(LinkEntityName, $"{companyId}/{corporationGroupId}");
        }

        await WritePayloadAsync(path, dto.Notes, dto.RelationshipType, ct).ConfigureAwait(false);
        return new CompanyCorporationGroupLinkResponseDto(companyId, corporationGroupId, dto.Notes, dto.RelationshipType);
    }

    public async Task DeleteAsync(int companyId, string corporationGroupId, CancellationToken ct = default)
    {
        var path = CompanyCorporationGroupLinkBlobPath.Build(companyId, corporationGroupId);
        if (!await _blob.ExistsAsync(path, ct).ConfigureAwait(false))
        {
            throw new EntityNotFound(LinkEntityName, $"{companyId}/{corporationGroupId}");
        }

        await _blob.DeleteAsync(path, ct).ConfigureAwait(false);
    }

    private async Task EnsureEntitiesExistAsync(int companyId, string corporationGroupId, CancellationToken ct)
    {
        if (await _companies.GetByIdAsync(companyId, ct).ConfigureAwait(false) is null)
        {
            throw new EntityNotFound(nameof(Company), companyId);
        }

        if (await _groups.GetByIdAsync(corporationGroupId, ct).ConfigureAwait(false) is null)
        {
            throw new EntityNotFound(nameof(CorporationGroup), corporationGroupId);
        }
    }

    private async Task WritePayloadAsync(string path, string notes, string relationshipType, CancellationToken ct)
    {
        var payload = new LinkPayload { Notes = notes, RelationshipType = relationshipType };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions);
        await using var ms = new MemoryStream(bytes);
        await _blob.UploadOrReplaceAsync(path, ms, "application/json", ct).ConfigureAwait(false);
    }

    private sealed class LinkPayload
    {
        public string Notes { get; set; } = string.Empty;
        public string RelationshipType { get; set; } = string.Empty;
    }
}
