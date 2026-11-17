namespace LMS.Application.Features.Wishlist.DTOs
{
    public class WishlistInstructorDto
    {
        public Guid InstructorId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public string Specialization { get; set; } = string.Empty;

        public decimal HourlyRate { get; set; }

        public decimal RatingAverage { get; set; }

        public int TotalReviews { get; set; }

        public DateTime AddedAt { get; set; }
    }

    public class WishlistLearnerDto
    {
        public Guid LearnerId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public DateTime AddedAt { get; set; }
    }
}
