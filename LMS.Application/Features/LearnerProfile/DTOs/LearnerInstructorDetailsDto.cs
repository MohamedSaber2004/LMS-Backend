using LMS.Application.Features.Onboarding.DTOs;

namespace LMS.Application.Features.LearnerProfile.DTOs
{
    public class LearnerInstructorDetailsDto
    {
        public InstructorCardDto Instructor { get; set; } = null!;
        public LearnerInstructorStatsDto Stats { get; set; } = new();
        public IReadOnlyCollection<MyReviewItemDto> MyReviews { get; set; } = Array.Empty<MyReviewItemDto>();
        public IReadOnlyCollection<InstructorRatingOfLearnerDto> RatingsFromInstructor { get; set; } = Array.Empty<InstructorRatingOfLearnerDto>();
        public IReadOnlyCollection<MySessionWithInstructorDto> MySessions { get; set; } = Array.Empty<MySessionWithInstructorDto>();
    }
}
