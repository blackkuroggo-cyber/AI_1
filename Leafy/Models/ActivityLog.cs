using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class ActivityLog
    {
        [Key]
        public long ActivityLogId { get; set; }

        [Required]
        public string AdminId { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty; // Create|Update|Delete|...

        [MaxLength(100)]
        public string? EntityName { get; set; } // tên bảng/entity

        public int? EntityId { get; set; }

        public string? OldValue { get; set; } // JSON

        public string? NewValue { get; set; } // JSON

        [MaxLength(45)]
        public string? IpAddress { get; set; } // IPv4 & IPv6

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("AdminId")]
        public virtual ApplicationUser? User { get; set; }
    }
}
