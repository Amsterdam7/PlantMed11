using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Services.Interfaces;

namespace PlantMed.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;

        public CommentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CommentServiceResult> CreateAsync(int plantId, int userId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return CommentServiceResult.Fail("Comment cannot be empty.", plantId);

            var trimmedContent = content.Trim();

            _context.Comments.Add(new Comment
            {
                PlantId = plantId,
                UserId = userId,
                Content = trimmedContent,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return CommentServiceResult.Ok(plantId);
        }

        public async Task<CommentServiceResult> DeleteAsync(int commentId, int currentUserId, bool isAdmin)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment == null)
                return CommentServiceResult.Fail("Comment not found.");

            if (!isAdmin && comment.UserId != currentUserId)
                return CommentServiceResult.Fail("You are not allowed to delete this comment.", comment.PlantId);

            var plantId = comment.PlantId;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return CommentServiceResult.Ok(plantId);
        }
    }
}