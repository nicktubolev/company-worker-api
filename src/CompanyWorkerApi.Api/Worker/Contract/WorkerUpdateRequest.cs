using System.ComponentModel.DataAnnotations;
using CompanyWorkerApi.Api.Validation;

namespace CompanyWorkerApi.Api.Worker.Contract;

public class WorkerUpdateRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [NotFutureDate]
    public DateTime HireDate { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Position { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Salary { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int CompanyId { get; set; }
}
