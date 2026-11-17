using LMS.Domain.Enums;

namespace LMS.Application.Features.Authentication.DTOs
{
    public class RegisterResponseDto
    {
        public RegisterResponseDto() { }

        public RegisterResponseDto(
            Guid userId,
            string email,
            string fullName,
            UserType role,
            bool requiresApproval,
            Guid? instructorApplicationId = null,
            string? accessToken = null,
            string? refreshToken = null,
            DateTime? refreshTokenExpiration = null,
            bool isEmailVerified = false,
            bool isApproved = false,
            bool canAccessDashboard = false,
            InstructorApplicationStatus? applicationStatus = null)
        {
            UserId = userId;
            Email = email;
            FullName = fullName;
            Role = role;
            RequiresApproval = requiresApproval;
            InstructorApplicationId = instructorApplicationId;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            RefreshTokenExpiration = refreshTokenExpiration;
            IsEmailVerified = isEmailVerified;
            IsApproved = isApproved;
            CanAccessDashboard = canAccessDashboard;
            ApplicationStatus = applicationStatus;
        }

        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserType Role { get; set; }
        public bool RequiresApproval { get; set; }
        public Guid? InstructorApplicationId { get; set; }

        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiration { get; set; }

        public bool IsEmailVerified { get; set; }
        public bool IsApproved { get; set; }
        public bool CanAccessDashboard { get; set; }
        public InstructorApplicationStatus? ApplicationStatus { get; set; }
    }
}
