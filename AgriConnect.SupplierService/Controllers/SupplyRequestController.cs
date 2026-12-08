using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Supplier")]
    public class SupplyRequestController : ControllerBase
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public SupplyRequestController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            httpClient = httpClientFactory.CreateClient("FarmerService");
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetSupplyRequests()
        {
            var apiKey =
                configuration["ServiceAuthentication:SupplierApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500, "API key is not configured.");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/SupplierRequests");

            request.Headers.Add("X-Api-Key", apiKey);

            try
            {
                using var response = await httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve supply requests.");
                }

                var data = await response.Content.ReadAsStringAsync();

                return Content(data, "application/json");
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Farmer Service is unavailable.");
            }
        }
    }
}