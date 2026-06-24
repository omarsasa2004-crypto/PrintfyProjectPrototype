using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int Inventory_Item_Id { get; set; }
        public decimal Quantity_Purchased { get; set; }
        public decimal Total_Cost { get; set; }
        public decimal Unit_Cost { get; set; }
        public string Supplier_Name { get; set; }
        public DateTime Purchased_Date { get; set; }
        public string Notes { get; set; }
        public DateTime Created_At { get; set; }
        public string Invoice_Number { get; set; }
        public int Recorder_By { get; set; }
        public User RecordedByUser { get; set; }
        public InventoryItem InventoryItem { get; set; }
    }
}
