using CompanyWorkerApi.Model;

namespace CompanyWorkerApi.Api.Worker;

public static class WorkerMap
{
    public static WorkerCreateDto ToCreateDto(Contract.WorkerCreateRequest request) =>
        new(request.FullName, request.HireDate, request.Position, request.Salary, request.CompanyId);

    public static WorkerUpdateDto ToUpdateDto(Contract.WorkerUpdateRequest request) =>
        new(request.FullName, request.HireDate, request.Position, request.Salary, request.CompanyId);
}
