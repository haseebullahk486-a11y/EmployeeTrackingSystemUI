using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace EmployeeTrackingSystemUI.Extensions
{
    public class LoginResponseDto

    {
        public string? EmployeeId { get; set; }
        public string? Role { get; set; }
    }
}
