using EmployeeTrackingSystemUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeTrackingSystemUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private string url = "https://localhost:7272/api/Dashboard/";
        private HttpClient client = new HttpClient();

        public async Task<IActionResult> Index()
        {
            HttpResponseMessage response = await client.GetAsync(url + "DashboardData");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<DashboardEmpDto>(json);

                return View(result);
            }

            return View();
        }


    }
}
