using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorProfile.DTOs;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.InstructorProfile.Queries.GetTeacherLearnerProfile
{
    public class GetTeacherLearnerProfileQueryHandler
        : IRequestHandler<GetTeacherLearnerProfileQuery, Result<TeacherLearnerProfileDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetTeacherLearnerProfileQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<TeacherLearnerProfileDto>> Handle(
            GetTeacherLearnerProfileQuery request,
            CancellationToken cancellationToken)
        {
            var instructorId = await _context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.UserId == _currentUserService.UserId)
                .Select(instructor => (Guid?)instructor.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var learner = await _context.Learners
                .AsNoTracking()
                .Include(item => item.User)
                    .ThenInclude(user => user.Country)
                .FirstOrDefaultAsync(item => item.Id == request.LearnerId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.ExceptionMessages.NotFound);

            var teachesLearner = await _context.LearnerPackages
                    .AsNoTracking()
                    .AnyAsync(package => package.InstructorId == instructorId && package.LearnerId == learner.Id,
                        cancellationToken)
                || await _context.Sessions
                    .AsNoTracking()
                    .AnyAsync(session => session.InstructorId == instructorId
                        && session.Bookings.Any(booking => booking.LearnerId == learner.Id),
                        cancellationToken);

            if (!teachesLearner)
            {
                throw new ForbiddenException(LocalizationKeys.ExceptionMessages.Forbidden);
            }

            var packages = await _context.LearnerPackages
                .AsNoTracking()
                .Where(package => package.InstructorId == instructorId && package.LearnerId == learner.Id)
                .Select(package => new { package.TotalHours, package.RemainingHours })
                .ToListAsync(cancellationToken);

            var sessions = await _context.Sessions
                .AsNoTracking()
                .Where(session => session.InstructorId == instructorId
                    && session.Bookings.Any(booking => booking.LearnerId == learner.Id))
                .Select(session => new { session.Status, session.StartsAtUtc })
                .ToListAsync(cancellationToken);

            var answers = await _context.OnboardingAnswers
                .AsNoTracking()
                .Include(answer => answer.OnboardingQuestion)
                .Include(answer => answer.OnboardingOption)
                .Where(answer => answer.UserId == learner.UserId
                    && answer.OnboardingQuestion.Audience == OnboardingAudience.Learner)
                .OrderBy(answer => answer.OnboardingQuestion.Order)
                .ThenBy(answer => answer.CreatedAt)
                .ToListAsync(cancellationToken);

            var answerGroups = answers
                .GroupBy(answer => answer.OnboardingQuestionId)
                .Select(group => new OnboardingAnswerGroupDto
                {
                    QuestionId = group.Key,
                    Key = group.First().OnboardingQuestion.Key,
                    Title = group.First().OnboardingQuestion.Title,
                    Answers = group.Select(answer => new OnboardingAnswerDto
                    {
                        Id = answer.Id,
                        OptionId = answer.OnboardingOptionId,
                        OptionLabel = answer.OnboardingOption?.Label,
                        OptionValue = answer.OnboardingOption?.Value,
                        NumericValue = answer.NumericValue
                    }).ToArray()
                })
                .ToArray();

            var dto = new TeacherLearnerProfileDto
            {
                LearnerId = learner.Id,
                UserId = learner.UserId,
                FullName = learner.User.FullName,
                Email = learner.User.Email ?? string.Empty,
                PhoneNumber = learner.User.PhoneNumber,
                ProfilePictureUrl = learner.User.ProfilePictureUrl,
                Country = learner.User.Country?.CountryEnName,
                TotalHoursPurchased = packages.Sum(package => package.TotalHours),
                RemainingHours = packages.Sum(package => package.RemainingHours),
                TotalSessionsCount = sessions.Count,
                CompletedSessionsCount = sessions.Count(session => session.Status == SessionStatus.Completed),
                LastSessionDate = sessions
                    .OrderByDescending(session => session.StartsAtUtc)
                    .Select(session => (DateTime?)session.StartsAtUtc)
                    .FirstOrDefault(),
                OnboardingSubmittedAt = answers.Count > 0
                    ? answers.Max(answer => answer.CreatedAt)
                    : (DateTime?)null,
                OnboardingAnswerGroups = answerGroups
            };

            return Result<TeacherLearnerProfileDto>.Success(
                dto,
                _localizer[LocalizationKeys.TeacherManagement.LearnerProfileRetrievedSuccess].Value);
        }
    }
}
