using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class OrderOption
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int Option_Id { get; set; }
        public string Option_Name_Snapshot { get; set; }
        public decimal Option_Modifier_Snapshot { get; set; }
        public Order Order { get; set; }
        public ProductOption ProductOption { get; set; }
    }
}
