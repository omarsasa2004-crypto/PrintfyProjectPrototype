using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElRehabPrinting.API.Models
{
    public class ProductOption
    {
        [Key]
        public int Id { get; set; }

        // FIX (Phase 1f): added FK to Product. Without this, ProductService
        // cannot filter options by product for price preview or catalog display.
        public int Product_Id { get; set; }
        public Product Product { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Group_Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Option_Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(12,2)")]
        public decimal Price_Modifier { get; set; }

        public bool Is_Active { get; set; } = true;

        public int Sort_Order { get; set; }

        public DateTime Created_At { get; set; }

        public ICollection<OrderOption> OrderOptions { get; set; } = new List<OrderOption>();
    }
}