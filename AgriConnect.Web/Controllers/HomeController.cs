using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http.Json;

namespace AgriConnect.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient httpClient;

        public HomeController(
            IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient(
                "FarmerService");
        }

        // Homepage and Public Crop Listings
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                using var response = await httpClient.GetAsync(
                    "api/Marketplace");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "Unable to retrieve crop listings.";

                    return View(new List<MarketplaceModel>());
                }

                var cropListings = await response.Content
                    .ReadFromJsonAsync<List<MarketplaceModel>>();

                return View(cropListings ??
                    new List<MarketplaceModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error =
                    "Crop listings are currently unavailable.";

                return View(new List<MarketplaceModel>());
            }
            catch (TaskCanceledException)
            {
                ViewBag.Error =
                    "Unable to retrieve crop listings at this time.";

                return View(new List<MarketplaceModel>());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ??
                    HttpContext.TraceIdentifier
            });
        }
    }
}