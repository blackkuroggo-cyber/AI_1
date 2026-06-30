using System.ComponentModel.DataAnnotations;

namespace Leafy.Models
{
    public class Depot
    {
        [Key]
        public int DepotId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(15)]
        public string? PhoneNumber { get; set; }

        [MaxLength(200)]
        public string? ManagerName { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<DepotStock> DepotStocks { get; set; } = new List<DepotStock>();
        public virtual ICollection<StockLog> StockLogs { get; set; } = new List<StockLog>();
    }
}
