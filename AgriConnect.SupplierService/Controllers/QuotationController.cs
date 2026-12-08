using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Model.DTOs;
using AgriConnect.SupplierService.Model.Entity;
using AgriConnect.SupplierService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Supplier")]
    public class QuotationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;
        private readonly ActivityLogger activityLogger;

        public QuotationController(
            ApplicationDbContext dbContext,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ActivityLogger activityLogger)
        {
            this.dbContext = dbContext;
            this.httpClient =
                httpClientFactory.CreateClient("FarmerService");
            this.configuration = configuration;
            this.activityLogger = activityLogger;
        }

        [HttpPost]
        public async Task<IActionResult> AddQuotation(
            AddQuotationDTO addQuotationDTO)
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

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
                using var response =
                    await httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve supply requests.");
                }

                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);

                var supplyRequest = document.RootElement
                    .EnumerateArray()
                    .FirstOrDefault(x =>
                        x.GetProperty("supplyRequestId").GetInt32()
                        == addQuotationDTO.SupplyRequestId);

                if (supplyRequest.ValueKind == JsonValueKind.Undefined)
                {
                    return BadRequest(
                        "Supply request does not exist or is not pending.");
                }

                var itemName = supplyRequest
                    .GetProperty("itemName").GetString();

                var quantity = supplyRequest
                    .GetProperty("quantity").GetInt32();

                var availableStock = await dbContext.Inventories
                    .Where(x => x.SupplierId == supplierId &&
                                x.ItemName == itemName)
                    .SumAsync(x => x.StockQuantity);

                if (addQuotationDTO.StockQuantity < quantity ||
                    addQuotationDTO.StockQuantity > availableStock)
                {
                    return BadRequest("Insufficient inventory stock.");
                }

                var existingQuotation =
                    await dbContext.Quotations.AnyAsync(x =>
                        x.SupplierId == supplierId &&
                        x.SupplyRequestId ==
                        addQuotationDTO.SupplyRequestId);

                if (existingQuotation)
                {
                    return BadRequest(
                        "You have already submitted a quotation.");
                }

                if (addQuotationDTO.EstimatedDeliveryDate!.Value.Date
                    < DateTime.Today)
                {
                    return BadRequest("Invalid delivery date.");
                }

                var quotation = new Quotation
                {
                    SupplierId = supplierId,
                    SupplyRequestId =
                        addQuotationDTO.SupplyRequestId,
                    Price = addQuotationDTO.Price,
                    StockQuantity = addQuotationDTO.StockQuantity,
                    EstimatedDeliveryDate =
                        addQuotationDTO.EstimatedDeliveryDate.Value
                };

                await dbContext.Quotations.AddAsync(quotation);

                await dbContext.SaveChangesAsync();

                await activityLogger.LogActivity(
                    supplierId,
                    $"Submitted quotation #{quotation.QuotationId}");

                return Ok(quotation);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Farmer Service is unavailable.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetQuotations()
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var quotations = await dbContext.Quotations
                .Where(x => x.SupplierId == supplierId)
                .ToListAsync();

            return Ok(quotations);
        }
    }
}