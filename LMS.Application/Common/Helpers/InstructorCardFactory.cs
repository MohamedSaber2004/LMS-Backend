using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Features.Sessions;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Common.Helpers
{
    public static class InstructorCardFactory
    {
        public static InstructorCardDto Build(
            Instructor instructor,
            int completedSessionsCount,
            int totalStudentsCount,
            bool isWishlisted,
            bool hasFreeTrialAvailable)
        {
            var certificates = instructor.Certificates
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
                .ToArray();

            var introVideo = instructor.Certificates
                .Where(c => c.Type == InstructorCertificateType.IntroVideo)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => c.FilePath)
                .FirstOrDefault();

            return new InstructorCardDto(
                instructor.Id,
                instructor.UserId,
                instructor.User.FullName,
                instructor.Specialization,
                instructor.Bio,
                instructor.YearsOfExperience,
                instructor.Education,
                instructor.LinkedInUrl,
                instructor.HourlyRate,
                instructor.User.Country?.CountryEnName,
                introVideo,
                certificates,
                instructor.Application?.ReviewedAt ?? instructor.CreatedAt,
                instructor.IsNativeSpeaker,
                instructor.GetLanguagesList(),
                instructor.RatingAverage,
                instructor.TotalReviews,
                Math.Max(instructor.CompletedSessionsCount, completedSessionsCount),
                instructor.User.ProfilePictureUrl,
                instructor.User.Country?.Code,
                totalStudentsCount,
                isWishlisted,
                session25MinPrice: ResolveSessionPrice(instructor.HourlyRate, 25),
                session50MinPrice: ResolveSessionPrice(instructor.HourlyRate, 50),
                hasFreeTrialAvailable: hasFreeTrialAvailable);
        }

        public static decimal ResolveSessionPrice(decimal hourlyRate, int durationMinutes)
            => Math.Round(hourlyRate * SessionsValidation.ResolveSessionHours(durationMinutes), 2);
    }
}
