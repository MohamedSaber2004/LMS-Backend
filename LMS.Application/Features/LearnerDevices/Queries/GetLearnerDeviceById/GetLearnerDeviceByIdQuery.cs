using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Queries.GetLearnerDeviceById
{
    public class GetLearnerDeviceByIdQuery : IRequest<Result<LearnerDeviceDto>>
    {
        public Guid DeviceId { get; set; }
        public Guid? LearnerId { get; set; }
    }
}
