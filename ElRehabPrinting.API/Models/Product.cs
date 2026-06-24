using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Thumbnail_Price { get; set; }
        public bool Is_Active { get; set; } 
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<ProductMaterialRequirement> MaterialRequirements { get; set; }
        public ICollection<ProductOption> Options { get; set; }
    = new List<ProductOption>();


    }
}
