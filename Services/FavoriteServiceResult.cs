namespace PlantMed.Services
{
    public class FavoriteServiceResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }

        public static FavoriteServiceResult Ok(string? message = null) => new()
        {
            Success = true,
            Message = message
        };

        public static FavoriteServiceResult Fail(string message) => new()
        {
            Success = false,
            Message = message
        };
    }
}