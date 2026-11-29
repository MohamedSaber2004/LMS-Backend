using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.Teacher.GetLearnerOnboardingAnswersForTeacher
{
    public class GetLearnerOnboardingAnswersForTeacherQueryHandler
        : IRequestHandler<GetLearnerOnboardingAnswersForTeacherQuery, Result<LearnerOnboardingAnswersDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerOnboardingAnswersForTeacherQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<LearnerOnboardingAnswersDto>> Handle(
            GetLearnerOnboardingAnswersForTeacherQuery request,
            CancellationToken cancellationToken)
        {
            if (_currentUserService.UserId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var instructorId = await _context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.UserId == _currentUserService.UserId)
                .Select(instructor => (Guid?)instructor.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Availability.InstructorNotFound);

            var learner = await _context.Learners
                .AsNoTracking()
                .Include(item => item.User)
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

            var answers = await _context.OnboardingAnswers
                .AsNoTracking()
                .Include(answer => answer.OnboardingQuestion)
                .Include(answer => answer.OnboardingOption)
                .Where(answer => answer.UserId == learner.UserId
                    && answer.OnboardingQuestion.Audience == OnboardingAudience.Learner)
                .OrderBy(answer => answer.OnboardingQuestion.Order)
                .ThenBy(answer => answer.CreatedAt)
                .ToListAsync(cancellationToken);

            var groups = answers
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

            var dto = new LearnerOnboardingAnswersDto
            {
                UserId = learner.UserId,
                LearnerId = learner.Id,
                FullName = learner.User.FullName,
                Email = learner.User.Email ?? string.Empty,
                PhoneNumber = learner.User.PhoneNumber,
                SubmittedAt = answers.Count > 0 ? answers.Max(answer => answer.CreatedAt) : (DateTime?)null,
                AnswerGroups = groups
            };

            return Result<LearnerOnboardingAnswersDto>.Success(
                dto,
                _localizer[LocalizationKeys.Onboarding.LearnerAnswersRetrievedForInstructor].Value);
        }
    }
}
