using EmployeeTrackingSystemUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeTrackingSystemUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private string url = "https://localhost:7272/api/Employee/";
        private HttpClient client = new HttpClient();

        [HttpGet]
        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 10;

            HttpResponseMessage response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<List<EmployeeDto>>(json);

             
                if (!string.IsNullOrEmpty(search))
                {
                    data = data
                        .Where(e =>
                            (!string.IsNullOrEmpty(e.UserName) && e.UserName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(e.Email) && e.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                        ).ToList();
                }

                int totalRecords = data.Count();
                var pagedData = data.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                ViewBag.Search = search;
                ViewBag.Page = page;
                ViewBag.TotalRecords = totalRecords;
                ViewBag.PageSize = pageSize;

                return View(pagedData);
            }

            return View(new List<EmployeeDto>());
        }


        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            HttpResponseMessage response = await client.GetAsync(url + id);
            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var recourd = JsonConvert.DeserializeObject<EmployeeDto>(data);
                return View(recourd);
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeDto emp)
        {
            var data = JsonConvert.SerializeObject(emp);
            StringContent content = new StringContent(data,Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PutAsync(url + emp.Id,content);
            if(response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            HttpResponseMessage response = await client.GetAsync(url + id);
            if(response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var recourd = JsonConvert.DeserializeObject<EmployeeDto>(data);
                return View(recourd); ;
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Delete(EmployeeDto emp)
        {
            var data = await client.DeleteAsync(url + emp.Id);
            if (data.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var data = await client.GetAsync(url + id);
            if (data.IsSuccessStatusCode)
            {
                var result = await data.Content.ReadAsStringAsync();
                var change = JsonConvert.DeserializeObject<EmployeeDto>(result);
                return View(change);
            }
            return View();
        }
    }
}
