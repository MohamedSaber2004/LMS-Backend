using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.TrialPeriods.Commands.Admin.DeleteTrialPeriod
{
    public class DeleteTrialPeriodCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
    }
}
