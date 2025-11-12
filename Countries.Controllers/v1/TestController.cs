using Countries.Contracts.Domains;
using Countries.Contracts.Domains;
using Countries.Contracts.Domains.Enums;
using Countries.Contracts.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Countries.Controllers.v1
{
    [ApiVersion("1")]
    [Route("v{version:apiVersion}/test")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TestController : ApiBaseController
    {
        private readonly ILogger<TestController> _logger;
        private readonly IClientConfiguration _clientConfiguration;


        public TestController(IClientConfiguration clientConfiguration, ILogger<TestController> logger)
        {
            _clientConfiguration = clientConfiguration;
            _logger = logger;
        }


        /// <summary>
        /// Ping API
        /// </summary>
        /// <returns></returns>
        [ApiExplorerSettings(IgnoreApi = false)]
        [HttpGet("ping")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StatusResponse))]
        public IActionResult Ping()
        {
            var status = new StatusResponse
            {
                OperationResults = new[]
                {
                new OperationResult
                {
                    Code = "200",
                    Message = $"Successful {_clientConfiguration.RequestId} accessed on {DateTime.Now.ToString(CultureInfo.InvariantCulture)}",
                    Severity = Severity.Information
                }
            }
            };


            _logger.LogInformation("Status: {@Status}", status);
            return Ok(status);
        }
    }
}
