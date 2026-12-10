using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AgriConnect.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient httpClient;

        public AdminController(
            IHttpClientFactory httpClientFactory)
        {
            httpClient =
                httpClientFactory.CreateClient(
                    "AdministrationService");
        }

        // Administrator Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            AdminLoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await httpClient.PostAsJsonAsync(
                "api/Admin/Login", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");

                return View(model);
            }

            var admin = await response.Content
                .ReadFromJsonAsync<AdminLoginResponseModel>();

            if (admin == null)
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
                x => x.StartsWith("AgriConnect.Admin.Auth="));

            if (authCookie == null)
            {
                ModelState.AddModelError("",
                    "Authentication cookie not found.");

                return View(model);
            }

            HttpContext.Session.Clear();

            HttpContext.Session.SetInt32(
                "AdministratorId", admin.AdministratorId);

            HttpContext.Session.SetString(
                "AdminAuthCookie",
                authCookie.Split(';')[0]);

            return RedirectToAction("Dashboard");
        }

        // Administrator Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var administratorId =
                HttpContext.Session.GetInt32(
                    "AdministratorId");

            var authCookie =
                HttpContext.Session.GetString(
                    "AdminAuthCookie");

            if (administratorId == null ||
                string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/Dashboard/{administratorId}");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized ||
                response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve dashboard statistics.";

                return View(new AdminDashboardModel());
            }

            var dashboard = await response.Content
                .ReadFromJsonAsync<AdminDashboardModel>();

            return View(dashboard ??
                new AdminDashboardModel());
        }

        // View Farmer Accounts
        [HttpGet]
        public async Task<IActionResult> Farmers()
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/UserManagement/Farmers");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve Farmer accounts.";

                return View(new List<AdminFarmerModel>());
            }

            var farmers = await response.Content
                .ReadFromJsonAsync<List<AdminFarmerModel>>();

            return View(farmers ??
                new List<AdminFarmerModel>());
        }

        // Edit Farmer Account
        [HttpGet]
        public async Task<IActionResult> EditFarmer(int id)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/UserManagement/Farmers");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to retrieve Farmer details.";

                return RedirectToAction("Farmers");
            }

            var farmers = await response.Content
                .ReadFromJsonAsync<List<AdminFarmerModel>>();

            var farmer = farmers?.FirstOrDefault(
                x => x.FarmerId == id);

            if (farmer == null)
            {
                TempData["Error"] =
                    "Farmer account not found.";

                return RedirectToAction("Farmers");
            }

            return View(farmer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFarmer(
            AdminFarmerModel model)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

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
                $"api/UserManagement/Farmers/{model.FarmerId}");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.FullName,
                model.Email,
                model.PhoneNumber,
                model.Address
            });

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Farmers");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        // View Supplier Accounts
        [HttpGet]
        public async Task<IActionResult> Suppliers()
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/UserManagement/Suppliers");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve Supplier accounts.";

                return View(new List<AdminSupplierModel>());
            }

            var suppliers = await response.Content
                .ReadFromJsonAsync<List<AdminSupplierModel>>();

            return View(suppliers ??
                new List<AdminSupplierModel>());
        }

        // Edit Supplier Account
        [HttpGet]
        public async Task<IActionResult> EditSupplier(int id)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/UserManagement/Suppliers");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to retrieve Supplier details.";

                return RedirectToAction("Suppliers");
            }

            var suppliers = await response.Content
                .ReadFromJsonAsync<List<AdminSupplierModel>>();

            var supplier = suppliers?.FirstOrDefault(
                x => x.SupplierId == id);

            if (supplier == null)
            {
                TempData["Error"] =
                    "Supplier account not found.";

                return RedirectToAction("Suppliers");
            }

            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSupplier(
            AdminSupplierModel model)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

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
                $"api/UserManagement/Suppliers/{model.SupplierId}");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.CompanyName,
                model.Email,
                model.PhoneNumber,
                model.Address
            });

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Suppliers");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        // View Agriculture Officer Accounts
        [HttpGet]
        public async Task<IActionResult> Officers()
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/UserManagement/Officers");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    "Unable to retrieve Officer accounts.";

                return View(new List<AdminOfficerModel>());
            }

            var officers = await response.Content
                .ReadFromJsonAsync<List<AdminOfficerModel>>();

            return View(officers ??
                new List<AdminOfficerModel>());
        }

        // Edit Agriculture Officer Account
        [HttpGet]
        public async Task<IActionResult> EditOfficer(int id)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/UserManagement/Officers");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "Unable to retrieve Officer details.";

                return RedirectToAction("Officers");
            }

            var officers = await response.Content
                .ReadFromJsonAsync<List<AdminOfficerModel>>();

            var officer = officers?.FirstOrDefault(
                x => x.OfficerId == id);

            if (officer == null)
            {
                TempData["Error"] =
                    "Officer account not found.";

                return RedirectToAction("Officers");
            }

            return View(officer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditOfficer(
            AdminOfficerModel model)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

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
                $"api/UserManagement/Officers/{model.OfficerId}");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.FullName,
                model.Email,
                model.PhoneNumber,
                model.Region
            });

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Officers");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        // Monitor SupplyRequests
        [HttpGet]
        public async Task<IActionResult> SupplyRequests()
        {
            return await GetTransactions<AdminSupplyRequestModel>(
                "api/Transaction/SupplyRequests",
                "Unable to retrieve supply requests.",
                "SupplyRequests");
        }

        // Monitor Quotations
        [HttpGet]
        public async Task<IActionResult> Quotations()
        {
            return await GetTransactions<AdminQuotationModel>(
                "api/Transaction/Quotations",
                "Unable to retrieve quotations.",
                "Quotations");
        }

        // Monitor Orders
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            return await GetTransactions<AdminOrderModel>(
                "api/Transaction/Orders",
                "Unable to retrieve orders.",
                "Orders");
        }

        // Monitor Deliveries
        [HttpGet]
        public async Task<IActionResult> Deliveries()
        {
            return await GetTransactions<AdminDeliveryModel>(
                "api/Transaction/Deliveries",
                "Unable to retrieve deliveries.",
                "Deliveries");
        }

        // Monitor Platform Activities
        [HttpGet]
        public async Task<IActionResult> Activities()
        {
            return await GetTransactions<AdminActivityLogModel>(
                "api/ActivityLog",
                "Unable to retrieve activity logs.",
                "Activities");
        }

        // Shared read-only transaction retrieval
        private async Task<IActionResult> GetTransactions<T>(
            string endpoint, string errorMessage, string viewName)
        {
            var authCookie = HttpContext.Session
                .GetString("AdminAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get, endpoint);

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (IsUnauthorized(response))
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = errorMessage;
                return View(viewName, new List<T>());
            }

            var records = await response.Content
                .ReadFromJsonAsync<List<T>>();

            return View(viewName, records ?? new List<T>());
        }

        // Check Authentication Response
        private bool IsUnauthorized(
            HttpResponseMessage response)
        {
            return response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized ||
                response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden;
        }

        // Administrator Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}