using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.DTOs;
using MediatR;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.AddTrialPeriod
{
    public class AddTrialPeriodCommand : IRequest<Result<TrialPeriodDto>>
    {
        public string Name { get; set; } = string.Empty;

        public DateTime StartsAtUtc { get; set; }

        public DateTime EndsAtUtc { get; set; }

        public int SessionsPerLearner { get; set; } = 1;
    }
}
