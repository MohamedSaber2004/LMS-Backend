using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public static class SubscriptionPlanSeeder
    {
        private sealed record PlanSeed(
            string CategoryName,
            string PlanName,
            string Description,
            decimal Price,
            int DurationDays,
            bool IncludesBooks,
            bool IncludesQuizzes,
            bool IncludesAiAgent,
            int DeviceLimit);

        private static readonly IReadOnlyList<PlanSeed> Seeds = new List<PlanSeed>
        {
            new(
                "Arabic Language",
                "Arabic Language Monthly Plan",
                "Full access to Arabic language foundational courses, study books, quizzes, and AI tutor for 30 days.",
                29.99m,
                30,
                true,
                true,
                true,
                2),
            new(
                "Spoken Dialects",
                "Spoken Dialects Monthly Plan",
                "Access to conversational dialect courses, audio/video lessons, study guides, and quizzes for 30 days.",
                24.99m,
                30,
                true,
                true,
                true,
                2),
            new(
                "Workplace Arabic",
                "Workplace Arabic Monthly Plan",
                "Master professional business Arabic, formal emails, and workplace conversations with full access for 30 days.",
                34.99m,
                30,
                true,
                true,
                true,
                2),
            new(
                "Culture & Vocabulary",
                "Culture & Vocabulary Monthly Plan",
                "Explore cultural topics, seasonal expressions, and enriched vocabulary modules with books and quizzes for 30 days.",
                19.99m,
                30,
                true,
                true,
                false,
                2),
            new(
                "Programming & Development",
                "Programming & Development Monthly Plan",
                "Complete access to software development courses including Frontend, practical projects, quizzes, and study material.",
                39.99m,
                30,
                true,
                true,
                true,
                3),
            new(
                "Exam Preparation",
                "Exam Preparation Monthly Plan",
                "Targeted exam preparation courses, mock tests, revision books, and AI assistant for 30 days.",
                49.99m,
                30,
                true,
                true,
                true,
                2)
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
                    .FirstOrDefaultAsync(c => c.Name == seed.CategoryName && !c.IsDeleted, cancellationToken);

                if (category is null)
                {
                    continue;
                }

                var existingPlan = await context.SubscriptionPlans
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(p => p.CategoryId == category.Id, cancellationToken);

                if (existingPlan is null)
                {
                    var plan = SubscriptionPlan.Create(
                        seed.PlanName,
                        category.Id,
                        seed.Description,
                        seed.Price,
                        seed.DurationDays,
                        seed.IncludesBooks,
                        seed.IncludesQuizzes,
                        seed.IncludesAiAgent,
                        seed.DeviceLimit);

                    await context.SubscriptionPlans.AddAsync(plan, cancellationToken);
                    rows += await context.SaveChangesAsync(cancellationToken);
                }
                else if (existingPlan.IsDeleted)
                {
                    existingPlan.Active();
                    rows += await context.SaveChangesAsync(cancellationToken);
                }
            }

            return rows;
        }
    }
}
