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
    public class DeliveryController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public DeliveryController(
            ApplicationDbContext dbContext,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;

            httpClient =
                httpClientFactory.CreateClient("SupplierService");
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetDelivery(int orderId)
        {
            var farmerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = await dbContext.Orders
                .FirstOrDefaultAsync(x =>
                    x.OrderId == orderId &&
                    x.FarmerId == farmerId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            var apiKey =
                configuration["ServiceAuthentication:FarmerApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500,
                    "API key is not configured.");
            }

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"api/FarmerDeliveries/{orderId}");

                request.Headers.Add("X-Api-Key", apiKey);

                using var response =
                    await httpClient.SendAsync(request);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound("Delivery not found.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve delivery status.");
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
            catch (TaskCanceledException)
            {
                return StatusCode(503,
                    "Supplier Service request timed out.");
            }
        }
    }
}