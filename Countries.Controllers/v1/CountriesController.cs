using AutoMapper;
using Countries.Contracts.Domains;
using Countries.Contracts.Interfaces;
using Countries.Controllers.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Countries.Controllers.v1
{
    [ApiVersion("1")]
    [Route("v{version:apiVersion}/countries")]
    public class CountriesController : ApiBaseController
    {
        private readonly ILogger<CountriesController> _logger;
        private readonly IRestCountriesManager _restCountriesManager;
        private readonly IMapper _mapper;


        public CountriesController(IRestCountriesManager restCountriesManager,
            IMapper mapper, ILogger<CountriesController> logger)
        {
            _logger = logger;
            _restCountriesManager = restCountriesManager;
            _mapper = mapper;
        }


        /// <summary>
        /// Get Country detatils
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns>
        /// <response code="200">Successful</response>
        /// <response code="400">Invalid request</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="404">Not found</response>
        /// <response code="500">Internal server error</response>
        /// </returns>
        [HttpPost("search")]
        [ModelValidation]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Models.CountryDetailsResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(StatusResponse))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(StatusResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(StatusResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(StatusResponse))]
        public async Task<IActionResult> GetBrokerAccounts(Models.SearchCountryCriteria request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _restCountriesManager.GetCountryDetails(request.CountryName, cancellationToken);


                if (response != null && response.HttpStatus != null && response.HttpStatus.IsSuccessful)
                {
                    return Ok(_mapper.Map<Models.CountryDetailsResponse>(response.Data));
                }
                return response == null || response.HttpStatus == null
                    ? BadRequestError()
                    : (IActionResult)StatusResponseError(response.HttpStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return InternalServerError(ex);
            }


        }


    }

}
