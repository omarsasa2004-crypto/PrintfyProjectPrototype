using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Quantity_In_Stock { get; set; }
        public decimal Reorder_Threshold { get; set; }
        public decimal Unit_Cost { get; set; }
        public string Supplier_Name { get; set; }
        public DateTime Last_Restocked_At { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }
        public ICollection<ProductMaterialRequirement> MaterialRequirements { get; set; }
        public ICollection<Purchase> Purchases { get; set; }
    }
}
