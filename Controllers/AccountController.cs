using EmployeeTrackingSystemUI.Extensions;
using EmployeeTrackingSystemUI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace EmployeeTrackingSystemUI.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private string url = "https://localhost:7272/api/Account/Register";
        private HttpClient client = new HttpClient();
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto emp)
        {
            if (!ModelState.IsValid)
            {

                return View(emp);
            }
            var data = JsonConvert.SerializeObject(emp);
            StringContent content = new StringContent(data , Encoding.UTF8,"application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);
            if(response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Employee");
            }
            return View(emp);
        }
        

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto emp)
        {
            string url1 = "https://localhost:7272/api/Account/Login";
            var data = JsonConvert.SerializeObject(emp);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url1, content);
            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<LoginResponseDto>(responseData);

                HttpContext.Session.SetString("EmployeeId", result.EmployeeId);
                HttpContext.Session.SetString("Role", result.Role);
                var loginResult = JsonConvert.DeserializeObject<LoginResponseDto>(await response.Content.ReadAsStringAsync());

                var claims = new List<Claim>
                {
                   new Claim(ClaimTypes.NameIdentifier, loginResult.EmployeeId),
                   new Claim(ClaimTypes.Role, loginResult.Role)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity)
                );

                if (loginResult.Role == "Admin")
                {
                    return RedirectToAction("Index", "Dashboard");  
                }
                else if (loginResult.Role == "Employee")
                {
                    return RedirectToAction("Index", "Attendance");
                }
            }

            return View();           
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            var url = "https://localhost:7272/api/Account/Logout";

            var response = await client.GetAsync(url);
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Account");
        }


    }
}
