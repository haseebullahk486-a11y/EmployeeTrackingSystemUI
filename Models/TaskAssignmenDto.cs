using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTrackingSystemUI.Models
{
    public enum TaskStatus
    {
        Pending = 1,
        InProgress = 2,
        Completed = 3
    }
    public class TaskAssignmenDto
    {
        public int TaskID { get; set; }
        public string? EmployeeId { get; set; }
        [Required]
        public string? EmployeeName { get; set; }
        [Required]
        public string? Title { get; set; }
        [Required]
        public string? Description { get; set; }
        [Required]
        public TaskStatus? Status { get; set; }
        [Required]
        public DateTime AssignedDate { get; set; }
        [Required]
        public DateTime? UpdatedDate { get; set; }
    }
}
