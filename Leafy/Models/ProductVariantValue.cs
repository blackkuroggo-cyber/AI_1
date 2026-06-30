using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class ProductVariantValue
    {
        [Key]
        public int VariantValueId { get; set; }

        [Required]
        public int VariantId { get; set; }

        [Required]
        public int AttributeId { get; set; }

        [Required]
        public int ValueId { get; set; }

        // Navigation properties
        [ForeignKey("VariantId")]
        public virtual ProductVariant? ProductVariant { get; set; }

        [ForeignKey("AttributeId")]
        public virtual VariantAttribute? VariantAttribute { get; set; }

        [ForeignKey("ValueId")]
        public virtual VariantAttributeValue? VariantAttributeValue { get; set; }
    }
}
