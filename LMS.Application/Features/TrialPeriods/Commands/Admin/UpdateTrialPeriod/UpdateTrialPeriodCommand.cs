using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.DTOs;
using MediatR;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.UpdateTrialPeriod
{
    public class UpdateTrialPeriodCommand : IRequest<Result<TrialPeriodDto>>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public int SessionsPerLearner { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }
}
