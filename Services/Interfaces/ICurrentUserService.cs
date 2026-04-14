namespace PlantMed.Services.Interfaces
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? FullName { get; }
        string? Email { get; }
        bool IsAuthenticated { get; }
        bool IsAdmin { get; }
    }
}