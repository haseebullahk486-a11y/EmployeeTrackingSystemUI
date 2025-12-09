using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTrackingSystemUI.Models
{
    public class AttendanceDto
    {
        public int AttendanceID { get; set; }
        public string? EmployeeId { get; set; }
        [Required]
        public string? EmployeeName { get; set; }
        [Required]
        public DateTime? Date { get; set; }
        [Required]
        public DateTime? CheckInTime { get; set; }
        [Required]
        public DateTime? CheckOutTime { get; set; }
    }
}
