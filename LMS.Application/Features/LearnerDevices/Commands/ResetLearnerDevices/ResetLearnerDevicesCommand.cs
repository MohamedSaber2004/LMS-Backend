using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Commands.ResetLearnerDevices
{
    public class ResetLearnerDevicesCommand : IRequest<Result<string>>
    {
        public Guid LearnerId { get; set; }
    }
}
