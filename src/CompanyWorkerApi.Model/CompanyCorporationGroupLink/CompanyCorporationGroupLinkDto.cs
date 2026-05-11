namespace CompanyWorkerApi.Model.CompanyCorporationGroupLink;

public record CompanyCorporationGroupLinkCreateDto(string Notes, string RelationshipType);

public record CompanyCorporationGroupLinkUpdateDto(string Notes, string RelationshipType);

public record CompanyCorporationGroupLinkResponseDto(
    int CompanyId,
    string CorporationGroupId,
    string Notes,
    string RelationshipType);
