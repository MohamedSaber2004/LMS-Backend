using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public static class AboutUsSeeder
    {
        public static async Task<int> SeedAsync(
            LmsDbContext context,
            CancellationToken cancellationToken = default)
        {
            if (await context.AboutUs.IgnoreQueryFilters().AnyAsync(cancellationToken))
                return 0;

            var aboutUs = AboutUs.Create(
                title: "About Our Learning Platform",
                shortDescription: "Empowering learners worldwide with live 1-on-1 sessions, structured courses, and expert instructors.",
                content: "Our platform connects motivated learners with certified instructors for personalized 1-on-1 lessons, interactive group sessions, and self-paced courses designed to achieve real-world mastery.",
                vision: "To make high-quality personalized education accessible to everyone, everywhere.",
                mission: "Providing an intuitive, engaging, and flexible learning ecosystem backed by top educators.",
                imageUrl: "https://cdn.example.com/images/about-us.jpg",
                metaTitle: "About Us | LMS Platform",
                metaDescription: "Learn more about our mission, vision, and how our LMS platform helps learners succeed.",
                metaKeywords: new[] { "LMS", "online learning", "about us", "1-on-1 tutoring" },
                ogImageUrl: "https://cdn.example.com/images/about-us-og.jpg");

            await context.AboutUs.AddAsync(aboutUs, cancellationToken);
            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
