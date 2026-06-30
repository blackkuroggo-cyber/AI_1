using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class StockLog
    {
        [Key]
        public int StockLogId { get; set; }

        [Required]
        public int VariantId { get; set; }

        public int? SupplierId { get; set; }

        [Required]
        public int DepotId { get; set; }

        public int? OrderId { get; set; }

        public string? CreatedBy { get; set; }

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // Import|Export|Adjust

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int QuantityBefore { get; set; }

        [Required]
        public int QuantityAfter { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("VariantId")]
        public virtual ProductVariant? ProductVariant { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey("DepotId")]
        public virtual Depot? Depot { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual ApplicationUser? User { get; set; }
    }
}
