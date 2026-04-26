namespace CompanyWorkerApi.Model;

public record CorporationGroupResponseDto(
    string Id,
    string GroupCode,
    string Name,
    string HeadquartersCountry,
    int FoundedYear,
    decimal AnnualRevenueMlnUsd,
    bool IsPublic,
    DateTime LastAuditAt
);

public record CorporationGroupCreateDto(
    string GroupCode,
    string Name,
    string HeadquartersCountry,
    int FoundedYear,
    decimal AnnualRevenueMlnUsd,
    bool IsPublic,
    DateTime LastAuditAt
);

public record CorporationGroupUpdateDto(
    string GroupCode,
    string Name,
    string HeadquartersCountry,
    int FoundedYear,
    decimal AnnualRevenueMlnUsd,
    bool IsPublic,
    DateTime LastAuditAt
);
