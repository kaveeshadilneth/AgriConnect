using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.Model.DTOs;
using AgriConnect.OfficerService.Model.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace AgriConnect.OfficerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Officer")]
    public class VerificationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly HttpClient farmerClient;
        private readonly HttpClient supplierClient;
        private readonly IConfiguration configuration;

        public VerificationController(
            ApplicationDbContext dbContext,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;

            farmerClient =
                httpClientFactory.CreateClient("FarmerService");

            supplierClient =
                httpClientFactory.CreateClient("SupplierService");
        }

        [HttpPost]
        public async Task<IActionResult> AddVerification(
            AddVerificationDTO addVerificationDTO)
        {
            var officerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (addVerificationDTO.Status != "Approved" &&
                addVerificationDTO.Status != "Rejected")
            {
                return BadRequest("Invalid status.");
            }

            if (addVerificationDTO.Status == "Approved" &&
                (addVerificationDTO.IsCompliant != true ||
                 addVerificationDTO.IsSuitable != true))
            {
                return BadRequest(
                    "Request must be compliant and suitable.");
            }

            var existingVerification =
                await dbContext.Verifications.AnyAsync(x =>
                    x.SupplyRequestId ==
                    addVerificationDTO.SupplyRequestId);

            if (existingVerification)
            {
                return BadRequest(
                    "Request has already been verified.");
            }

            var apiKey =
                configuration["ServiceAuthentication:OfficerApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500,
                    "API key is not configured.");
            }

            try
            {
                using var quotationRequest =
                    new HttpRequestMessage(
                        HttpMethod.Get,
                        $"api/OfficerQuotations/{addVerificationDTO.SupplyRequestId}");

                quotationRequest.Headers.Add("X-Api-Key", apiKey);

                using var quotationResponse =
                    await supplierClient.SendAsync(quotationRequest);

                if (!quotationResponse.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to retrieve quotations.");
                }

                var json = await quotationResponse.Content
                    .ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);

                if (document.RootElement.GetArrayLength() == 0)
                {
                    return BadRequest(
                        "No quotations available for verification.");
                }

                using var statusRequest =
                    new HttpRequestMessage(
                        HttpMethod.Put,
                        $"api/OfficerRequests/{addVerificationDTO.SupplyRequestId}/Status");

                statusRequest.Headers.Add("X-Api-Key", apiKey);

                statusRequest.Content = JsonContent.Create(new
                {
                    Status = addVerificationDTO.Status
                });

                using var statusResponse =
                    await farmerClient.SendAsync(statusRequest);

                if (!statusResponse.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Unable to update supply request status.");
                }

                var verification = new Verification
                {
                    OfficerId = officerId,

                    SupplyRequestId =
                        addVerificationDTO.SupplyRequestId,

                    IsCompliant =
                        addVerificationDTO.IsCompliant!.Value,

                    IsSuitable =
                        addVerificationDTO.IsSuitable!.Value,

                    Status = addVerificationDTO.Status,

                    Recommendations =
                        addVerificationDTO.Recommendations,

                    VerificationDate = DateTime.UtcNow
                };

                await dbContext.Verifications
                    .AddAsync(verification);

                await dbContext.SaveChangesAsync();

                return Ok(verification);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Required service is unavailable.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetVerifications()
        {
            var officerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var verifications = await dbContext.Verifications
                .Where(x => x.OfficerId == officerId)
                .ToListAsync();

            return Ok(verifications);
        }
    }
}