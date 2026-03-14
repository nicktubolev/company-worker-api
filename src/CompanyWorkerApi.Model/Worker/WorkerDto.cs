namespace CompanyWorkerApi.Model;

public record WorkerResponseDto(
    int Id,
    string FullName,
    DateTime HireDate,
    string Position,
    decimal Salary,
    int CompanyId,
    string? CompanyName
);

public record WorkerCreateDto(
    string FullName,
    DateTime HireDate,
    string Position,
    decimal Salary,
    int CompanyId
);

public record WorkerUpdateDto(
    string FullName,
    DateTime HireDate,
    string Position,
    decimal Salary,
    int CompanyId
);
