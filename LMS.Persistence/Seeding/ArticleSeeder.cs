using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public static class ArticleSeeder
    {
        public static async Task<int> SeedAsync(
            LmsDbContext context,
            CancellationToken cancellationToken = default)
        {
            var rows = 0;

            if (!await context.ArticleCategories.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                var categories = new[]
                {
                    ArticleCategory.Create("Study Tips", "Practical strategies for effective learning.", true),
                    ArticleCategory.Create("Platform Updates", "Latest features and announcements.", true)
                };

                await context.ArticleCategories.AddRangeAsync(categories, cancellationToken);
                rows += await context.SaveChangesAsync(cancellationToken);
            }

            if (!await context.Articles.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                var firstCategory = await context.ArticleCategories
                    .IgnoreQueryFilters()
                    .OrderBy(c => c.Name)
                    .FirstOrDefaultAsync(cancellationToken);

                if (firstCategory is not null)
                {
                    var articles = new[]
                    {
                        Article.Create(
                            title: "5 Proven Tips to Stay Consistent with Online Learning",
                            summary: "Discover simple daily habits that help you stay motivated and finish your courses.",
                            content: "Consistency is the key to mastering any new skill. Set a fixed schedule, break goals into small milestones, and book regular live sessions with your instructor.",
                            coverImageUrl: "https://cdn.example.com/images/article-1.jpg",
                            authorName: "LMS Editorial Team",
                            categoryId: firstCategory.Id,
                            isPublished: true,
                            metaTitle: "5 Proven Tips for Online Learning Consistency",
                            metaDescription: "Learn 5 practical tips to stay consistent and motivated in your online learning journey.",
                            metaKeywords: new[] { "study tips", "online learning", "consistency" }),
                        Article.Create(
                            title: "How 1-on-1 Live Sessions Accelerate Your Progress",
                            summary: "Why personalized feedback from an expert instructor makes all the difference.",
                            content: "Live 1-on-1 sessions give you immediate feedback, tailored pacing, and accountability that pre-recorded videos alone cannot match.",
                            coverImageUrl: "https://cdn.example.com/images/article-2.jpg",
                            authorName: "LMS Editorial Team",
                            categoryId: firstCategory.Id,
                            isPublished: true,
                            metaTitle: "Benefits of 1-on-1 Live Sessions",
                            metaDescription: "Explore how live 1-on-1 tutoring accelerates skill mastery.",
                            metaKeywords: new[] { "1-on-1", "live sessions", "tutoring" })
                    };

                    await context.Articles.AddRangeAsync(articles, cancellationToken);
                    rows += await context.SaveChangesAsync(cancellationToken);
                }
            }

            return rows;
        }
    }
}
