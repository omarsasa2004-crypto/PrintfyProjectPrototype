namespace ElRehabPrinting.API.DTOs.Attendance
{
    public class AttendanceResponseDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateOnly AttendanceDate { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
        public string Notes { get; set; } = string.Empty ;
        public DateTime CreatedAt { get; set; }
    }
}
