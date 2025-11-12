using Countries.Contracts.Domains;

namespace Countries.Contracts.Interfaces
{
    public interface IRestCountriesManager
    {
        public Task<Response<CountryDetailsResponse>> GetCountryDetails(string countrtyName, CancellationToken cancellationToken);

    }
}
