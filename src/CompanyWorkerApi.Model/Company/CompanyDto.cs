namespace CompanyWorkerApi.Model;
// TODO: move each record to separate file (in next phase)
public record CompanyResponseDto(
    int Id,
    string Name,
    DateTime FoundedAt,
    int EmployeeCount,
    bool IsActive
);

public record CompanyCreateDto(
    string Name,
    DateTime FoundedAt,
    int EmployeeCount,
    bool IsActive
);

public record CompanyUpdateDto(
    string Name,
    DateTime FoundedAt,
    int EmployeeCount,
    bool IsActive
);

public record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
