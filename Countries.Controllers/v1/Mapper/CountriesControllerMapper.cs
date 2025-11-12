using AutoMapper;

namespace Countries.Controllers.v1.Mapper
{
    public class CountriesControllerMapper : Profile
    {
        public CountriesControllerMapper()
        {
            CreateMap<Contracts.Domains.CountryDetailsResponse, Models.CountryDetailsResponse>();
        }
    }
}
