using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetLearnerOnboardingAnswersPagginated
{
    public class GetLearnerOnboardingAnswersPagginatedQueryHandler
        : IRequestHandler<GetLearnerOnboardingAnswersPagginatedQuery, Result<PagginatedResult<LearnerOnboardingSummaryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetLearnerOnboardingAnswersPagginatedQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<LearnerOnboardingSummaryDto>>> Handle(
            GetLearnerOnboardingAnswersPagginatedQuery request,
            CancellationToken cancellationToken)
        {
            var answersQuery = _context.OnboardingAnswers
                .AsNoTracking()
                .AsQueryable();

            if (request.QuestionId.HasValue)
            {
                var qId = request.QuestionId.Value;
                answersQuery = answersQuery.Where(a => a.OnboardingQuestionId == qId);
            }

            if (request.OptionId.HasValue)
            {
                var optId = request.OptionId.Value;
                answersQuery = answersQuery.Where(a => a.OnboardingOptionId == optId);
            }

            if (request.UserId.HasValue)
            {
                var uId = request.UserId.Value;
                answersQuery = answersQuery.Where(a => a.UserId == uId);
            }

            if (request.LearnerId.HasValue)
            {
                var learnerUserId = await _context.Learners
                    .AsNoTracking()
                    .Where(l => l.Id == request.LearnerId.Value)
                    .Select(l => (Guid?)l.UserId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (learnerUserId.HasValue)
                {
                    answersQuery = answersQuery.Where(a => a.UserId == learnerUserId.Value);
                }
                else
                {
                    // Learner ID given but does not exist -> return empty page
                    var emptyResult = PagginatedResult<LearnerOnboardingSummaryDto>.Create(
                        Array.Empty<LearnerOnboardingSummaryDto>(), 0, request.PageNumber, request.PageSize);
                    return Result<PagginatedResult<LearnerOnboardingSummaryDto>>.Success(
                        emptyResult, _localizer[LocalizationKeys.Onboarding.AnswersRetrieved].Value);
                }
            }

            var userIdsQuery = answersQuery.Select(a => a.UserId).Distinct();

            var usersQuery = _context.ApplicationUsers
                .AsNoTracking()
                .Where(u => userIdsQuery.Contains(u.Id));

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().ToLower();
                usersQuery = usersQuery.Where(u => u.FullName.ToLower().Contains(term) || (u.Email != null && u.Email.ToLower().Contains(term)));
            }

            var totalCount = await usersQuery.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<LearnerOnboardingSummaryDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<LearnerOnboardingSummaryDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<LearnerOnboardingSummaryDto>.MaxPageSize);

            var users = await usersQuery
                .OrderBy(u => u.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber
                })
                .ToListAsync(cancellationToken);

            var targetUserIds = users.Select(u => u.Id).ToList();

            var learnerMap = await _context.Learners
                .AsNoTracking()
                .Where(l => targetUserIds.Contains(l.UserId))
                .ToDictionaryAsync(l => l.UserId, l => l.Id, cancellationToken);

            var userAnswers = await _context.OnboardingAnswers
                .AsNoTracking()
                .Include(a => a.OnboardingQuestion)
                .Include(a => a.OnboardingOption)
                .Where(a => targetUserIds.Contains(a.UserId))
                .OrderBy(a => a.OnboardingQuestion.Order)
                .ThenBy(a => a.CreatedAt)
                .ToListAsync(cancellationToken);

            var answersByUser = userAnswers
                .GroupBy(a => a.UserId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var items = new List<LearnerOnboardingSummaryDto>();

            foreach (var user in users)
            {
                var userAns = answersByUser.TryGetValue(user.Id, out var ansList) ? ansList : new List<OnboardingAnswer>();

                var groups = userAns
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

                var lastSubmitted = userAns.Count > 0 ? userAns.Max(a => a.CreatedAt) : (DateTime?)null;

                items.Add(new LearnerOnboardingSummaryDto
                {
                    UserId = user.Id,
                    LearnerId = learnerMap.TryGetValue(user.Id, out var lid) ? lid : null,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    PhoneNumber = user.PhoneNumber,
                    LastSubmittedAt = lastSubmitted,
                    TotalQuestionsAnswered = groups.Length,
                    AnswerGroups = groups
                });
            }

            var result = PagginatedResult<LearnerOnboardingSummaryDto>.Create(items, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<LearnerOnboardingSummaryDto>>.Success(
                result,
                _localizer[LocalizationKeys.Onboarding.AnswersRetrieved].Value);
        }
    }
}
