using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public int Product_Id { get; set; }
        public decimal Total_Price { get; set; }
        public int Quantity { get; set; }
        public string Notes { get; set; }
        public string Order_Status { get; set; }
        public int? Approved_By { get; set; }
        public DateTime Approved_At { get; set; }
        public string Rejection_Reason { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }
        public User User { get; set; }  
        public User? Approver { get; set; }  
        public Product Product { get; set; }
        public ICollection<OrderOption> OrderOptions { get; set; }
        public DesignFile DesignFile { get; set; }
        public ProductionJob ProductionJob { get; set; }
        public Payment Payment { get; set; }

    }
}
