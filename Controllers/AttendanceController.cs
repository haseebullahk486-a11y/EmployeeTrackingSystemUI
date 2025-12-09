using EmployeeTrackingSystemUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Text;

namespace EmployeeTrackingSystemUI.Controllers
{
    [AllowAnonymous]
    public class AttendanceController : Controller
    {
        private string url = "https://localhost:7272/api/Attendance/";
        private string empurl = "https://localhost:7272/api/Employee/";

        private HttpClient client = new HttpClient();
        [AllowAnonymous]
        public async Task<IActionResult> Index(string search, int page = 1)
        {
          
            string role = User.FindFirst(ClaimTypes.Role)?.Value;
            string empId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            HttpResponseMessage response;

            if (role == "Admin")
                response = await client.GetAsync(url + "List?role=Admin");
            else
                response = await client.GetAsync(url + $"List?employeeId={empId}&role=Employee");

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<AttendanceDto>>(json);

            if (role == "Employee")
                list = list.Where(t => t.EmployeeId == empId).ToList();

          
            if (role == "Admin" && !string.IsNullOrEmpty(search))
            {
                list = list.Where(x => x.EmployeeName.ToLower().Contains(search.ToLower())).ToList();


                int pageSize = 5;
                int totalRecords = list.Count;
                int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

                var pagedList = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.Search = search;
                return View(pagedList);
            }
               

            return View(list);
        }

        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> CheckIn()
        {
        
            string role = User.FindFirst(ClaimTypes.Role)?.Value;
            string empId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            List<EmployeeDto> emp = new List<EmployeeDto>();
            HttpResponseMessage response;
                response = await client.GetAsync(empurl + $"CurrentList?employeeId={empId}&role=Employee");


            var data = await response.Content.ReadAsStringAsync();
            emp =  JsonConvert.DeserializeObject<List<EmployeeDto>>(data);


            ViewBag.EmployeeList = new SelectList(emp, "Id", "UserName");
            return View(new AttendanceDto());
        }
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> CheckIn(AttendanceDto attendance)
        {
           
            var data = JsonConvert.SerializeObject(attendance);
            StringContent content = new StringContent(data,Encoding.UTF8,"application/json");
            var response = await client.PostAsync(url+ "CheckIn", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> CheckOut()
        {

            string role = User.FindFirst(ClaimTypes.Role)?.Value;
            string empId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            List<EmployeeDto> emp = new List<EmployeeDto>();
            HttpResponseMessage response;
            
                response = await client.GetAsync(empurl + $"CurrentList?employeeId={empId}&role=Employee");


            var data = await response.Content.ReadAsStringAsync();
            emp = JsonConvert.DeserializeObject<List<EmployeeDto>>(data);


            ViewBag.EmployeeList = new SelectList(emp, "Id", "UserName");
            return View(new AttendanceDto());
        }
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> CheckOut(AttendanceDto attendance)
        {
           
            var data = JsonConvert.SerializeObject(attendance);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url + "CheckOut", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
      
    }
}
