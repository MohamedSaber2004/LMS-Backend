using LMS.API.Services;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Application.Localization;
using MediatR;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Onboarding.Queries.GetInstructorOnboardingStatus
{
    public class GetInstructorOnboardingStatusQueryHandler
        : IRequestHandler<GetInstructorOnboardingStatusQuery, Result<InstructorOnboardingStatusDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IStringLocalizer<Messages> _localizer;

        public GetInstructorOnboardingStatusQueryHandler(
            ILmsDbContext context,
            ICurrentUserService currentUserService,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _currentUserService = currentUserService;
            _localizer = localizer;
        }

        public async Task<Result<InstructorOnboardingStatusDto>> Handle(
            GetInstructorOnboardingStatusQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == Guid.Empty)
            {
                throw new UnAuthorizedException();
            }

            var evaluation = await InstructorOnboardingEvaluator.EvaluateAsync(
                _context, userId, cancellationToken);

            var dto = new InstructorOnboardingStatusDto
            {
                OnboardingRequired = evaluation.TotalQuestions > 0 && !evaluation.IsCompleted,
                OnboardingCompleted = evaluation.IsCompleted,
                TotalQuestions = evaluation.TotalQuestions,
                AnsweredQuestions = evaluation.AnsweredQuestions,
                PendingQuestionIds = evaluation.PendingQuestionIds
            };

            return Result<InstructorOnboardingStatusDto>.Success(
                dto,
                _localizer[LocalizationKeys.Onboarding.InstructorOnboardingStatusRetrieved].Value);
        }
    }
}
