using LMS.Application.Common.Models;
using LMS.Application.Features.InstructorBanPolicy.DTOs;
using MediatR;

namespace LMS.Application.Features.InstructorBanPolicy.Commands.UpdateInstructorBanPolicy
{
    public class UpdateInstructorBanPolicyCommand
        : IRequest<Result<InstructorBanPolicyDto>>
    {
        public bool AutoBanEnabled { get; set; } = true;

        public int DurationHours { get; set; } = 48;
    }
}
