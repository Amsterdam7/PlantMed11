namespace PlantMed.Services
{
    public class PlantServiceResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public static PlantServiceResult Ok() => new() { Success = true };

        public static PlantServiceResult Fail(string errorMessage) => new()
        {
            Success = false,
            ErrorMessage = errorMessage
        };
    }
}