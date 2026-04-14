using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlantMed.Models;

namespace PlantMed.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            var hasher = new PasswordHasher<ApplicationUser>();

            if (!await context.Users.AnyAsync())
            {
                var admin = new ApplicationUser
                {
                    FullName = "PlantMed Administrator",
                    Email = "admin@plantmed.local",
                    Role = "Admin"
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

                var user = new ApplicationUser
                {
                    FullName = "Demo User",
                    Email = "user@plantmed.local",
                    Role = "User"
                };
                user.PasswordHash = hasher.HashPassword(user, "User123!");

                context.Users.AddRange(admin, user);
            }

            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "Herbal Medicine" },
                    new Category { Name = "Cultivation" },
                    new Category { Name = "Respiratory Care" },
                    new Category { Name = "Digestive Health" }
                );
            }

            if (!await context.Plants.AnyAsync())
            {
                context.Plants.AddRange(
                    new Plant
                    {
                        PlantName = "Lagundi",
                        ScientificName = "Vitex negundo",
                        Family = "Lamiaceae",
                        Description = "A medicinal shrub commonly used in traditional herbal preparations.",
                        MedicinalUses = "Traditionally used to help relieve cough and mild respiratory discomfort.",
                        PreparationMethod = "Leaves may be boiled and prepared as herbal tea according to proper guidance.",
                        CultivationTips = "Thrives in sunny areas with well-drained soil.",
                        HarvestingGuide = "Harvest mature leaves only and avoid overharvesting.",
                        EthicalSourcingInfo = "Source responsibly and respect local biodiversity.",
                        IsPublished = true
                    },
                    new Plant
                    {
                        PlantName = "Sambong",
                        ScientificName = "Blumea balsamifera",
                        Family = "Asteraceae",
                        Description = "An aromatic medicinal plant used in local herbal traditions.",
                        MedicinalUses = "Often associated with urinary and wellness support in traditional practice.",
                        PreparationMethod = "Prepared carefully as guided by herbal references.",
                        CultivationTips = "Grow in warm climates with enough sunlight.",
                        HarvestingGuide = "Harvest leaves during healthy growth.",
                        EthicalSourcingInfo = "Use sustainable cultivation whenever possible.",
                        IsPublished = true
                    }
                );
            }

            if (!await context.Articles.AnyAsync())
            {
                context.Articles.AddRange(
                    new Article
                    {
                        Title = "Responsible Harvesting of Medicinal Plants",
                        Content = "Responsible harvesting helps preserve plant populations and ecosystems while supporting long-term community use.",
                        ArticleType = "Guide",
                        Author = "PlantMed Team",
                        IsPublished = true
                    },
                    new Article
                    {
                        Title = "Introduction to Phytotherapy",
                        Content = "Phytotherapy refers to the use of plants and plant-derived materials in traditional and evidence-based wellness contexts.",
                        ArticleType = "Study",
                        Author = "PlantMed Team",
                        IsPublished = true
                    }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}