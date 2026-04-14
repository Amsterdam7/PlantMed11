namespace PlantMed.Models
{
    public class PlantCategory
    {
        public int PlantId { get; set; }
        public Plant Plant { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
