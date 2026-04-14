using System.ComponentModel.DataAnnotations;

namespace PlantMed.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = string.Empty;

        public ICollection<PlantCategory> PlantCategories { get; set; } = new List<PlantCategory>();
    }
}
