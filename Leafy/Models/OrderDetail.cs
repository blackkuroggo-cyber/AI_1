using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int VariantId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal UnitPrice { get; set; } // snapshot giá lúc mua

        [Column(TypeName = "decimal(18,0)")]
        public decimal? DiscountPrice { get; set; } // snapshot giá giảm

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal SubTotal { get; private set; }

        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [ForeignKey("VariantId")]
        public virtual ProductVariant? ProductVariant { get; set; }

        public virtual Review? Review { get; set; }
    }
}
