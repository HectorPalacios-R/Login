using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MVCPets.Models;

namespace MvcFrontend.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new Register());
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Register(Register model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("PetsApi");

            var payload = new
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password,
                Role = model.Role
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/register", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registration successful. You may now sign in.";
                return RedirectToAction(nameof(Login));
            }

            var errorText = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(errorText)
                ? "Registration failed."
                : errorText);

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new Login());
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("PetsApi");

            var payload = new
            {
                Username = model.Username,
                Password = model.Password
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/login", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Login successful.";
                return RedirectToAction(nameof(Login)); 
            }
            var errorText = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(errorText)
                ? "Invalid username or password."
                : errorText);

            return View(model);
        }
    }
}
