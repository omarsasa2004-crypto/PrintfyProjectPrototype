namespace ElRehabPrinting.API.DTOs.Attendance
{
    public class CheckInDto
    {
        public int EmployeeId { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
