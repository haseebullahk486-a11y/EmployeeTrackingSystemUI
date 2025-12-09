namespace EmployeeTrackingSystemUI.Models
{
    public class DashboardEmpDto
    {
        public int TotalEmployeesCount { get; set; }


        public int PresentTodayCount { get; set; }


        public int PendingTasksCount { get; set; }


        public int CompletedTasksCount { get; set; }
        public int InProgressCount { get; set; }
    }
}
