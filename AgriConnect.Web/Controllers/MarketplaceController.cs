using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AgriConnect.Web.Controllers
{
    public class MarketplaceController : Controller
    {
        private readonly HttpClient httpClient;

        public MarketplaceController(
            IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient(
                "FarmerService");
        }

        // Browse Published Crop Listings
        [HttpGet]
        public async Task<IActionResult> Index()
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
    }
}