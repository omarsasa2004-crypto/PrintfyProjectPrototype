using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class ProductMaterialRequirement
    {
        public int Id { get; set; }
        public int Product_Id { get; set; }
        public int Inventory_Item_Id { get; set; }
        public decimal Quantity_Per_Unit { get; set; }
        public string  Notes { get; set; }
        public Product Product { get; set; }
        public InventoryItem InventoryItem { get; set; }

    }
}
