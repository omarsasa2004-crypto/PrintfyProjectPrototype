using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Attendance
    {
        public int  Id { get; set; }
        public int Employee_Id { get; set; }
        public DateOnly Attendance_Date { get; set; }
        public DateTime Check_In_Time { get; set; }
        public DateTime? Check_Out_Time { get; set; }
        public string Notes { get; set; }
         public DateTime Created_At { get; set; }
        public Employee Employee { get; set; }

    }
}
