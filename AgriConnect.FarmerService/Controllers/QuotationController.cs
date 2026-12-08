using AgriConnect.FarmerService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Farmer")]
    public class QuotationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public QuotationController(
            ApplicationDbContext dbContext,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;

            httpClient =
                httpClientFactory.CreateClient("SupplierService");
        }

        [HttpGet("{supplyRequestId}")]
        public async Task<IActionResult> GetQuotations(
            int supplyRequestId)
        {
            var farmerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var supplyRequest = await dbContext.SupplyRequests
                .FirstOrDefaultAsync(x =>
                    x.SupplyRequestId == supplyRequestId &&
                    x.FarmerId == farmerId);

            if (supplyRequest == null)
            {
                return NotFound("Supply request not found.");
            }

            if (supplyRequest.Status != "Approved")
            {
                return BadRequest(
                    "Supply request has not been approved.");
            }

            var apiKey =
                configuration["ServiceAuthentication:FarmerApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500,
                    "API key is not configured.");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/FarmerQuotations/{supplyRequestId}");

            request.Headers.Add("X-Api-Key", apiKey);

            try
            {
                using var response =
                    await httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve quotations.");
                }

                var data =
                    await response.Content.ReadAsStringAsync();

                return Content(data, "application/json");
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Supplier Service is unavailable.");
            }
        }
    }
}