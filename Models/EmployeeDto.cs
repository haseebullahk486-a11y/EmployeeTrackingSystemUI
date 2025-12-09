using System.ComponentModel.DataAnnotations;

namespace EmployeeTrackingSystemUI.Models
{
    public class EmployeeDto
    {
        public string? Id { get; set; }
        [Required]
        public string? UserName { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; }
        [Required]
        public string? Role { get; set; }
    }
}
