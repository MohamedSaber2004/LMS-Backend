using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Queries.GetLearnerDevicePolicy
{
    public class GetLearnerDevicePolicyQuery
        : IRequest<Result<LearnerDevicePolicyDto>>
    {
    }
}
