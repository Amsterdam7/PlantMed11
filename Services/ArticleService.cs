using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Models.ViewModels.ServiceResults;
using PlantMed.Services.Interfaces;

namespace PlantMed.Services
{
    public class ArticleService : IArticleService
    {
        private readonly AppDbContext _context;
        private readonly FileUploadService _fileUploadService;
        private readonly ActivityLogService _activityLogService;

        public ArticleService(
            AppDbContext context,
            FileUploadService fileUploadService,
            ActivityLogService activityLogService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
            _activityLogService = activityLogService;
        }

        public async Task<IEnumerable<Article>> GetAllAsync(string? search)
        {
            var query = _context.Articles
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    (!string.IsNullOrEmpty(a.Title) && a.Title.Contains(search)) ||
                    (!string.IsNullOrEmpty(a.Content) && a.Content.Contains(search)) ||
                    (!string.IsNullOrEmpty(a.ArticleType) && a.ArticleType.Contains(search)));
            }

            return await query
                .OrderByDescending(a => a.PublishedAt)
                .ToListAsync();
        }

        public async Task<Article?> GetByIdAsync(int id)
        {
            return await _context.Articles
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<ArticleServiceResult> CreateAsync(Article model, IFormFile? imageFile, int? currentUserId)
        {
            if (imageFile != null)
            {
                var uploadResult = await _fileUploadService.SaveImageAsync(imageFile, "articles");
                if (!uploadResult.Success)
                    return ArticleServiceResult.Fail(uploadResult.ErrorMessage ?? "Image upload failed.");

                model.ImagePath = uploadResult.FilePath;
            }

            if (model.PublishedAt == default)
                model.PublishedAt = DateTime.UtcNow;

            _context.Articles.Add(model);
            await _context.SaveChangesAsync();

            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Create Article",
                    $"Article '{model.Title}' was created.");
            }

            return ArticleServiceResult.Ok();
        }

        public async Task<ArticleServiceResult> UpdateAsync(int id, Article model, IFormFile? imageFile, int? currentUserId)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return ArticleServiceResult.Fail("Article not found.");

            article.Title = model.Title;
            article.Content = model.Content;
            article.ArticleType = model.ArticleType;
            article.Author = model.Author;
            article.IsPublished = model.IsPublished;
            article.PublishedAt = model.PublishedAt;

            if (imageFile != null)
            {
                var oldImagePath = article.ImagePath;

                var uploadResult = await _fileUploadService.SaveImageAsync(imageFile, "articles");
                if (!uploadResult.Success)
                    return ArticleServiceResult.Fail(uploadResult.ErrorMessage ?? "Image upload failed.");

                article.ImagePath = uploadResult.FilePath;
                _fileUploadService.DeleteFile(oldImagePath);
            }

            await _context.SaveChangesAsync();

            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Edit Article",
                    $"Article '{article.Title}' was updated.");
            }

            return ArticleServiceResult.Ok();
        }

        public async Task<ArticleServiceResult> DeleteAsync(int id, int? currentUserId)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return ArticleServiceResult.Fail("Article not found.");

            var title = article.Title;

            _fileUploadService.DeleteFile(article.ImagePath);

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Delete Article",
                    $"Article '{title}' was deleted.");
            }

            return ArticleServiceResult.Ok();
        }
    }
}