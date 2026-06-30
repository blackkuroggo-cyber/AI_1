using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Method { get; set; } = string.Empty; // COD|VNPay|MoMo|ZaloPay

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // Pending|Success|Failed|Refunded

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal Amount { get; set; }

        [MaxLength(100)]
        public string? TransactionId { get; set; }

        public string? GatewayResponse { get; set; }

        public DateTime? PaidAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }
    }
}
