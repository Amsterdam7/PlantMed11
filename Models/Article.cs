using System.ComponentModel.DataAnnotations;

namespace PlantMed.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Article Type")]
        public string ArticleType { get; set; } = "News";

        [StringLength(100)]
        public string Author { get; set; } = "PlantMed Team";

        public string? ImagePath { get; set; }
        public bool IsPublished { get; set; } = true;

        [Display(Name = "Published At")]
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    }
}
