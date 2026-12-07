using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Web.Controllers
{
    public class FarmerController : Controller
    {
        private readonly HttpClient httpClient;

        public FarmerController(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient("FarmerService");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(FarmerRegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await httpClient.PostAsJsonAsync(
                "api/Farmer/Register", model);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Success = "Farmer registered successfully";
                ModelState.Clear();
                return View(new FarmerRegisterModel());
            }

            ModelState.AddModelError("", "Registration failed.");

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(FarmerLoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await httpClient.PostAsJsonAsync(
                "api/Farmer/Login", model);

            if (response.IsSuccessStatusCode)
            {
                var loginResult = await response.Content
                    .ReadFromJsonAsync<FarmerLoginResponseModel>();

                if (loginResult != null && loginResult.FarmerId > 0 &&
                    response.Headers.TryGetValues("Set-Cookie", out var cookies))
                {
                    var cookie = cookies.FirstOrDefault(c =>
                        c.StartsWith(".AspNetCore.Cookies="));

                    if (cookie != null)
                    {
                        HttpContext.Session.Clear();

                        HttpContext.Session.SetString(
                            "FarmerAuthCookie", cookie.Split(';')[0]);

                        HttpContext.Session.SetInt32(
                            "FarmerId", loginResult.FarmerId);

                        return RedirectToAction("Dashboard");
                    }
                }

                ModelState.AddModelError("", "Unable to create login session.");
                return View(model);
            }

            ModelState.AddModelError("", "Login failed.");

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");

            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || cookie == null)
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, $"api/Dashboard/{farmerId}");

            request.Headers.Add("Cookie", cookie);

            var response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            var dashboard = await response.Content
                .ReadFromJsonAsync<FarmerDashboardModel>();

            return View(dashboard);
        }

        [HttpGet]
        public IActionResult SupplyRequest()
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || cookie == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupplyRequest(SupplyRequestModel model)
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || cookie == null)
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var supplyRequest = new
            {
                FarmerId = farmerId.Value,
                model.ItemName,
                model.Quantity,
                model.DeliveryLocation,
                model.PreferredDeliveryDate
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/SupplyRequest");

            request.Headers.Add("Cookie", cookie);
            request.Content = JsonContent.Create(supplyRequest);

            var response = await httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Dashboard");
            }

            ModelState.AddModelError("", "Supply request failed.");

            return View(model);
        }
        [HttpGet]
        public IActionResult CropListing()
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || cookie == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CropListing(CropListingModel model)
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || cookie == null)
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var cropListing = new
            {
                FarmerId = farmerId.Value,
                model.CropName,
                model.Quantity,
                model.Price,
                model.Location
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/CropListing");

            request.Headers.Add("Cookie", cookie);
            request.Content = JsonContent.Create(cropListing);

            var response = await httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Dashboard");
            }

            ModelState.AddModelError("", "Crop listing failed.");

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}