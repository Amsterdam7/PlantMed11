using PlantMed.Models;

namespace PlantMed.Services
{
    public class AdminUserServiceResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public ApplicationUser? User { get; set; }

        public static AdminUserServiceResult Ok(ApplicationUser? user = null) => new()
        {
            Success = true,
            User = user
        };

        public static AdminUserServiceResult Fail(string errorMessage) => new()
        {
            Success = false,
            ErrorMessage = errorMessage
        };
    }
}