using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int? AddressId { get; set; }

        public int? CouponId { get; set; }

        public int? PromotionId { get; set; }

        [Required]
        [MaxLength(20)]
        public string OrderCode { get; set; } = string.Empty; // VD: ORD-20240001

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal TotalAmount { get; set; } // tổng trước giảm (VND)

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal ShippingFee { get; set; } = 0;

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal FinalAmount { get; private set; }

        [Required]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } = string.Empty; // snapshot địa chỉ lúc đặt

        [Required]
        [MaxLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string ReceiverName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending|Confirmed|Shipping|Delivered|Cancelled

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "COD"; // COD|VNPay|MoMo|ZaloPay

        [Required]
        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid|Paid|Refunded

        [MaxLength(100)]
        public string? ShippingProvider { get; set; } // GHN|GHTK|VNPost

        [MaxLength(50)]
        public string? ShippingCode { get; set; } // mã vận đơn

        [MaxLength(500)]
        public string? Note { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey("AddressId")]
        public virtual UserAddress? UserAddress { get; set; }

        [ForeignKey("CouponId")]
        public virtual Coupon? Coupon { get; set; }

        [ForeignKey("PromotionId")]
        public virtual Promotion? Promotion { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();
        public virtual ICollection<StockLog> StockLogs { get; set; } = new List<StockLog>();
    }
}
