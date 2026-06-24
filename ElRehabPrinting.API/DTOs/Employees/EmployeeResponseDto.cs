namespace ElRehabPrinting.API.DTOs.Employees
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string National_Id { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Role { get; set; }   = string.Empty;
        public string Phone { get; set; }  = string.Empty;
        public string Address { get; set; }= string.Empty;
        public DateOnly HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserEmail { get; set; } = string.Empty;

    }
}
