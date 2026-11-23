using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Commands.UpdateLearnerDevicePolicy
{
    public class UpdateLearnerDevicePolicyCommand
        : IRequest<Result<LearnerDevicePolicyDto>>
    {
        public int InactivityDays { get; set; } = 30;
    }
}
