using Countries.Contracts.Domains;

namespace Countries.Contracts.Interfaces
{
    public interface IRestCountriesService
    {
        public Task<Response<CountryDetailsResponse>> GetCountryDetails(string countryName, CancellationToken cancellationToken);
    }
}
