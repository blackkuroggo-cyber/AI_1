using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Leafy.Models
{
    public class PlantDetail
    {
        [Key]
        public int PlantDetailId { get; set; }

        [Required]
        public int ProductId { get; set; }

        // Biological properties
        [MaxLength(100)]
        public string? LightRequirement { get; set; }

        [MaxLength(100)]
        public string? WaterFrequency { get; set; }

        [MaxLength(100)]
        public string? SoilType { get; set; }

        [MaxLength(50)]
        public string? HumidityLevel { get; set; }

        [MaxLength(50)]
        public string? Temperature { get; set; }

        [MaxLength(100)]
        public string? FertilizerType { get; set; }

        [MaxLength(100)]
        public string? FertilizerFreq { get; set; }

        public bool IsToxic { get; set; } = false;

        public bool IsPetFriendly { get; set; } = true;

        // Origin properties
        [MaxLength(200)]
        public string? NativeName { get; set; }

        [MaxLength(200)]
        public string? ScientificName { get; set; }

        [MaxLength(100)]
        public string? Family { get; set; }

        [MaxLength(100)]
        public string? Origin { get; set; }

        [MaxLength(100)]
        public string? GrowingSeason { get; set; }

        [MaxLength(100)]
        public string? FloweringSeason { get; set; }

        [MaxLength(50)]
        public string? Lifespan { get; set; }

        [MaxLength(50)]
        public string? GrowthRate { get; set; } // Slow|Medium|Fast

        // Dimension properties
        [Column(TypeName = "decimal(5,1)")]
        public decimal? HeightMin { get; set; }

        [Column(TypeName = "decimal(5,1)")]
        public decimal? HeightMax { get; set; }

        [Column(TypeName = "decimal(5,1)")]
        public decimal? PotDiameter { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? WeightKg { get; set; }

        [MaxLength(100)]
        public string? PotMaterial { get; set; }

        [MaxLength(50)]
        public string? PotColor { get; set; }

        // Navigation properties
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
