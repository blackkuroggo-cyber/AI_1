using System.ComponentModel.DataAnnotations;

namespace Leafy.Models
{
    public class Tag
    {
        [Key]
        public int TagId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(60)]
        public string Slug { get; set; } = string.Empty;

        [MaxLength(7)]
        public string? Color { get; set; } // #RRGGBB

        // Navigation property
        public virtual ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    }
}
