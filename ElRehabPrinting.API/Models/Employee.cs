using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public string Name { get; set; }
        public string National_Id { get; set; }
        public string Gender { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateOnly Hire_Date { get; set; }
        public decimal Salary { get; set; }
        public bool Is_Active { get; set; }
        public DateTime  Created_At { get; set; }
        public User User { get; set; }  
        public ICollection<Attendance> Attendances { get; set; }
    }
}
