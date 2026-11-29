using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.Admin.GetInstructorOnboardingAnswersPagginated
{
    public class GetInstructorOnboardingAnswersPagginatedQueryHandler
        : IRequestHandler<GetInstructorOnboardingAnswersPagginatedQuery,
            Result<PagginatedResult<InstructorOnboardingSummaryDto>>>
    {
        private readonly ILmsDbContext _context;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorOnboardingAnswersPagginatedQueryHandler(
            ILmsDbContext context,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<Result<PagginatedResult<InstructorOnboardingSummaryDto>>> Handle(
            GetInstructorOnboardingAnswersPagginatedQuery request,
            CancellationToken cancellationToken)
        {
            var totalQuestions = await _context.OnboardingQuestions
                .AsNoTracking()
                .CountAsync(question => question.Audience == OnboardingAudience.Instructor && question.IsActive,
                    cancellationToken);

            var instructorsQuery = _context.Instructors
                .AsNoTracking()
                .Where(instructor => instructor.Application != null
                    && instructor.Application.Status == InstructorApplicationStatus.Approved);

            if (request.InstructorId.HasValue)
            {
                instructorsQuery = instructorsQuery.Where(instructor => instructor.Id == request.InstructorId.Value);
            }

            if (request.UserId.HasValue)
            {
                instructorsQuery = instructorsQuery.Where(instructor => instructor.UserId == request.UserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                instructorsQuery = instructorsQuery.Where(instructor =>
                    instructor.User.FullName.Contains(search)
                    || (instructor.User.Email != null && instructor.User.Email.Contains(search)));
            }

            if (request.QuestionId.HasValue || request.OptionId.HasValue)
            {
                var answersFilter = _context.OnboardingAnswers
                    .AsNoTracking()
                    .Where(answer => answer.OnboardingQuestion.Audience == OnboardingAudience.Instructor);

                if (request.QuestionId.HasValue)
                {
                    var questionId = request.QuestionId.Value;
                    answersFilter = answersFilter.Where(answer => answer.OnboardingQuestionId == questionId);
                }

                if (request.OptionId.HasValue)
                {
                    var optionId = request.OptionId.Value;
                    answersFilter = answersFilter.Where(answer => answer.OnboardingOptionId == optionId);
                }

                var matchedUserIds = answersFilter.Select(answer => answer.UserId).Distinct();
                instructorsQuery = instructorsQuery.Where(instructor => matchedUserIds.Contains(instructor.UserId));
            }

            if (request.Status != InstructorOnboardingStatusFilter.All)
            {
                if (totalQuestions == 0)
                {
                    if (request.Status == InstructorOnboardingStatusFilter.Pending)
                    {
                        instructorsQuery = instructorsQuery.Where(_ => false);
                    }
                }
                else if (request.Status == InstructorOnboardingStatusFilter.Completed)
                {
                    instructorsQuery = instructorsQuery.Where(instructor =>
                        _context.OnboardingQuestions.Count(question =>
                            question.Audience == OnboardingAudience.Instructor
                            && question.IsActive
                            && _context.OnboardingAnswers.Any(answer =>
                                answer.UserId == instructor.UserId
                                && answer.OnboardingQuestionId == question.Id)) >= totalQuestions);
                }
                else
                {
                    instructorsQuery = instructorsQuery.Where(instructor =>
                        _context.OnboardingQuestions.Count(question =>
                            question.Audience == OnboardingAudience.Instructor
                            && question.IsActive
                            && _context.OnboardingAnswers.Any(answer =>
                                answer.UserId == instructor.UserId
                                && answer.OnboardingQuestionId == question.Id)) < totalQuestions);
                }
            }

            var totalCount = await instructorsQuery.CountAsync(cancellationToken);

            var pageNumber = request.PageNumber < 1
                ? PagginatedResult<InstructorOnboardingSummaryDto>.DefaultPageNumber
                : request.PageNumber;
            var pageSize = request.PageSize < 1
                ? PagginatedResult<InstructorOnboardingSummaryDto>.DefaultPageSize
                : Math.Min(request.PageSize, PagginatedResult<InstructorOnboardingSummaryDto>.MaxPageSize);

            var pageItems = await instructorsQuery
                .OrderBy(instructor => instructor.User.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(instructor => new
                {
                    instructor.Id,
                    instructor.UserId,
                    instructor.User.FullName,
                    Email = instructor.User.Email ?? string.Empty,
                    instructor.User.PhoneNumber
                })
                .ToListAsync(cancellationToken);

            var userIds = pageItems.Select(item => item.UserId).ToArray();

            var answers = userIds.Length == 0
                ? new List<OnboardingAnswer>()
                : await _context.OnboardingAnswers
                    .AsNoTracking()
                    .Include(answer => answer.OnboardingQuestion)
                    .Include(answer => answer.OnboardingOption)
                    .Where(answer => userIds.Contains(answer.UserId)
                        && answer.OnboardingQuestion.Audience == OnboardingAudience.Instructor)
                    .OrderBy(answer => answer.OnboardingQuestion.Order)
                    .ThenBy(answer => answer.CreatedAt)
                    .ToListAsync(cancellationToken);

            var answersByUser = answers
                .GroupBy(answer => answer.UserId)
                .ToDictionary(group => group.Key, group => group.ToArray());

            var items = pageItems.Select(item =>
            {
                var userAnswers = answersByUser.TryGetValue(item.UserId, out var found)
                    ? found
                    : Array.Empty<OnboardingAnswer>();

                var answeredQuestions = userAnswers
                    .Where(answer => answer.OnboardingQuestion.IsActive)
                    .Select(answer => answer.OnboardingQuestionId)
                    .Distinct()
                    .Count();

                var groups = userAnswers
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

                return new InstructorOnboardingSummaryDto
                {
                    UserId = item.UserId,
                    InstructorId = item.Id,
                    FullName = item.FullName,
                    Email = item.Email,
                    PhoneNumber = item.PhoneNumber,
                    TotalQuestions = totalQuestions,
                    AnsweredQuestions = answeredQuestions,
                    OnboardingCompleted = answeredQuestions >= totalQuestions,
                    LastSubmittedAt = userAnswers.Length > 0
                        ? userAnswers.Max(answer => answer.CreatedAt)
                        : null,
                    AnswerGroups = groups
                };
            }).ToArray();

            var result = PagginatedResult<InstructorOnboardingSummaryDto>.Create(
                items, totalCount, pageNumber, pageSize);

            return Result<PagginatedResult<InstructorOnboardingSummaryDto>>.Success(
                result,
                _localizer[LocalizationKeys.Onboarding.InstructorAnswersRetrieved].Value);
        }
    }
}
