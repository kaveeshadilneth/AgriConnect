using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AgriConnect.Web.Controllers
{
    public class FarmerController : Controller
    {
        private readonly HttpClient httpClient;

        public FarmerController(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient("FarmerService");
        }

        // Farmer Registration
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

        // Farmer Login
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

        // Farmer Dashboard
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

        // Create Supply Request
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

        // View Submitted Supply Requests
        [HttpGet]
        public async Task<IActionResult> SupplyRequests()
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || string.IsNullOrWhiteSpace(cookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/SupplyRequest");

            request.Headers.Add("Cookie", cookie);

            using var response = await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve supply requests.";

                return View(new List<FarmerSupplyRequestModel>());
            }

            var supplyRequests = await response.Content
                .ReadFromJsonAsync<List<FarmerSupplyRequestModel>>();

            return View(supplyRequests ??
                new List<FarmerSupplyRequestModel>());
        }

        // View and Compare Quotations
        [HttpGet]
        public async Task<IActionResult> Quotations(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || string.IsNullOrWhiteSpace(cookie))
            {
                return RedirectToAction("Login");
            }

            ViewBag.SupplyRequestId = id;

            using var request = new HttpRequestMessage(
                HttpMethod.Get, $"api/Quotation/{id}");

            request.Headers.Add("Cookie", cookie);

            using var response = await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve quotations.";

                return View(new List<FarmerQuotationModel>());
            }

            var quotations = await response.Content
                .ReadFromJsonAsync<List<FarmerQuotationModel>>();

            return View(quotations ??
                new List<FarmerQuotationModel>());
        }

        // Confirm Selected Quotation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOrder(
            int quotationId, int supplyRequestId)
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || string.IsNullOrWhiteSpace(cookie))
            {
                return RedirectToAction("Login");
            }

            if (quotationId <= 0)
            {
                TempData["Error"] = "Invalid quotation.";

                return RedirectToAction("SupplyRequests");
            }

            var order = new
            {
                FarmerId = farmerId.Value,
                QuotationId = quotationId
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/Order");

            request.Headers.Add("Cookie", cookie);

            request.Content = JsonContent.Create(order);

            using var response = await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Order confirmed successfully.";

                return RedirectToAction("Orders");
            }

            var error = await response.Content.ReadAsStringAsync();

            TempData["Error"] = string.IsNullOrWhiteSpace(error)
                ? "Unable to confirm order."
                : error;

            return RedirectToAction("Orders");
        }

        // View Farmer Orders
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || string.IsNullOrWhiteSpace(cookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Order");

            request.Headers.Add("Cookie", cookie);

            using var response = await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve orders.";

                return View(new List<FarmerOrderModel>());
            }

            var orders = await response.Content
                .ReadFromJsonAsync<List<FarmerOrderModel>>();

            return View(orders ??
                new List<FarmerOrderModel>());
        }

        // View Delivery Status
        [HttpGet]
        public async Task<IActionResult> Delivery(int id)
        {
            var farmerId = HttpContext.Session.GetInt32("FarmerId");
            var cookie = HttpContext.Session.GetString("FarmerAuthCookie");

            if (farmerId == null || string.IsNullOrWhiteSpace(cookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, $"api/Delivery/{id}");

            request.Headers.Add("Cookie", cookie);

            using var response = await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to retrieve delivery details.";

                return RedirectToAction("Orders");
            }

            var delivery = await response.Content
                .ReadFromJsonAsync<FarmerDeliveryModel>();

            if (delivery == null)
            {
                TempData["Error"] = "Delivery details not found.";

                return RedirectToAction("Orders");
            }

            return View(delivery);
        }

        // Publish Crop Listing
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

        // Check Authentication Response
        private bool IsUnauthorized(HttpResponseMessage response)
        {
            return response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized ||
                response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden;
        }

        // Farmer Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}