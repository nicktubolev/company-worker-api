using AutoMapper;
using CompanyWorkerApi.Api.CompanyCorporationGroupLink.Contract;
using CompanyWorkerApi.Model.CompanyCorporationGroupLink;

namespace CompanyWorkerApi.Api.CompanyCorporationGroupLink;

public class CompanyCorporationGroupLinkProfile : Profile
{
    public CompanyCorporationGroupLinkProfile()
    {
        CreateMap<CompanyCorporationGroupLinkCreateRequest, CompanyCorporationGroupLinkCreateDto>();
        CreateMap<CompanyCorporationGroupLinkUpdateRequest, CompanyCorporationGroupLinkUpdateDto>();
    }
}
