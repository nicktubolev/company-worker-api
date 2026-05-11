using System.ComponentModel.DataAnnotations;

namespace CompanyWorkerApi.Api.Company.Contract;

public class CompanyGetAllRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
