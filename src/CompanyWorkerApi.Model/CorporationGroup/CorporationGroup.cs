namespace CompanyWorkerApi.Model;

public class CorporationGroup
{
    public string Id { get; set; } = string.Empty;
    public string GroupCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string HeadquartersCountry { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
    public decimal AnnualRevenueMlnUsd { get; set; }
    public bool IsPublic { get; set; }
    public DateTime LastAuditAt { get; set; }
}
