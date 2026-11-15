using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public static class CourseCategorySeeder
    {
        private sealed record CategorySeed(string Name, int Order, string[] CourseTitles);

        private static readonly IReadOnlyList<CategorySeed> Seeds = new List<CategorySeed>
        {
            new("Arabic Language", 1, new[] { "Modern Standard Arabic Foundations" }),
            new("Spoken Dialects", 2, new[] { "Egyptian Arabic 101: First Conversations" }),
            new("Workplace Arabic", 3, new[] { "Arabic for Work: Meetings and Emails" }),
            new("Culture & Vocabulary", 4, new[] { "Ramadan and Culture Vocabulary" }),
            new("Programming & Development", 5, new[] { "Frontend" }),
            new("Exam Preparation", 6, Array.Empty<string>())
        };

        public static async Task<int> SeedAsync(
            LmsDbContext context,
            CancellationToken cancellationToken)
        {
            var rows = 0;

            foreach (var seed in Seeds)
            {
                var category = await context.CourseCategories
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(item => item.Name == seed.Name, cancellationToken);

                if (category is null)
                {
                    category = CourseCategory.Create(seed.Name, seed.Order);
                    await context.CourseCategories.AddAsync(category, cancellationToken);
                    rows += await context.SaveChangesAsync(cancellationToken);
                }
                else if (category.IsDeleted)
                {
                    category.Active();
                    rows += await context.SaveChangesAsync(cancellationToken);
                }

                rows += await AssignCoursesAsync(
                    context, category.Id, seed.CourseTitles, cancellationToken);
            }

            return rows;
        }

        public static async Task<Guid?> ResolveCategoryIdAsync(
            LmsDbContext context,
            string courseTitle,
            CancellationToken cancellationToken)
        {
            var seed = Seeds.FirstOrDefault(item => item.CourseTitles.Contains(courseTitle));

            if (seed is null)
            {
                return null;
            }

            return await context.CourseCategories
                .Where(item => item.Name == seed.Name)
                .Select(item => (Guid?)item.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static async Task<int> AssignCoursesAsync(
            LmsDbContext context,
            Guid categoryId,
            string[] courseTitles,
            CancellationToken cancellationToken)
        {
            if (courseTitles.Length == 0)
            {
                return 0;
            }

            var unclassified = await context.Courses
                .Where(course => courseTitles.Contains(course.Title) && course.CategoryId == null)
                .ToListAsync(cancellationToken);

            if (unclassified.Count == 0)
            {
                return 0;
            }

            foreach (var course in unclassified)
            {
                course.AssignCategory(categoryId);
            }

            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
