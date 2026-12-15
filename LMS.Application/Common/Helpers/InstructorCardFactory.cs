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
            bool hasFreeTrialAvailable,
            IEnumerable<InstructorAvailabilitySlot>? availabilitySlots = null)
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
                Math.Round(instructor.HourlyRate, 2, MidpointRounding.AwayFromZero),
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
                hasFreeTrialAvailable: hasFreeTrialAvailable,
                availabilitySlots: ResolveAvailabilitySlots(availabilitySlots));
        }

        public static IReadOnlyCollection<InstructorAvailabilitySlotItemDto> ResolveAvailabilitySlots(
            IEnumerable<InstructorAvailabilitySlot>? slots)
        {
            if (slots is null)
            {
                return Array.Empty<InstructorAvailabilitySlotItemDto>();
            }

            return slots
                .OrderBy(slot => slot.Day)
                .ThenBy(slot => slot.StartTime)
                .Select(slot => new InstructorAvailabilitySlotItemDto
                {
                    Day = (int)slot.Day,
                    DayName = slot.Day.ToString(),
                    StartTime = slot.StartTime,
                    EndTime = slot.EndTime
                })
                .ToArray();
        }

        public static decimal ResolveSessionPrice(decimal hourlyRate, int durationMinutes)
            => Math.Round(hourlyRate * SessionsValidation.ResolveSessionHours(durationMinutes), 2, MidpointRounding.AwayFromZero);
    }
}
