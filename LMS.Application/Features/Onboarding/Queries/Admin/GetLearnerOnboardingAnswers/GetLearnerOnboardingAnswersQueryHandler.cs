using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetLearnerOnboardingAnswers
{
    public class GetLearnerOnboardingAnswersQueryHandler
        : IRequestHandler<GetLearnerOnboardingAnswersQuery, Result<LearnerOnboardingAnswersDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerOnboardingAnswersQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<LearnerOnboardingAnswersDto>> Handle(
            GetLearnerOnboardingAnswersQuery request,
            CancellationToken cancellationToken)
        {
            Guid targetUserId;
            Guid? targetLearnerId = null;

            if (request.LearnerId.HasValue && request.LearnerId.Value != Guid.Empty)
            {
                var learner = await _context.Learners
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == request.LearnerId.Value, cancellationToken)
                    ?? throw new NotFoundException(LocalizationKeys.ExceptionMessages.NotFound);

                targetUserId = learner.UserId;
                targetLearnerId = learner.Id;
            }
            else if (request.UserId.HasValue && request.UserId.Value != Guid.Empty)
            {
                targetUserId = request.UserId.Value;

                targetLearnerId = await _context.Learners
                    .AsNoTracking()
                    .Where(l => l.UserId == targetUserId)
                    .Select(l => (Guid?)l.Id)
                    .FirstOrDefaultAsync(cancellationToken);
            }
            else
            {
                throw new NotFoundException(LocalizationKeys.ExceptionMessages.NotFound);
            }

            var user = await _context.ApplicationUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.ExceptionMessages.NotFound);

            var answers = await _context.OnboardingAnswers
                .AsNoTracking()
                .Include(a => a.OnboardingQuestion)
                .Include(a => a.OnboardingOption)
                .Where(a => a.UserId == targetUserId)
                .OrderBy(a => a.OnboardingQuestion.Order)
                .ThenBy(a => a.CreatedAt)
                .ToListAsync(cancellationToken);

            var groups = answers
                .GroupBy(a => a.OnboardingQuestionId)
                .Select(g => new OnboardingAnswerGroupDto
                {
                    QuestionId = g.Key,
                    Key = g.First().OnboardingQuestion.Key,
                    Title = g.First().OnboardingQuestion.Title,
                    Answers = g.Select(a => new OnboardingAnswerDto
                    {
                        Id = a.Id,
                        OptionId = a.OnboardingOptionId,
                        OptionLabel = a.OnboardingOption?.Label,
                        OptionValue = a.OnboardingOption?.Value,
                        NumericValue = a.NumericValue
                    }).ToArray()
                })
                .ToArray();

            var submittedAt = answers.Count > 0 ? answers.Max(a => a.CreatedAt) : (DateTime?)null;

            var dto = new LearnerOnboardingAnswersDto
            {
                UserId = user.Id,
                LearnerId = targetLearnerId,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                SubmittedAt = submittedAt,
                AnswerGroups = groups
            };

            return Result<LearnerOnboardingAnswersDto>.Success(
                dto,
                _localizer[LocalizationKeys.Onboarding.AnswersRetrieved].Value);
        }
    }
}
