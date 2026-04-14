using PlantMed.Models;

namespace PlantMed.Services
{
    public class ProfileServiceResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public ApplicationUser? User { get; set; }

        public static ProfileServiceResult Ok(ApplicationUser? user = null) => new()
        {
            Success = true,
            User = user
        };

        public static ProfileServiceResult Fail(string errorMessage) => new()
        {
            Success = false,
            ErrorMessage = errorMessage
        };
    }
}