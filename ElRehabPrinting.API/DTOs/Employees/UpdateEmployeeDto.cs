namespace ElRehabPrinting.API.DTOs.Employees
{
    public class UpdateEmployeeDto
    {
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty ;
        public decimal Salary { get; set; }
    }
}
