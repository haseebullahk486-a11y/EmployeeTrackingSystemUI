using EmployeeTrackingSystemUI.Extensions;
using EmployeeTrackingSystemUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace EmployeeTrackingSystemUI.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class TaskAssignmentController : Controller
    {
        private string url = "https://localhost:7272/api/TaskAssignment/";
        private string empurl = "https://localhost:7272/api/Employee/";
        private HttpClient client = new HttpClient();

        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 10;
            string role = User.FindFirst(ClaimTypes.Role)?.Value;
            string empId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            HttpResponseMessage response;

            if (role == "Admin")
                response = await client.GetAsync(url + $"GetTask?role=Admin");
            else
                response = await client.GetAsync(url + $"GetTask?employeeId={empId}&role=Employee");

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "API Error: " + json;
                return View(new List<TaskAssignmenDto>());
            }
            var list = JsonConvert.DeserializeObject<List<TaskAssignmenDto>>(json);

            if (!string.IsNullOrEmpty(search) && role == "Admin")
            {
                list = list.Where(x =>
                    (x.EmployeeName != null && x.EmployeeName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                    (x.Title != null && x.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }
            int totalRecords = list.Count;
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            list = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> AssignTask()
        {

            List<EmployeeDto> emp = new List<EmployeeDto>();
            var response = await client.GetAsync(empurl);
            var data = await response.Content.ReadAsStringAsync();
            emp = JsonConvert.DeserializeObject<List<EmployeeDto>>(data);
            ViewBag.EmployeeList = new SelectList(emp, "Id", "UserName");
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AssignTask(TaskAssignmenDto task)
        {
            var data = JsonConvert.SerializeObject(task);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url + "AssignTask", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(task);
        }


[Authorize(Roles = "Admin,Employee")]
[HttpGet]
public async Task<IActionResult> UpdateTask(int id)
{
    string role = User.FindFirst(ClaimTypes.Role)?.Value;
    string empId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (role == "Admin")
    {
        var empRes = await client.GetAsync(empurl + "CurrentList?role=Admin");
        var empJson = await empRes.Content.ReadAsStringAsync();
        ViewBag.EmployeeList = new SelectList(JsonConvert.DeserializeObject<List<EmployeeDto>>(empJson), "Id", "UserName");
    }

    var taskRes = await client.GetAsync(url + $"GetSingleTask?id={id}&employeeId={empId}&role={role}");
    var taskJson = await taskRes.Content.ReadAsStringAsync();
    var task = JsonConvert.DeserializeObject<TaskAssignmenDto>(taskJson);

    return View(task);
}

        [Authorize(Roles = "Admin,Employee")]
        [HttpPost]
        public async Task<IActionResult> UpdateTask(TaskAssignmenDto attendance)
        {


            var data = JsonConvert.SerializeObject(attendance);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url + "UpdateTaskStatus", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await client.DeleteAsync(url + $"DeleteTask?id={id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            TempData["Error"] = "Delete Failed!";
            return RedirectToAction("Index");
        }

    }
}
