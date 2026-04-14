using System.ComponentModel.DataAnnotations;

namespace PlantMed.Models
{
    public class Plant
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string PlantName { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string ScientificName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Family { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string MedicinalUses { get; set; } = string.Empty;

        public string? PreparationMethod { get; set; }
        public string? CultivationTips { get; set; }
        public string? HarvestingGuide { get; set; }
        public string? EthicalSourcingInfo { get; set; }
        public string? ImagePath { get; set; }

        public bool IsPublished { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<PlantCategory> PlantCategories { get; set; } = new List<PlantCategory>();
    }
}