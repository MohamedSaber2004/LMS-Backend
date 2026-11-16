using LMS.Application.Common.Models;
using LMS.Application.Features.TrialPeriods.DTOs;
using MediatR;

namespace LMS.Application.Features.TrialPeriods.Queries.GetTrialPeriods
{
    public class GetTrialPeriodsQuery : IRequest<Result<IReadOnlyCollection<TrialPeriodDto>>>
    {
    }
}
