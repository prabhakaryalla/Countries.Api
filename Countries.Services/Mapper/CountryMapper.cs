using AutoMapper;

namespace Countries.Services.Mapper
{
    public class CountryMapper : Profile
    {
        public CountryMapper()
        {
            #region Responses
            CreateMap<Models.CountryDetails, Contracts.Domains.CountryDetailsResponse>()
                .ForPath(x => x.Name, opt => opt.MapFrom(src => src.name.common))
                .ForPath(x => x.Capital, opt => opt.MapFrom(src => src.capital.FirstOrDefault()))
                .ForPath(x => x.TimeZones, opt => opt.MapFrom(src => src.timezones));
            #endregion
        }
    }
}
