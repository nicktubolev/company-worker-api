using CompanyWorkerApi.Model;

namespace CompanyWorkerApi.Api.Company;
// TODO: Use AutoMapper for mapping (in next phase)
public static class CompanyMap
{
    public static CompanyCreateDto ToCreateDto(Contract.CompanyCreateRequest request) =>
        new(request.Name, request.FoundedAt, request.EmployeeCount, request.IsActive);

    public static CompanyUpdateDto ToUpdateDto(Contract.CompanyUpdateRequest request) =>
        new(request.Name, request.FoundedAt, request.EmployeeCount, request.IsActive);
}
