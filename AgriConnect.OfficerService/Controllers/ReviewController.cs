using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.OfficerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Officer")]
    public class ReviewController : ControllerBase
    {
        private readonly HttpClient farmerClient;
        private readonly HttpClient supplierClient;
        private readonly IConfiguration configuration;

        public ReviewController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            farmerClient =
                httpClientFactory.CreateClient("FarmerService");

            supplierClient =
                httpClientFactory.CreateClient("SupplierService");

            this.configuration = configuration;
        }

        [HttpGet("SupplyRequests")]
        public async Task<IActionResult> GetSupplyRequests()
        {
            return await GetServiceData(
                farmerClient, "api/OfficerRequests");
        }

        [HttpGet("Quotations/{supplyRequestId}")]
        public async Task<IActionResult> GetQuotations(
            int supplyRequestId)
        {
            return await GetServiceData(
                supplierClient,
                $"api/OfficerQuotations/{supplyRequestId}");
        }

        private async Task<IActionResult> GetServiceData(
            HttpClient client, string url)
        {
            var apiKey =
                configuration["ServiceAuthentication:OfficerApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500,
                    "API key is not configured.");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, url);

            request.Headers.Add("X-Api-Key", apiKey);

            try
            {
                using var response =
                    await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve data.");
                }

                var data =
                    await response.Content.ReadAsStringAsync();

                return Content(data, "application/json");
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Service is unavailable.");
            }
        }
    }
}