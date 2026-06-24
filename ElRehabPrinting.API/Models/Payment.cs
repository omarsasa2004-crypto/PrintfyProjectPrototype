using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int Order_Id  { get; set; }
        public int User_Id { get; set; }
        public decimal Amount { get; set; }
        public string Payment_Method { get; set; }
        public string Payment_Status { get; set; }
        public string Transaction_Reference { get; set; }
        public DateTime Paid_At { get; set; }
        public string Failure_Reason { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }
        public User User { get; set; }
        public Order Order { get; set; }
    }
}
