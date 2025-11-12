using AutoMapper;
using Countries.Contracts.Configuration;
using Countries.Contracts.Domains;
using Countries.Contracts.Interfaces;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace Countries.Services
{
    public class RestCountriesService : IRestCountriesService
    {
        private readonly HttpClient _httpClient;
        private readonly ConfigurationSettings _configurationSettings;
        private readonly IMapper _mapper;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public RestCountriesService(HttpClient httpClient, IOptions<ConfigurationSettings> options, IMapper mapper)
        {
            _httpClient = httpClient;
            _configurationSettings = options.Value;
            _httpClient.BaseAddress = new Uri(_configurationSettings.RestCountriesBaseUrl);
            _mapper = mapper;
            _jsonSerializerOptions = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        }

        public async Task<Response<CountryDetailsResponse>> GetCountryDetails(string countryName, CancellationToken cancellationToken)
        {
            var countryDetailsResponse = new Response<CountryDetailsResponse>();
            var uri = $"v3.1/name/{countryName}?fullText=true";
            var response = await SendRequestAsync<List<Models.CountryDetails>, string>(HttpMethod.Get, uri, null, cancellationToken);
            if (!response.HttpStatus.IsSuccessful)
                return new Response<CountryDetailsResponse>(response.HttpStatus);

            countryDetailsResponse.HttpStatus = response.HttpStatus;
            countryDetailsResponse.Data = _mapper.Map<CountryDetailsResponse>(response.Data.FirstOrDefault());

            return countryDetailsResponse;
        }


        protected async Task<Response<R>> SendRequestAsync<R, U>(HttpMethod httpMethod, string requestUri, U? requestBody = null, CancellationToken cancellationToken = default) where U : class
        {
            HttpRequestMessage HttpRequest = new(httpMethod, requestUri);


            if (requestBody != null)
            {
                string jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody, _jsonSerializerOptions);
                HttpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }


            using HttpResponseMessage httpResponse = await _httpClient.SendAsync(HttpRequest, cancellationToken);
            var responseContent = await httpResponse.Content.ReadAsStringAsync();


            Response<R> response = httpResponse.IsSuccessStatusCode ?
            new Response<R>(new HttpStatus(httpResponse.StatusCode), System.Text.Json.JsonSerializer.Deserialize<R>(responseContent, _jsonSerializerOptions)) :
            new Response<R>() { HttpStatus = new HttpStatus(httpResponse.StatusCode, "Bad Request") };

            return response;
        }
    }
}
