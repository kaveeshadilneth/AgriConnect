using System.Net.Http.Json;

namespace AgriConnect.SupplierService.Services
{
    public class ActivityLogger
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;
        private readonly ILogger<ActivityLogger> logger;

        public ActivityLogger(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<ActivityLogger> logger)
        {
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
            this.logger = logger;
        }

        public async Task LogActivity(int supplierId, string activity)
        {
            var apiKey =
                configuration["ServiceAuthentication:AdminApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                logger.LogWarning("Activity API key is missing.");
                return;
            }

            var httpClient =
                httpClientFactory.CreateClient("AdministrationService");

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/ActivityLog");

            request.Headers.Add("X-Api-Key", apiKey);

            request.Content = JsonContent.Create(new
            {
                ServiceName = "SupplierService",
                UserId = supplierId,
                UserRole = "Supplier",
                Activity = activity
            });

            try
            {
                using var response =
                    await httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("Unable to record activity.");
                }
            }
            catch (HttpRequestException)
            {
                logger.LogWarning("Administration Service unavailable.");
            }
            catch (TaskCanceledException)
            {
                logger.LogWarning("Activity recording timed out.");
            }
        }
    }
}