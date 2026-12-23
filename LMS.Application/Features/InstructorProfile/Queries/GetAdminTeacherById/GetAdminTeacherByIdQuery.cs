using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorProfile.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.InstructorProfile.Queries.GetAdminTeacherById
{
    public class GetAdminTeacherByIdQuery : IRequest<Result<AdminTeacherDetailsDto>>
    {
        public Guid InstructorId { get; set; }
    }

    public class GetAdminTeacherByIdQueryHandler : IRequestHandler<GetAdminTeacherByIdQuery, Result<AdminTeacherDetailsDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetAdminTeacherByIdQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<AdminTeacherDetailsDto>> Handle(
            GetAdminTeacherByIdQuery request,
            CancellationToken cancellationToken)
        {
            var instructor = await _context.Instructors
                .AsNoTracking()
                .Include(i => i.User)
                    .ThenInclude(u => u.Country)
                .Include(i => i.Application)
                .Include(i => i.Certificates)
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var introVideo = instructor.Certificates
                .Where(certificate => certificate.Type == InstructorCertificateType.IntroVideo)
                .OrderByDescending(certificate => certificate.CreatedAt)
                .Select(certificate => certificate.FilePath)
                .FirstOrDefault();

            var certificates = instructor.Certificates
                .Where(certificate => certificate.Type != InstructorCertificateType.IntroVideo)
                .Select(certificate => certificate.FilePath)
                .ToArray();

            var reviews = await _context.SessionReviews
                .AsNoTracking()
                .Where(r => r.InstructorId == instructor.Id)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new AdminTeacherReviewDto
                {
                    Id = r.Id,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    LearnerFirstName = r.Learner.User.FullName,
                    LearnerCountryCode = r.Learner.User.Country != null ? r.Learner.User.Country.Code : null
                })
                .ToArrayAsync(cancellationToken);

            var dto = new AdminTeacherDetailsDto
            {
                InstructorId = instructor.Id,
                UserId = instructor.UserId,
                FullName = instructor.User.FullName,
                Email = instructor.User.Email ?? string.Empty,
                PhoneNumber = instructor.User.PhoneNumber,
                ProfilePictureUrl = instructor.User.ProfilePictureUrl,
                Country = instructor.User.Country?.CountryEnName,
                Specialization = instructor.Specialization,
                Bio = instructor.Bio,
                YearsOfExperience = instructor.YearsOfExperience,
                Education = instructor.Education,
                LinkedInUrl = instructor.LinkedInUrl,
                HourlyRate = instructor.HourlyRate,
                CommissionRate = instructor.CommissionRate,
                IsNativeSpeaker = instructor.IsNativeSpeaker,
                Languages = instructor.GetLanguagesList(),
                Rank = instructor.Rank,
                RatingAverage = instructor.RatingAverage,
                TotalReviews = instructor.TotalReviews,
                CompletedSessionsCount = instructor.CompletedSessionsCount,
                VacationMode = instructor.VacationMode,
                IsActive = instructor.User.IsActive,
                IsBanned = instructor.BannedUntil.HasValue && instructor.BannedUntil.Value > DateTime.UtcNow,
                BannedAt = instructor.BannedAt,
                BanReason = instructor.BanReason,
                BannedUntil = instructor.BannedUntil,
                JoinedAtUtc = instructor.CreatedAt,
                ApplicationStatus = instructor.Application?.Status,
                ApplicationReviewedAtUtc = instructor.Application?.ReviewedAt,
                ApplicationReviewNotes = instructor.Application?.ReviewNotes,
                IntroVideoPath = introVideo,
                CertificatePaths = certificates,
                Reviews = reviews
            };

            return Result<AdminTeacherDetailsDto>.Success(
                dto,
                _localizer[LocalizationKeys.AdminManagement.TeacherDetailsRetrievedSuccess].Value);
        }
    }
}
