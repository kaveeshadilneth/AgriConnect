using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TransactionController : ControllerBase
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public TransactionController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }

        [HttpGet("SupplyRequests")]
        public async Task<IActionResult> GetSupplyRequests()
        {
            return await GetServiceData(
                "FarmerService",
                "api/AdminTransactions/SupplyRequests");
        }

        [HttpGet("Orders")]
        public async Task<IActionResult> GetOrders()
        {
            return await GetServiceData(
                "FarmerService",
                "api/AdminTransactions/Orders");
        }

        [HttpGet("Quotations")]
        public async Task<IActionResult> GetQuotations()
        {
            return await GetServiceData(
                "SupplierService",
                "api/AdminTransactions/Quotations");
        }

        [HttpGet("Deliveries")]
        public async Task<IActionResult> GetDeliveries()
        {
            return await GetServiceData(
                "SupplierService",
                "api/AdminTransactions/Deliveries");
        }

        private async Task<IActionResult> GetServiceData(
            string serviceName, string endpoint)
        {
            var apiKey =
                configuration["ServiceAuthentication:AdminApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500,
                    "API key is not configured.");
            }

            var httpClient =
                httpClientFactory.CreateClient(serviceName);

            using var request = new HttpRequestMessage(
                HttpMethod.Get, endpoint);

            request.Headers.Add("X-Api-Key", apiKey);

            try
            {
                using var response =
                    await httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve transaction details.");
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
            catch (TaskCanceledException)
            {
                return StatusCode(503,
                    "Service request timed out.");
            }
        }
    }
}