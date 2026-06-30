using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class DepotStock
    {
        [Key]
        public int DepotStockId { get; set; }

        [Required]
        public int DepotId { get; set; }

        [Required]
        public int VariantId { get; set; }

        public int StockQuantity { get; set; } = 0;

        public int ReservedQty { get; set; } = 0;

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int AvailableQty { get; private set; }

        public int MinStockAlert { get; set; } = 5;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("DepotId")]
        public virtual Depot? Depot { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariant? ProductVariant { get; set; }
    }
}
