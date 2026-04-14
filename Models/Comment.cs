namespace PlantMed.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int PlantId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Plant? Plant { get; set; }
        public ApplicationUser? User { get; set; }
    }
}