using LMS.Application.Features.AboutUs.DTOs;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Features.Courses.DTOs;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Packages.DTOs;
using LMS.Application.Features.Sessions.DTOs;
using LMS.Application.Features.Subscriptions.DTOs;

namespace LMS.Application.Features.Home.DTOs
{
    public class LearnerHomeDto
    {
        public LearnerHomeHeaderDto Header { get; set; } = new();

        public LearnerHomeBalanceDto Balance { get; set; } = new();

        public SessionDto? NextSession { get; set; }

        public IReadOnlyCollection<SessionDto> LaterSessions { get; set; } = Array.Empty<SessionDto>();

        public LearnerHomeAttentionDto Attention { get; set; } = new();

        public IReadOnlyCollection<MyCourseDto> ContinueWatching { get; set; } = Array.Empty<MyCourseDto>();

        public LearnerHomeDiscoverDto Discover { get; set; } = new();

        public IReadOnlyCollection<SessionDto> GroupSessions { get; set; } = Array.Empty<SessionDto>();

        public LearnerHomeCoursesDto Courses { get; set; } = new();

        public AboutUsSummaryDto? AboutUs { get; set; }

        public IReadOnlyDictionary<string, HomeActionDto> Actions { get; set; } =
            new Dictionary<string, HomeActionDto>();
    }

    public class LearnerHomeHeaderDto
    {
        public string FullName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }
    }

    public class LearnerHomeBalanceDto
    {
        public LearnerSessionsWalletDto Wallet { get; set; } = new();

        public LearnerSubscriptionDto? ActiveSubscription { get; set; }
    }

    public class LearnerHomeAttentionDto
    {
        public int Count { get; set; }

        public IReadOnlyCollection<LearnerRescheduleRequestDto> PendingRescheduleRequests { get; set; } =
            Array.Empty<LearnerRescheduleRequestDto>();

        public IReadOnlyCollection<SessionDto> SessionsToRate { get; set; } = Array.Empty<SessionDto>();
    }

    public class LearnerHomeDiscoverDto
    {
        public decimal? MaxPrice { get; set; }

        public IReadOnlyCollection<InstructorCardDto> Instructors { get; set; } =
            Array.Empty<InstructorCardDto>();
    }

    public class LearnerHomeCoursesDto
    {
        public IReadOnlyCollection<CourseCategoryDto> Categories { get; set; } =
            Array.Empty<CourseCategoryDto>();

        public IReadOnlyCollection<CourseListItemDto> Items { get; set; } =
            Array.Empty<CourseListItemDto>();
    }

    public class HomeActionDto
    {
        public string Method { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;
    }
}
