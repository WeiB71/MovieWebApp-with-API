using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace MovieWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public AccountController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiBaseUrl = configuration["ApiSettings:BaseUrl"]
                ?? throw new ArgumentNullException("ApiSettings:BaseUrl is missing in appsettings.json");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            try
            {
                var requestBody = new { Username = username, Password = password };
                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}Auth/login", content);

                var responseText = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response: {responseText}");

                if (response.IsSuccessStatusCode)
                {
                    HttpContext.Session.SetString("Username", username);
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = $"Invalid login credentials. Server said: {responseText}";
                return View();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request failed: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");

                ViewBag.Error = $"Connection failed: {ex.Message}";
                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                ViewBag.Error = $"An unexpected error occurred: {ex.Message}";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
