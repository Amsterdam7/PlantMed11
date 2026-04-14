
using Microsoft.EntityFrameworkCore;
using PlantMed.Models;

namespace PlantMed.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
        public DbSet<Plant> Plants => Set<Plant>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<PlantCategory> PlantCategories => Set<PlantCategory>();
        public DbSet<Article> Articles => Set<Article>();
        public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
        public DbSet<Favorite> Favorites => Set<Favorite>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<PlantCategory>()
                .HasKey(pc => new { pc.PlantId, pc.CategoryId });

            modelBuilder.Entity<PlantCategory>()
                .HasOne(pc => pc.Plant)
                .WithMany(p => p.PlantCategories)
                .HasForeignKey(pc => pc.PlantId);

            modelBuilder.Entity<PlantCategory>()
                .HasOne(pc => pc.Category)
                .WithMany(c => c.PlantCategories)
                .HasForeignKey(pc => pc.CategoryId);

            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.PlantId })
                .IsUnique();

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Plant)
                .WithMany()
                .HasForeignKey(f => f.PlantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
