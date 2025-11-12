using Countries.Contracts.Domains;
using Countries.Contracts.Interfaces;

namespace Countries.Managers
{
    public class RestCountriesManager : IRestCountriesManager
    {
        private readonly IRestCountriesService _restCountriesService;

        public RestCountriesManager(IRestCountriesService restCountriesService)
        {
            _restCountriesService = restCountriesService;
        }

        public Task<Response<CountryDetailsResponse>> GetCountryDetails(string countryName, CancellationToken cancellationToken)
        {
            return _restCountriesService.GetCountryDetails(countryName, cancellationToken);
        }
    }
}
