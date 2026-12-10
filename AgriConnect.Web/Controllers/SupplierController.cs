using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AgriConnect.Web.Controllers
{
    public class SupplierController : Controller
    {
        private readonly HttpClient httpClient;

        public SupplierController(
            IHttpClientFactory httpClientFactory)
        {
            httpClient =
                httpClientFactory.CreateClient("SupplierService");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            SupplierRegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await httpClient.PostAsJsonAsync(
                "api/Supplier/Register", model);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Success = "Registration successful.";

                ModelState.Clear();

                return View(new SupplierRegisterModel());
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            SupplierLoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await httpClient.PostAsJsonAsync(
                "api/Supplier/Login", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");

                return View(model);
            }

            var supplier = await response.Content
                .ReadFromJsonAsync<SupplierLoginResponseModel>();

            if (supplier == null)
            {
                ModelState.AddModelError("", "Login failed.");

                return View(model);
            }

            if (!response.Headers.TryGetValues(
                "Set-Cookie", out var cookies))
            {
                ModelState.AddModelError("",
                    "Authentication cookie not received.");

                return View(model);
            }

            var authCookie = cookies.FirstOrDefault(
                x => x.StartsWith("AgriConnect.Supplier.Auth="));

            if (authCookie == null)
            {
                ModelState.AddModelError("",
                    "Authentication cookie not found.");

                return View(model);
            }

            HttpContext.Session.Clear();

            HttpContext.Session.SetInt32(
                "SupplierId", supplier.SupplierId);

            HttpContext.Session.SetString(
                "SupplierAuthCookie",
                authCookie.Split(';')[0]);

            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var supplierId =
                HttpContext.Session.GetInt32("SupplierId");

            var authCookie =
                HttpContext.Session.GetString(
                    "SupplierAuthCookie");

            if (supplierId == null ||
                string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/Dashboard/{supplierId}");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            var dashboard = await response.Content
                .ReadFromJsonAsync<SupplierDashboardModel>();

            return View(dashboard);
        }

        // View Inventory
        [HttpGet]
        public async Task<IActionResult> Inventory()
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Inventory");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve inventory.";

                return View(new List<InventoryModel>());
            }

            var inventory = await response.Content
                .ReadFromJsonAsync<List<InventoryModel>>();

            return View(inventory ?? new List<InventoryModel>());
        }

        // Add Inventory
        [HttpGet]
        public IActionResult AddInventory()
        {
            if (string.IsNullOrWhiteSpace(
                HttpContext.Session.GetString(
                    "SupplierAuthCookie")))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddInventory(
            InventoryModel model)
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/Inventory");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.ItemName,
                model.StockQuantity,
                model.UnitPrice
            });

            using var response =
                await httpClient.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Inventory");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        // Edit Inventory
        [HttpGet]
        public async Task<IActionResult> EditInventory(int id)
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Inventory");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to retrieve inventory.";

                return RedirectToAction("Inventory");
            }

            var inventory = await response.Content
                .ReadFromJsonAsync<List<InventoryModel>>();

            var item = inventory?.FirstOrDefault(
                x => x.InventoryId == id);

            if (item == null)
            {
                return NotFound("Inventory item not found.");
            }

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInventory(
            InventoryModel model)
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Put,
                $"api/Inventory/{model.InventoryId}");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.ItemName,
                model.StockQuantity,
                model.UnitPrice
            });

            using var response =
                await httpClient.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Inventory");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        // Delete Inventory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Delete,
                $"api/Inventory/{id}");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to delete inventory item.";
            }

            return RedirectToAction("Inventory");
        }

        // View Farmer Supply Requests
        [HttpGet]
        public async Task<IActionResult> SupplyRequests()
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/SupplyRequest");

            request.Headers.Add("Cookie", authCookie);

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve supply requests.";
                return View(new List<SupplierSupplyRequestModel>());
            }

            var requests = await response.Content
                .ReadFromJsonAsync<List<SupplierSupplyRequestModel>>();

            return View(requests ?? new List<SupplierSupplyRequestModel>());
        }

        // Submit Quotation
        [HttpGet]
        public IActionResult SubmitQuotation(int id)
        {
            var supplierId = HttpContext.Session.GetInt32("SupplierId");
            var authCookie = HttpContext.Session.GetString("SupplierAuthCookie");

            if (supplierId == null || string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            return View(new SupplierQuotationModel
            {
                SupplyRequestId = id,
                SupplierId = supplierId.Value
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuotation(
            SupplierQuotationModel model)
        {
            var supplierId = HttpContext.Session.GetInt32("SupplierId");
            var authCookie = HttpContext.Session.GetString("SupplierAuthCookie");

            if (supplierId == null || string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/Quotation");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                SupplierId = supplierId.Value,
                model.SupplyRequestId,
                model.Price,
                model.StockQuantity,
                model.EstimatedDeliveryDate
            });

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Quotations");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);

            return View(model);
        }

        // View Submitted Quotations
        [HttpGet]
        public async Task<IActionResult> Quotations()
        {
            var authCookie = HttpContext.Session
                .GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Quotation");

            request.Headers.Add("Cookie", authCookie);

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve quotations.";
                return View(new List<SupplierQuotationModel>());
            }

            var quotations = await response.Content
                .ReadFromJsonAsync<List<SupplierQuotationModel>>();

            return View(quotations ?? new List<SupplierQuotationModel>());
        }

        // View Deliveries
        [HttpGet]
        public async Task<IActionResult> Deliveries()
        {
            var authCookie = HttpContext.Session.GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Delivery");

            request.Headers.Add("Cookie", authCookie);

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to retrieve deliveries.";
                return View(new List<SupplierDeliveryModel>());
            }

            var deliveries = await response.Content
                .ReadFromJsonAsync<List<SupplierDeliveryModel>>();

            return View(deliveries ?? new List<SupplierDeliveryModel>());
        }

        // Update Delivery Status
        [HttpGet]
        public async Task<IActionResult> UpdateDelivery(int id)
        {
            var authCookie = HttpContext.Session.GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, "api/Delivery");

            request.Headers.Add("Cookie", authCookie);

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Unable to retrieve deliveries.";
                return RedirectToAction("Deliveries");
            }

            var deliveries = await response.Content
                .ReadFromJsonAsync<List<SupplierDeliveryModel>>();

            var delivery = deliveries?.FirstOrDefault(x => x.DeliveryId == id);

            if (delivery == null)
            {
                return NotFound("Delivery not found.");
            }

            return View(delivery);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDelivery(
            SupplierDeliveryModel model)
        {
            var authCookie = HttpContext.Session.GetString("SupplierAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Put, $"api/Delivery/{model.DeliveryId}");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.Status
            });

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Deliveries");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}