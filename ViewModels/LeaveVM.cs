namespace LeaveManagementSystem.ViewModels
{
    public class LeaveVM
    {
        public int LeaveId { get; set; }

        public string EmployeeName { get; set; }

        public string LeaveType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; }
    }
}
