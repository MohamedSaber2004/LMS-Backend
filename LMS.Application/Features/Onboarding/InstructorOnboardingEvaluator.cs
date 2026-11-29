using LMS.Application.Common.Interfaces;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Onboarding
{
    public sealed class InstructorOnboardingEvaluation
    {
        public int TotalQuestions { get; init; }
        public int AnsweredQuestions { get; init; }
        public IReadOnlyCollection<Guid> PendingQuestionIds { get; init; } = Array.Empty<Guid>();

        public bool IsCompleted => AnsweredQuestions >= TotalQuestions;
        public int PendingQuestions => TotalQuestions - AnsweredQuestions;
    }

    public static class InstructorOnboardingEvaluator
    {
        public static async Task<InstructorOnboardingEvaluation> EvaluateAsync(
            ILmsDbContext context,
            Guid userId,
            CancellationToken cancellationToken)
        {
            var questionIds = await context.OnboardingQuestions
                .AsNoTracking()
                .Where(question => question.Audience == OnboardingAudience.Instructor && question.IsActive)
                .Select(question => question.Id)
                .ToListAsync(cancellationToken);

            if (questionIds.Count == 0)
            {
                return new InstructorOnboardingEvaluation();
            }

            var answeredQuestionIds = await context.OnboardingAnswers
                .AsNoTracking()
                .Where(answer => answer.UserId == userId
                    && questionIds.Contains(answer.OnboardingQuestionId))
                .Select(answer => answer.OnboardingQuestionId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var answeredSet = answeredQuestionIds.ToHashSet();
            var pending = questionIds.Where(id => !answeredSet.Contains(id)).ToArray();

            return new InstructorOnboardingEvaluation
            {
                TotalQuestions = questionIds.Count,
                AnsweredQuestions = answeredSet.Count,
                PendingQuestionIds = pending
            };
        }
    }
}
