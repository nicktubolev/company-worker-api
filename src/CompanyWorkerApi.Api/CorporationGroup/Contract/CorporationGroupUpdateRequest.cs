using System.ComponentModel.DataAnnotations;
using CompanyWorkerApi.Api.Validation;

namespace CompanyWorkerApi.Api.CorporationGroup.Contract;

public class CorporationGroupUpdateRequest
{
    [Required]
    [RegularExpression("^[A-Z0-9-]{3,20}$")]
    public string GroupCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string HeadquartersCountry { get; set; } = string.Empty;

    [Range(1800, 2100)]
    public int FoundedYear { get; set; }

    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal AnnualRevenueMlnUsd { get; set; }

    [Required]
    public bool IsPublic { get; set; }

    [Required]
    [NotFutureDate]
    public DateTime LastAuditAt { get; set; }
}
