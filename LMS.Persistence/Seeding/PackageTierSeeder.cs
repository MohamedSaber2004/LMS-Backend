using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public class PackageTierSeeder
    {
        public static async Task SeedPackageTiersAsync(LmsDbContext context)
        {
            foreach (var seed in GetTiers())
            {
                var alreadySeeded = await context.PackageTiers
                    .IgnoreQueryFilters()
                    .AnyAsync(tier => tier.Type == seed.Type && tier.TotalHours == seed.TotalHours);

                if (alreadySeeded)
                {
                    continue;
                }

                await context.PackageTiers.AddAsync(seed);
            }

            await context.SaveChangesAsync();
            await SeedPackageTierInstructorsAsync(context);
        }

        private static async Task SeedPackageTierInstructorsAsync(LmsDbContext context)
        {
            var tiers = await context.PackageTiers
                .AsNoTracking()
                .Select(t => t.Id)
                .ToListAsync();

            var instructors = await context.Instructors
                .AsNoTracking()
                .Select(i => i.Id)
                .ToListAsync();

            if (tiers.Count == 0 || instructors.Count == 0)
            {
                return;
            }

            var existingPairs = await context.PackageTierInstructors
                .IgnoreQueryFilters()
                .Select(pti => new { pti.PackageTierId, pti.InstructorId })
                .ToListAsync();

            var existingSet = existingPairs
                .Select(p => (p.PackageTierId, p.InstructorId))
                .ToHashSet();

            var newLinks = new List<PackageTierInstructor>();
            foreach (var tierId in tiers)
            {
                foreach (var instructorId in instructors)
                {
                    if (existingSet.Contains((tierId, instructorId)))
                    {
                        continue;
                    }

                    newLinks.Add(PackageTierInstructor.Create(tierId, instructorId));
                }
            }

            if (newLinks.Count > 0)
            {
                await context.PackageTierInstructors.AddRangeAsync(newLinks);
                await context.SaveChangesAsync();
            }
        }

        private static IReadOnlyList<PackageTier> GetTiers() => new List<PackageTier>
        {
            PackageTier.Create(
                "4 Academic Hours Package",
                4.0m,
                "Book up to 4 full sessions (50 min) or 8 half sessions (25 min), with complete scheduling flexibility.",
                SessionType.OneToOne,
                20m,
                80m),
            PackageTier.Create(
                "8 Academic Hours Package",
                8.0m,
                "Book up to 8 full sessions (50 min) or 16 half sessions (25 min) with your chosen instructor.",
                SessionType.OneToOne,
                18m,
                144m),
            PackageTier.Create(
                "12 Academic Hours Package",
                12.0m,
                "Book up to 12 full sessions (50 min) or 24 half sessions (25 min) for steady learning progress.",
                SessionType.OneToOne,
                16m,
                192m),
            PackageTier.Create(
                "16 Academic Hours Package",
                16.0m,
                "Best value package for long-term commitment and comprehensive learning.",
                SessionType.OneToOne,
                15m,
                240m)
        };
    }
}
