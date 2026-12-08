using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Net.Http.Json;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserManagementController : ControllerBase
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public UserManagementController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }

        [HttpGet("Farmers")]
        public async Task<IActionResult> GetFarmers()
        {
            return await SendRequest(
                "FarmerService",
                "api/AdminFarmers",
                HttpMethod.Get);
        }

        [HttpGet("Suppliers")]
        public async Task<IActionResult> GetSuppliers()
        {
            return await SendRequest(
                "SupplierService",
                "api/AdminSuppliers",
                HttpMethod.Get);
        }

        [HttpGet("Officers")]
        public async Task<IActionResult> GetOfficers()
        {
            return await SendRequest(
                "OfficerService",
                "api/AdminOfficers",
                HttpMethod.Get);
        }

        [HttpPut("Farmers/{id}")]
        public async Task<IActionResult> UpdateFarmer(
            int id, [FromBody] JsonElement data)
        {
            return await SendRequest(
                "FarmerService",
                $"api/AdminFarmers/{id}",
                HttpMethod.Put,
                data);
        }

        [HttpPut("Suppliers/{id}")]
        public async Task<IActionResult> UpdateSupplier(
            int id, [FromBody] JsonElement data)
        {
            return await SendRequest(
                "SupplierService",
                $"api/AdminSuppliers/{id}",
                HttpMethod.Put,
                data);
        }

        [HttpPut("Officers/{id}")]
        public async Task<IActionResult> UpdateOfficer(
            int id, [FromBody] JsonElement data)
        {
            return await SendRequest(
                "OfficerService",
                $"api/AdminOfficers/{id}",
                HttpMethod.Put,
                data);
        }

        private async Task<IActionResult> SendRequest(
            string serviceName,
            string endpoint,
            HttpMethod method,
            JsonElement? data = null)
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

            using var request =
                new HttpRequestMessage(method, endpoint);

            request.Headers.Add("X-Api-Key", apiKey);

            if (data.HasValue)
            {
                request.Content = JsonContent.Create(data.Value);
            }

            try
            {
                using var response =
                    await httpClient.SendAsync(request);

                var result =
                    await response.Content.ReadAsStringAsync();

                return new ContentResult
                {
                    Content = result,
                    ContentType = response.Content.Headers
                        .ContentType?.ToString() ?? "text/plain",
                    StatusCode = (int)response.StatusCode
                };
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