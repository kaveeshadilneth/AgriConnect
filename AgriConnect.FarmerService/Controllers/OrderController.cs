using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.DTOs;
using AgriConnect.FarmerService.Model.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using System.Data;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Farmer")]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public OrderController(
            ApplicationDbContext dbContext,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;

            httpClient =
                httpClientFactory.CreateClient("SupplierService");
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmOrder(
            ConfirmOrderDTO confirmOrderDTO)
        {
            var farmerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (confirmOrderDTO.FarmerId != farmerId)
            {
                return Forbid();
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
                    $"api/FarmerQuotations/Details/{confirmOrderDTO.QuotationId}");

                request.Headers.Add("X-Api-Key", apiKey);

                using var response =
                    await httpClient.SendAsync(request);

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound("Quotation not found.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve quotation.");
                }

                var json =
                    await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);

                var quotation = document.RootElement;

                var supplyRequestId = quotation
                    .GetProperty("supplyRequestId").GetInt32();

                var price = quotation
                    .GetProperty("price").GetDecimal();

                var stockQuantity = quotation
                    .GetProperty("stockQuantity").GetInt32();

                await using var transaction =
                    await dbContext.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var supplyRequest = await dbContext.SupplyRequests
                    .FirstOrDefaultAsync(x =>
                        x.SupplyRequestId == supplyRequestId &&
                        x.FarmerId == farmerId);

                if (supplyRequest == null)
                {
                    return NotFound("Supply request not found.");
                }

                var order = await dbContext.Orders
                    .FirstOrDefaultAsync(x =>
                        x.QuotationId == confirmOrderDTO.QuotationId &&
                        x.FarmerId == farmerId);

                if (order != null && order.Status == "Confirmed")
                {
                    return Ok(order);
                }

                if (order == null)
                {
                    if (supplyRequest.Status != "Approved")
                    {
                        return BadRequest(
                            "Request is not available for confirmation.");
                    }

                    if (stockQuantity < supplyRequest.Quantity)
                    {
                        return BadRequest(
                            "Insufficient quoted stock.");
                    }

                    order = new Order
                    {
                        FarmerId = farmerId,
                        QuotationId = confirmOrderDTO.QuotationId,
                        OrderDate = DateTime.UtcNow,
                        TotalAmount = price,
                        Status = "Processing"
                    };

                    await dbContext.Orders.AddAsync(order);

                    supplyRequest.Status = "Processing";

                    await dbContext.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                using var orderRequest =
                    new HttpRequestMessage(
                        HttpMethod.Post, "api/FarmerOrders");

                orderRequest.Headers.Add("X-Api-Key", apiKey);

                orderRequest.Content = JsonContent.Create(new
                {
                    order.OrderId,
                    order.QuotationId,
                    supplyRequest.ItemName,
                    supplyRequest.Quantity
                });

                using var orderResponse =
                    await httpClient.SendAsync(orderRequest);

                if (!orderResponse.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Order is processing. Retry the same quotation.");
                }

                order.Status = "Confirmed";

                supplyRequest.Status = "Confirmed";

                await dbContext.SaveChangesAsync();

                return Ok(order);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Supplier Service is unavailable. Retry the same quotation.");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(503,
                    "Request timed out. Retry the same quotation.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var farmerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var orders = await dbContext.Orders
                .Where(x => x.FarmerId == farmerId)
                .ToListAsync();

            return Ok(orders);
        }
    }
}