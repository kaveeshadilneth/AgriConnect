using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AgriConnect.Web.Controllers
{
    public class OfficerController : Controller
    {
        private readonly HttpClient httpClient;

        public OfficerController(
            IHttpClientFactory httpClientFactory)
        {
            httpClient =
                httpClientFactory.CreateClient("OfficerService");
        }

        // Officer Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            OfficerLoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await httpClient.PostAsJsonAsync(
                "api/Officer/Login", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");

                return View(model);
            }

            var officer = await response.Content
                .ReadFromJsonAsync<OfficerLoginResponseModel>();

            if (officer == null)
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
                x => x.StartsWith("AgriConnect.Officer.Auth="));

            if (authCookie == null)
            {
                ModelState.AddModelError("",
                    "Authentication cookie not found.");

                return View(model);
            }

            HttpContext.Session.Clear();

            HttpContext.Session.SetInt32(
                "OfficerId", officer.OfficerId);

            HttpContext.Session.SetString(
                "OfficerAuthCookie",
                authCookie.Split(';')[0]);

            return RedirectToAction("Dashboard");
        }

        // Officer Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var officerId =
                HttpContext.Session.GetInt32("OfficerId");

            var authCookie =
                HttpContext.Session.GetString(
                    "OfficerAuthCookie");

            if (officerId == null ||
                string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/Dashboard/{officerId}");

            request.Headers.Add("Cookie", authCookie);

            using var response =
                await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login");
            }

            var dashboard = await response.Content
                .ReadFromJsonAsync<OfficerDashboardModel>();

            return View(dashboard);
        }

        // View Supply Requests
        [HttpGet]
        public async Task<IActionResult> SupplyRequests()
        {
            var authCookie = HttpContext.Session
                .GetString("OfficerAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/Review/SupplyRequests");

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
                ViewBag.Error =
                    "Unable to retrieve supply requests.";

                return View(
                    new List<OfficerSupplyRequestModel>());
            }

            var requests = await response.Content
                .ReadFromJsonAsync<
                    List<OfficerSupplyRequestModel>>();

            return View(requests ??
                new List<OfficerSupplyRequestModel>());
        }

        // Review Supplier Quotations
        [HttpGet]
        public async Task<IActionResult> Quotations(int id)
        {
            var authCookie = HttpContext.Session
                .GetString("OfficerAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            ViewBag.SupplyRequestId = id;

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/Review/Quotations/{id}");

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
                ViewBag.Error =
                    "Unable to retrieve quotations.";

                return View(
                    new List<OfficerQuotationModel>());
            }

            var quotations = await response.Content
                .ReadFromJsonAsync<
                    List<OfficerQuotationModel>>();

            return View(quotations ??
                new List<OfficerQuotationModel>());
        }

        // Verify Supply Request
        [HttpGet]
        public IActionResult Verify(int id)
        {
            var officerId = HttpContext.Session
                .GetInt32("OfficerId");

            var authCookie = HttpContext.Session
                .GetString("OfficerAuthCookie");

            if (officerId == null ||
                string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            return View(new OfficerVerificationModel
            {
                SupplyRequestId = id,
                OfficerId = officerId.Value
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(
            OfficerVerificationModel model)
        {
            var officerId = HttpContext.Session
                .GetInt32("OfficerId");

            var authCookie = HttpContext.Session
                .GetString("OfficerAuthCookie");

            if (officerId == null ||
                string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            model.OfficerId = officerId.Value;

            model.Recommendations ??= string.Empty;

            ModelState.Remove(
                nameof(model.Recommendations));

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "api/Verification");

            request.Headers.Add("Cookie", authCookie);

            request.Content = JsonContent.Create(new
            {
                model.SupplyRequestId,
                model.IsCompliant,
                model.IsSuitable,
                model.Status,
                model.Recommendations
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
                return RedirectToAction("Verifications");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }

        // View Previous Verifications
        [HttpGet]
        public async Task<IActionResult> Verifications()
        {
            var authCookie = HttpContext.Session
                .GetString("OfficerAuthCookie");

            if (string.IsNullOrWhiteSpace(authCookie))
            {
                return RedirectToAction("Login");
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/Verification");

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
                ViewBag.Error =
                    "Unable to retrieve verifications.";

                return View(
                    new List<OfficerVerificationModel>());
            }

            var verifications = await response.Content
                .ReadFromJsonAsync<
                    List<OfficerVerificationModel>>();

            return View(verifications ??
                new List<OfficerVerificationModel>());
        }

        // Officer Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}