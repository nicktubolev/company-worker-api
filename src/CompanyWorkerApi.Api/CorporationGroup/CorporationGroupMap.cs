using CompanyWorkerApi.Model;

namespace CompanyWorkerApi.Api.CorporationGroup;

public static class CorporationGroupMap
{
    public static CorporationGroupCreateDto ToCreateDto(Contract.CorporationGroupCreateRequest request) =>
        new(
            request.GroupCode,
            request.Name,
            request.HeadquartersCountry,
            request.FoundedYear,
            request.AnnualRevenueMlnUsd,
            request.IsPublic,
            request.LastAuditAt
        );

    public static CorporationGroupUpdateDto ToUpdateDto(Contract.CorporationGroupUpdateRequest request) =>
        new(
            request.GroupCode,
            request.Name,
            request.HeadquartersCountry,
            request.FoundedYear,
            request.AnnualRevenueMlnUsd,
            request.IsPublic,
            request.LastAuditAt
        );
}
