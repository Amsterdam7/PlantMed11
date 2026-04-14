namespace PlantMed.Services
{
    public class CommentServiceResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public int? PlantId { get; set; }

        public static CommentServiceResult Ok(int? plantId = null) => new()
        {
            Success = true,
            PlantId = plantId
        };

        public static CommentServiceResult Fail(string errorMessage, int? plantId = null) => new()
        {
            Success = false,
            ErrorMessage = errorMessage,
            PlantId = plantId
        };
    }
}