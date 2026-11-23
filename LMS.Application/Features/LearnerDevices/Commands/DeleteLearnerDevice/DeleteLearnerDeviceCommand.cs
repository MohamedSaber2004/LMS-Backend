using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Commands.DeleteLearnerDevice
{
    public class DeleteLearnerDeviceCommand : IRequest<Result<string>>
    {
        public Guid LearnerId { get; set; }
        public Guid DeviceId { get; set; }
    }
}
