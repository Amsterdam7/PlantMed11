namespace PlantMed.Services.Interfaces
{
    public interface ICommentService
    {
        Task<CommentServiceResult> CreateAsync(int plantId, int userId, string content);
        Task<CommentServiceResult> DeleteAsync(int commentId, int currentUserId, bool isAdmin);
    }
}