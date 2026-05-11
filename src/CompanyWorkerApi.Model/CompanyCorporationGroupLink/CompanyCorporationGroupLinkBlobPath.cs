namespace CompanyWorkerApi.Model.CompanyCorporationGroupLink;

public static class CompanyCorporationGroupLinkBlobPath
{
    public static string Build(int companyId, string corporationGroupId) =>
        $"links/company-{companyId}/group-{corporationGroupId}.json";
}
