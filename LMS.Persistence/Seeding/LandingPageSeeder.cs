using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public static class LandingPageSeeder
    {
        public static async Task<int> SeedAsync(
            LmsDbContext context,
            CancellationToken cancellationToken = default)
        {
            var changes = 0;

            if (!await context.LandingPageHeroes.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                await context.LandingPageHeroes.AddAsync(new LandingPageHero
                {
                    Title = "Master New Skills with Live 1-on-1 Tutoring",
                    Description = "Connect with certified instructors, join interactive courses, and achieve your learning goals at your own pace.",
                    ImageUrl = "https://images.unsplash.com/photo-1522202176988-66273c2fd55f?auto=format&fit=crop&w=1200&q=80"
                }, cancellationToken);
                changes++;
            }

            if (!await context.LandingPageStatistics.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                await context.LandingPageStatistics.AddRangeAsync(new[]
                {
                    new LandingPageStatistic { Label = "Active Learners", Value = "15,000+", Icon = "users", DisplayOrder = 1 },
                    new LandingPageStatistic { Label = "Expert Instructors", Value = "350+", Icon = "award", DisplayOrder = 2 },
                    new LandingPageStatistic { Label = "Completed Sessions", Value = "80,000+", Icon = "video", DisplayOrder = 3 },
                    new LandingPageStatistic { Label = "Average Rating", Value = "4.9/5", Icon = "star", DisplayOrder = 4 }
                }, cancellationToken);
                changes++;
            }

            if (!await context.LandingPageFeatures.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                await context.LandingPageFeatures.AddRangeAsync(new[]
                {
                    new LandingPageFeature { Title = "Live 1-on-1 Sessions", Description = "Personalized lessons tailored to your level and goals.", Icon = "video", DisplayOrder = 1 },
                    new LandingPageFeature { Title = "Certified Instructors", Description = "Learn from vetted, experienced educators worldwide.", Icon = "shield-check", DisplayOrder = 2 },
                    new LandingPageFeature { Title = "Flexible Scheduling", Description = "Book sessions anytime that fits your calendar.", Icon = "calendar", DisplayOrder = 3 },
                    new LandingPageFeature { Title = "Structured Courses", Description = "Follow step-by-step curricula with quizzes and certificates.", Icon = "book-open", DisplayOrder = 4 }
                }, cancellationToken);
                changes++;
            }

            if (!await context.LandingPageHowItWorksSteps.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                await context.LandingPageHowItWorksSteps.AddRangeAsync(new[]
                {
                    new LandingPageHowItWorksStep { StepNumber = 1, Title = "Create Your Account", Description = "Sign up in seconds and tell us your learning goals.", Icon = "user-plus", DisplayOrder = 1 },
                    new LandingPageHowItWorksStep { StepNumber = 2, Title = "Choose an Instructor or Course", Description = "Browse profiles, ratings, and availability to find your match.", Icon = "search", DisplayOrder = 2 },
                    new LandingPageHowItWorksStep { StepNumber = 3, Title = "Start Learning Live", Description = "Join interactive video sessions and track your progress.", Icon = "play-circle", DisplayOrder = 3 }
                }, cancellationToken);
                changes++;
            }

            if (!await context.LandingPageTestimonials.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                await context.LandingPageTestimonials.AddRangeAsync(new[]
                {
                    new LandingPageTestimonial
                    {
                        AuthorName = "Ahmed Hassan",
                        AuthorRole = "Learner",
                        Content = "The 1-on-1 sessions helped me improve my speaking confidence in just a few weeks!",
                        Rating = 5,
                        DisplayOrder = 1,
                        IsApproved = true
                    },
                    new LandingPageTestimonial
                    {
                        AuthorName = "Sara Al-Mansoor",
                        AuthorRole = "Learner",
                        Content = "Very easy to book sessions and the instructors are super supportive and professional.",
                        Rating = 5,
                        DisplayOrder = 2,
                        IsApproved = true
                    },
                    new LandingPageTestimonial
                    {
                        AuthorName = "Omar Khaled",
                        AuthorRole = "Learner",
                        Content = "Structured courses combined with live practice made all the difference for me.",
                        Rating = 5,
                        DisplayOrder = 3,
                        IsApproved = true
                    }
                }, cancellationToken);
                changes++;
            }

            if (!await context.LandingPageFooters.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                await context.LandingPageFooters.AddAsync(new LandingPageFooter
                {
                    TwitterUrl = "https://twitter.com/lmsplatform",
                    SnapchatUrl = "https://www.snapchat.com/add/lmsplatform",
                    TikTokUrl = "https://www.tiktok.com/@lmsplatform",
                    YouTubeUrl = "https://www.youtube.com/@lmsplatform",
                    InstagramUrl = "https://www.instagram.com/lmsplatform",
                    FacebookUrl = "https://www.facebook.com/lmsplatform",
                    CopyrightText = "© 2026 LMS Platform. All rights reserved.",
                    HyperLinks = new List<FooterHyperLink>
                    {
                        new() { Title = "About Us", Url = "/about" },
                        new() { Title = "Privacy Policy", Url = "/privacy-policy" },
                        new() { Title = "Terms of Service", Url = "/terms" }
                    }
                }, cancellationToken);
                changes++;
            }

            if (!await context.LandingPageSectionOrders.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                var sections = new[]
                {
                    "hero", "aboutUs", "statistics", "features", "howItWorks",
                    "featuredCourses", "featuredInstructors", "testimonials", "faqs", "articles", "footer"
                };

                var orderEntities = sections.Select((key, index) => new LandingPageSectionOrder
                {
                    SectionKey = key,
                    DisplayOrder = index + 1,
                    IsVisible = true
                });

                await context.LandingPageSectionOrders.AddRangeAsync(orderEntities, cancellationToken);
                changes++;
            }

            if (changes > 0)
                return await context.SaveChangesAsync(cancellationToken);

            return 0;
        }
    }
}
