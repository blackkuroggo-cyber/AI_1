using System.ComponentModel.DataAnnotations;

namespace Leafy.Models
{
    public class VariantAttribute
    {
        [Key]
        public int AttributeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // e.g. size, color

        [Required]
        [MaxLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;

        // Navigation properties
        public virtual ICollection<VariantAttributeValue> VariantAttributeValues { get; set; } = new List<VariantAttributeValue>();
        public virtual ICollection<ProductVariantValue> ProductVariantValues { get; set; } = new List<ProductVariantValue>();
    }
}
