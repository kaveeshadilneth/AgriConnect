using AgriConnect.AdministrationService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public DashboardController(
            ApplicationDbContext dbContext,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }

        [HttpGet("{administratorId}")]
        public async Task<IActionResult> GetDashboard(
            int administratorId)
        {
            var loggedInAdminId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (loggedInAdminId != administratorId)
            {
                return Forbid();
            }

            var admin = await dbContext.Administrators
                .FindAsync(administratorId);

            if (admin == null)
            {
                return NotFound("Administrator not found");
            }

            var apiKey =
                configuration["ServiceAuthentication:AdminApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500,
                    "API key is not configured.");
            }

            try
            {
                var dashboard = new
                {
                    TotalAdministrators =
                        await dbContext.Administrators.CountAsync(),

                    TotalFarmers = await GetCount(
                        "FarmerService",
                        "api/AdminFarmers",
                        apiKey),

                    TotalSuppliers = await GetCount(
                        "SupplierService",
                        "api/AdminSuppliers",
                        apiKey),

                    TotalOfficers = await GetCount(
                        "OfficerService",
                        "api/AdminOfficers",
                        apiKey),

                    TotalSupplyRequests = await GetCount(
                        "FarmerService",
                        "api/AdminTransactions/SupplyRequests",
                        apiKey),

                    TotalQuotations = await GetCount(
                        "SupplierService",
                        "api/AdminTransactions/Quotations",
                        apiKey),

                    TotalOrders = await GetCount(
                        "FarmerService",
                        "api/AdminTransactions/Orders",
                        apiKey),

                    TotalDeliveries = await GetCount(
                        "SupplierService",
                        "api/AdminTransactions/Deliveries",
                        apiKey),

                    TotalActivities =
                        await dbContext.ActivityLogs.CountAsync(),

                    FarmerActivities = await dbContext.ActivityLogs
                        .CountAsync(a => a.UserRole == "Farmer"),

                    SupplierActivities = await dbContext.ActivityLogs
                        .CountAsync(a => a.UserRole == "Supplier"),

                    OfficerActivities = await dbContext.ActivityLogs
                        .CountAsync(a => a.UserRole == "Officer"),

                    AdminActivities = await dbContext.ActivityLogs
                        .CountAsync(a => a.UserRole == "Admin")
                };

                return Ok(dashboard);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "Unable to retrieve dashboard information.");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(503,
                    "Service request timed out.");
            }
        }

        private async Task<int> GetCount(
            string serviceName,
            string endpoint,
            string apiKey)
        {
            var httpClient =
                httpClientFactory.CreateClient(serviceName);

            using var request = new HttpRequestMessage(
                HttpMethod.Get, endpoint);

            request.Headers.Add("X-Api-Key", apiKey);

            using var response =
                await httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var json =
                await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            return document.RootElement.GetArrayLength();
        }
    }
}