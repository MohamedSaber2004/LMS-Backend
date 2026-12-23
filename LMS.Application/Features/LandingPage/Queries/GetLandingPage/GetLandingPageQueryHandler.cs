using LMS.Application.Common.Helpers;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.AboutUs.DTOs;
using LMS.Application.Features.Articles.DTOs;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Features.Subscriptions.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LandingPage.Queries.GetLandingPage
{
    public class GetLandingPageQueryHandler : IRequestHandler<GetLandingPageQuery, Result<LandingPageDto>>
    {
        private readonly ILmsDbContext _context;

        public GetLandingPageQueryHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<LandingPageDto>> Handle(GetLandingPageQuery request, CancellationToken cancellationToken)
        {
            var hero = await _context.LandingPageHeroes
                .AsNoTracking()
                .Where(x => x.IsActive)
                .Select(x => new HeroDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    ImageUrl = x.ImageUrl
                })
                .FirstOrDefaultAsync(cancellationToken);

            var aboutUs = await _context.AboutUs
                .AsNoTracking()
                .Select(a => new AboutUsDetailsDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    ShortDescription = a.ShortDescription,
                    Content = a.Content,
                    Vision = a.Vision,
                    Mission = a.Mission,
                    ImageUrl = a.ImageUrl,
                    MetaTitle = a.MetaTitle,
                    MetaDescription = a.MetaDescription,
                    MetaKeywords = a.MetaKeywords,
                    OgImageUrl = a.OgImageUrl
                })
                .FirstOrDefaultAsync(cancellationToken);

            var learnersCount = await _context.Learners.CountAsync(cancellationToken);
            var instructorsCount = await _context.Instructors.CountAsync(cancellationToken);
            var completedSessionsCount = await _context.Sessions
                .CountAsync(s => s.Status == SessionStatus.Completed, cancellationToken);
            var averageRating = await _context.SessionReviews.AnyAsync(cancellationToken)
                ? await _context.SessionReviews.AverageAsync(r => (double)r.Rating, cancellationToken)
                : 0.0;

            var statistics = new List<StatisticDto>
            {
                new StatisticDto
                {
                    Label = "Active Learners",
                    Value = learnersCount.ToString("N0"),
                    Icon = "users",
                    DisplayOrder = 1
                },
                new StatisticDto
                {
                    Label = "Expert Instructors",
                    Value = instructorsCount.ToString("N0"),
                    Icon = "award",
                    DisplayOrder = 2
                },
                new StatisticDto
                {
                    Label = "Completed Sessions",
                    Value = completedSessionsCount.ToString("N0"),
                    Icon = "video",
                    DisplayOrder = 3
                },
                new StatisticDto
                {
                    Label = "Average Rating",
                    Value = $"{averageRating:0.0}/5",
                    Icon = "star",
                    DisplayOrder = 4
                }
            };

            var features = await _context.LandingPageFeatures
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new FeatureDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    Icon = x.Icon,
                    DisplayOrder = x.DisplayOrder
                })
                .ToListAsync(cancellationToken);

            var howItWorks = await _context.LandingPageHowItWorksSteps
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new HowItWorksStepDto
                {
                    Id = x.Id,
                    StepNumber = x.StepNumber,
                    Title = x.Title,
                    Description = x.Description,
                    Icon = x.Icon,
                    DisplayOrder = x.DisplayOrder
                })
                .ToListAsync(cancellationToken);

            var testimonials = await _context.LandingPageTestimonials
                .AsNoTracking()
                .Where(x => x.IsActive && x.IsApproved)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new TestimonialDto
                {
                    Id = x.Id,
                    AuthorName = x.AuthorName,
                    AuthorRole = x.AuthorRole,
                    AuthorImageUrl = x.AuthorImageUrl,
                    Content = x.Content,
                    Rating = x.Rating,
                    DisplayOrder = x.DisplayOrder
                })
                .ToListAsync(cancellationToken);

            var faqs = await _context.HelpArticles
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order)
                .Take(10)
                .Select(x => new FaqDto
                {
                    Id = x.Id,
                    Question = x.Question,
                    Answer = x.Answer,
                    Order = x.Order
                })
                .ToListAsync(cancellationToken);

            var featuredCourses = await _context.Courses
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order)
                .Take(6)
                .Select(x => new FeaturedCourseDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    CoverUrl = x.CoverUrl,
                    Price = x.Price,
                    Level = x.Level.ToString()
                })
                .ToListAsync(cancellationToken);

            var featuredInstructors = await _context.Instructors
                .AsNoTracking()
                .Include(x => x.User)
                    .ThenInclude(u => u.Country)
                .Include(x => x.Certificates)
                .Include(x => x.Application)
                .Include(x => x.AvailabilitySlots)
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.RatingAverage)
                .Take(6)
                .ToListAsync(cancellationToken);

            var featuredInstructorDtos = featuredInstructors
                .Select(x => new FeaturedInstructorDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    FullName = x.User.FullName,
                    Specialization = x.Specialization,
                    Bio = x.Bio,
                    YearsOfExperience = x.YearsOfExperience,
                    Education = x.Education,
                    LinkedInUrl = x.LinkedInUrl,
                    HourlyRate = x.HourlyRate,
                    Session25MinPrice = InstructorCardFactory.ResolveSessionPrice(x.HourlyRate, 25),
                    Session50MinPrice = InstructorCardFactory.ResolveSessionPrice(x.HourlyRate, 50),
                    CountryName = x.User.Country?.CountryEnName,
                    CountryCode = x.User.Country?.Code,
                    ProfileImageUrl = x.User.ProfilePictureUrl,
                    IntroVideoPath = x.Certificates
                        .Where(c => c.Type == InstructorCertificateType.IntroVideo)
                        .OrderByDescending(c => c.CreatedAt)
                        .Select(c => c.FilePath)
                        .FirstOrDefault(),
                    Certificates = x.Certificates
                        .Where(c => c.Type != InstructorCertificateType.IntroVideo)
                        .OrderByDescending(c => c.CreatedAt)
                        .Select(c => new InstructorCertificateItemDto
                        {
                            Id = c.Id,
                            FilePath = c.FilePath,
                            OriginalFileName = c.OriginalFileName,
                            Type = c.Type,
                            UploadedAt = c.CreatedAt
                        })
                        .ToArray(),
                    ApprovedAt = x.Application?.ReviewedAt ?? x.CreatedAt,
                    IsNativeSpeaker = x.IsNativeSpeaker,
                    Languages = x.GetLanguagesList(),
                    RatingAverage = x.RatingAverage,
                    TotalReviews = x.TotalReviews,
                    CompletedSessionsCount = x.CompletedSessionsCount,
                    AvailabilitySlots = InstructorCardFactory.ResolveAvailabilitySlots(x.AvailabilitySlots)
                })
                .ToList();

            var articles = await _context.Articles
                .AsNoTracking()
                .Include(x => x.Category)
                .Where(x => x.IsPublished && x.IsActive)
                .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
                .Take(6)
                .Select(x => new ArticleListItemDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Summary = x.Summary,
                    CoverImageUrl = x.CoverImageUrl,
                    CategoryId = x.CategoryId,
                    CategoryName = x.Category != null ? x.Category.Name : string.Empty,
                    IsPublished = x.IsPublished,
                    PublishedAt = x.PublishedAt
                })
                .ToListAsync(cancellationToken);

            var footerEntity = await _context.LandingPageFooters
                .AsNoTracking()
                .Where(x => x.IsActive)
                .FirstOrDefaultAsync(cancellationToken);

            var footer = footerEntity is null
                ? null
                : new FooterDto
                {
                    Id = footerEntity.Id,
                    TwitterUrl = footerEntity.TwitterUrl,
                    SnapchatUrl = footerEntity.SnapchatUrl,
                    TikTokUrl = footerEntity.TikTokUrl,
                    YouTubeUrl = footerEntity.YouTubeUrl,
                    InstagramUrl = footerEntity.InstagramUrl,
                    FacebookUrl = footerEntity.FacebookUrl,
                    CopyrightText = footerEntity.CopyrightText,
                    HyperLinks = (footerEntity.HyperLinks ?? new())
                        .Select(l => new FooterHyperLinkDto { Title = l.Title, Url = l.Url })
                        .ToList()
                };

            var sectionOrders = await _context.LandingPageSectionOrders
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToDictionaryAsync(x => x.SectionKey, cancellationToken);

            LandingPageSectionDto<T> WrapSection<T>(string key, T data)
            {
                sectionOrders.TryGetValue(key, out var order);
                return new LandingPageSectionDto<T>
                {
                    Data = data,
                    DisplayOrder = order?.DisplayOrder ?? 0,
                    IsVisible = order?.IsVisible ?? true
                };
            }

            var subscriptionPlans = await _context.SubscriptionPlans
                .AsNoTracking()
                .Include(plan => plan.Category)
                .Where(plan => plan.IsActive)
                .OrderBy(plan => plan.Price)
                .Select(plan => new SubscriptionPlanDto
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    CategoryId = plan.CategoryId,
                    CategoryName = plan.Category != null ? plan.Category.Name : null,
                    Description = plan.Description,
                    Price = plan.Price,
                    DurationDays = plan.DurationDays,
                    IncludesBooks = plan.IncludesBooks,
                    IncludesQuizzes = plan.IncludesQuizzes,
                    IncludesAiAgent = plan.IncludesAiAgent,
                    DeviceLimit = LMS.Domain.Entities.SubscriptionPlan.DeviceLimit,
                    IsActive = plan.IsActive,
                    CreatedAt = plan.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var sessionPackages = await _context.PackageTiers
                .AsNoTracking()
                .Where(t => t.IsActive)
                .OrderBy(t => t.TotalHours)
                .Select(t => new PackageCatalogItemDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Type = t.Type,
                    TotalHours = t.TotalHours,
                    TotalFullSessions = t.TotalFullSessions,
                    TotalHalfSessions = t.TotalHalfSessions,
                    PricePerHour = t.PricePerHour,
                    TotalPrice = t.TotalPrice,
                    Description = t.Description
                })
                .ToListAsync(cancellationToken);

            return Result<LandingPageDto>.Success(new LandingPageDto
            {
                Hero = WrapSection("hero", hero),
                AboutUs = WrapSection("aboutUs", aboutUs),
                Statistics = WrapSection("statistics", statistics),
                Features = WrapSection("features", features),
                HowItWorks = WrapSection("howItWorks", howItWorks),
                Testimonials = WrapSection("testimonials", testimonials),
                Faqs = WrapSection("faqs", faqs),
                FeaturedCourses = WrapSection("featuredCourses", featuredCourses),
                FeaturedInstructors = WrapSection("featuredInstructors", featuredInstructorDtos),
                Articles = WrapSection("articles", articles),
                SubscriptionPlans = WrapSection("subscriptionPlans", subscriptionPlans),
                SessionPackages = WrapSection("sessionPackages", sessionPackages),
                Footer = WrapSection("footer", footer)
            });
        }
    }
}
