using LMS.Application.Common.Models;
using LMS.Application.Features.Onboarding.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Onboarding.Commands.Admin.UpdateOnboardingQuestion
{
    public class UpdateOnboardingQuestionCommand : IRequest<Result<OnboardingQuestionDto>>
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int Order { get; set; }

        public bool IsActive { get; set; } = true;

        /// <summary>Null keeps the existing audience (older clients omit the field).</summary>
        public OnboardingAudience? Audience { get; set; }

        public decimal? MinValue { get; set; }

        public decimal? MaxValue { get; set; }

        public decimal? Step { get; set; }
    }
}
