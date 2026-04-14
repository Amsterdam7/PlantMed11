
namespace PlantMed.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public int PlantId { get; set; }
        public Plant Plant { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
