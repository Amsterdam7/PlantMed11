namespace PlantMed.Models.ViewModels.ServiceResults
{
    public class ArticleServiceResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public static ArticleServiceResult Ok() => new() { Success = true };

        public static ArticleServiceResult Fail(string errorMessage) =>
            new() { Success = false, ErrorMessage = errorMessage };
    }
}