namespace CompanyWorkerApi.Model;

public record EntityMutationStatisticsResponseDto(
    long CompanyCreated,
    long CompanyUpdated,
    long CorporationGroupCreated,
    long CorporationGroupUpdated,
    DateTimeOffset ServiceStartedAtUtc);
