namespace ElRehabPrinting.API.DTOs.Employees
{
    public class CreateEmployeeDto
    {
        public int UserId { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Phone {  get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateOnly HireDate { get; set; }
        public decimal Salary { get; set; }

    }
}
