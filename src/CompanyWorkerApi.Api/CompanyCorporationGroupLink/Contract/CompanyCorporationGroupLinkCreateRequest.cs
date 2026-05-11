using System.ComponentModel.DataAnnotations;

namespace CompanyWorkerApi.Api.CompanyCorporationGroupLink.Contract;

public class CompanyCorporationGroupLinkCreateRequest
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string RelationshipType { get; set; } = string.Empty;
}
