using System.ComponentModel.DataAnnotations;
using CompanyWorkerApi.Api.Validation;

namespace CompanyWorkerApi.Api.Company.Contract;

public class CompanyCreateRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [NotFutureDate]
    public DateTime FoundedAt { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int EmployeeCount { get; set; }

    public bool IsActive { get; set; }
}
