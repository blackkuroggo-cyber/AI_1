using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class VariantAttributeValue
    {
        [Key]
        public int ValueId { get; set; }

        [Required]
        public int AttributeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Value { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DisplayValue { get; set; } = string.Empty;

        [MaxLength(7)]
        public string? ColorHex { get; set; } // #RRGGBB

        public int DisplayOrder { get; set; } = 0;

        // Navigation properties
        [ForeignKey("AttributeId")]
        public virtual VariantAttribute? VariantAttribute { get; set; }

        public virtual ICollection<ProductVariantValue> ProductVariantValues { get; set; } = new List<ProductVariantValue>();
    }
}
